import { Component, OnInit } from '@angular/core';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-sales',
  templateUrl: './sales.component.html',
  styleUrls: ['./sales.component.css']
})
export class SalesComponent implements OnInit {
  salesData: any[] = [];
  totalSales = 0;
  totalOrders = 0;
  totalRevenue = 0;
  pendingOrders = 0;
  completedOrders = 0;
  specialOrdersCount = 0;
  orderGrowthPercentage = 0;
  revenueGrowthPercentage = 0;
  monthlyTrends: any[] = [];
  topPerformingDrugs: any[] = [];
  recentOrders: any[] = [];
  loading = false;
  error = '';

  constructor(private authService: AuthService) {}

  ngOnInit() {
    this.loadSalesData();
  }

  loadSalesData() {
    this.loading = true;
    this.authService.getSalesAnalytics().subscribe({
      next: (data) => {
        this.salesData = data.drugSales || [];
        this.totalSales = data.totalSales || 0;
        this.totalOrders = data.totalOrders || 0;
        this.totalRevenue = data.totalRevenue || 0;
        this.pendingOrders = data.pendingOrders || 0;
        this.completedOrders = data.completedOrders || 0;
        this.specialOrdersCount = data.specialOrdersCount || 0;
        this.orderGrowthPercentage = data.orderGrowthPercentage || 0;
        this.revenueGrowthPercentage = data.revenueGrowthPercentage || 0;
        this.monthlyTrends = data.monthlyTrends || [];
        this.topPerformingDrugs = data.topPerformingDrugs || [];
        this.recentOrders = data.recentOrders || [];
        this.loading = false;
      },
      error: (error) => {
        this.error = 'Failed to load sales data';
        this.loading = false;
        console.error('Error loading sales:', error);
      }
    });
  }

  getGrowthColor(growth: number): string {
    if (growth > 0) return 'success';
    if (growth < 0) return 'danger';
    return 'secondary';
  }

  getGrowthIcon(growth: number): string {
    if (growth > 0) return 'fa-arrow-up';
    if (growth < 0) return 'fa-arrow-down';
    return 'fa-minus';
  }
}