import { Component, inject } from '@angular/core';
import { SignUpServices } from '../../Core/service/auth/SignUp/sign-up-services';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';

@Component({
  selector: 'app-register',
  imports: [ReactiveFormsModule],

templateUrl: './register.html',
  styleUrl: './register.css',
})
export class Register {
constructor(private _signUP:SignUpServices){}
  private router=inject(Router)
registerForm:FormGroup=new FormGroup({
  fullName:new FormControl(null,[Validators.required]),
      email:new FormControl(null,[Validators.required,Validators.email]),
    password:new FormControl(null,[Validators.required,Validators.pattern(/^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)[A-Za-z\d]{6,}$/)]),
    phoneNumber:new FormControl(null,[Validators.required,Validators.pattern(/^01[0125][0-9]{8}$/)]),
    userType:new FormControl(1)
})
Register(){
  this._signUP.SignUp(this.registerForm.value).subscribe({
    next:(res)=>{
      console.log('res',res)
        this.router.navigate(['/login'])
    },
error:(err)=>{
      console.log(err)
}
  })
}
}
