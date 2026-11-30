import { TestBed } from '@angular/core/testing';
import { of } from 'rxjs';
import { CategoryService } from '../../services/category';
import { AdminCategories } from './admin-categories';

describe('AdminCategories', () => {
  async function setup() {
    const categoriesApi = {
      getAll: vi.fn().mockReturnValue(of([{ id: 1, title: 'Entradas' }])),
      create: vi.fn().mockReturnValue(of({ id: 2, title: 'Bebidas' })),
      update: vi.fn().mockReturnValue(of(undefined)),
      delete: vi.fn().mockReturnValue(of(undefined)),
    };
    await TestBed.configureTestingModule({
      imports: [AdminCategories],
      providers: [{ provide: CategoryService, useValue: categoriesApi }],
    }).compileComponents();

    const fixture = TestBed.createComponent(AdminCategories);
    fixture.detectChanges();
    return { fixture, categoriesApi };
  }

  it('lists categories and refuses an empty title', async () => {
    const { fixture, categoriesApi } = await setup();

    expect(fixture.nativeElement.textContent).toContain('Entradas');
    fixture.componentInstance.create();

    expect(categoriesApi.create).not.toHaveBeenCalled();
  });

  it('creates, renames, and deletes a category', async () => {
    const { fixture, categoriesApi } = await setup();
    fixture.componentInstance.createForm.controls.title.setValue(' Bebidas ');
    fixture.componentInstance.create();
    expect(categoriesApi.create).toHaveBeenCalledWith('Bebidas');

    fixture.componentInstance.startEdit({ id: 1, title: 'Entradas' });
    fixture.detectChanges();
    fixture.componentInstance.editForm.controls.title.setValue('Sopas');
    fixture.componentInstance.saveEdit(1);
    expect(categoriesApi.update).toHaveBeenCalledWith(1, 'Sopas');

    fixture.componentInstance.remove({ id: 1, title: 'Entradas' });
    expect(categoriesApi.delete).toHaveBeenCalledWith(1);
  });
});
