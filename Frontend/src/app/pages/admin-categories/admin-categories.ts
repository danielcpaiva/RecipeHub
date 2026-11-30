import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Category } from '../../model/recipe';
import { readApiError } from '../../services/api-error';
import { CategoryService } from '../../services/category';

@Component({
  selector: 'app-admin-categories',
  imports: [ReactiveFormsModule],
  templateUrl: './admin-categories.html',
})
export class AdminCategories implements OnInit {
  private readonly categoriesApi = inject(CategoryService);
  private readonly formBuilder = inject(FormBuilder);

  readonly categories = signal<Category[]>([]);
  readonly errorMessage = signal('');
  readonly editingId = signal<number | null>(null);

  readonly createForm = this.formBuilder.nonNullable.group({
    title: ['', [Validators.required, Validators.maxLength(60)]],
  });

  readonly editForm = this.formBuilder.nonNullable.group({
    title: ['', [Validators.required, Validators.maxLength(60)]],
  });

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.categoriesApi.getAll().subscribe({
      next: (categories) => {
        this.categories.set(categories);
        this.errorMessage.set('');
      },
      error: (error: unknown) => this.errorMessage.set(readApiError(error, 'Could not load categories.')),
    });
  }

  create(): void {
    this.createForm.markAllAsTouched();
    if (this.createForm.invalid) {
      return;
    }

    this.categoriesApi.create(this.createForm.controls.title.value.trim()).subscribe({
      next: () => {
        this.createForm.reset();
        this.load();
      },
      error: (error: unknown) => this.errorMessage.set(readApiError(error, 'Could not create the category.')),
    });
  }

  startEdit(category: Category): void {
    this.editingId.set(category.id);
    this.editForm.setValue({ title: category.title });
  }

  saveEdit(id: number): void {
    this.editForm.markAllAsTouched();
    if (this.editForm.invalid) {
      return;
    }

    this.categoriesApi.update(id, this.editForm.controls.title.value.trim()).subscribe({
      next: () => {
        this.editingId.set(null);
        this.load();
      },
      error: (error: unknown) => this.errorMessage.set(readApiError(error, 'Could not rename the category.')),
    });
  }

  remove(category: Category): void {
    this.categoriesApi.delete(category.id).subscribe({
      next: () => this.load(),
      error: (error: unknown) => this.errorMessage.set(readApiError(error, 'Could not delete the category.')),
    });
  }
}
