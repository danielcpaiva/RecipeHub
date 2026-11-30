import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Recipe, recipeStatuses } from '../../model/recipe';
import { readApiError } from '../../services/api-error';
import { RecipeService } from '../../services/recipe';

@Component({
  selector: 'app-admin-recipes',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './admin-recipes.html',
})
export class AdminRecipes implements OnInit {
  private readonly recipesApi = inject(RecipeService);
  private readonly formBuilder = inject(FormBuilder);

  readonly statuses = recipeStatuses;
  readonly recipes = signal<Recipe[]>([]);
  readonly errorMessage = signal('');
  readonly rejectingId = signal<number | null>(null);

  readonly filters = this.formBuilder.nonNullable.group({ status: 'Pending' });
  readonly rejectForm = this.formBuilder.nonNullable.group({
    reason: ['', [Validators.required, Validators.maxLength(500)]],
  });

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    const status = this.filters.controls.status.value;
    this.recipesApi
      .search({ status: status ? (status as (typeof recipeStatuses)[number]) : undefined })
      .subscribe({
        next: (recipes) => {
          this.recipes.set(recipes);
          this.errorMessage.set('');
        },
        error: (error: unknown) => this.errorMessage.set(readApiError(error, 'Could not load recipes.')),
      });
  }

  approve(id: number): void {
    this.recipesApi.approve(id).subscribe({
      next: () => this.load(),
      error: (error: unknown) => this.errorMessage.set(readApiError(error, 'Could not approve the recipe.')),
    });
  }

  startReject(id: number): void {
    this.rejectingId.set(id);
    this.rejectForm.reset();
  }

  reject(id: number): void {
    this.rejectForm.markAllAsTouched();
    if (this.rejectForm.invalid) {
      return;
    }

    this.recipesApi.reject(id, this.rejectForm.controls.reason.value.trim()).subscribe({
      next: () => {
        this.rejectingId.set(null);
        this.load();
      },
      error: (error: unknown) => this.errorMessage.set(readApiError(error, 'Could not reject the recipe.')),
    });
  }

  remove(recipe: Recipe): void {
    if (!window.confirm(`Delete ${recipe.title}?`)) {
      return;
    }

    this.recipesApi.delete(recipe.id).subscribe({
      next: () => this.load(),
      error: (error: unknown) => this.errorMessage.set(readApiError(error, 'Could not delete the recipe.')),
    });
  }
}
