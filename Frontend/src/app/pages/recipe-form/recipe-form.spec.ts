import { TestBed } from '@angular/core/testing';
import { ActivatedRoute, provideRouter, Router } from '@angular/router';
import { of } from 'rxjs';
import { CategoryService } from '../../services/category';
import { RecipeService } from '../../services/recipe';
import { activatedRouteDouble } from '../../testing/route-double';
import { sampleRecipe } from '../../testing/sample-recipe';
import { RecipeForm } from './recipe-form';

describe('RecipeForm', () => {
  async function setup() {
    const recipesApi = {
      getById: vi.fn(),
      create: vi.fn().mockReturnValue(of(sampleRecipe())),
      update: vi.fn(),
      submit: vi.fn(),
    };
    const categoriesApi = { getAll: vi.fn().mockReturnValue(of([{ id: 1, title: 'Entradas' }])) };
    await TestBed.configureTestingModule({
      imports: [RecipeForm],
      providers: [
        provideRouter([]),
        { provide: ActivatedRoute, useValue: activatedRouteDouble() },
        { provide: RecipeService, useValue: recipesApi },
        { provide: CategoryService, useValue: categoriesApi },
      ],
    }).compileComponents();

    const fixture = TestBed.createComponent(RecipeForm);
    fixture.detectChanges();
    return { fixture, recipesApi, router: TestBed.inject(Router) };
  }

  it('keeps at least one ingredient row and tracks selected categories', async () => {
    const { fixture } = await setup();
    const component = fixture.componentInstance;

    expect(component.form.controls.ingredients.length).toBe(1);
    component.removeIngredient(0);
    expect(component.form.controls.ingredients.length).toBe(1);

    component.addIngredient();
    expect(component.form.controls.ingredients.length).toBe(2);

    component.toggleCategory(1, true);
    expect(component.categoryChecked(1)).toBe(true);
    component.toggleCategory(1, false);
    expect(component.categoryChecked(1)).toBe(false);
  });

  it('does not create a recipe until the required fields are filled', async () => {
    const { fixture, recipesApi } = await setup();

    fixture.componentInstance.save(false);

    expect(recipesApi.create).not.toHaveBeenCalled();
  });

  it('creates a draft and opens it', async () => {
    const { fixture, recipesApi, router } = await setup();
    const navigate = vi.spyOn(router, 'navigate').mockResolvedValue(true);
    const component = fixture.componentInstance;
    component.form.patchValue({
      title: 'Caldo verde',
      description: 'Sopa tradicional.',
      instructions: 'Coza a batata.',
      durationInMinutes: 40,
      difficulty: 'Easy',
      categoryIds: [1],
    });
    component.form.controls.ingredients.at(0).patchValue({ title: 'Couve', quantity: 100, unit: 'Grams' });

    component.save(false);
    await fixture.whenStable();

    expect(recipesApi.create).toHaveBeenCalledWith(
      expect.objectContaining({
        title: 'Caldo verde',
        categoryIds: [1],
        ingredients: [{ title: 'Couve', quantity: 100, unit: 'Grams' }],
      }),
    );
    expect(navigate).toHaveBeenCalledWith(['/recipes', 3]);
  });
});
