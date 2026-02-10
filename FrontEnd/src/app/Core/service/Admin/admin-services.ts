import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { CookieService } from 'ngx-cookie-service';
import { Observable, Observer } from 'rxjs';
import { environment } from '../../../../environments/environment.development';
import { DoctorCreateResultDto, DoctorsWithStats, IDoctor } from '../../interface/Doctor/idoctor';
import { Idepartment } from '../../interface/Admin/idepartment';
import { DoctorCreate } from '../../interface/Admin/doctor-create';
import { Route, Router } from '@angular/router';
import { DepartmentCreate } from '../../interface/Admin/department-create';



@Injectable({
  providedIn: 'root',
})
export class AdminServices {
    constructor(private http:HttpClient,private cookieService: CookieService,private router:Router){}
   LogOut():void{


  this.cookieService.delete('token');




  
  this.router.navigate(['/login']);
}
   getAllDoctorsWithStats(): Observable<DoctorsWithStats> {
    return this.http.get<DoctorsWithStats>(`${environment.baseUrl}Admin`);}
CreateDoctor(data: FormData): Observable<DoctorCreateResultDto> {

  return this.http.post<DoctorCreateResultDto>(`${environment.baseUrl}Admin`, data);
}
UpdateDoctor(id: number, formData: FormData) {
  return this.http.put<IDoctor>(`${environment.baseUrl}Admin/${id}`, formData);
}



    DeleteDoctor(id:number):Observable<any>{
     
      return this.http.delete(`${environment.baseUrl}Admin/${id}`)
    }
    GetAllDepartments():Observable<Idepartment[]>{
          
return this.http.get<Idepartment[]>(`${environment.baseUrl}Admin/Departments`)
    }
    AddDepartment(data:DepartmentCreate):Observable<Idepartment>{
      return this.http.post<Idepartment>(`${environment.baseUrl}Admin/AddDepartment`,data)
    }
    DeleteDepartment(id:number):Observable<void>{
     return this.http.delete<void>(`${environment.baseUrl}Admin/DeleteDepartment/${id}`)
    }
    UpdateDepartment(id:number,data:FormData):Observable<Idepartment>{
       return this.http.put<Idepartment>(`${environment.baseUrl}Admin/UpdateDepartment/${id}`,data)
    }
   GetAllAppointments(filters?: any): Observable<any> {
  return this.http.get<any>(`${environment.baseUrl}Admin/Appointments`, { params: filters });
}

}
