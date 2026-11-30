import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { App } from './app';
import { AuthService } from './services/auth';
import { createAuthDouble } from './testing/auth-double';

describe('App', () => {
  it('renders the header and the footer around the page outlet', async () => {
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [provideRouter([]), { provide: AuthService, useValue: createAuthDouble() }],
    }).compileComponents();

    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();

    const text = fixture.nativeElement.textContent as string;
    expect(text).toContain('RecipeHub');
    expect(text).toContain('Sign in');
    expect(text).toContain('Household recipes');
    expect(fixture.nativeElement.querySelector('router-outlet')).not.toBeNull();
  });
});
