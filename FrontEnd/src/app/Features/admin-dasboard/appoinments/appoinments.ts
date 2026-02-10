import { Component, OnInit, signal, WritableSignal } from '@angular/core';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { AdminServices } from '../../../Core/service/Admin/admin-services';
import { ToastrService } from 'ngx-toastr';
import { IDoctor } from '../../../Core/interface/Doctor/idoctor';
import { Idepartment } from '../../../Core/interface/Admin/idepartment';
import { ClientAppointment } from '../../../Core/interface/Appointment/client-appointment';

@Component({
  selector: 'app-appoinments',
  imports: [ReactiveFormsModule,CommonModule,FormsModule],
  templateUrl: './appoinments.html',
  styleUrl: './appoinments.css',
})

export class Appoinments implements OnInit {

constructor(private adminService:AdminServices,
      private toastr: ToastrService
){

}
doctors:WritableSignal<IDoctor[]>=signal([])
departments:WritableSignal<Idepartment[]>=signal([])
appointments:WritableSignal<ClientAppointment[]>=signal([])
 selectedDoctor: string = '';
  selectedDepartment: string = '';
  selectedDate: string = '';
ngOnInit(): void {
  this.GetAllDepartments()
  
    this.loadDoctors()
    this.GetAllAppoinments()
}
GetAllAppoinments(){

    //   if (!this.selectedDoctor && !this.selectedDepartment && !this.selectedDate) {
    // this.toastr.info("Please select a filter first");
    // return;}
     const filters: any = {};
    if (this.selectedDoctor) filters.DoctorId = this.selectedDoctor;
    if (this.selectedDepartment) filters.DepartmentId = this.selectedDepartment;
    if (this.selectedDate) filters.Date = this.selectedDate;
  this.adminService.GetAllAppointments(filters).subscribe({
    next:(res)=>{
      this.toastr.success("Appoinments Loaded Successfully")
console.log(res)
this.appointments.set(res)
    },
    error:(err)=>{
      console.log(err);
      
    }
  })
}

loadDoctors() {
  this.adminService.getAllDoctorsWithStats().subscribe({
    next: (res) => {
      console.log('res',res)
      this.doctors.set(res.doctors)

    },
    error: (err) => {
      console.error('Failed to load doctors', err);
    }
  });
}

  GetAllDepartments() {
    
    this.adminService.GetAllDepartments().subscribe({
     next: (res) => {
      console.log('res',res)
      this.departments.set(res)

    },
    error: (err) => {
      console.error('Failed to load Departments', err);
    }
    });
  }



 

 
}

