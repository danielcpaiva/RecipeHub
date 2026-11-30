import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { RecipeService } from '../../services/recipe';
import { sampleRecipe } from '../../testing/sample-recipe';
import { MyRecipes } from './my-recipes';

describe('MyRecipes', () => {
  it('lists only the signed-in cook recipes and can submit a draft', async () => {
    const recipesApi = {
      search: vi.fn().mockReturnValue(of([sampleRecipe({ status: 'Draft' })])),
      submit: vi.fn().mockReturnValue(of(undefined)),
    };
    await TestBed.configureTestingModule({
      imports: [MyRecipes],
      providers: [provideRouter([]), { provide: RecipeService, useValue: recipesApi }],
    }).compileComponents();

    const fixture = TestBed.createComponent(MyRecipes);
    fixture.detectChanges();

    expect(recipesApi.search).toHaveBeenCalledWith({ mine: true, status: undefined });
    expect(fixture.nativeElement.textContent).toContain('Caldo verde');

    const button = [...fixture.nativeElement.querySelectorAll('button')].find((element) =>
      (element.textContent ?? '').includes('Submit'),
    ) as HTMLButtonElement;
    button.click();

    expect(recipesApi.submit).toHaveBeenCalledWith(3);
  });
});
