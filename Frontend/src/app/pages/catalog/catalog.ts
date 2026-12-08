import { Component, inject, OnInit, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { catchError, of, Subject, switchMap } from 'rxjs';
import { RecipeCard } from '../../components/recipe-card/recipe-card';
import { Category, difficulties, Recipe, RecipeSearch } from '../../model/recipe';
import { readApiError } from '../../services/api-error';
import { AuthService } from '../../services/auth';
import { CategoryService } from '../../services/category';
import { RecipeService } from '../../services/recipe';

@Component({
  selector: 'app-catalog',
  imports: [ReactiveFormsModule, RouterLink, RecipeCard],
  templateUrl: './catalog.html',
})
export class Catalog implements OnInit {
  private readonly recipesApi = inject(RecipeService);
  private readonly categoriesApi = inject(CategoryService);
  private readonly formBuilder = inject(FormBuilder);
  private readonly searches = new Subject<RecipeSearch>();

  readonly auth = inject(AuthService);
  readonly difficulties = difficulties;
  readonly categories = signal<Category[]>([]);
  readonly recipes = signal<Recipe[]>([]);
  readonly errorMessage = signal('');
  readonly isLoading = signal(true);

  readonly form = this.formBuilder.nonNullable.group({
    title: '',
    ingredient: '',
    categoryId: '',
    difficulty: '',
    maxDuration: '',
  });

  constructor() {
    this.searches
      .pipe(
        switchMap((filters) =>
          this.recipesApi.search(filters).pipe(
            catchError((error: unknown) => {
              this.errorMessage.set(readApiError(error, 'Could not load recipes.'));
              return of<Recipe[]>([]);
            }),
          ),
        ),
        takeUntilDestroyed(),
      )
      .subscribe((recipes) => {
        this.recipes.set(recipes);
        this.isLoading.set(false);
      });
  }

  ngOnInit(): void {
    this.categoriesApi.getAll().subscribe({
      next: (categories) => this.categories.set(categories),
      error: () => this.categories.set([]),
    });
    this.search();
  }

  search(): void {
    this.isLoading.set(true);
    this.errorMessage.set('');
    const values = this.form.getRawValue();

    this.searches.next({
      title: values.title.trim() || undefined,
      ingredient: values.ingredient.trim() || undefined,
      categoryId: values.categoryId ? Number(values.categoryId) : undefined,
      difficulty: values.difficulty ? (values.difficulty as (typeof difficulties)[number]) : undefined,
      maxDuration: values.maxDuration ? Number(values.maxDuration) : undefined,
    });
  }

  clear(): void {
    this.form.reset({ title: '', ingredient: '', categoryId: '', difficulty: '', maxDuration: '' });
    this.search();
  }
}
