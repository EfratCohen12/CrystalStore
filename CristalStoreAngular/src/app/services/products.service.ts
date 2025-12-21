
import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable, observeOn } from 'rxjs';
import { Products } from '../models/products';
import { Category } from '../models/category';

@Injectable({
  providedIn: 'root'
})
export class ProductsService {

 private apiUrl = 'http://localhost:5235/api/Product';

  constructor(private http: HttpClient) {}
  
  getProducts(): Observable<Products[]> {
    return this.http.get<Products[]>(this.apiUrl);
  }
 
  getProductById(ProductId:number):Observable<Products> {
     return this.http.get<Products>(`${this.apiUrl}/GetProductById?productId=${ProductId}`);
  }

  getProductsByCategory(category: string): Observable<Products[]> {
    return this.http.get<Products[]>(`${this.apiUrl}/SortByCategory?Category=${category}`);
  }
 getProductsByFilterPrice(priceFilter:Number): Observable<Products[]>{
 return this.http.get<Products[]>(`${this.apiUrl}/SortByFilterPrice?FilterPrice=${priceFilter}`);
  }

  
  

}
