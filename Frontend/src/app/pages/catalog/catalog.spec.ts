import { HttpErrorResponse } from '@angular/common/http';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of, Subject, throwError } from 'rxjs';
import { Recipe } from '../../model/recipe';
import { AuthService } from '../../services/auth';
import { CategoryService } from '../../services/category';
import { RecipeService } from '../../services/recipe';
import { createAuthDouble, member } from '../../testing/auth-double';
import { sampleRecipe } from '../../testing/sample-recipe';
import { Catalog } from './catalog';

describe('Catalog', () => {
  async function setup(signedIn: boolean) {
    const recipesApi = { search: vi.fn().mockReturnValue(of([sampleRecipe()])) };
    const categoriesApi = { getAll: vi.fn().mockReturnValue(of([{ id: 1, title: 'Entradas' }])) };
    await TestBed.configureTestingModule({
      imports: [Catalog],
      providers: [
        provideRouter([]),
        { provide: AuthService, useValue: createAuthDouble(signedIn ? member : null) },
        { provide: RecipeService, useValue: recipesApi },
        { provide: CategoryService, useValue: categoriesApi },
      ],
    }).compileComponents();

    const fixture = TestBed.createComponent(Catalog);
    fixture.detectChanges();
    return { fixture, recipesApi };
  }

  it('invites a guest to create an account and lists the published recipes', async () => {
    const { fixture, recipesApi } = await setup(false);

    expect(recipesApi.search).toHaveBeenCalledWith({
      title: undefined,
      ingredient: undefined,
      categoryId: undefined,
      difficulty: undefined,
      maxDuration: undefined,
    });
    const text = fixture.nativeElement.textContent as string;
    expect(text).toContain('Create an account');
    expect(text).toContain('Caldo verde');
    expect(text).toContain('Entradas');
  });

  it('offers a signed-in cook a way to add a recipe', async () => {
    const { fixture } = await setup(true);

    expect(fixture.nativeElement.textContent).toContain('Add a recipe');
  });

  it('searches with the filled filters', async () => {
    const { fixture, recipesApi } = await setup(false);
    fixture.componentInstance.form.setValue({
      title: ' verde ',
      ingredient: 'couve',
      categoryId: '1',
      difficulty: 'Easy',
      maxDuration: '45',
    });

    fixture.componentInstance.search();

    expect(recipesApi.search).toHaveBeenLastCalledWith({
      title: 'verde',
      ingredient: 'couve',
      categoryId: 1,
      difficulty: 'Easy',
      maxDuration: 45,
    });
  });

  it('ignores the response of an earlier search that arrives late', async () => {
    const { fixture, recipesApi } = await setup(false);
    const earlier = new Subject<Recipe[]>();
    const latest = new Subject<Recipe[]>();
    recipesApi.search.mockReturnValueOnce(earlier).mockReturnValueOnce(latest);

    fixture.componentInstance.form.controls.title.setValue('Caldo');
    fixture.componentInstance.search();
    fixture.componentInstance.form.controls.title.setValue('ZZRevisaoSemResultado');
    fixture.componentInstance.search();
    latest.next([]);
    earlier.next([sampleRecipe()]);
    fixture.detectChanges();

    expect(fixture.componentInstance.recipes()).toEqual([]);
    expect(earlier.observed).toBe(false);
  });

  it('shows the server message when the catalog cannot be loaded', async () => {
    const { fixture, recipesApi } = await setup(false);
    recipesApi.search.mockReturnValue(
      throwError(() => new HttpErrorResponse({ status: 500, error: { detail: 'The catalog is unavailable.' } })),
    );

    fixture.componentInstance.search();
    fixture.detectChanges();

    expect(fixture.nativeElement.textContent).toContain('The catalog is unavailable.');
  });
});
