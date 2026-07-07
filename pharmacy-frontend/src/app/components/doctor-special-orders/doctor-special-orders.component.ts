import { Component, OnInit } from '@angular/core';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-doctor-special-orders',
  templateUrl: './doctor-special-orders.component.html',
  styleUrls: ['./doctor-special-orders.component.css']
})
export class DoctorSpecialOrdersComponent implements OnInit {
  specialOrders: any[] = [];
  availableDrugs: any[] = [];
  loading = false;
  error = '';
  
  newSpecialOrder = {
    drugName: '',
    manufacturer: '',
    reason: '',
    quantity: 1,
    doctorId: 1
  };

  constructor(private authService: AuthService) {}

  ngOnInit() {
    this.loadAvailableDrugs();
    this.loadMySpecialOrders();
  }

  loadAvailableDrugs() {
    this.authService.getAllDrugs().subscribe({
      next: (data) => {
        this.availableDrugs = data || [];
      },
      error: (error) => {
        console.error('Error loading drugs:', error);
      }
    });
  }

  loadMySpecialOrders() {
    this.loading = true;
    console.log('Loading special orders...');
    this.authService.getAllSpecialOrders().subscribe({
      next: (data) => {
        console.log('Special orders response:', data);
        this.specialOrders = Array.isArray(data) ? data : [];
        this.loading = false;
        console.log('Loaded special orders:', this.specialOrders.length);
      },
      error: (error) => {
        this.error = 'Failed to load special orders';
        this.loading = false;
        console.error('Error loading special orders:', error);
      }
    });
  }

  checkDrugAvailability(drugName: string): boolean {
    const drug = this.availableDrugs.find(d => 
      d.name.toLowerCase().includes(drugName.toLowerCase())
    );
    return drug && drug.stock > 0;
  }

  createSpecialOrder() {
    if (!this.newSpecialOrder.drugName || !this.newSpecialOrder.reason || !this.newSpecialOrder.quantity) {
      alert('Please fill in drug name, quantity, and reason');
      return;
    }

    // Check if drug is available
    if (this.checkDrugAvailability(this.newSpecialOrder.drugName)) {
      alert('This drug is available in stock. Please use regular order instead.');
      return;
    }

    this.loading = true;
    console.log('Creating special order:', this.newSpecialOrder);
    
    this.authService.createSpecialOrder(this.newSpecialOrder).subscribe({
      next: (result) => {
        console.log('Special order created:', result);
        if (result.success) {
          alert(result.message || 'Special order created successfully!');
        } else {
          alert('Special order created successfully!');
        }
        this.resetForm();
        this.loadMySpecialOrders();
        this.loading = false;
      },
      error: (error) => {
        console.error('Error creating special order:', error);
        alert('Failed to create special order: ' + (error.error?.details || error.message));
        this.loading = false;
      }
    });
  }

  resetForm() {
    this.newSpecialOrder = {
      drugName: '',
      manufacturer: '',
      reason: '',
      quantity: 1,
      doctorId: 1
    };
  }

  getStatusColor(status: string): string {
    switch (status?.toLowerCase()) {
      case 'pending': return 'warning';
      case 'approved': return 'success';
      case 'rejected': return 'danger';
      case 'completed': return 'info';
      default: return 'secondary';
    }
  }

  getStatusIcon(status: string): string {
    switch (status?.toLowerCase()) {
      case 'pending': return 'fa-clock';
      case 'approved': return 'fa-check';
      case 'rejected': return 'fa-times';
      case 'completed': return 'fa-check-double';
      default: return 'fa-question';
    }
  }
}