import { Routes } from '@angular/router';
import { adminGuard } from './guards/admin-guard';
import { authGuard } from './guards/auth-guard';
import { AdminCategories } from './pages/admin-categories/admin-categories';
import { AdminRecipes } from './pages/admin-recipes/admin-recipes';
import { AdminUsers } from './pages/admin-users/admin-users';
import { Catalog } from './pages/catalog/catalog';
import { Favorites } from './pages/favorites/favorites';
import { Login } from './pages/login/login';
import { MyRecipes } from './pages/my-recipes/my-recipes';
import { NotFound } from './pages/not-found/not-found';
import { Profile } from './pages/profile/profile';
import { RecipeDetail } from './pages/recipe-detail/recipe-detail';
import { RecipeForm } from './pages/recipe-form/recipe-form';
import { Register } from './pages/register/register';

export const routes: Routes = [
  { path: 'login', component: Login, title: 'RecipeHub - Sign in' },
  { path: 'register', component: Register, title: 'RecipeHub - Create account' },
  { path: '', component: Catalog, title: 'RecipeHub' },
  { path: 'recipes/new', component: RecipeForm, canActivate: [authGuard], title: 'RecipeHub - New recipe' },
  { path: 'recipes/:id/edit', component: RecipeForm, canActivate: [authGuard], title: 'RecipeHub - Edit recipe' },
  { path: 'recipes/:id', component: RecipeDetail, title: 'RecipeHub - Recipe' },
  { path: 'mine', component: MyRecipes, canActivate: [authGuard], title: 'RecipeHub - My recipes' },
  { path: 'favorites', component: Favorites, canActivate: [authGuard], title: 'RecipeHub - Favorites' },
  { path: 'profile', component: Profile, canActivate: [authGuard], title: 'RecipeHub - Profile' },
  { path: 'admin/recipes', component: AdminRecipes, canActivate: [adminGuard], title: 'RecipeHub - Review' },
  { path: 'admin/users', component: AdminUsers, canActivate: [adminGuard], title: 'RecipeHub - Users' },
  { path: 'admin/categories', component: AdminCategories, canActivate: [adminGuard], title: 'RecipeHub - Categories' },
  { path: 'not-found', component: NotFound, title: 'RecipeHub - Not found' },
  { path: '**', component: NotFound, title: 'RecipeHub - Not found' },
];
