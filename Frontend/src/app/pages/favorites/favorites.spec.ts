import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { FavoriteService } from '../../services/favorite';
import { RecipeService } from '../../services/recipe';
import { Favorites } from './favorites';

describe('Favorites', () => {
  async function setup(items: { id: number; recipeId: number; recipeTitle: string; recipeStatus: 'Approved' }[]) {
    const favoritesApi = { mine: vi.fn().mockReturnValue(of(items)) };
    const recipesApi = { removeFavorite: vi.fn().mockReturnValue(of(undefined)) };
    await TestBed.configureTestingModule({
      imports: [Favorites],
      providers: [
        provideRouter([]),
        { provide: FavoriteService, useValue: favoritesApi },
        { provide: RecipeService, useValue: recipesApi },
      ],
    }).compileComponents();

    const fixture = TestBed.createComponent(Favorites);
    fixture.detectChanges();
    return { fixture, favoritesApi, recipesApi };
  }

  it('explains an empty list', async () => {
    const { fixture } = await setup([]);

    expect(fixture.nativeElement.textContent).toContain('No favorites yet');
  });

  it('removes a saved recipe and reloads the list', async () => {
    const { fixture, favoritesApi, recipesApi } = await setup([
      { id: 8, recipeId: 3, recipeTitle: 'Caldo verde', recipeStatus: 'Approved' },
    ]);
    const button = [...fixture.nativeElement.querySelectorAll('button')].find((element) =>
      (element.textContent ?? '').includes('Remove'),
    ) as HTMLButtonElement;

    button.click();

    expect(recipesApi.removeFavorite).toHaveBeenCalledWith(3);
    expect(favoritesApi.mine).toHaveBeenCalledTimes(2);
  });
});
