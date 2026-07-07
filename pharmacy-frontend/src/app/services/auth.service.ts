import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, BehaviorSubject } from 'rxjs';
import { tap } from 'rxjs/operators';
import { LoginRequest, RegisterRequest, AuthResponse } from '../models/user.model';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private apiUrl = `${environment.apiUrl}/api/authentication`;
  private baseUrl = environment.apiUrl;
  private currentUserSubject = new BehaviorSubject<any>(null);
  public currentUser$ = this.currentUserSubject.asObservable();

  constructor(private http: HttpClient) {
    const token = localStorage.getItem('token');
    if (token) {
      this.currentUserSubject.next({ token });
    }
  }

  login(credentials: LoginRequest): Observable<any> {
    return this.http.post<any>(`${this.apiUrl}/login_user`, credentials)
      .pipe(
        tap(response => {
          console.log('Doctor login success:', response);
          const token = response.Token || response.token || response.access_token;
          if (token) {
            localStorage.setItem('token', token);
            localStorage.setItem('userType', 'doctor');
            this.currentUserSubject.next({ email: credentials.email, type: 'doctor' });
          }
        })
      );
  }

  register(userData: RegisterRequest): Observable<any> {
    const registerData = {
      Email: userData.email,
      Name: `${userData.firstName} ${userData.lastName}`,
      Password: userData.password
    };
    console.log('Sending registration data:', registerData);
    return this.http.post<any>(`${this.apiUrl}/register_user`, registerData)
      .pipe(
        tap(response => {
          this.currentUserSubject.next({ email: userData.email, name: registerData.Name });
        })
      );
  }

  logout(): void {
    localStorage.removeItem('token');
    localStorage.removeItem('userType');
    this.currentUserSubject.next(null);
  }

  isAuthenticated(): boolean {
    return !!localStorage.getItem('token');
  }

  getToken(): string | null {
    return localStorage.getItem('token');
  }

  adminLogin(credentials: LoginRequest): Observable<any> {
    console.log('Admin login API call:', `${this.apiUrl}/login_admin`, credentials);
    return this.http.post<any>(`${this.apiUrl}/login_admin`, credentials)
      .pipe(
        tap(response => {
          console.log('Admin login success:', response);
          const token = response.Token || response.token || response.access_token;
          if (token) {
            localStorage.setItem('token', token);
            localStorage.setItem('userType', 'admin');
            this.currentUserSubject.next({ email: credentials.email, type: 'admin' });
          }
        })
      );
  }

  getAdminDashboard(): Observable<any> {
    const headers = { 'Authorization': `Bearer ${this.getToken()}` };
    return this.http.get<any>(`${this.baseUrl}/api/admin/dashboard`, { headers });
  }

  getAdminUsers(): Observable<any> {
    const headers = { 'Authorization': `Bearer ${this.getToken()}` };
    return this.http.get<any>(`${this.baseUrl}/api/admin/users`, { headers });
  }

  testApi(): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}/api/authentication/test`);
  }

  testRegister(userData: RegisterRequest): Observable<any> {
    const registerData = {
      Email: userData.email,
      Name: `${userData.firstName} ${userData.lastName}`,
      Password: userData.password
    };
    return this.http.post<any>(`${this.baseUrl}/api/authentication/test_register`, registerData);
  }

  directRegisterTest(): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}/api/authentication/direct_register`, {});
  }

  getAllDrugs(): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/api/drugs`);
  }

  getAllDrugsDetailed(): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/api/drugs`);
  }

  getDrugsFromInventory(): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/api/drugs/from-inventory`);
  }

  getDrugById(id: number): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}/api/drugs/${id}`);
  }

  getInventoryById(drugId: number): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}/api/inventory/byId/${drugId}`);
  }

  getInventoryByName(drugName: string): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}/api/inventory/byName/${drugName}`);
  }

  addInventory(drugData: any): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}/api/inventory/add`, drugData);
  }

  updateInventoryStock(drugId: number, stockData: any): Observable<any> {
    return this.http.put<any>(`${this.baseUrl}/api/inventory/update/${drugId}`, stockData);
  }

  addDrug(drugData: any): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}/api/drugs`, drugData);
  }

  getAllSales(): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/api/sales`);
  }

  getAllInventory(): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/api/inventory/view`);
  }

  getInventoryTest(): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}/api/inventory/test`);
  }

  getInventoryDebug(): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}/api/inventory/debug`);
  }

  getAllSuppliers(): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/api/suppliers`);
  }

  addStock(drugId: number, stockData: any): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}/api/drugs/${drugId}/add-stock`, stockData);
  }

  reduceStock(drugId: number, stockData: any): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}/api/drugs/${drugId}/reduce-stock`, stockData);
  }

  addSupplier(supplierData: any): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}/api/suppliers/add`, supplierData);
  }

  processSupplierDelivery(supplierId: number, deliveryData: any): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}/api/suppliers/${supplierId}/delivery`, deliveryData);
  }

  getSupplierById(id: number): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}/api/suppliers/${id}`);
  }

  placeOrder(orderData: any): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}/api/orders/place`, orderData);
  }

  getAllOrders(): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/api/orders`);
  }

  getSalesAnalytics(): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}/api/orders/sales-analytics`);
  }

  getAllSpecialOrders(): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/api/special-orders`);
  }

  createSpecialOrder(orderData: any): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}/api/special-orders/doctor/submit`, orderData);
  }

  getSpecialOrderById(id: number): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}/api/special-orders/${id}`);
  }

  updateSpecialOrderStatus(id: number, statusData: any): Observable<any> {
    return this.http.put<any>(`${this.baseUrl}/api/special-orders/${id}/status`, statusData);
  }

  updateOrderStatus(id: number, statusData: any): Observable<any> {
    return this.http.put<any>(`${this.baseUrl}/api/orders/${id}/status`, statusData);
  }

}