import { Injectable } from '@angular/core';
import { Products } from '../models/products';
import { HttpClient } from '@angular/common/http';
import { Observable, observeOn } from 'rxjs';
import { json } from 'stream/consumers';
import { Order } from '../models/order';


@Injectable({
  providedIn: 'root'
})
export class CartService {
 private apiUrl = 'http://localhost:5235/api/order';
 constructor(private Http:HttpClient){

 }
 insertOrder(order:Order):Observable<Order>{
  return this.Http.put<Order>(this.apiUrl,Order)
 }

  addProduct(product: Products) {
    let cartJson = localStorage.getItem('cart')
    let CartArr = cartJson ? JSON.parse(cartJson) : [];


    let amountJson = localStorage.getItem('amount')
    let AmountArr = amountJson ? JSON.parse(amountJson) : [];

    let same = CartArr.some((p: Products) => p.productId === product.productId);
    if (same) {
      for (let i = 0; i < AmountArr.length; i++) {
        if (AmountArr[i].productId == product.productId) {
          AmountArr[i].amount++;
          AmountArr[i].finalPrice += product.price
          
        }
      }
    }

    else {
      CartArr.push(product)
      AmountArr.push({ productId: product.productId, amount: 1, finalPrice: product.price })
    }
    cartJson = JSON.stringify(CartArr)
    amountJson = JSON.stringify(AmountArr)
    localStorage.setItem('cart', cartJson)
    localStorage.setItem('amount', amountJson)

  }
}
