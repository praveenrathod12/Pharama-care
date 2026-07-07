import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent {
  loginForm: FormGroup;
  loading = false;
  error = '';
  userType = 'doctor';

  constructor(
    private formBuilder: FormBuilder,
    private authService: AuthService,
    private router: Router
  ) {
    this.loginForm = this.formBuilder.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', [Validators.required, Validators.minLength(6)]]
    });
  }

  onSubmit(): void {
    if (this.loginForm.invalid) {
      return;
    }

    this.loading = true;
    this.error = '';

    console.log('Login attempt:', {
      userType: this.userType,
      email: this.loginForm.value.email,
      hasPassword: !!this.loginForm.value.password
    });

    const loginMethod = this.userType === 'admin' 
      ? this.authService.adminLogin(this.loginForm.value)
      : this.authService.login(this.loginForm.value);

    loginMethod.subscribe({
      next: (response) => {
        console.log('Full login response:', JSON.stringify(response, null, 2));
        console.log('Response keys:', Object.keys(response));
        
        // Check for different possible token property names
        const token = response.Token || response.token || response.access_token;
        
        if (token) {
          console.log('Token found:', token);
          this.router.navigate(['/dashboard']);
        } else {
          console.log('No token found in response');
          this.error = 'Login failed - no token received';
          this.loading = false;
        }
      },
      error: (error) => {
        console.error('Login error:', error);
        this.error = error.error?.Reason || error.message || 'Invalid email or password';
        this.loading = false;
      }
    });
  }

  get f() { return this.loginForm.controls; }
}