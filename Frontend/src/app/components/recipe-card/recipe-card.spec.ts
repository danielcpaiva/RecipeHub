import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { sampleRecipe } from '../../testing/sample-recipe';
import { RecipeCard } from './recipe-card';

describe('RecipeCard', () => {
  async function setup(showStatus = false, averageRating: number | null = null, ratingCount = 0) {
    await TestBed.configureTestingModule({
      imports: [RecipeCard],
      providers: [provideRouter([])],
    }).compileComponents();

    const fixture = TestBed.createComponent(RecipeCard);
    fixture.componentRef.setInput('recipe', sampleRecipe({ averageRating, ratingCount, status: 'Pending' }));
    fixture.componentRef.setInput('showStatus', showStatus);
    fixture.detectChanges();
    return fixture;
  }

  it('links to the recipe and says when it has no ratings', async () => {
    const fixture = await setup();
    const link = fixture.nativeElement.querySelector('a') as HTMLAnchorElement;

    expect(link.getAttribute('href')).toBe('/recipes/3');
    expect(link.textContent).toContain('Caldo verde');
    expect(link.textContent).toContain('No ratings');
    expect(link.textContent).not.toContain('Pending');
  });

  it('shows the average and the status when requested', async () => {
    const fixture = await setup(true, 4.5, 2);
    const text = fixture.nativeElement.textContent as string;

    expect(text).toContain('4.5 (2)');
    expect(text).toContain('Pending');
    expect(text).toContain('Entradas');
  });
});
