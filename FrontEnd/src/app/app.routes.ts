import { Routes } from '@angular/router';
import { Home } from './Features/home/home';
import { Component } from '@angular/core';
import { Doctors } from './Features/doctors/doctors';
import { BookAppointment } from './Shared/Components/book-appointment/book-appointment';
import { MyAppointments } from './Features/my-appointments/my-appointments';
import { Login } from './Features/login/login';
import { register } from 'module';
import { Register } from './Features/register/register';
import { DoctorDasboard } from './Features/doctor-dasboard/doctor-dasboard';
import { AdminDasboard } from './Features/admin-dasboard/admin-dasboard';
import { guardAuthGuard } from './Core/guards/guard-auth-guard';
import { AllDoctors } from './Features/admin-dasboard/all-doctors/all-doctors';
import { AdminDashboardComponent } from './Features/admin-dasboard/admin-dashboard-component/admin-dashboard-component';
import { Departments } from './Features/admin-dasboard/departments/departments';
import { Appoinments } from './Features/admin-dasboard/appoinments/appoinments';

export const routes: Routes = [
    {path:'home',component:Home},
    {path:'doctors',component:Doctors},
    {path:'Appointment',component:BookAppointment,canActivate:[guardAuthGuard]},
    {path:'MyAppointments',component:MyAppointments,canActivate:[guardAuthGuard]},
    {path:'login',component:Login},
    {path:'register',component:Register},
    {path:'doctor-dashboard',component:DoctorDasboard},
 {
  path: 'admin',
  component: AdminDasboard,
  canActivate: [guardAuthGuard],
  children: [
    { path: '', redirectTo: 'dashboard', pathMatch: 'full' }, // default
    { path: 'dashboard', component: AdminDashboardComponent },
    { path: 'doctors', component: AllDoctors },
    {path:'departments',component:Departments},
    {path:'appointments',component:Appoinments}
  ]
}

,
        {path:"",redirectTo:'home',pathMatch:"full"},
];
