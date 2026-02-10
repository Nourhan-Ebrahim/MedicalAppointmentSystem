import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { IDoctor } from '../../interface/Doctor/idoctor';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment.development';
import { ClientAppointment } from '../../interface/Appointment/client-appointment';

@Injectable({
  providedIn: 'root',
})
export class DoctorService {
  constructor (private http :HttpClient){}
  GetAllDoctors():Observable<IDoctor[]>{
return this.http.get<IDoctor[]>(`${environment.baseUrl}doctors`)
  }
  GetMyAppointments():Observable<ClientAppointment[]>{
return this.http.get<ClientAppointment[]>(`${environment.baseUrl}DoctorAdmin/MyAppointments`)
  }
UpdateStatus(appointmentId: number, status: string): Observable<ClientAppointment> {
  return this.http.put<ClientAppointment>(
    `${environment.baseUrl}DoctorAdmin`,
    null,
    {
      params: {
        appointmentId: appointmentId.toString(),
        status: status
      }
    }
  );
}

}
