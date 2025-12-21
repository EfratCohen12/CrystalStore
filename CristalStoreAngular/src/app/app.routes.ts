import { Routes } from '@angular/router';
import { Open } from './open/open';
import { ProductsList } from './products-list/products-list';
import { Cart } from './cart/cart';
import { NotFound } from './not-found/not-found';
import { ProductDetailsComponent } from './product-details/product-details.component';;
import { LoginComponent } from './login/login.component';
import { RegisterComponent } from './register/register.component';
import { WheelOfFortuneComponent } from './wheel-of-fortune/wheel-of-fortune.component';

export const routes: Routes = [
      {path:'', component:Open},
      {path:'open', component:Open},
      {path:'productsList', component:ProductsList},
      {path:'cart', component:Cart},
        {path:'login', component:LoginComponent},
      {path:'ProductDetails/:id', component:ProductDetailsComponent},
        {path:'register', component:RegisterComponent},
       { path: 'wheel-of-fortune', component: WheelOfFortuneComponent },

            

      {path:'**', component:NotFound}



];
