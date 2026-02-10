import { Component, OnInit, signal, WritableSignal } from '@angular/core';
import { AdminServices } from '../../../Core/service/Admin/admin-services';
import { ToastrService } from 'ngx-toastr';
import { Idepartment } from '../../../Core/interface/Admin/idepartment';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-departments',
  imports: [ReactiveFormsModule,CommonModule,RouterLink],
  templateUrl: './departments.html',
  styleUrl: './departments.css',
})
export class Departments implements OnInit {
dataList:WritableSignal<Idepartment[]>=signal([])
    constructor(private _adminServices: AdminServices, 
        private toastr: ToastrService,
        private fb: FormBuilder) {
            this.departmentForm = this.fb.group({
      name: ['', Validators.required]
    });
        }
      showForm: WritableSignal<boolean> = signal(false);
  departmentForm!: FormGroup;
  editDepartmentForm!: FormGroup;
showEditForm = false;
selectedDepartmentId!: number;
openEditModal(department: Idepartment) {
  this.selectedDepartmentId = department.id;
  this.editDepartmentForm = this.fb.group({
    name: [department.name, Validators.required]
  });
  this.showEditForm = true;
}
closeEditModal() {
  this.showEditForm = false;
}
    toggleForm() {
    this.showForm.set(!this.showForm());
  }
    ngOnInit(): void {
        this.GetAllDepartments()
    }
    GetAllDepartments(){
      this._adminServices.GetAllDepartments().subscribe({
        next:(res)=> {
            console.log('departments',res)
            this.dataList.set(res)
               this.toastr.success('Departments loaded successfully');
        },
        error:(err)=>{
          console.log(err)
        }
      })
    }
    addDepartment(){
this._adminServices.AddDepartment(this.departmentForm.value).subscribe({
      next: (res) => {
      this.toastr.success('Department added successfully');
      this.toggleForm();
    this.GetAllDepartments()
    },
    error: () => {
      this.toastr.error('Failed to add department');
    }
  });

    }
    DeleteDepartment(id:number){
this._adminServices.DeleteDepartment(id).subscribe({
   next: (res) => {
        this.toastr.success('Department deleted successfully');
        this.GetAllDepartments();
        console.log('clicked')

      },
      error: () => this.toastr.error('Failed to delete Department'),
    });

    }
UpdateDepartment() {
  if (!this.editDepartmentForm.valid) {
    this.toastr.error('Please fill in the department name');
    return;
  }

  const formData = new FormData();
  formData.append('Id', this.selectedDepartmentId.toString()); // مهم
  formData.append('Name', this.editDepartmentForm.value.name);

  this._adminServices.UpdateDepartment(this.selectedDepartmentId, formData).subscribe({
    next: () => {
      this.toastr.success('Department updated successfully');
      this.GetAllDepartments();       
      this.closeEditModal();           
    },
    error: (err) => {
      console.log(err);
      this.toastr.error('Failed to update department');
    }
  });
}


  
}
