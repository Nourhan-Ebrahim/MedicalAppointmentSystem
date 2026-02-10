import { Component } from '@angular/core';
import { OnInit } from '@angular/core';
import { initFlowbite } from 'flowbite';
import { RouterLink } from "@angular/router";
import { LoginServices } from '../../../Core/service/auth/login/login-services';
import { AdminServices } from '../../../Core/service/Admin/admin-services';
import { CommonModule } from '@angular/common';
import { UserResult } from '../../../Core/interface/auth/user-result';
@Component({
  selector: 'app-navbar',
  imports: [RouterLink,CommonModule],

templateUrl: './navbar.html',
  styleUrl: './navbar.css',
})
export class Navbar  implements OnInit  {
  isLoggedIn!:boolean
    role: string | null = null;
userName!:string;
constructor(private _AdminService:AdminServices,private _loginServices:LoginServices){}
  ngOnInit(): void {
        const user: UserResult  = this._loginServices.decodeUserData();
    initFlowbite();
    
  this._loginServices.userData.subscribe(decodedToken => {
  if (decodedToken) {
    this.isLoggedIn = true;

    // type assertion
    const token: any = decodedToken;

    const roleClaim = "http://schemas.microsoft.com/ws/2008/06/identity/claims/role";
    const nameClaim = "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name";

    this.role = token[roleClaim] || null;
    this.userName = token[nameClaim] || '';
  } else {
    this.isLoggedIn = false;
    this.role = null;
    this.userName = '';
  }
});

  }
      isSidebarOpen = false;

  toggleSidebar() {
    this.isSidebarOpen = !this.isSidebarOpen;
  }
    updateState() {
    this.role = this._loginServices.getRoleFromToken(); 
  }

  logOut(){
this._loginServices.logout()
    this.updateState();
       this.role = null;

  }

}
