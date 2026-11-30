import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { SiteFooter } from './site-footer';

describe('SiteFooter', () => {
  it('links back to the catalog and to account creation', async () => {
    await TestBed.configureTestingModule({
      imports: [SiteFooter],
      providers: [provideRouter([])],
    }).compileComponents();

    const fixture = TestBed.createComponent(SiteFooter);
    fixture.detectChanges();
    const links = [...fixture.nativeElement.querySelectorAll('a')].map((link) => link.getAttribute('href'));

    expect(links).toContain('/');
    expect(links).toContain('/login');
    expect(links).toContain('/register');
  });
});
