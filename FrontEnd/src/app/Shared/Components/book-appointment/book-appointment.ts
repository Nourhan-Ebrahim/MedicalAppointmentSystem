import { Component, OnInit, signal, WritableSignal } from '@angular/core';
import { AppointmentServices } from '../../../Core/service/Appointement/appointment-services';
import { FormControl, FormGroup, FormsModule, ReactiveFormsModule, Validators } from '@angular/forms';
import { AdminServices } from '../../../Core/service/Admin/admin-services';
import { Idepartment } from '../../../Core/interface/Admin/idepartment';
import { IDoctor } from '../../../Core/interface/Doctor/idoctor';
import { CommonModule } from '@angular/common';
import { IAppointment } from '../../../Core/interface/Appointment/iappointment';
import { CookieService } from 'ngx-cookie-service';
import { ToastrService } from 'ngx-toastr';
import { Router } from '@angular/router';


@Component({
  selector: 'app-book-appointment',
  imports: [ReactiveFormsModule,FormsModule,CommonModule],
  templateUrl: './book-appointment.html',
  styleUrl: './book-appointment.css',
})
export class BookAppointment implements OnInit {
    BookForm: FormGroup;

constructor(private _appointmentService:AppointmentServices,private router:Router,
  private cookieService:CookieService,private toastr: ToastrService){
   this.BookForm = new FormGroup({
      departmentId: new FormControl(null, [Validators.required]),
      doctorId: new FormControl(null, [Validators.required]),
      date: new FormControl(null, [Validators.required]),
      time: new FormControl(null, [Validators.required]),
      additionalNotes: new FormControl('')
    });
}
doctors:WritableSignal<IDoctor[]>=signal([]);
departments:WritableSignal<Idepartment[]>=signal([]);
appointments:WritableSignal<IAppointment[]>=signal([]);

ngOnInit(): void {
  this.GetAllDepartments();


  this.BookForm.get('departmentId')?.valueChanges.subscribe(deptId => {
    if (!deptId) return;
    this._appointmentService.GetDoctorsByDepartments(deptId).subscribe(res => {
      this.doctors.set(res);
    });
  });

  const updateAvailableTimes = () => {
    const doctorId = this.BookForm.get('doctorId')?.value;
    const date = this.BookForm.get('date')?.value;
    if (!doctorId || !date) return;

    this.GetAvaliableTime(doctorId, date);
  }

  this.BookForm.get('doctorId')?.valueChanges.subscribe(updateAvailableTimes);
  this.BookForm.get('date')?.valueChanges.subscribe(updateAvailableTimes);
}

GetDoctorsByDepartments(departmentId:number){
  this._appointmentService.GetDoctorsByDepartments(departmentId).subscribe({
    next:(res)=>{
console.log(res) 


      console.log('Doctors:', res);
this.doctors.set(res)      },
      error:(err)=>{
        console.log(err)
      }

  })
}
GetAllDepartments(){
  this._appointmentService.GetAllDepartments().subscribe({
    next:(res)=>{
        console.log('Departments:', res);
      this.departments.set(res)
    },
    error:(err)=>{
      console.log(err)
    }
  })
}
GetAvaliableTime(doctorId:number,date:Date){
this._appointmentService.GetAllAvalivableTime(doctorId,date).subscribe({
  next:(res)=>{
    console.log('Times',res)
    this.appointments.set(res)
    console.log(this.appointments());

  },
  error:(err)=>{
    console.log(err)
  }
})
}

bookAppointment(){
    if (this.BookForm.invalid) {
    this.toastr.error('Please fill all required fields!', 'Validation Error');
    return;
  }
  this._appointmentService.BookAppointment(this.BookForm.value).subscribe({
    next:(res)=>{
console.log(res)
  this.toastr.success(res.message || 'Appointment booked successfully', 'Success');
      this.BookForm.reset();
      this.router.navigate(['/MyAppointments'])
    },
    error:(err)=>{
      console.log(err)
        const message = err.error?.message || 'Something went wrong!';
      this.toastr.error(message, 'Error');
    }
  })
}


}
