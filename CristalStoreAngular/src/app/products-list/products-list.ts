import { ChangeDetectorRef, Component,OnInit } from '@angular/core';
import { CommonModule } from '@angular/common'
import { HttpClientModule } from '@angular/common/http';
import { Category } from '../models/category';
import { Products } from '../models/products';
import { ProductsService } from '../services/products.service';
import { CategoryService } from '../services/category.service';
import { Console, log } from 'console';
import { FormsModule } from '@angular/forms';
import { Company } from '../models/company';
import { CompanyService} from '../services/company.service';
import { RouterModule } from '@angular/router';
import { CartService } from '../services/cart.service';




@Component({
  selector: 'app-products-list',
  imports: [CommonModule,HttpClientModule,FormsModule,RouterModule],
  templateUrl: './products-list.html',
  styleUrls: ['./products-list.css'],
})
export class ProductsList implements OnInit {
  priceFilter = 0;
  allProducts: Products[] = []; // כל המוצרים
  Productslist: Products[] = [];
  Categorylist: Category[] = [];
  CompanyList: Company[] = [];
  selectedCompanies: string[] = []; // חברות מסומנות

constructor(private ProductsService: ProductsService , private CategoryService:CategoryService,private CompanyService:CompanyService, private crd:ChangeDetectorRef,private CartService:CartService ){
}

  add(product:Products){
    this.CartService.addProduct(product)
  }
    

 ngOnInit() {
    this.ProductsService.getProducts().subscribe(d => {
      this.allProducts = d;
      this.Productslist = [...this.allProducts];
    });
    this.CategoryService.getCategory().subscribe(d => this.Categorylist = d);
    this.CompanyService.getCompany().subscribe(d => 
      {
        this.CompanyList = d;
      });
  }

  CategorySort(event: Event) {
    const selectElement = event.target as HTMLSelectElement;
    const categoryName = selectElement.value.trim();

    if (!categoryName) {
      this.Productslist = [...this.allProducts];
      return;
    }

    this.ProductsService.getProductsByCategory(categoryName).subscribe(p => {
      this.Productslist = p;
      this.crd.detectChanges();
    });
  }

  SortByCompany(company: Company, event: Event) {
    const checked = (event.target as HTMLInputElement).checked;

    if (checked) {
      this.selectedCompanies.push(company.companyName);
    } else {
      this.selectedCompanies = this.selectedCompanies.filter(c => c !== company.companyName);
    }

    if (this.selectedCompanies.length === 0) {
      this.Productslist = [...this.allProducts];
    } else {
      this.Productslist = this.allProducts.filter(p =>
        this.selectedCompanies.includes(p.companyName)
      );
    }
  }

  filterByPrice() {
    this.ProductsService.getProductsByFilterPrice(this.priceFilter).subscribe(p => {
      this.Productslist = p;
    });
  }
  SortPrice(event :any){
    if(event.target.value=="max")
    this.Productslist=[...this.allProducts].sort((a,b)=>b.price-a.price)
  else if (event.target.value=="min")
    this.Productslist=[...this.allProducts].sort((a,b)=>a.price-b.price)
  else if (event.target.value=="randomal")
     this.Productslist=[...this.allProducts]

  }
}