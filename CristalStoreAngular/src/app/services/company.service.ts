import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Company } from '../models/company';
import { tap, of } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class CompanyService {
   companies: Company[] = [];
 private apiUrl = 'http://localhost:5235/api/Company';
constructor(private http: HttpClient) {}

  getCompany(): Observable<Company[]> {
 if (this.companies && this.companies.length > 0) {
  return of(this.companies);
}

    return this.http.get<Company[]>(this.apiUrl)
      .pipe( tap(c => this.companies =c))
      ;
  }
}
