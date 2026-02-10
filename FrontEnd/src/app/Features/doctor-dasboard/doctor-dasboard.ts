import { Component, OnInit, signal, WritableSignal } from '@angular/core';
import { ToastrService } from 'ngx-toastr';
import { DoctorService } from '../../Core/service/Doctor/doctor-service';
import { ClientAppointment } from '../../Core/interface/Appointment/client-appointment';
import { LoginServices } from '../../Core/service/auth/login/login-services';
import { CommonModule, DatePipe } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';

@Component({
  selector: 'app-doctor-dasboard',
  imports: [DatePipe,CommonModule],
  templateUrl: './doctor-dasboard.html',
  styleUrl: './doctor-dasboard.css',
})
export class DoctorDasboard implements OnInit {
  //constructor
    constructor(
private AdminDoc:DoctorService,
    private toastr: ToastrService,
 private _loginServices:LoginServices
  ) {}
  dataList:WritableSignal<ClientAppointment[]>=signal([])
  doctorName = signal<string>('');
   isSidebarOpen = false;

ngOnInit(): void {
  this.LoadAppointments()
 
}
LoadAppointments(){
  this.AdminDoc.GetMyAppointments().subscribe({
    next:(res)=>{
this.dataList.set(res)
 if (res.length > 0) {
        this.doctorName.set(res[0].doctorName);
      }
console.log('Appoinments',res)
this.toastr.success("Appoinments Loaded Successfully")
    },
    error:(err)=>{
console.log(err)
    }
  })
}
LogOut(){
  this._loginServices.logout()
}
approveAppoinment(appointmentId: number){
  this.AdminDoc.UpdateStatus(appointmentId,'Confirmed').subscribe({
    next:(res)=>{
         this.toastr.success('Appointment approved');
            this.LoadAppointments();
            console.log('res',res)
      },
    error: (err) => this.toastr.error(err.error?.message || 'Failed to update status')
  });
  
}
RejectAppoinment(appointmentId: number){
    this.AdminDoc.UpdateStatus(appointmentId,'Cancelled').subscribe({
    next:(res)=>{
         this.toastr.success('Appointment Cancelled');
            this.LoadAppointments();
            console.log('res',res)
      },
    error: (err) => this.toastr.error(err.error?.message || 'Failed to update status')
  });
}

}
