
import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { Category, CategoryCreate, CategoryUpdate } from '../../models/category';
import { CategoryService } from '../../services/category.service';

@Component({
  selector: 'app-categories',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './categories.html',
  styleUrl: './categories.css'
})
export class Categories implements OnInit {
  private readonly cdr = inject(ChangeDetectorRef);

  private categoryService = inject(CategoryService);

  categories: Category[] = [];

  categoryName = '';
  description = '';
  isActive = true;

  editingCategoryId: number | null = null;

  isLoading = false;
  isSaving = false;

  errorMessage = '';
  successMessage = '';

  ngOnInit(): void {
    this.loadCategories();
  }

  // Retrieve categories from the backend
  loadCategories(): void {
    this.isLoading = true;
    this.cdr.detectChanges();
    this.errorMessage = '';
    this.cdr.detectChanges();

    this.categoryService.getAllCategories().subscribe({
      next: (response) => {
        this.categories = response;
        this.cdr.detectChanges();
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Error loading categories:', error);

        this.errorMessage =
          error.error?.message || 'Unable to load categories.';

        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  // Save a new category or update an existing category
  saveCategory(): void {
    const name = this.categoryName.trim();

    if (!name) {
      this.errorMessage = 'Category name is required.';
      this.cdr.detectChanges();
      return;
    }

    this.isSaving = true;
    this.cdr.detectChanges();
    this.errorMessage = '';
    this.cdr.detectChanges();
    this.successMessage = '';
    this.cdr.detectChanges();

    if (this.editingCategoryId === null) {

      const category: CategoryCreate = {
        categoryName: name,
        description: this.description.trim() || null
      };

      this.categoryService.createCategory(category).subscribe({
        next: () => {
          this.successMessage = 'Category created successfully.';
          this.cdr.detectChanges();
          this.resetForm();
          this.loadCategories();
        },
        error: (error) => {
          this.handleSaveError(error);
        }
      });

    } else {

      const category: CategoryUpdate = {
        categoryName: name,
        description: this.description.trim() || null,
        isActive: this.isActive
      };

      this.categoryService.updateCategory(
        this.editingCategoryId,
        category
      ).subscribe({
        next: () => {
          this.successMessage = 'Category updated successfully.';
          this.cdr.detectChanges();
          this.resetForm();
          this.loadCategories();
        },
        error: (error) => {
          this.handleSaveError(error);
        }
      });

    }
  }

  // Load selected category into the form
  editCategory(category: Category): void {
    this.editingCategoryId = category.categoryId;
    this.cdr.detectChanges();
    this.categoryName = category.categoryName;
    this.cdr.detectChanges();
    this.description = category.description ?? '';
    this.cdr.detectChanges();
    this.isActive = category.isActive;
    this.cdr.detectChanges();

    this.errorMessage = '';
    this.cdr.detectChanges();
    this.successMessage = '';
    this.cdr.detectChanges();
  }

  // Activate or deactivate a category
  toggleCategoryStatus(category: Category): void {
    const updatedCategory: CategoryUpdate = {
      categoryName: category.categoryName,
      description: category.description,
      isActive: !category.isActive
    };

    this.categoryService.updateCategory(
      category.categoryId,
      updatedCategory
    ).subscribe({
      next: () => {
        this.successMessage = 'Category status updated successfully.';
        this.cdr.detectChanges();
        this.loadCategories();
      },
      error: (error) => {
        this.errorMessage =
          error.error?.message || 'Unable to update category status.';
      }
    });
  }

  // Delete a category
  deleteCategory(category: Category): void {
    const confirmed = window.confirm(
      `Are you sure you want to delete "${category.categoryName}"?`
    );

    if (!confirmed) {
      return;
    }

    this.errorMessage = '';
    this.cdr.detectChanges();
    this.successMessage = '';
    this.cdr.detectChanges();

    this.categoryService.deleteCategory(category.categoryId).subscribe({
      next: () => {
        this.successMessage = 'Category deleted successfully.';
        this.cdr.detectChanges();
        this.loadCategories();
      },
      error: (error) => {
        this.errorMessage =
          error.error?.message || 'Unable to delete category.';
      }
    });
  }

  // Handle API errors while saving
  private handleSaveError(error: any): void {
    this.errorMessage =
      error.error?.message || 'Unable to save category.';

    this.isSaving = false;
    this.cdr.detectChanges();
  }

  // Clear the form
  resetForm(): void {
    this.categoryName = '';
    this.cdr.detectChanges();
    this.description = '';
    this.cdr.detectChanges();
    this.isActive = true;
    this.cdr.detectChanges();
    this.editingCategoryId = null;
    this.cdr.detectChanges();
    this.isSaving = false;
    this.cdr.detectChanges();
  }

}
