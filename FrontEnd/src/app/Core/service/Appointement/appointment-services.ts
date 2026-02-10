import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { BookAppointment } from './../../../Shared/Components/book-appointment/book-appointment';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment.development';
import { ClientAppointment } from '../../interface/Appointment/client-appointment';
import { IcreateAppointment } from '../../interface/Appointment/icreate-appointment';
import { CookieService } from 'ngx-cookie-service';
import { IDoctor } from '../../interface/Doctor/idoctor';
import { Idepartment } from '../../interface/Admin/idepartment';
import { IAppointment } from '../../interface/Appointment/iappointment';


@Injectable({
  providedIn: 'root',
})
export class AppointmentServices {
  constructor(private http:HttpClient,private cookieService:CookieService ){}
  BookAppointment(data:IcreateAppointment):Observable<ClientAppointment>{
   
   return this.http.post<ClientAppointment>(`${environment.baseUrl}Appointment`,data) }
   GetDoctorsByDepartments(departmentId: number):Observable<IDoctor[]>{
   
  
    return this.http.get<IDoctor[]>(`${environment.baseUrl}Appointment/DoctorsByDepartments?departmentId=${departmentId}`)
   }
    GetAllDepartments():Observable<Idepartment[]>{
            
   return this.http.get<Idepartment[]>(`${environment.baseUrl}Appointment/Departments`)
       }
  GetAllAvalivableTime(doctorId:number,date:Date):Observable<IAppointment[]>{
   
       const formattedDate = date instanceof Date ? date.toISOString().split('T')[0] : date;
    return this.http.get<IAppointment[]>(`${environment.baseUrl}Appointment/AvailableSlots?doctorId=${doctorId}&date=${formattedDate}`)
  }
  GetMyAppointments():Observable<ClientAppointment[]>{
    return this.http.get<ClientAppointment[]>(`${environment.baseUrl}Appointment/AllAppointments`)
  }
CancelAppointment(id: number): Observable<ClientAppointment> {
    return this.http.patch<ClientAppointment>(
        `${environment.baseUrl}Appointment/cancel/${id}`, {}
    );
}

}
