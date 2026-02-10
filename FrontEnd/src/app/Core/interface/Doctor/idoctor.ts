export interface IDoctor {
  id:number
      fullName: string
  imageUrl: string
  bio: string
  yearsOfExperience: number
  status: string
  price: number
  location: string
  departmentName: string
    departmentId: number; 
}
export interface DoctorsWithStats{
  totalDoctors: number
  appointmentsToday: number
  totalPatients:number
  totalDepartments:number
  doctors: IDoctor[]
}
export interface  DoctorCreateResultDto{
    id:number
      fullName: string
      email:string
      tempPassword:string
}
