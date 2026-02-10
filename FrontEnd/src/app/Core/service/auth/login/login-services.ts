import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable } from 'rxjs';
import { UserResult } from '../../../interface/auth/user-result';
import { environment } from '../../../../../environments/environment.development';
import { Ilogin } from '../../../interface/auth/ilogin';
import { CookieService } from 'ngx-cookie-service';
import { jwtDecode, JwtPayload } from "jwt-decode";
import { Router } from '@angular/router';
@Injectable({
  providedIn: 'root',
})
export class LoginServices {
  userData:BehaviorSubject<null|JwtPayload>=new BehaviorSubject<null|JwtPayload>(null)
  constructor(private http:HttpClient,private cookieService: CookieService,private router:Router){
    if(cookieService.get('token')){
      this.decodeUserData()
    }
  }
  login(data:Ilogin):Observable<UserResult>{
  return this.http.post<UserResult>(`${environment.baseUrl}Authentication/login`,data)
  }
  decodeUserData():any{
    const token = this.cookieService.get('token');
  if (!token) return null;

  const decoded = jwtDecode<JwtPayload>(token);
  this.userData.next(decoded);
  return decoded;

  }
getRoleFromToken(): string | null {
  const decoded: any = this.decodeUserData();
  const roleClaim = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role";
  return decoded ? decoded[roleClaim] : null;
}

logout() {
  this.cookieService.delete('token');    
  this.userData.next(null);   
    this.router.navigate(['/login']);
        
}


}
