import { Component, Injectable } from '@angular/core';
import { LoginServices } from '../../Core/service/auth/login/login-services';
import { CookieService } from 'ngx-cookie-service';

import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { ToastrService } from 'ngx-toastr';


@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {
  constructor(private _loginServices:LoginServices,private _cookieService: CookieService,
     private router:Router,private toastr:ToastrService ){}
  loginForm:FormGroup=new FormGroup({
    email:new FormControl(null,[Validators.required,Validators.email]),
    password:new FormControl(null,[Validators.required,Validators.pattern(/^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)[A-Za-z\d]{6,}$/
)]),
  })
  submit(){
    this._loginServices.login(this.loginForm.value).subscribe({
      next:(value)=> {
          console.log(value)
          //save token
         this._cookieService.set('token',value.token)
         localStorage.setItem('doctorId',value.id.toString());

        const userData= this._loginServices.decodeUserData()
             console.log('userData in component', userData);
                 this.toastr.success('Login successful');
          const role=this._loginServices.getRoleFromToken()
          console.log('role: ',role)
          if (role=="Admin")
            this.router.navigate(['/admin'])
          if(role=="Doctor")
                this.router.navigate(['/doctor-dashboard'])
              if (role=="Patient")
                this.router.navigate(['Appointment'])
      },
      error:(err)=> { 
          console.log(err)
           this.toastr.error(err.error?.message || 'Login failed. Please check your credentials.');
      },
    })
  }

}
