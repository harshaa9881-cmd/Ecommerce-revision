import {
  Component,
  OnInit,
  DestroyRef,
  inject, ChangeDetectorRef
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
  private readonly cdr = inject(ChangeDetectorRef);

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
        this.cdr.detectChanges();
        this.loadProducts();
      });

    this.loadProducts();
    this.loadCategories();
  }

  // Retrieve products from the backend
  loadProducts(): void {

    this.isLoading = true;
    this.cdr.detectChanges();
    this.errorMessage = '';
    this.cdr.detectChanges();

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
        this.cdr.detectChanges();

        this.totalCount = response.totalCount;
        this.cdr.detectChanges();

        this.pageNumber = response.pageNumber;
        this.cdr.detectChanges();

        this.pageSize = response.pageSize;
        this.cdr.detectChanges();

        this.totalPages = response.totalPages;
        this.cdr.detectChanges();

        this.isLoading = false;
        this.cdr.detectChanges();
      },

      error: (error) => {

        console.error('Error loading products:', error);

        this.errorMessage =
          error.error?.message ||
          'Unable to load products. Please try again later.';

        this.isLoading = false;
        this.cdr.detectChanges();
      }

    });
  }

  // Retrieve categories for the product form
  loadCategories(): void {
    this.categoryService.getAllCategories().subscribe({
      next: (response) => {
        this.categories = response.filter(category => category.isActive);
        this.cdr.detectChanges();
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
    this.cdr.detectChanges();
    this.loadProducts();
  }

  // Move to another page.
  changePage(page: number): void {

    if (page < 1 || page > this.totalPages) {
      return;
    }

    this.pageNumber = page;
    this.cdr.detectChanges();
    this.loadProducts();
  }

  // Clear all catalogue filters.
  clearFilters(): void {

    this.searchText = '';
    this.cdr.detectChanges();
    this.filterCategoryId = null;
    this.cdr.detectChanges();
    this.minPrice = null;
    this.cdr.detectChanges();
    this.maxPrice = null;
    this.cdr.detectChanges();

    this.sortBy = 'ProductName';
    this.cdr.detectChanges();
    this.sortOrder = 'asc';
    this.cdr.detectChanges();

    this.pageNumber = 1;
    this.cdr.detectChanges();

    this.loadProducts();
  }

  // Create a new product or update an existing product
  saveProduct(): void {
    const name = this.productName.trim();

    if (!name) {
      this.errorMessage = 'Product name is required.';
      this.cdr.detectChanges();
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
    this.cdr.detectChanges();
    this.errorMessage = '';
    this.cdr.detectChanges();
    this.successMessage = '';
    this.cdr.detectChanges();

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
          this.cdr.detectChanges();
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
          this.cdr.detectChanges();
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
    this.cdr.detectChanges();
    this.productName = product.productName;
    this.cdr.detectChanges();
    this.description = product.description ?? '';
    this.cdr.detectChanges();
    this.price = product.price;
    this.cdr.detectChanges();
    this.stockQuantity = product.stockQuantity;
    this.cdr.detectChanges();
    this.categoryId = product.categoryId;
    this.cdr.detectChanges();
    this.isActive = product.isActive;
    this.cdr.detectChanges();

    this.errorMessage = '';
    this.cdr.detectChanges();
    this.successMessage = '';
    this.cdr.detectChanges();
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
    this.cdr.detectChanges();
    this.successMessage = '';
    this.cdr.detectChanges();

    this.productService.deleteProduct(product.productId).subscribe({
      next: () => {
        this.successMessage = 'Product deleted successfully.';
        this.cdr.detectChanges();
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
    this.cdr.detectChanges();
  }

  // Clear the product form
  resetForm(): void {
    this.productName = '';
    this.cdr.detectChanges();
    this.description = '';
    this.cdr.detectChanges();
    this.price = null;
    this.cdr.detectChanges();
    this.stockQuantity = null;
    this.cdr.detectChanges();
    this.categoryId = null;
    this.cdr.detectChanges();
    this.isActive = true;
    this.cdr.detectChanges();

    this.editingProductId = null;
    this.cdr.detectChanges();
    this.isSaving = false;
    this.cdr.detectChanges();
  }

  // Handle Add to Cart event

  onAddToCart(product: Product): void {
    const customerId = this.authService.customerId;

    if (!customerId) {
      this.cartErrorMessage = 'Please login to add products to your cart.';
      this.cdr.detectChanges();
      this.cartMessage = '';
      this.cdr.detectChanges();
      return;
    }

    this.cartErrorMessage = '';
    this.cdr.detectChanges();

    this.cartService.addItem(
      customerId,
      product.productId,
      1
    ).subscribe({
      next: cart => {
        this.cartCount = cart.totalQuantity;
        this.cdr.detectChanges();
        this.cartMessage = `${product.productName} added to cart.`;
        this.cdr.detectChanges();
        this.cartErrorMessage = '';
        this.cdr.detectChanges();
      },
      error: () => {
        this.cartErrorMessage = 'Unable to add product to cart.';
        this.cdr.detectChanges();
        this.cartMessage = '';
        this.cdr.detectChanges();
      }
    });
  }

}
