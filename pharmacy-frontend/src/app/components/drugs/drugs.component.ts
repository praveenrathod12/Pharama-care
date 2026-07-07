import { Component } from '@angular/core';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-drugs',
  templateUrl: './drugs.component.html',
  styleUrls: ['./drugs.component.css']
})
export class DrugsComponent {
  drugs: any[] = [];
  selectedDrug: any = null;
  loading = false;
  searchId: number = 0;

  constructor(private authService: AuthService) {}

  getAllDrugs(): void {
    this.loading = true;
    this.authService.getAllDrugsDetailed().subscribe({
      next: (data) => {
        this.drugs = data;
        this.selectedDrug = null;
        this.loading = false;
      },
      error: (error) => {
        console.error('Failed to load drugs:', error);
        this.loading = false;
      }
    });
  }

  getDrugById(): void {
    if (this.searchId <= 0) {
      alert('Please enter a valid drug ID');
      return;
    }
    
    this.loading = true;
    this.authService.getDrugById(this.searchId).subscribe({
      next: (data) => {
        this.selectedDrug = data;
        this.drugs = [];
        this.loading = false;
      },
      error: (error) => {
        console.error('Failed to load drug:', error);
        this.selectedDrug = null;
        this.loading = false;
        alert('Drug not found');
      }
    });
  }

  getDrugCardColor(index: number): string {
    const colors = ['primary', 'success', 'info', 'warning', 'danger', 'secondary', 'dark'];
    return colors[index % colors.length];
  }

  clearResults(): void {
    this.drugs = [];
    this.selectedDrug = null;
    this.searchId = 0;
  }
}