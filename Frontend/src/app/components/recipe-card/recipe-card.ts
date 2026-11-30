import { Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Recipe } from '../../model/recipe';

@Component({
  selector: 'app-recipe-card',
  imports: [RouterLink],
  templateUrl: './recipe-card.html',
})
export class RecipeCard {
  readonly recipe = input.required<Recipe>();
  readonly showStatus = input(false);

  ratingLabel(): string {
    const recipe = this.recipe();
    if (recipe.averageRating === null || recipe.ratingCount === 0) {
      return 'No ratings';
    }

    return `${recipe.averageRating.toFixed(1)} (${recipe.ratingCount})`;
  }
}
