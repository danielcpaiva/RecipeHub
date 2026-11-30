import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Recipe, recipeStatuses } from '../../model/recipe';
import { readApiError } from '../../services/api-error';
import { RecipeService } from '../../services/recipe';

@Component({
  selector: 'app-my-recipes',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './my-recipes.html',
})
export class MyRecipes implements OnInit {
  private readonly recipesApi = inject(RecipeService);
  private readonly formBuilder = inject(FormBuilder);

  readonly statuses = recipeStatuses;
  readonly recipes = signal<Recipe[]>([]);
  readonly errorMessage = signal('');

  readonly form = this.formBuilder.nonNullable.group({
    status: '',
  });

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    const status = this.form.controls.status.value;
    this.recipesApi
      .search({
        mine: true,
        status: status ? (status as (typeof recipeStatuses)[number]) : undefined,
      })
      .subscribe({
        next: (recipes) => {
          this.recipes.set(recipes);
          this.errorMessage.set('');
        },
        error: (error: unknown) => this.errorMessage.set(readApiError(error, 'Could not load your recipes.')),
      });
  }

  submit(id: number): void {
    this.recipesApi.submit(id).subscribe({
      next: () => this.load(),
      error: (error: unknown) => this.errorMessage.set(readApiError(error, 'Could not submit the recipe.')),
    });
  }
}
