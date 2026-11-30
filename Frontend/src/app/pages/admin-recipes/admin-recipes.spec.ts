import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { of } from 'rxjs';
import { RecipeService } from '../../services/recipe';
import { sampleRecipe } from '../../testing/sample-recipe';
import { AdminRecipes } from './admin-recipes';

describe('AdminRecipes', () => {
  async function setup() {
    const recipesApi = {
      search: vi.fn().mockReturnValue(of([sampleRecipe({ status: 'Pending' })])),
      approve: vi.fn().mockReturnValue(of(undefined)),
      reject: vi.fn().mockReturnValue(of(undefined)),
      delete: vi.fn().mockReturnValue(of(undefined)),
    };
    await TestBed.configureTestingModule({
      imports: [AdminRecipes],
      providers: [provideRouter([]), { provide: RecipeService, useValue: recipesApi }],
    }).compileComponents();

    const fixture = TestBed.createComponent(AdminRecipes);
    fixture.detectChanges();
    return { fixture, recipesApi };
  }

  it('starts on the pending queue and approves a recipe', async () => {
    const { fixture, recipesApi } = await setup();

    expect(recipesApi.search).toHaveBeenCalledWith({ status: 'Pending' });
    const approve = [...fixture.nativeElement.querySelectorAll('button')].find((element) =>
      (element.textContent ?? '').includes('Approve'),
    ) as HTMLButtonElement;
    approve.click();

    expect(recipesApi.approve).toHaveBeenCalledWith(3);
  });

  it('requires a reason before rejecting', async () => {
    const { fixture, recipesApi } = await setup();

    fixture.componentInstance.startReject(3);
    fixture.componentInstance.reject(3);

    expect(recipesApi.reject).not.toHaveBeenCalled();

    fixture.componentInstance.rejectForm.controls.reason.setValue(' Falta o passo final. ');
    fixture.componentInstance.reject(3);

    expect(recipesApi.reject).toHaveBeenCalledWith(3, 'Falta o passo final.');
  });

  it('deletes a recipe only after confirmation', async () => {
    const { fixture, recipesApi } = await setup();
    const confirm = vi.spyOn(window, 'confirm').mockReturnValue(false);
    const recipe = sampleRecipe({ status: 'Pending' });

    fixture.componentInstance.remove(recipe);
    expect(recipesApi.delete).not.toHaveBeenCalled();

    confirm.mockReturnValue(true);
    fixture.componentInstance.remove(recipe);
    expect(recipesApi.delete).toHaveBeenCalledWith(3);
  });
});
