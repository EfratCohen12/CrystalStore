import { Component, ViewChild, ElementRef, AfterViewInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LuckyServiceService } from '../services/lucky-service.service';
import { Router} from '@angular/router';

@Component({
  selector: 'app-wheel-of-fortune',
  imports: [CommonModule],
  templateUrl: './wheel-of-fortune.component.html',
  styleUrl: './wheel-of-fortune.component.css'
})
export class WheelOfFortuneComponent {

  rotation = 0;
  rotationStyle = 'rotate(0deg)';
  result = '';

  // חלקים בגלגל לפי צבעים בסדר
  sections = [
    'אדום',
    'ירוק',
    'כחול',
    'כתום',
    'ורוד',
    'סגול'

  ];
  constructor(private LuckyService: LuckyServiceService, private Router: Router) { }
  spin() {
    this.result = '';

    // 5 סיבובים שלמים
    const extra = 360 * 5;

    // זווית אקראית לעצירה
    const randomDeg = Math.floor(Math.random() * 360);

    // מעדכנים סה״כ סיבוב
    this.rotation += extra + randomDeg;

    this.rotationStyle = `rotate(${this.rotation}deg)`;

    // מחשבים מאיפה הגלגל יעצור
    setTimeout(() => {
      const normalized = (this.rotation % 360 + 360) % 360;
      const index = Math.floor(normalized / 60); // כי כל חלק הוא 60 מעלות
      this.result = this.sections[index];
      console.log(this.result);
      this.LuckyService.GetPercent(this.result).subscribe(res => {
        let percent = res;
        console.log(percent);
        this.LuckyService.setPercent(percent);
       alert(`קיבלת הנחה של ${percent*100}%`)
      })
    }, 4000);
    setTimeout(() => {
    this.Router.navigate(['/cart']);
    }, 5000)
  }
}

