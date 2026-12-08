import { DatePipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { Comment, Recipe } from '../../model/recipe';
import { readApiError } from '../../services/api-error';
import { AuthService } from '../../services/auth';
import { FavoriteService } from '../../services/favorite';
import { RecipeService } from '../../services/recipe';

@Component({
  selector: 'app-recipe-detail',
  imports: [DatePipe, ReactiveFormsModule, RouterLink],
  templateUrl: './recipe-detail.html',
})
export class RecipeDetail implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly recipesApi = inject(RecipeService);
  private readonly favoritesApi = inject(FavoriteService);
  private readonly formBuilder = inject(FormBuilder);

  readonly auth = inject(AuthService);
  readonly recipe = signal<Recipe | null>(null);
  readonly comments = signal<Comment[]>([]);
  readonly isFavorite = signal(false);
  readonly errorMessage = signal('');
  readonly notice = signal('');
  readonly stars = [1, 2, 3, 4, 5];

  readonly commentForm = this.formBuilder.nonNullable.group({
    text: ['', [Validators.required, Validators.maxLength(1000)]],
  });

  readonly rejectForm = this.formBuilder.nonNullable.group({
    reason: ['', [Validators.required, Validators.maxLength(500)]],
  });

  ngOnInit(): void {
    let navigationNotice = this.navigationNotice();
    this.route.paramMap.subscribe((params) => {
      const id = Number(params.get('id'));
      this.load(id);
      if (navigationNotice) {
        this.notice.set(navigationNotice);
        navigationNotice = '';
      }
    });
  }

  private navigationNotice(): string {
    const state: unknown = history.state;
    if (typeof state !== 'object' || state === null) {
      return '';
    }
    const notice = (state as Record<string, unknown>)['notice'];
    return typeof notice === 'string' ? notice : '';
  }

  private load(id: number): void {
    this.errorMessage.set('');
    this.notice.set('');
    this.recipesApi.getById(id).subscribe({
      next: (recipe) => {
        this.recipe.set(recipe);
        this.loadComments(recipe.id);
        this.loadFavorite(recipe.id);
      },
      error: (error: unknown) => {
        this.recipe.set(null);
        this.errorMessage.set(readApiError(error, 'Recipe was not found.'));
      },
    });
  }

  private loadComments(id: number): void {
    this.recipesApi.comments(id).subscribe({
      next: (comments) => this.comments.set(comments),
      error: () => this.comments.set([]),
    });
  }

  private loadFavorite(id: number): void {
    if (!this.auth.isAuthenticated()) {
      this.isFavorite.set(false);
      return;
    }

    this.favoritesApi.mine().subscribe({
      next: (favorites) => this.isFavorite.set(favorites.some((favorite) => favorite.recipeId === id)),
      error: () => this.isFavorite.set(false),
    });
  }

  canManage(): boolean {
    const recipe = this.recipe();
    const user = this.auth.user();
    return recipe !== null && user !== null && (this.auth.isAdmin() || user.id === recipe.authorId);
  }

  canSubmit(): boolean {
    const recipe = this.recipe();
    const user = this.auth.user();
    return (
      recipe !== null &&
      user !== null &&
      user.id === recipe.authorId &&
      (recipe.status === 'Draft' || recipe.status === 'Rejected')
    );
  }

  addComment(): void {
    const recipe = this.recipe();
    this.commentForm.markAllAsTouched();
    if (recipe === null || this.commentForm.invalid) {
      return;
    }

    this.recipesApi.addComment(recipe.id, this.commentForm.controls.text.value.trim()).subscribe({
      next: () => {
        this.commentForm.reset();
        this.loadComments(recipe.id);
      },
      error: (error: unknown) => this.errorMessage.set(readApiError(error, 'Could not add the comment.')),
    });
  }

  removeComment(commentId: number): void {
    const recipe = this.recipe();
    if (recipe === null) {
      return;
    }

    this.recipesApi.deleteComment(recipe.id, commentId).subscribe({
      next: () => this.loadComments(recipe.id),
      error: (error: unknown) => this.errorMessage.set(readApiError(error, 'Could not delete the comment.')),
    });
  }

  rate(value: number): void {
    const recipe = this.recipe();
    if (recipe === null) {
      return;
    }

    this.recipesApi.rate(recipe.id, value).subscribe({
      next: (updated) => this.recipe.set(updated),
      error: (error: unknown) => this.errorMessage.set(readApiError(error, 'Could not save the rating.')),
    });
  }

  toggleFavorite(): void {
    const recipe = this.recipe();
    if (recipe === null) {
      return;
    }

    const onError = (error: unknown) => this.errorMessage.set(readApiError(error, 'Could not update favorites.'));
    if (this.isFavorite()) {
      this.recipesApi.removeFavorite(recipe.id).subscribe({
        next: () => this.isFavorite.set(false),
        error: onError,
      });
      return;
    }

    this.recipesApi.addFavorite(recipe.id).subscribe({
      next: () => this.isFavorite.set(true),
      error: onError,
    });
  }

  submitRecipe(): void {
    const recipe = this.recipe();
    if (recipe === null) {
      return;
    }

    this.recipesApi.submit(recipe.id).subscribe({
      next: () => this.load(recipe.id),
      error: (error: unknown) => this.errorMessage.set(readApiError(error, 'Could not submit the recipe.')),
    });
  }

  approve(): void {
    const recipe = this.recipe();
    if (recipe === null) {
      return;
    }

    this.recipesApi.approve(recipe.id).subscribe({
      next: () => this.load(recipe.id),
      error: (error: unknown) => this.errorMessage.set(readApiError(error, 'Could not approve the recipe.')),
    });
  }

  reject(): void {
    const recipe = this.recipe();
    this.rejectForm.markAllAsTouched();
    if (recipe === null || this.rejectForm.invalid) {
      return;
    }

    this.recipesApi.reject(recipe.id, this.rejectForm.controls.reason.value.trim()).subscribe({
      next: () => {
        this.rejectForm.reset();
        this.load(recipe.id);
      },
      error: (error: unknown) => this.errorMessage.set(readApiError(error, 'Could not reject the recipe.')),
    });
  }

  remove(): void {
    const recipe = this.recipe();
    if (recipe === null || !window.confirm(`Delete ${recipe.title}?`)) {
      return;
    }

    this.recipesApi.delete(recipe.id).subscribe({
      next: () => void this.router.navigateByUrl('/'),
      error: (error: unknown) => this.errorMessage.set(readApiError(error, 'Could not delete the recipe.')),
    });
  }

  canDeleteComment(comment: Comment): boolean {
    const user = this.auth.user();
    return user !== null && (this.auth.isAdmin() || user.id === comment.userId);
  }
}
