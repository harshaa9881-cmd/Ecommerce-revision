
import { Routes } from '@angular/router';

import { Home } from './pages/home/home';
import { Products } from './pages/products/products';
import { Categories } from './pages/categories/categories';
import { CartPage } from './pages/cart/cart';

import { Login } from './pages/auth/login';
import { Register } from './pages/auth/register';

import { authGuard } from './guards/auth.guard';
import { roleGuard } from './guards/role.guard';

import { ProductDetails } from './pages/product-details/product-details';
import { Checkout } from './pages/checkout/checkout';
import { OrderConfirmation } from './pages/order-confirmation/order-confirmation';
import { OrderHistory } from './pages/orders/order-history';
import { OrderDetails } from './pages/orders/order-details';
import { Inventory } from './pages/inventory/inventory';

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
    path: 'products/:id',
    component: ProductDetails
  },
  {
    path: 'categories',
    component: Categories,
    canActivate: [authGuard, roleGuard],
    data: { role: 'Admin' }
  },
  {
    path: 'cart',
    component: CartPage,
    canActivate: [authGuard]
  }, {
    path: 'checkout',
    component: Checkout,
    canActivate: [authGuard]
  },
  {
    path: 'order-confirmation/:id',
    component: OrderConfirmation,
    canActivate: [authGuard]
  },
  {
    path: 'orders',
    component: OrderHistory,
    canActivate: [authGuard]
  },
  {
    path: 'orders/:id',
    component: OrderDetails,
    canActivate: [authGuard]
  },
  {
    path: 'login',
    component: Login
  },
  {
    path: 'register',
    component: Register
  },
  {
    path: 'admin/inventory',
    component: Inventory,
    canActivate: [authGuard, roleGuard],
    data: { role: 'Admin' }
  },
  {
    path: '**',
    redirectTo: ''
  }
];
