import { Component, OnInit, signal, WritableSignal } from '@angular/core';
import { RouterLink } from "@angular/router";
import { DoctorService } from '../../Core/service/Doctor/doctor-service';
import { IDoctor } from '../../Core/interface/Doctor/idoctor';
import { CommonModule, CurrencyPipe } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';

@Component({
  selector: 'app-doctors',
  imports: [RouterLink,CurrencyPipe,CommonModule],
  templateUrl: './doctors.html',
  styleUrl: './doctors.css',
})
export class Doctors implements OnInit{
constructor (private _doctorService:DoctorService){ }
dataList:WritableSignal<IDoctor[]>=signal([]);
ngOnInit(): void {
    this.getAllDoctors()
}
getAllDoctors(){
  this._doctorService.GetAllDoctors().subscribe({
    next:(res)=>{
console.log(res)
this.dataList.set(res)
    },
    error(err) {
        console.log(err)
    },
  })
}
}
