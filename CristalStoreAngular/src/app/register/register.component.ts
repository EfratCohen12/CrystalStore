import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { CustomerService } from '../services/customer.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, HttpClientModule],
  templateUrl: './register.component.html',
  styleUrls: ['./register.component.css']
})
export class RegisterComponent {
  registerForm: FormGroup;

  constructor(private fb: FormBuilder, private http: HttpClient , private CustomerService:CustomerService) {
    this.registerForm = this.fb.group({
      fullName: ['', [Validators.required, Validators.minLength(3)]],
      phone: ['', [Validators.pattern('^[0-9]{8,15}$')]], // מספר טלפון בלבד
      email: ['', [Validators.required, Validators.email]],
      address: ['', Validators.required],
      birthDate: ['', Validators.required]
    }, {  });
  }

 

  // שליחת הטופס
  onSubmit() {
    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched(); // מראה את כל השגיאות אם יש
      return;
    }
     this.CustomerService.InsertCustomer(this.registerForm.value).subscribe({
       next:(p)=>{
             alert(p)
        this.CustomerService.InsertStorge(this.registerForm)}
       })}


   
}
     
  

