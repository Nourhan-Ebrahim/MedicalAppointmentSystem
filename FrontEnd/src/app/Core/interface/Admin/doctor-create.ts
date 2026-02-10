export interface DoctorCreate {
  fullName: string;
 imageFile: File; 
  bio: string;
  yearsOfExperience: number;
  status: string;
  price: number;
  location: string;
  departmentId: number; 
}
