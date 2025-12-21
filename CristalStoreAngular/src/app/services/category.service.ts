
import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Category } from '../models/category';
import { tap ,of} from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class CategoryService {
  categories: Category[] = [];
  private apiUrl = 'http://localhost:5235/api/Category';

  constructor(private http: HttpClient) { }

  getCategory(): Observable< Category[]> {
    if (this.categories && this.categories.length > 0) {
  return of(this.categories);
}
    return this.http.get< Category[]>(this.apiUrl)
      .pipe( tap(c => this.categories =c))
      ;
  }
}
