import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { CustomerService } from '../services/customer.service';

@Component({
  selector: 'app-login',
  imports: [CommonModule, ReactiveFormsModule, HttpClientModule],
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css']
})
export class LoginComponent {
loginForm: FormGroup;
  userNotFound: boolean = false;

  constructor(private fb: FormBuilder, private http: HttpClient, private CustomerService: CustomerService)  {
    this.loginForm = this.fb.group({
      fullName: ['', [Validators.required, Validators.minLength(3)]],
      email: ['', [Validators.required, Validators.email]]
    });
  }

    onSubmit() {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched(); // מראה את כל השגיאות אם יש
      return;
    }
     this.CustomerService.InsertCustomer(this.loginForm.value).subscribe({
       next:(p)=>{
        alert(p)
       this.CustomerService.InsertStorge(this.loginForm)}
       })}

        
   

     
}
 