import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { CookieService } from 'ngx-cookie-service';
import {  Observable } from 'rxjs';
import { environment } from '../../../../../environments/environment.development';

import { IRegister } from '../../../interface/auth/iregister';
import { UserResult } from '../../../interface/auth/user-result';

@Injectable({
  providedIn: 'root',
})
export class SignUpServices {
    constructor(private http:HttpClient,private cookieService: CookieService){}

    
    SignUp(data:IRegister):Observable<UserResult>{
      return this.http.post<UserResult>(`${environment.baseUrl}Authentication/register`,data)
    }

}
