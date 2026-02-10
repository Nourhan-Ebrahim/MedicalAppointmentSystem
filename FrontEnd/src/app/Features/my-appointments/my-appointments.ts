import { Component, OnInit, signal, WritableSignal } from '@angular/core';

import { CookieService } from 'ngx-cookie-service';
import { ToastrService } from 'ngx-toastr';
import { AppointmentServices } from '../../Core/service/Appointement/appointment-services';
import { ClientAppointment } from '../../Core/interface/Appointment/client-appointment';
import { Router } from '@angular/router';
import { CommonModule, DatePipe } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { AppointmentStatus } from '../../Shared/appointment-status-';

@Component({
  selector: 'app-my-appointments',
  imports: [DatePipe,ReactiveFormsModule,CommonModule,FormsModule],
  templateUrl: './my-appointments.html',
  styleUrl: './my-appointments.css',
})
export class MyAppointments implements OnInit {
constructor(private _appointmentService:AppointmentServices,private router:Router,
  private cookieService:CookieService,private toastr: ToastrService){}
  ngOnInit(): void {
      this.GetMyAppoinments()
  }
   AppointmentStatus = AppointmentStatus;
  dataList:WritableSignal<ClientAppointment[]>=signal([])
  GetMyAppoinments(){
    this._appointmentService.GetMyAppointments().subscribe({
      next:(res)=>{
   this.dataList.set(res)
   console.log('Appointments : ',res)
      },
      error:(err)=>{
        console.log(err)
      }
    })
  }
  Cancel(id:number){
    this._appointmentService.CancelAppointment(id).subscribe({
      next:(res)=>{
             this.toastr.success(res.message);
               console.log('Appointment ID:', id)

      },
         error: (err) => {
      this.toastr.error("Failed to cancel appointment");
    }
    })
  }
  getStatusText(status: number): string {
  switch (status) {
    case 0: return 'Pending';
    case 1: return 'Confirmed';
    case 2: return 'Cancelled';
    default: return '';
  }
}

}
