import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { RecipeCard } from '../../components/recipe-card/recipe-card';
import { Category, difficulties, Recipe } from '../../model/recipe';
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

    this.recipesApi
      .search({
        title: values.title.trim() || undefined,
        ingredient: values.ingredient.trim() || undefined,
        categoryId: values.categoryId ? Number(values.categoryId) : undefined,
        difficulty: values.difficulty ? (values.difficulty as (typeof difficulties)[number]) : undefined,
        maxDuration: values.maxDuration ? Number(values.maxDuration) : undefined,
      })
      .subscribe({
        next: (recipes) => {
          this.recipes.set(recipes);
          this.isLoading.set(false);
        },
        error: (error: unknown) => {
          this.recipes.set([]);
          this.isLoading.set(false);
          this.errorMessage.set(readApiError(error, 'Could not load recipes.'));
        },
      });
  }

  clear(): void {
    this.form.reset({ title: '', ingredient: '', categoryId: '', difficulty: '', maxDuration: '' });
    this.search();
  }
}
