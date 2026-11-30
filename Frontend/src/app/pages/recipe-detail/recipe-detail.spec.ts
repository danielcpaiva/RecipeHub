import { TestBed } from '@angular/core/testing';
import { ActivatedRoute, provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { AuthService } from '../../services/auth';
import { FavoriteService } from '../../services/favorite';
import { RecipeService } from '../../services/recipe';
import { administrator, createAuthDouble, member } from '../../testing/auth-double';
import { activatedRouteDouble } from '../../testing/route-double';
import { sampleRecipe } from '../../testing/sample-recipe';
import { RecipeDetail } from './recipe-detail';

describe('RecipeDetail', () => {
  async function setup(user: Parameters<typeof createAuthDouble>[0], status: 'Approved' | 'Draft' = 'Approved') {
    const recipe = sampleRecipe({ status });
    const recipesApi = {
      getById: vi.fn().mockReturnValue(of(recipe)),
      comments: vi.fn().mockReturnValue(
        of([
          {
            id: 9,
            text: 'Muito bom.',
            recipeId: recipe.id,
            userId: 7,
            userName: 'Rui Ferreira',
            createdAt: '2026-01-02T00:00:00Z',
          },
        ]),
      ),
      addComment: vi.fn().mockReturnValue(of(undefined)),
      rate: vi.fn().mockReturnValue(of(sampleRecipe({ averageRating: 4, ratingCount: 1 }))),
      addFavorite: vi.fn(),
      removeFavorite: vi.fn(),
      deleteComment: vi.fn(),
      submit: vi.fn(),
      approve: vi.fn(),
      reject: vi.fn(),
      delete: vi.fn(),
    };
    const favoritesApi = { mine: vi.fn().mockReturnValue(of([])) };
    await TestBed.configureTestingModule({
      imports: [RecipeDetail],
      providers: [
        provideRouter([]),
        { provide: ActivatedRoute, useValue: activatedRouteDouble({ id: '3' }) },
        { provide: AuthService, useValue: createAuthDouble(user) },
        { provide: RecipeService, useValue: recipesApi },
        { provide: FavoriteService, useValue: favoritesApi },
      ],
    }).compileComponents();

    const fixture = TestBed.createComponent(RecipeDetail);
    fixture.detectChanges();
    return { fixture, recipesApi };
  }

  it('shows the recipe and lets its author manage a draft', async () => {
    const { fixture } = await setup(member, 'Draft');
    const component = fixture.componentInstance;

    expect(fixture.nativeElement.textContent).toContain('Caldo verde');
    expect(fixture.nativeElement.textContent).toContain('Recipe author: Ana Silva');
    expect(fixture.nativeElement.textContent).toContain('Draft');
    expect(component.canManage()).toBe(true);
    expect(component.canSubmit()).toBe(true);
  });

  it('hides management from a different cook and blocks an empty comment', async () => {
    const { fixture, recipesApi } = await setup({ ...member, id: 8 });
    const component = fixture.componentInstance;

    expect(fixture.nativeElement.textContent).not.toContain('Approved');
    expect(component.canManage()).toBe(false);
    expect(component.canSubmit()).toBe(false);
    component.addComment();
    expect(recipesApi.addComment).not.toHaveBeenCalled();
  });

  it('saves a rating and lets an administrator remove someone else comment', async () => {
    const { fixture, recipesApi } = await setup(administrator);
    const component = fixture.componentInstance;

    component.rate(4);
    expect(recipesApi.rate).toHaveBeenCalledWith(3, 4);
    expect(component.canDeleteComment(component.comments()[0])).toBe(true);
  });
});
