import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Favorite } from '../../model/recipe';
import { readApiError } from '../../services/api-error';
import { FavoriteService } from '../../services/favorite';
import { RecipeService } from '../../services/recipe';

@Component({
  selector: 'app-favorites',
  imports: [RouterLink],
  templateUrl: './favorites.html',
})
export class Favorites implements OnInit {
  private readonly favoritesApi = inject(FavoriteService);
  private readonly recipesApi = inject(RecipeService);

  readonly favorites = signal<Favorite[]>([]);
  readonly errorMessage = signal('');

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.favoritesApi.mine().subscribe({
      next: (favorites) => {
        this.favorites.set(favorites);
        this.errorMessage.set('');
      },
      error: (error: unknown) => this.errorMessage.set(readApiError(error, 'Could not load favorites.')),
    });
  }

  remove(recipeId: number): void {
    this.recipesApi.removeFavorite(recipeId).subscribe({
      next: () => this.load(),
      error: (error: unknown) => this.errorMessage.set(readApiError(error, 'Could not remove the favorite.')),
    });
  }
}
