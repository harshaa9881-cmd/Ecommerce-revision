import {
  Component,
  OnInit,
  DestroyRef,
  inject
} from '@angular/core';

import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';

import {
  Subject,
  debounceTime
} from 'rxjs';

import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

import { AuthService } from '../../services/auth.service';

import {
  Product,
  ProductCreate,
  ProductUpdate
} from '../../models/product';

import { Category } from '../../models/category';

import { ProductCard } from '../../components/product-card/product-card';
import { ProductService } from '../../services/product.service';
import { CategoryService } from '../../services/category.service';
import { CartService } from '../../services/cart.service';
@Component({
  selector: 'app-products',
  standalone: true,
  imports: [FormsModule, ProductCard, RouterLink],
  templateUrl: './products.html',
  styleUrl: './products.css'
})
export class Products implements OnInit {

  private productService = inject(ProductService);
  private categoryService = inject(CategoryService);

  private cartService = inject(CartService);

  private authService = inject(AuthService);
  private destroyRef = inject(DestroyRef);

  private searchSubject = new Subject<void>();

  // Catalogue filters
  filterCategoryId: number | null = null;
  minPrice: number | null = null;
  maxPrice: number | null = null;

  // Sorting
  sortBy = 'ProductName';
  sortOrder = 'asc';

  // Pagination
  pageNumber = 1;
  pageSize = 8;
  totalCount = 0;
  totalPages = 0;
  get isAdmin(): boolean {
    return this.authService.isAdmin;
  }

  products: Product[] = [];
  categories: Category[] = [];

  cartMessage = '';
  cartErrorMessage = '';

  searchText = '';
  cartCount = 0;

  // Product form fields
  productName = '';
  description = '';
  price: number | null = null;
  stockQuantity: number | null = null;
  categoryId: number | null = null;
  isActive = true;

  editingProductId: number | null = null;

  isLoading = false;
  isSaving = false;

  errorMessage = '';
  successMessage = '';
  categoryErrorMessage = '';
  pageMessage: any;

  ngOnInit(): void {

    this.searchSubject
      .pipe(
        debounceTime(300),
        takeUntilDestroyed(this.destroyRef)
      )
      .subscribe(() => {
        this.pageNumber = 1;
        this.loadProducts();
      });

    this.loadProducts();
    this.loadCategories();
  }

  // Retrieve products from the backend
  loadProducts(): void {

    this.isLoading = true;
    this.errorMessage = '';

    this.productService.searchProducts({

      searchTerm: this.searchText.trim() || undefined,

      categoryId: this.filterCategoryId ?? undefined,

      minPrice: this.minPrice ?? undefined,

      maxPrice: this.maxPrice ?? undefined,

      isActive: true,

      sortBy: this.sortBy,

      sortOrder: this.sortOrder,

      pageNumber: this.pageNumber,

      pageSize: this.pageSize

    }).subscribe({

      next: (response) => {

        this.products = response.items;

        this.totalCount = response.totalCount;

        this.pageNumber = response.pageNumber;

        this.pageSize = response.pageSize;

        this.totalPages = response.totalPages;

        this.isLoading = false;
      },

      error: (error) => {

        console.error('Error loading products:', error);

        this.errorMessage =
          error.error?.message ||
          'Unable to load products. Please try again later.';

        this.isLoading = false;
      }

    });
  }

  // Retrieve categories for the product form
  loadCategories(): void {
    this.categoryService.getAllCategories().subscribe({
      next: (response) => {
        this.categories = response.filter(category => category.isActive);
      },
      error: (error) => {
        console.error('Error loading categories:', error);

        this.categoryErrorMessage =
          error.error?.message || 'Unable to load categories.';
      }
    });
  }

  // Search input changes are debounced.
  onSearchChange(): void {
    this.searchSubject.next();
  }

  // Category, price and sorting changes.
  onFilterChange(): void {
    this.pageNumber = 1;
    this.loadProducts();
  }

