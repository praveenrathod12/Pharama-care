import { Component, OnInit } from '@angular/core';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-special-orders',
  templateUrl: './special-orders.component.html',
  styleUrls: ['./special-orders.component.css']
})
export class SpecialOrdersComponent implements OnInit {
  specialOrders: any[] = [];
  loading = false;
  error = '';

  constructor(private authService: AuthService) {}

  ngOnInit() {
    this.loadSpecialOrders();
  }

  loadSpecialOrders() {
    this.loading = true;
    console.log('Admin: Loading special orders...');
    this.authService.getAllSpecialOrders().subscribe({
      next: (data) => {
        console.log('Admin: Special orders response:', data);
        this.specialOrders = Array.isArray(data) ? data : [];
        this.loading = false;
        console.log('Admin: Loaded special orders:', this.specialOrders.length);
      },
      error: (error) => {
        this.error = 'Failed to load special orders';
        this.loading = false;
        console.error('Admin: Error loading special orders:', error);
      }
    });
  }



  updateOrderStatus(orderId: number, status: string) {
    console.log('Updating order status:', orderId, status);
    this.authService.updateSpecialOrderStatus(orderId, { status }).subscribe({
      next: (response) => {
        console.log('Order status updated:', response);
        alert(`Order ${status} successfully!`);
        this.loadSpecialOrders();
      },
      error: (error) => {
        console.error('Error updating order status:', error);
        alert('Failed to update order status');
      }
    });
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
}