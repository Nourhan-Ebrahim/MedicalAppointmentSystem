import { Component, OnInit, signal, WritableSignal } from '@angular/core';
import { AdminServices } from '../../Core/service/Admin/admin-services';
import { DoctorsWithStats, IDoctor } from '../../Core/interface/Doctor/idoctor';
import { ToastrService } from 'ngx-toastr';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Idepartment } from '../../Core/interface/Admin/idepartment';
import { RouterLink, RouterOutlet } from "@angular/router";

@Component({
  selector: 'app-admin-dasboard',
  standalone: true,
  imports: [ReactiveFormsModule, CommonModule, RouterOutlet,RouterLink],
  templateUrl: './admin-dasboard.html',
  styleUrl: './admin-dasboard.css',
})
export class AdminDasboard implements OnInit {
    isSidebarOpen = false;

  toggleSidebar() {
    this.isSidebarOpen = !this.isSidebarOpen;
  }

totalDoctors = 0;
appointmentsToday = 0;
  showForm: WritableSignal<boolean> = signal(false);
  doctorForm!: FormGroup;
  previewImage: string | null = null;
  sidebarOpen: boolean = false;




  showEditForm = false;
  selectedDoctorId!: number;
  editDoctorForm!: FormGroup;
  editPreviewImage: string | null = null;
  editImageFile!: File;

  constructor(
    private _adminServices: AdminServices,
    private toastr: ToastrService,
    private fb: FormBuilder
  ) {}

  ngOnInit(): void {
   
  }

 

  logOut() {
    this._adminServices.LogOut();
  }
}
