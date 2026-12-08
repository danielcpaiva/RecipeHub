import { TestBed } from '@angular/core/testing';
import { ActivatedRoute, provideRouter, Router } from '@angular/router';
import { of } from 'rxjs';
import { Recipe } from '../../model/recipe';
import { CategoryService } from '../../services/category';
import { RecipeService } from '../../services/recipe';
import { activatedRouteDouble } from '../../testing/route-double';
import { sampleRecipe } from '../../testing/sample-recipe';
import { RecipeForm } from './recipe-form';

describe('RecipeForm', () => {
  const caldoVerde = sampleRecipe({
    ingredients: [
      { title: 'Couve galega', quantity: 200, unit: 'Grams' },
      { title: 'Batata', quantity: 500, unit: 'Grams' },
      { title: 'Azeite', quantity: 30, unit: 'Milliliters' },
    ],
    steps: [
      { title: 'Finalizar', description: 'Junte a couve.', order: 2 },
      { title: 'Cozer', description: 'Coza a batata.', order: 1 },
    ],
  });

  async function setup(existing: Recipe | null = null) {
    const recipesApi = {
      getById: vi.fn().mockReturnValue(of(existing)),
      create: vi.fn().mockReturnValue(of(sampleRecipe())),
      update: vi.fn().mockReturnValue(of(undefined)),
      submit: vi.fn().mockReturnValue(of(undefined)),
    };
    const categoriesApi = { getAll: vi.fn().mockReturnValue(of([{ id: 1, title: 'Entradas' }])) };
    await TestBed.configureTestingModule({
      imports: [RecipeForm],
      providers: [
        provideRouter([]),
        {
          provide: ActivatedRoute,
          useValue: activatedRouteDouble(existing ? { id: String(existing.id) } : {}),
        },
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

  function inputValues(fixture: { nativeElement: HTMLElement }, prefix: string): string[] {
    return Array.from(fixture.nativeElement.querySelectorAll<HTMLInputElement>(`[id^="${prefix}"]`)).map(
      (input) => input.value,
    );
  }

  it('shows every loaded ingredient and step, including the first row', async () => {
    const { fixture } = await setup(caldoVerde);
    fixture.detectChanges();

    expect(inputValues(fixture, 'ingredient-title-')).toEqual(['Couve galega', 'Batata', 'Azeite']);
    expect(inputValues(fixture, 'ingredient-qty-')).toEqual(['200', '500', '30']);
    expect(inputValues(fixture, 'ingredient-unit-')).toEqual(['Grams', 'Grams', 'Milliliters']);
    expect(inputValues(fixture, 'step-title-')).toEqual(['Cozer', 'Finalizar']);
  });

  it('saves what was typed in the first row', async () => {
    const { fixture, recipesApi, router } = await setup(caldoVerde);
    vi.spyOn(router, 'navigate').mockResolvedValue(true);
    recipesApi.getById.mockReturnValue(of({ ...caldoVerde, status: 'Pending' }));
    fixture.detectChanges();
    const input = fixture.nativeElement.querySelector('#ingredient-title-0') as HTMLInputElement;
    input.value = 'Couve portuguesa';
    input.dispatchEvent(new Event('input'));

    fixture.componentInstance.save(false);

    expect(recipesApi.update).toHaveBeenCalledWith(
      3,
      expect.objectContaining({
        ingredients: expect.arrayContaining([{ title: 'Couve portuguesa', quantity: 200, unit: 'Grams' }]),
      }),
    );
  });

  it('only saves an approved recipe and sends it back for review', async () => {
    const { fixture, recipesApi, router } = await setup(caldoVerde);
    const navigate = vi.spyOn(router, 'navigate').mockResolvedValue(true);
    recipesApi.getById.mockReturnValue(of({ ...caldoVerde, status: 'Pending' }));
    fixture.detectChanges();

    expect(fixture.nativeElement.textContent).not.toContain('Save and submit');

    fixture.componentInstance.save(false);
    await fixture.whenStable();

    expect(recipesApi.submit).not.toHaveBeenCalled();
    expect(navigate).toHaveBeenCalledWith(['/recipes', 3], {
      state: { notice: 'Changes saved, recipe sent for review.' },
    });
  });

  it('submits a draft and confirms it', async () => {
    const draft = { ...caldoVerde, status: 'Draft' as const };
    const { fixture, recipesApi, router } = await setup(draft);
    const navigate = vi.spyOn(router, 'navigate').mockResolvedValue(true);
    fixture.detectChanges();

    expect(fixture.nativeElement.textContent).toContain('Save and submit');

    fixture.componentInstance.save(true);
    await fixture.whenStable();

    expect(recipesApi.submit).toHaveBeenCalledWith(3);
    expect(navigate).toHaveBeenCalledWith(['/recipes', 3], {
      state: { notice: 'Recipe submitted for review.' },
    });
  });
});
