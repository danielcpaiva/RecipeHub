import { Recipe } from '../model/recipe';

export function sampleRecipe(overrides: Partial<Recipe> = {}): Recipe {
  return {
    id: 3,
    title: 'Caldo verde',
    description: 'Sopa tradicional.',
    instructions: 'Coza a batata.',
    durationInMinutes: 40,
    difficulty: 'Easy',
    status: 'Approved',
    authorId: 2,
    authorName: 'Ana Silva',
    reviewedById: 1,
    reviewedByName: 'Admin User',
    reviewedAt: '2026-01-01T00:00:00Z',
    rejectionReason: null,
    createdAt: '2026-01-01T00:00:00Z',
    averageRating: null,
    ratingCount: 0,
    categories: [{ id: 1, title: 'Entradas' }],
    ingredients: [{ title: 'Couve', quantity: 100, unit: 'Grams' }],
    steps: [{ title: 'Cozer', description: 'Coza a batata.', order: 1 }],
    ...overrides,
  };
}
