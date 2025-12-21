import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable} from 'rxjs'


@Injectable({
  providedIn: 'root'
})
export class LuckyServiceService {

   percent:number=0;
  private apiUrl='http://localhost:5235/api/Lucky'
  constructor(private http:HttpClient){}
  GetPercent(color: string):Observable<number>{
    return this.http.get<number>(`${this.apiUrl}?color=${color}`)
  }
  setPercent(p: number) {
    this.percent = p;
  }

  getPercentValue(): number {
    return this.percent;
  }
}
