import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-inventory',
  templateUrl: './inventory.component.html',
  styleUrls: ['./inventory.component.css']
})
export class InventoryComponent {
  inventory: any[] = [];
  selectedItem: any = null;
  loading = false;
  searchId: number = 0;
  searchName: string = '';
  
  // Form visibility controls
  showGetByIdForm = false;
  showGetByNameForm = false;
  showAddForm = false;
  showUpdateForm = false;
  
  newDrug = {
    name: '',
    manufacturer: '',
    price: 0.01,
    stock: 1,
    storageInstructions: 'Store in cool, dry place',
    isPrescriptionRequired: false
  };
  
  updateData = {
    drugId: 0,
    quantity: 1
  };

  constructor(private authService: AuthService, private router: Router) {}

  goBack(): void {
    this.router.navigate(['/dashboard']);
  }

  getAllInventory(): void {
    this.loading = true;
    this.hideAllForms();
    this.authService.getAllInventory().subscribe({
      next: (data) => {
        this.inventory = Array.isArray(data) ? data : [];
        this.selectedItem = null;
        this.loading = false;
        console.log('Loaded inventory:', data);
      },
      error: (error) => {
        console.error('Failed to load inventory:', error);
        alert('Failed to load inventory');
        this.loading = false;
      }
    });
  }

  getInventoryById(): void {
    if (this.searchId <= 0) {
      alert('Please enter a valid drug ID');
      return;
    }
    
    this.loading = true;
    this.authService.getInventoryById(this.searchId).subscribe({
      next: (data) => {
        this.selectedItem = data;
        this.inventory = [];
        this.loading = false;
        this.showGetByIdForm = false;
        console.log('Found inventory by ID:', data);
      },
      error: (error) => {
        console.error('Failed to load inventory:', error);
        this.selectedItem = null;
        this.loading = false;
        alert('Inventory not found for Drug ID: ' + this.searchId);
      }
    });
  }

  getInventoryByName(): void {
    if (!this.searchName.trim()) {
      alert('Please enter a drug name');
      return;
    }
    
    this.loading = true;
    this.authService.getInventoryByName(this.searchName.trim()).subscribe({
      next: (data) => {
        this.selectedItem = data;
        this.inventory = [];
        this.loading = false;
        this.showGetByNameForm = false;
        console.log('Found inventory by name:', data);
      },
      error: (error) => {
        console.error('Failed to load inventory:', error);
        this.selectedItem = null;
        this.loading = false;
        alert('Inventory not found for Drug Name: ' + this.searchName);
      }
    });
  }

  addInventory(): void {
    if (!this.newDrug.name.trim() || !this.newDrug.manufacturer.trim() || this.newDrug.price <= 0 || this.newDrug.stock <= 0) {
      alert('Please fill all required fields with valid values');
      return;
    }
    
    this.loading = true;
    console.log('Adding drug via inventory controller:', this.newDrug);
    
    const drugData = {
      name: this.newDrug.name.trim(),
      manufacturer: this.newDrug.manufacturer.trim(),
      price: this.newDrug.price,
      stock: this.newDrug.stock,
      storageInstructions: this.newDrug.storageInstructions,
      isPrescriptionRequired: this.newDrug.isPrescriptionRequired
    };
    
    this.authService.addInventory(drugData).subscribe({
      next: (response) => {
        console.log('Drug added successfully via inventory controller:', response);
        alert('Drug added successfully to inventory!');
        this.resetAddForm();
        this.showAddForm = false;
        this.loading = false;
      },
      error: (error) => {
        console.error('Failed to add drug:', error);
        let errorMessage = 'Unknown error';
        if (error.error?.message) {
          errorMessage = error.error.message;
        } else if (error.message) {
          errorMessage = error.message;
        } else if (typeof error.error === 'string') {
          errorMessage = error.error;
        }
        alert('Failed to add drug: ' + errorMessage);
        this.loading = false;
      }
    });
  }

  updateQuantity(): void {
    if (this.updateData.drugId <= 0 || this.updateData.quantity < 0) {
      alert('Please fill all required fields with valid values');
      return;
    }
    
    this.loading = true;
    const stockData = { quantity: this.updateData.quantity };
    
    this.authService.updateInventoryStock(this.updateData.drugId, stockData).subscribe({
      next: (response) => {
        alert('Stock updated successfully!');
        this.resetUpdateForm();
        this.showUpdateForm = false;
        this.loading = false;
      },
      error: (error) => {
        console.error('Failed to update stock:', error);
        let errorMessage = 'Unknown error';
        if (error.error?.message) {
          errorMessage = error.error.message;
        } else if (error.message) {
          errorMessage = error.message;
        } else if (typeof error.error === 'string') {
          errorMessage = error.error;
        }
        alert('Failed to update stock: ' + errorMessage);
        this.loading = false;
      }
    });
  }

  resetAddForm(): void {
    this.newDrug = {
      name: '',
      manufacturer: '',
      price: 0.01,
      stock: 1,
      storageInstructions: 'Store in cool, dry place',
      isPrescriptionRequired: false
    };
  }

  resetUpdateForm(): void {
    this.updateData = {
      drugId: 0,
      quantity: 1
    };
  }

  hideAllForms(): void {
    this.showGetByIdForm = false;
    this.showGetByNameForm = false;
    this.showAddForm = false;
    this.showUpdateForm = false;
  }

  getInventoryCardColor(index: number): string {
    const colors = ['success', 'primary', 'info', 'warning', 'danger', 'secondary', 'dark'];
    return colors[index % colors.length];
  }

  clearResults(): void {
    this.inventory = [];
    this.selectedItem = null;
    this.searchId = 0;
    this.searchName = '';
    this.hideAllForms();
  }
}