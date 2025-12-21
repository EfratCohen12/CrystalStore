import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { HttpClient } from '@angular/common/http';


@Injectable({
  providedIn: 'root'
})
export class CustomerService {

private apiUrl = 'http://localhost:5235/api/Customer';
constructor(private http: HttpClient) {}
  
  
  InsertCustomer(customer:any):Observable<any>{
  return this.http.put<any>(this.apiUrl,customer)
  }

    InsertStorge(customerDetail: any){
     var c =customerDetail.value
        var customerStorage={fullName:c.fullName,email:c.email}
        localStorage.setItem('customer', JSON.stringify(customerStorage));
         console.log(customerStorage)}
    
}
