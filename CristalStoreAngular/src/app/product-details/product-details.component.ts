import { ChangeDetectorRef, Component,OnInit} from '@angular/core';
import { ProductsService } from '../services/products.service';
import { Products } from '../models/products';
import { ActivatedRoute } from '@angular/router';
import { HttpClientModule } from '@angular/common/http'; 
import { CommonModule } from '@angular/common'; 
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { CartService } from '../services/cart.service';

@Component({
  selector: 'app-product-details',
    standalone: true, 
  imports: [HttpClientModule,CommonModule,FormsModule,RouterModule],
  templateUrl: './product-details.component.html',
  styleUrl: './product-details.component.css'
})

 export class ProductDetailsComponent implements OnInit {
  productId!: number;
  product!: Products;
  is=false;

  constructor(
    private route: ActivatedRoute,
    private productService: ProductsService,
    private crd :ChangeDetectorRef,
      private CartService :CartService
  ) {}

  add(product:Products){
    this.CartService.addProduct(product)

  // הוסיפי את הקוד הזה לקובץ ה-JavaScript שלך
document.querySelectorAll('button').forEach(button => {
  button.addEventListener('click', function(e) {
    // יצירת אלמנט ✓
    const checkmark = document.createElement('div');
    checkmark.className = 'electric-checkmark';
    checkmark.textContent = '✓';
    this.appendChild(checkmark);
    
    // יצירת אפקט גלים
    const ripple = document.createElement('div');
    ripple.className = 'ripple-effect';
    this.appendChild(ripple);
    
    // הסרת האלמנטים לאחר האנימציה
    setTimeout(() => {
      checkmark.remove();
      ripple.remove();
    }, 800);
  });
});

  }
  ngOnInit(): void {
    // קבלת הפרמטר מה־URL
    this.route.paramMap.subscribe(params => {
      const id = params.get('id'); // תלוי איך הגדרת הנתיב ב-routing
      if (id) {
        console.log(id)
        this.productId = +id; // המרה ל־number
        this.loadProduct();
      }
    });
  }

  loadProduct() {
    this.productService.getProductById(this.productId).subscribe(p => {
         console.log(p)
      this.product= p;
       this.is = true;
      this.crd.detectChanges();
    });
  }
}

 