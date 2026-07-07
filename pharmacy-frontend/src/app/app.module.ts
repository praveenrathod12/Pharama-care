import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { ReactiveFormsModule, FormsModule } from '@angular/forms';
import { HttpClientModule, HTTP_INTERCEPTORS } from '@angular/common/http';
import { AuthInterceptor } from './interceptors/auth.interceptor';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { LoginComponent } from './components/login/login.component';
import { RegisterComponent } from './components/register/register.component';
import { DashboardComponent } from './components/dashboard/dashboard.component';
import { DrugsComponent } from './components/drugs/drugs.component';
import { InventoryComponent } from './components/inventory/inventory.component';
import { PlaceOrderComponent } from './components/place-order/place-order.component';
import { MyOrdersComponent } from './components/my-orders/my-orders.component';
import { SalesComponent } from './components/sales/sales.component';
import { SpecialOrdersComponent } from './components/special-orders/special-orders.component';
import { DoctorSpecialOrdersComponent } from './components/doctor-special-orders/doctor-special-orders.component';
import { AdminOrdersComponent } from './components/admin-orders/admin-orders.component';


@NgModule({
  declarations: [
    AppComponent,
    LoginComponent,
    RegisterComponent,
    DashboardComponent,
    DrugsComponent,
    InventoryComponent,
    PlaceOrderComponent,
    MyOrdersComponent,
    SalesComponent,
    SpecialOrdersComponent,
    DoctorSpecialOrdersComponent,
    AdminOrdersComponent,

  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    ReactiveFormsModule,
    FormsModule,
    HttpClientModule
  ],
  providers: [
    {
      provide: HTTP_INTERCEPTORS,
      useClass: AuthInterceptor,
      multi: true
    }
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }