import { Routes } from '@angular/router';
import { Register } from './features/auth/register/register';
import { Login } from './features/auth/login/login';
import { CategoryManagement } from './features/categories/category-management/category-management';
import { ProductManagement } from './features/products/product-management/product-management';
import { Dashboard as AdminDashboard } from './features/admin/dashboard/dashboard';
import { Dashboard as CustomerDashboard } from './features/customer/dashboard/dashboard';
import { authGuard } from './features/auth/guards/auth-guard';
import { adminGuard } from './features/auth/guards/admin-guard';
import { customerGuard } from './features/auth/guards/customer-guard';
import { Component, inject } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { AdminOverview } from './features/admin/overview/overview';
import {ProductDetails} from './features/products/product-details/product-details';

@Component({
  standalone: true,
  template: '<section class="coming-soon"><p class="eyebrow">ADMIN WORKSPACE</p><h1>{{ title }}</h1><p>This section is not connected to a backend feature yet.</p></section>',
  styles: [':host{display:block}.coming-soon{padding:28px;background:#fff;border:1px solid #e8edf3;border-radius:12px}.eyebrow{color:#315ee8;font-size:10px;font-weight:700;letter-spacing:1px}h1{margin:8px 0;font-size:24px}p{color:#667085}']
})
class AdminPlaceholder {
  private readonly route = inject(ActivatedRoute);
  title = this.route.snapshot.data['title'] as string;
}

const placeholder = (title: string) => ({ component: AdminPlaceholder, data: { title } });

export const routes: Routes = [
  { path: 'register', component: Register },
  { path: 'login', component: Login },
  {
    path: 'admin-dashboard',
    component: AdminDashboard,
    canActivate: [authGuard, adminGuard],
    canActivateChild: [authGuard, adminGuard],
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'overview' },
      { path: 'overview', component: AdminOverview },
      { path: 'products', component: ProductManagement },
      { path: 'categories', component: CategoryManagement },
      { path: 'orders', ...placeholder('Orders') },
      { path: 'customers', ...placeholder('Customers') },
      { path: 'reviews', ...placeholder('Reviews') },
      { path: 'settings', ...placeholder('Settings') }
    ]
  },
  { path: 'customer-dashboard', component: CustomerDashboard, canActivate: [authGuard, customerGuard] },
  { path: 'products', redirectTo: 'admin-dashboard/products', pathMatch: 'full' },
  { path: 'categories', redirectTo: 'admin-dashboard/categories', pathMatch: 'full' },
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  {
    path: 'customer-dashboard/products/:id',
    component: ProductDetails,
    canActivate: [authGuard, customerGuard]
  },
  { path: '**', redirectTo: 'login' },

];
