import { Component, OnInit, signal, WritableSignal } from '@angular/core';
import { AdminServices } from '../../../Core/service/Admin/admin-services';
import { ToastrService } from 'ngx-toastr';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { IDoctor } from '../../../Core/interface/Doctor/idoctor';
import { Idepartment } from '../../../Core/interface/Admin/idepartment';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-all-doctors',
  imports: [ReactiveFormsModule,CommonModule],
  templateUrl: './all-doctors.html',
  styleUrl: './all-doctors.css',
})
export class AllDoctors implements OnInit {
    constructor(
    private _adminServices: AdminServices,
    private toastr: ToastrService,
    private fb: FormBuilder
  ) {}
  dataList: WritableSignal<IDoctor[]> = signal([]);
  departments: Idepartment[] = [];
    showForm: WritableSignal<boolean> = signal(false);
  doctorForm!: FormGroup;
  previewImage: string | null = null;
  sidebarOpen: boolean = false;

toggleSidebar() {
  this.sidebarOpen = !this.sidebarOpen;
}

totalDoctors = 0;
appointmentsToday = 0;
  showEditForm = false;
  selectedDoctorId!: number;
  editDoctorForm!: FormGroup;
  editPreviewImage: string | null = null;
  editImageFile!: File;
   ngOnInit(): void {
    this.initAddForm();
    this.initEditForm();
    this.loadDoctors();
    this.GetAllDepartments();
  }
  Delete(doctorId: number) {
    this._adminServices.DeleteDoctor(doctorId).subscribe({
      next: () => {
        this.toastr.success('Doctor deleted successfully');
        this.loadDoctors();
      },
      error: () => this.toastr.error('Failed to delete doctor'),
    });
  }
   initAddForm() {
    this.doctorForm = this.fb.group({
      fullName: ['', Validators.required],
      bio: ['', Validators.required],
      departmentId: [null, Validators.required],
      location: ['', Validators.required],
      status: ['Available', Validators.required],
      price: [0, [Validators.required, Validators.min(1)]],
      yearsOfExperience: [0, [Validators.required, Validators.min(0)]],
      imageFile: [null, Validators.required],
    });
  }

  initEditForm() {
    this.editDoctorForm = this.fb.group({
      fullName: ['', Validators.required],
      bio: ['', Validators.required],
      departmentId: [null, Validators.required],
      location: ['', Validators.required],
      status: ['', Validators.required],
      price: [0, Validators.required],
      yearsOfExperience: [0, Validators.required],
    });
  }

  toggleForm() {
    this.showForm.update(v => !v);
  }

  closeEditModal() {
    this.showEditForm = false;
    this.editDoctorForm.reset();
    this.editPreviewImage = null;
    this.editImageFile = undefined as any;
  }

loadDoctors() {
  this._adminServices.getAllDoctorsWithStats().subscribe({
    next: (res) => {
      console.log('res',res)
      this.dataList.set(res.doctors)
      this.totalDoctors = res.totalDoctors;
      this.appointmentsToday = res.appointmentsToday;
    },
    error: (err) => {
      console.error('Failed to load doctors', err);
    }
  });
}

  GetAllDepartments() {
    this._adminServices.GetAllDepartments().subscribe({
      next: res => this.departments = res,
      error: err => console.log(err),
    });
  }

  onFileSelected(event: Event) {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files[0]) {
      const file = input.files[0];
      this.previewImage = URL.createObjectURL(file);
      this.doctorForm.patchValue({ imageFile: file });
    }
  }

  AddDoctor() {
    if (this.doctorForm.invalid) {
      this.toastr.warning('Please fill in all required fields');
      return;
    }

    const formData = new FormData();
    const formValue = this.doctorForm.value;

    // Append fields
    formData.append('fullName', formValue.fullName);
    formData.append('bio', formValue.bio);
    formData.append('location', formValue.location);
    formData.append('status', formValue.status);
    formData.append('price', formValue.price.toString());
    formData.append('yearsOfExperience', formValue.yearsOfExperience.toString());
    formData.append('departmentId', formValue.departmentId.toString());

    if (formValue.imageFile) formData.append('imageFile', formValue.imageFile);

    this._adminServices.CreateDoctor(formData).subscribe({
      next: (res) => {
        this.toastr.success('Doctor added successfully');
        this.loadDoctors();
        this.toggleForm();
        this.doctorForm.reset();
        this.previewImage = null;
        console.log("res",res)
      },
      error: () => this.toastr.error('Failed to add doctor'),
    });
  }

  openEditModal(doctor: IDoctor) {
    this.showEditForm = true;
    this.selectedDoctorId = doctor.id;

    this.editDoctorForm.patchValue({
      fullName: doctor.fullName,
      bio: doctor.bio,
      location: doctor.location,
      status: doctor.status,
      price: doctor.price,
      yearsOfExperience: doctor.yearsOfExperience,
      departmentId: this.getDepartmentIdByName(doctor.departmentName),
    });

    this.editPreviewImage = doctor.imageUrl;
  }

  onEditImageSelected(event: Event) {
    const input = event.target as HTMLInputElement;
    if (input.files && input.files[0]) {
      this.editImageFile = input.files[0];
      this.editPreviewImage = URL.createObjectURL(this.editImageFile);
    }
  }

  UpdateDoctor() {
    if (this.editDoctorForm.invalid) {
      this.toastr.warning('Please fill in all required fields');
      return;
    }

    const formData = new FormData();
    const formValue = this.editDoctorForm.value;

    formData.append('Id', this.selectedDoctorId.toString());
    formData.append('fullName', formValue.fullName);
    formData.append('bio', formValue.bio);
    formData.append('location', formValue.location);
    formData.append('status', formValue.status);
    formData.append('price', formValue.price.toString());
    formData.append('yearsOfExperience', formValue.yearsOfExperience.toString());
    formData.append('departmentId', formValue.departmentId.toString());

    if (this.editImageFile) formData.append('imageFile', this.editImageFile);

    this._adminServices.UpdateDoctor(this.selectedDoctorId, formData).subscribe({
      next: () => {
        this.toastr.success('Doctor updated successfully');
        this.loadDoctors();
        this.closeEditModal();
      },
      error: () => this.toastr.error('Failed to update doctor'),
    });
  }



  getDepartmentIdByName(name: string): number | null {
    return this.departments.find(d => d.name === name)?.id ?? null;
  }
}
