
import { Category } from './category';

export interface Product {
  productId: number;
  productName: string;
  description: string | null;
  price: number;
  stockQuantity: number;
  categoryId: number;
  isActive: boolean;
  category?: Category;
}

export interface ProductCreate {
  productName: string;
  description: string | null;
  price: number;
  stockQuantity: number;
  categoryId: number;
}

export interface ProductUpdate {
  productName: string;
  description: string | null;
  price: number;
  stockQuantity: number;
  categoryId: number;
  isActive: boolean;
}
