
import { Routes } from '@angular/router';

import { Home } from './pages/home/home';
import { Products } from './pages/products/products';
import { Categories } from './pages/categories/categories';
import { CartPage } from './pages/cart/cart';

export const routes: Routes = [
  {
    path: '',
    component: Home
  },
  {
    path: 'products',
    component: Products
  },
  {
    path: 'categories',
    component: Categories
  },
  {
    path: 'cart',
    component: CartPage
  },
  {
    path: '**',
    redirectTo: ''
  }
];
