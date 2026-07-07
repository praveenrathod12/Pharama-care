import { Component, OnInit } from '@angular/core';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-admin-orders',
  templateUrl: './admin-orders.component.html',
  styleUrls: ['./admin-orders.component.css']
})
export class AdminOrdersComponent implements OnInit {
  orders: any[] = [];
  loading = false;
  error = '';

  constructor(private authService: AuthService) {}

  ngOnInit() {
    this.loadOrders();
  }

  loadOrders() {
    this.loading = true;
    this.authService.getAllOrders().subscribe({
      next: (data) => {
        this.orders = data || [];
        this.loading = false;
      },
      error: (error) => {
        this.error = 'Failed to load orders';
        this.loading = false;
        console.error('Error loading orders:', error);
      }
    });
  }

  updateOrderStatus(orderId: number, status: string) {
    console.log(`Attempting to update order ${orderId} to status: ${status}`);
    this.loading = true;
    this.authService.updateOrderStatus(orderId, { status }).subscribe({
      next: (response) => {
        console.log(`Order ${orderId} status updated successfully:`, response);
        this.loading = false;
        this.loadOrders(); // Refresh the list
      },
      error: (error) => {
        console.error('Error updating order status:', error);
        console.error('Error details:', error.error);
        this.loading = false;
        alert(`Failed to update order status: ${error.error?.message || error.message}`);
      }
    });
  }

  getStatusColor(status: string): string {
    switch (status?.toLowerCase()) {
      case 'pending': return 'warning';
      case 'accepted': return 'success';
      case 'rejected': return 'danger';
      case 'completed': return 'info';
      default: return 'secondary';
    }
  }

  getStatusIcon(status: string): string {
    switch (status?.toLowerCase()) {
      case 'pending': return 'fa-clock';
      case 'accepted': return 'fa-check';
      case 'rejected': return 'fa-times';
      case 'completed': return 'fa-check-double';
      default: return 'fa-question';
    }
  }

  getPendingOrders(): any[] {
    return this.orders.filter(order => order.status?.toLowerCase() === 'pending');
  }

  getAcceptedOrders(): any[] {
    return this.orders.filter(order => order.status?.toLowerCase() === 'accepted');
  }

  getProcessedOrders(): any[] {
    return this.orders.filter(order => order.status?.toLowerCase() !== 'pending');
  }
}