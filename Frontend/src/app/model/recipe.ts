export type Difficulty = 'Easy' | 'Medium' | 'Moderate' | 'Hard';
export type RecipeStatus = 'Draft' | 'Pending' | 'Approved' | 'Rejected';
export type IngredientUnit = 'Grams' | 'Kilograms' | 'Liters' | 'Milliliters' | 'Units';

export const difficulties: Difficulty[] = ['Easy', 'Medium', 'Moderate', 'Hard'];
export const recipeStatuses: RecipeStatus[] = ['Draft', 'Pending', 'Approved', 'Rejected'];
export const ingredientUnits: IngredientUnit[] = [
  'Grams',
  'Kilograms',
  'Liters',
  'Milliliters',
  'Units',
];

export interface Ingredient {
  title: string;
  quantity: number;
  unit: IngredientUnit;
}

export interface RecipeStep {
  title: string;
  description: string;
  order: number;
}

export interface Category {
  id: number;
  title: string;
}

export interface Recipe {
  id: number;
  title: string;
  description: string;
  instructions: string;
  durationInMinutes: number;
  difficulty: Difficulty;
  status: RecipeStatus;
  authorId: number;
  authorName: string;
  reviewedById: number | null;
  reviewedByName: string | null;
  reviewedAt: string | null;
  rejectionReason: string | null;
  createdAt: string;
  averageRating: number | null;
  ratingCount: number;
  categories: Category[];
  ingredients: Ingredient[];
  steps: RecipeStep[];
}

export interface RecipeWrite {
  title: string;
  description: string;
  instructions: string;
  durationInMinutes: number;
  difficulty: Difficulty;
  categoryIds: number[];
  ingredients: Ingredient[];
  steps: RecipeStep[];
}

export interface RecipeSearch {
  title?: string;
  categoryId?: number;
  difficulty?: Difficulty;
  maxDuration?: number;
  ingredient?: string;
  status?: RecipeStatus;
  mine?: boolean;
}

export interface Comment {
  id: number;
  text: string;
  recipeId: number;
  userId: number;
  userName: string;
  createdAt: string;
}

export interface Favorite {
  id: number;
  recipeId: number;
  recipeTitle: string;
  recipeStatus: RecipeStatus;
}