  // Move to another page.
  changePage(page: number): void {

    if (page < 1 || page > this.totalPages) {
      return;
    }

    this.pageNumber = page;
    this.loadProducts();
  }

  // Clear all catalogue filters.
  clearFilters(): void {

    this.searchText = '';
    this.filterCategoryId = null;
    this.minPrice = null;
    this.maxPrice = null;

    this.sortBy = 'ProductName';
    this.sortOrder = 'asc';

    this.pageNumber = 1;

    this.loadProducts();
  }

  // Create a new product or update an existing product
  saveProduct(): void {
    const name = this.productName.trim();

    if (!name) {
      this.errorMessage = 'Product name is required.';
      return;
    }

    if (
      this.price === null ||
      this.price <= 0 ||
      this.stockQuantity === null ||
      this.stockQuantity < 0 ||
      this.categoryId === null
    ) {
      this.errorMessage =
        'Enter a valid price, stock quantity, and category.';
      return;
    }

    this.isSaving = true;
    this.errorMessage = '';
    this.successMessage = '';

    const productData: ProductCreate = {
      productName: name,
      description: this.description.trim() || null,
      price: this.price,
      stockQuantity: this.stockQuantity,
      categoryId: this.categoryId
    };

    if (this.editingProductId === null) {

      this.productService.createProduct(productData).subscribe({
        next: () => {
          this.successMessage = 'Product created successfully.';
          this.resetForm();
          this.loadProducts();
        },
        error: (error) => {
          this.handleSaveError(error);
        }
      });

    } else {

      const updatedProduct: ProductUpdate = {
        ...productData,
        isActive: this.isActive
      };

      this.productService.updateProduct(
        this.editingProductId,
        updatedProduct
      ).subscribe({
        next: () => {
          this.successMessage = 'Product updated successfully.';
          this.resetForm();
          this.loadProducts();
        },
        error: (error) => {
          this.handleSaveError(error);
        }
      });

    }
  }

  // Load the selected product into the form
  editProduct(product: Product): void {
    this.editingProductId = product.productId;
    this.productName = product.productName;
    this.description = product.description ?? '';
    this.price = product.price;
    this.stockQuantity = product.stockQuantity;
    this.categoryId = product.categoryId;
    this.isActive = product.isActive;

    this.errorMessage = '';
    this.successMessage = '';
  }

  // Delete a product
  deleteProduct(product: Product): void {
    const confirmed = window.confirm(
      `Are you sure you want to delete "${product.productName}"?`
    );

    if (!confirmed) {
      return;
    }

    this.errorMessage = '';
    this.successMessage = '';

    this.productService.deleteProduct(product.productId).subscribe({
      next: () => {
        this.successMessage = 'Product deleted successfully.';
        this.loadProducts();
      },
      error: (error) => {
        this.errorMessage =
          error.error?.message || 'Unable to delete product.';
      }
    });
  }

  // Handle API errors while saving
  private handleSaveError(error: any): void {
    console.error('Error saving product:', error);

    this.errorMessage =
      error.error?.message || 'Unable to save product.';

    this.isSaving = false;
  }

  // Clear the product form
  resetForm(): void {
    this.productName = '';
    this.description = '';
    this.price = null;
    this.stockQuantity = null;
    this.categoryId = null;
    this.isActive = true;

    this.editingProductId = null;
    this.isSaving = false;
  }

  // Handle Add to Cart event

  onAddToCart(product: Product): void {
    const customerId = this.authService.customerId;

    if (!customerId) {
      this.cartErrorMessage = 'Please login to add products to your cart.';
      this.cartMessage = '';
      return;
    }

    this.cartErrorMessage = '';

    this.cartService.addItem(
      customerId,
      product.productId,
      1
    ).subscribe({
      next: cart => {
        this.cartCount = cart.totalQuantity;
        this.cartMessage = `${product.productName} added to cart.`;
        this.cartErrorMessage = '';
      },
      error: () => {
        this.cartErrorMessage = 'Unable to add product to cart.';
        this.cartMessage = '';
      }
    });
  }

}
