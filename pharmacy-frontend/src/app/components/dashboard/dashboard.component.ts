import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.css']
})
export class DashboardComponent implements OnInit {
  user: any;
  userType: string | null = null;
  adminData: any = null;
  drugs: any[] = [];
  sales: any[] = [];
  inventory: any[] = [];
  suppliers: any[] = [];
  orders: any[] = [];
  specialOrders: any[] = [];
  
  // Inventory management
  showInventorySection = false;
  newDrug = {
    name: '',
    manufacturer: '',
    price: 0.01,
    stock: 1,
    storageInstructions: 'Store in cool, dry place',
    isPrescriptionRequired: false
  };
  updateStock = {
    drugId: 0,
    quantity: 1
  };

  loading = false;

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.userType = localStorage.getItem('userType');
    this.authService.currentUser$.subscribe(user => {
      this.user = user;
    });

    if (this.userType === 'admin') {
      this.loadAdminData();
    }
  }

  loadAdminData(): void {
    this.authService.getAdminDashboard().subscribe({
      next: (data) => {
        this.adminData = data;
        console.log('Admin dashboard data:', data);
      },
      error: (error) => {
        console.error('Failed to load admin data:', error);
        if (error.status === 401) {
          alert('Admin access denied. Please check your credentials.');
        }
      }
    });
  }



  viewDrugs(): void {
    this.loading = true;
    console.log('Calling getAllDrugs API...');
    this.authService.getAllDrugs().subscribe({
      next: (data) => {
        console.log('Raw API response:', data);
        this.drugs = Array.isArray(data) ? data : [];
        this.loading = false;
        console.log('Drugs array set to:', this.drugs);
      },
      error: (error) => {
        console.error('Failed to load drugs:', error);
        this.drugs = [];
        this.loading = false;
        if (error.status === 401) {
          this.router.navigate(['/login']);
        }
      }
    });
  }

  viewSales(): void {
    this.loading = true;
    this.authService.getAllSales().subscribe({
      next: (data) => {
        this.sales = data;
        this.loading = false;
        console.log('Sales loaded:', data);
      },
      error: (error) => {
        console.error('Failed to load sales:', error);
        this.loading = false;
        if (error.status === 401) {
          this.router.navigate(['/login']);
        }
      }
    });
  }



  viewSuppliers(): void {
    this.loading = true;
    this.authService.getAllSuppliers().subscribe({
      next: (data) => {
        this.suppliers = data;
        this.loading = false;
        console.log('Suppliers loaded:', data);
      },
      error: (error) => {
        console.error('Failed to load suppliers:', error);
        this.loading = false;
        if (error.status === 401) {
          this.router.navigate(['/login']);
        }
      }
    });
  }

  processDelivery(supplierId: number): void {
    // Sample delivery data - in real app, this would come from a form
    const deliveryData = {
      drugs: [
        {
          drugId: 1,
          drugName: 'Paracetamol',
          quantity: 100,
          expiryDate: '2025-12-31',
          price: 5.50
        }
      ],
      deliveryDate: new Date().toISOString(),
      notes: 'Regular delivery'
    };

    this.authService.processSupplierDelivery(supplierId, deliveryData).subscribe({
      next: (result) => {
        console.log('Delivery processed:', result);
        alert('Delivery processed successfully! Stock updated.');
        // Refresh drugs to show updated stock
        this.viewDrugs();
      },
      error: (error) => {
        console.error('Delivery processing failed:', error);
        alert('Failed to process delivery: ' + (error.error?.message || error.message));
      }
    });
  }



  navigateToDrugs(): void {
    this.router.navigate(['/drugs']);
  }



  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }

  getDrugCardColor(index: number): string {
    const colors = ['primary', 'success', 'info', 'warning', 'danger', 'secondary', 'dark'];
    return colors[index % colors.length];
  }

  placeOrder(drug?: any): void {
    this.router.navigate(['/place-order']);
  }

  viewOrders(): void {
    this.router.navigate(['/my-orders']);
  }

  navigateToSales(): void {
    this.router.navigate(['/sales']);
  }

  navigateToSpecialOrders(): void {
    this.router.navigate(['/special-orders']);
  }

  navigateToAdminSpecialOrders(): void {
    this.router.navigate(['/admin-special-orders']);
  }

  viewSpecialOrders(): void {
    this.loading = true;
    console.log('Fetching special orders from backend...');
    this.authService.getAllSpecialOrders().subscribe({
      next: (data) => {
        console.log('Raw special orders response:', data);
        this.specialOrders = Array.isArray(data) ? data : [];
        this.loading = false;
        console.log('Special Orders loaded:', this.specialOrders.length, 'items');
      },
      error: (error) => {
        console.error('Failed to load special orders:', error);
        this.specialOrders = [];
        this.loading = false;
        if (error.status === 401) {
          this.router.navigate(['/login']);
        }
      }
    });
  }

  navigateToAdminOrders(): void {
    this.router.navigate(['/admin-orders']);
  }

  // Inventory Management Methods
  viewInventory(): void {
    this.loading = true;
    this.showInventorySection = true;
    this.authService.getAllInventory().subscribe({
      next: (data) => {
        this.inventory = Array.isArray(data) ? data : [];
        this.loading = false;
        console.log('Inventory loaded:', this.inventory);
      },
      error: (error) => {
        console.error('Failed to load inventory:', error);
        this.inventory = [];
        this.loading = false;
      }
    });
  }

  addDrugToInventory(): void {
    if (!this.newDrug.name.trim() || !this.newDrug.manufacturer.trim() || this.newDrug.price <= 0 || this.newDrug.stock <= 0) {
      alert('Please fill all required fields with valid values');
      return;
    }
    
    this.loading = true;
    
    const drugData = {
      name: this.newDrug.name.trim(),
      manufacturer: this.newDrug.manufacturer.trim(),
      price: this.newDrug.price,
      quantity: this.newDrug.stock,
      expiryDate: new Date(new Date().setFullYear(new Date().getFullYear() + 1)),
      supplierId: 1,
      storageInstructions: this.newDrug.storageInstructions,
      isPrescriptionRequired: this.newDrug.isPrescriptionRequired
    };
    
    console.log('Sending drug data:', drugData);
    
    this.authService.addDrug(drugData).subscribe({
      next: (response) => {
        alert('Drug added successfully to inventory!');
        this.resetNewDrugForm();
        this.viewInventory(); // Refresh inventory
        this.loading = false;
      },
      error: (error) => {
        console.error('Failed to add drug:', error);
        console.log('Error details:', error.error);
        let errorMessage = 'Failed to add drug';
        if (error.error?.errors) {
          const validationErrors = Object.values(error.error.errors).flat();
          errorMessage += ': ' + validationErrors.join(', ');
        } else if (error.error?.message) {
          errorMessage += ': ' + error.error.message;
        } else if (error.message) {
          errorMessage += ': ' + error.message;
        }
        alert(errorMessage);
        this.loading = false;
      }
    });
  }

  updateDrugStock(): void {
    if (this.updateStock.drugId <= 0 || this.updateStock.quantity < 0) {
      alert('Please enter valid Drug ID and quantity');
      return;
    }
    
    this.loading = true;
    
    // Map to backend AddStockDTO structure
    const stockData = {
      quantity: this.updateStock.quantity,
      expiryDate: new Date(new Date().setFullYear(new Date().getFullYear() + 1)),
      supplierId: 1
    };
    
    this.authService.updateInventoryStock(this.updateStock.drugId, stockData).subscribe({
      next: (response) => {
        alert('Stock updated successfully!');
        this.resetUpdateStockForm();
        this.viewInventory(); // Refresh inventory
        this.loading = false;
      },
      error: (error) => {
        console.error('Failed to update stock:', error);
        console.log('Error details:', error.error);
        let errorMessage = 'Failed to update stock';
        if (error.error?.errors) {
          const validationErrors = Object.values(error.error.errors).flat();
          errorMessage += ': ' + validationErrors.join(', ');
        } else if (error.error?.message) {
          errorMessage += ': ' + error.error.message;
        } else if (error.message) {
          errorMessage += ': ' + error.message;
        }
        alert(errorMessage);
        this.loading = false;
      }
    });
  }

  resetNewDrugForm(): void {
    this.newDrug = {
      name: '',
      manufacturer: '',
      price: 0.01,
      stock: 1,
      storageInstructions: 'Store in cool, dry place',
      isPrescriptionRequired: false
    };
  }

  resetUpdateStockForm(): void {
    this.updateStock = {
      drugId: 0,
      quantity: 1
    };
  }

  navigateToInventory(): void {
    this.router.navigate(['/inventory']);
  }
}