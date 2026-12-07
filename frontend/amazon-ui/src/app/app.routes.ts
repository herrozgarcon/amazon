import { Routes } from '@angular/router';
import { Register } from './features/auth/register/register';
import { Login } from './features/auth/login/login';
import {CategoryManagement} from './features/categories/category-management/category-management';

export const routes: Routes = [
  {
    path: 'register',
    component: Register
  },
  {
    path: 'login',
    component: Login
  },
  {
    path: 'categories',
    component: CategoryManagement
  },
  {
    path: '',
    redirectTo: 'login',
    pathMatch: 'full'
  }
];
