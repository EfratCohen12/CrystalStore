import { Component, OnInit, ChangeDetectorRef, Inject } from '@angular/core';
import { Products } from '../models/products';
import { CommonModule } from '@angular/common';
import { isPlatformBrowser } from '@angular/common';
import { PLATFORM_ID } from '@angular/core';
import { OrderDetails } from '../models/order-details';
import { json } from 'stream/consumers';
import { Order } from '../models/order';
import { CartService } from '../services/cart.service';
import { LuckyServiceService } from '../services/lucky-service.service';
import { RouterLink } from '@angular/router';


@Component({
  selector: 'app-cart',
  imports: [CommonModule,RouterLink],
  templateUrl: './cart.html',
  styleUrl: './cart.css',
})
export class Cart implements OnInit {
  productCart: Products[] = [];
  orderDetails: OrderDetails[] = [];
  percent :number=1
  totalPrice = 0
  buttonDisabled = false;
  amountCart: { productId: number, amount: number, finalPrice: number }[] = [];
  productCartToShow: { product: Products, amount: number, finalPrice: number }[] = [];
  constructor(@Inject(PLATFORM_ID) private platformId: Object, private crd: ChangeDetectorRef, private CartService: CartService, private LuckyServiceService: LuckyServiceService) { }
  
  ngOnInit() {
    if (!isPlatformBrowser(this.platformId)) return;

    const saved = localStorage.getItem('buttonDisabled');
    this.buttonDisabled = saved === 'true';

    let productCartJOSN = localStorage.getItem('cart');
    if (productCartJOSN) {
      this.productCart = JSON.parse(productCartJOSN);
    }
    let amountCartJOSN = localStorage.getItem('amount');
    if (amountCartJOSN) {
      this.amountCart = JSON.parse(amountCartJOSN);
    }
    for (let i = 0; i < this.productCart.length; i++) {
      for (let x = 0; x < this.amountCart.length; x++) {
        if (this.productCart[i].productId == this.amountCart[x].productId) {
          this.productCartToShow.push({
            product: this.productCart[i],
            amount: this.amountCart[x].amount,
            finalPrice: this.amountCart[x].finalPrice
          })
          this.totalPrice += this.amountCart[x].finalPrice
        }
      }
    }
    this.percent=this.LuckyServiceService.getPercentValue()
    if(this.percent!=1)
    this.totalPrice *= (1-this.percent)
    this.crd.detectChanges();
    
  }

  onClick(){
    this.buttonDisabled = true;
    localStorage.setItem('buttonDisabled', 'true');
  }

  endShopping() {
    if (localStorage.getItem('customer') == null) {
      alert('יש לבצע התחברות כדי לסיים קניה')
    }
    else {
      if (this.totalPrice > 5000)
        alert('לא ניתן לבצע קניה מעל 5000 שקלים')

      else {
       
        for (let i = 0; i < this.productCartToShow.length; i++) {
          let orderDetail = new OrderDetails(this.productCartToShow[i].amount, this.productCartToShow[i].product)
          this.orderDetails.push(orderDetail)
        }
        this.percent = this.LuckyServiceService.getPercentValue()
        let customerNameJson = localStorage.getItem('customer')
        let customer = customerNameJson ? JSON.parse(customerNameJson) : null;
        let order = new Order(customer.CustomerName, this.totalPrice, customer.customerEmail, this.orderDetails)
        this.CartService.insertOrder(order).subscribe(
          () => { }
        )

      }
    }
  }
}