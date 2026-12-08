import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { switchMap } from 'rxjs';
import {
  Category,
  difficulties,
  Difficulty,
  ingredientUnits,
  IngredientUnit,
  RecipeStatus,
  RecipeWrite,
} from '../../model/recipe';
import { readApiError } from '../../services/api-error';
import { CategoryService } from '../../services/category';
import { RecipeService } from '../../services/recipe';

@Component({
  selector: 'app-recipe-form',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './recipe-form.html',
})
export class RecipeForm implements OnInit {
  private readonly formBuilder = inject(FormBuilder);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly recipesApi = inject(RecipeService);
  private readonly categoriesApi = inject(CategoryService);

  readonly difficulties = difficulties;
  readonly units = ingredientUnits;
  readonly categories = signal<Category[]>([]);
  readonly recipeId = signal<number | null>(null);
  readonly errorMessage = signal('');
  readonly isSubmitting = signal(false);
  readonly status = signal<RecipeStatus | null>(null);
  readonly canSubmit = computed(() => {
    const status = this.status();
    return status === null || status === 'Draft' || status === 'Rejected';
  });

  readonly form = this.formBuilder.nonNullable.group({
    title: ['', [Validators.required, Validators.maxLength(120)]],
    description: ['', [Validators.required, Validators.maxLength(2000)]],
    instructions: ['', Validators.maxLength(8000)],
    durationInMinutes: [30, [Validators.required, Validators.min(1)]],
    difficulty: this.formBuilder.nonNullable.control<Difficulty>('Easy', Validators.required),
    categoryIds: this.formBuilder.nonNullable.control<number[]>([], (control) =>
      control.value.length > 0 ? null : { required: true },
    ),
    ingredients: this.formBuilder.array([this.ingredientGroup()]),
    steps: this.formBuilder.array([this.stepGroup()]),
  });

  ngOnInit(): void {
    this.categoriesApi.getAll().subscribe({
      next: (categories) => this.categories.set(categories),
      error: (error: unknown) => this.errorMessage.set(readApiError(error, 'Could not load categories.')),
    });

    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (!Number.isInteger(id) || id <= 0) {
      return;
    }

    this.recipeId.set(id);
    this.recipesApi.getById(id).subscribe({
      next: (recipe) => {
        this.form.patchValue({
          title: recipe.title,
          description: recipe.description,
          instructions: recipe.instructions,
          durationInMinutes: recipe.durationInMinutes,
          difficulty: recipe.difficulty,
          categoryIds: recipe.categories.map((category) => category.id),
        });
        this.status.set(recipe.status);
        const ingredients = recipe.ingredients.map((ingredient) =>
          this.ingredientGroup(ingredient.title, ingredient.quantity, ingredient.unit),
        );
        this.form.setControl(
          'ingredients',
          this.formBuilder.array(ingredients.length > 0 ? ingredients : [this.ingredientGroup()]),
        );
        const steps = [...recipe.steps].sort((left, right) => left.order - right.order);
        this.form.setControl(
          'steps',
          this.formBuilder.array(steps.map((step) => this.stepGroup(step.title, step.description))),
        );
      },
      error: (error: unknown) => this.errorMessage.set(readApiError(error, 'Could not load the recipe.')),
    });
  }

  addIngredient(): void {
    this.form.controls.ingredients.push(this.ingredientGroup());
  }

  removeIngredient(index: number): void {
    if (this.form.controls.ingredients.length === 1) {
      return;
    }
    this.form.controls.ingredients.removeAt(index);
  }

  addStep(): void {
    this.form.controls.steps.push(this.stepGroup());
  }

  removeStep(index: number): void {
    this.form.controls.steps.removeAt(index);
  }

  toggleCategory(id: number, checked: boolean): void {
    const current = this.form.controls.categoryIds.value;
    const next = checked ? [...current, id] : current.filter((value) => value !== id);
    this.form.controls.categoryIds.setValue(next);
    this.form.controls.categoryIds.markAsTouched();
  }

  categoryChecked(id: number): boolean {
    return this.form.controls.categoryIds.value.includes(id);
  }

  save(submitAfter: boolean): void {
    this.form.markAllAsTouched();
    if (submitAfter && this.form.controls.instructions.value.trim().length === 0) {
      this.form.controls.instructions.setErrors({ required: true });
    }
    if (this.form.invalid || this.isSubmitting()) {
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set('');
    const payload = this.payload();
    const id = this.recipeId();
    const request =
      id === null
        ? this.recipesApi.create(payload)
        : this.recipesApi.update(id, payload).pipe(switchMap(() => this.recipesApi.getById(id)));

    request.subscribe({
      next: (recipe) => {
        if (id !== null && (recipe.status === 'Pending' || recipe.status === 'Approved')) {
          this.openRecipe(recipe.id, 'Changes saved, recipe sent for review.');
          return;
        }

        if (!submitAfter) {
          this.openRecipe(recipe.id);
          return;
        }

        this.recipesApi.submit(recipe.id).subscribe({
          next: () => this.openRecipe(recipe.id, 'Recipe submitted for review.'),
          error: (error: unknown) => {
            this.isSubmitting.set(false);
            this.recipeId.set(recipe.id);
            this.errorMessage.set(readApiError(error, 'The recipe was saved, but it could not be submitted.'));
          },
        });
      },
      error: (error: unknown) => {
        this.isSubmitting.set(false);
        this.errorMessage.set(readApiError(error, 'Could not save the recipe.'));
      },
    });
  }

  private openRecipe(id: number, notice?: string): void {
    this.isSubmitting.set(false);
    if (notice) {
      void this.router.navigate(['/recipes', id], { state: { notice } });
    } else {
      void this.router.navigate(['/recipes', id]);
    }
  }

  private payload(): RecipeWrite {
    const values = this.form.getRawValue();
    return {
      title: values.title.trim(),
      description: values.description.trim(),
      instructions: values.instructions.trim(),
      durationInMinutes: Number(values.durationInMinutes),
      difficulty: values.difficulty,
      categoryIds: values.categoryIds,
      ingredients: values.ingredients.map((ingredient) => ({
        title: ingredient.title.trim(),
        quantity: Number(ingredient.quantity),
        unit: ingredient.unit,
      })),
      steps: values.steps
        .filter((step) => step.title.trim().length > 0 || step.description.trim().length > 0)
        .map((step, index) => ({
          title: step.title.trim(),
          description: step.description.trim(),
          order: index + 1,
        })),
    };
  }

  private ingredientGroup(title = '', quantity = 1, unit: IngredientUnit = 'Grams') {
    return this.formBuilder.nonNullable.group({
      title: [title, [Validators.required, Validators.maxLength(80)]],
      quantity: [quantity, [Validators.required, Validators.min(0.01)]],
      unit: this.formBuilder.nonNullable.control<IngredientUnit>(unit, Validators.required),
    });
  }

  private stepGroup(title = '', description = '') {
    return this.formBuilder.nonNullable.group(
      {
        title: [title, [Validators.maxLength(120)]],
        description: [description, [Validators.maxLength(2000)]],
      },
      {
        validators: (group) => {
          const stepTitle = String(group.get('title')?.value ?? '').trim();
          const stepDescription = String(group.get('description')?.value ?? '').trim();
          if (stepTitle.length === 0 && stepDescription.length === 0) {
            return null;
          }

          return stepTitle.length > 0 && stepDescription.length > 0 ? null : { incomplete: true };
        },
      },
    );
  }
}
