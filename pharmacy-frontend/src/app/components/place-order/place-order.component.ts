import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-place-order',
  templateUrl: './place-order.component.html',
  styleUrls: ['./place-order.component.css']
})
export class PlaceOrderComponent implements OnInit {
  drugs: any[] = [];
  loading = false;
  selectedDrug: any = null;
  quantity: number = 1;

  constructor(
    private authService: AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadDrugs();
  }

  loadDrugs(): void {
    this.loading = true;
    this.authService.getAllDrugs().subscribe({
      next: (data) => {
        this.drugs = Array.isArray(data) ? data : [];
        this.loading = false;
      },
      error: (error) => {
        console.error('Failed to load drugs:', error);
        this.drugs = [];
        this.loading = false;
      }
    });
  }

  selectDrug(drug: any): void {
    this.selectedDrug = drug;
    this.quantity = 1;
  }

  placeOrder(): void {
    if (!this.selectedDrug || this.quantity <= 0 || this.quantity > this.selectedDrug.stock) {
      alert('Please select a valid drug and quantity');
      return;
    }

    this.loading = true;
    this.authService.placeOrder({
      doctorId: 1, // Set a valid doctor ID
      drugId: this.selectedDrug.drugId,
      quantity: this.quantity
    }).subscribe({
      next: (response) => {
        console.log('Order response:', response);
        if (response && (response.OrderId || response.orderId)) {
          alert(`Order placed successfully! Order ID: ${response.OrderId || response.orderId}`);
          this.selectedDrug = null;
          this.quantity = 1;
          this.loadDrugs();
        } else {
          alert('Order may have been placed but there was an issue. Please check your orders.');
        }
        this.loading = false;
      },
      error: (error) => {
        console.error('Order error:', error);
        alert('Failed to place order: ' + (error.error?.message || error.message || 'Unknown error'));
        this.loading = false;
      }
    });
  }

  goBack(): void {
    this.router.navigate(['/dashboard']);
  }
}