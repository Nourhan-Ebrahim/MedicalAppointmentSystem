import { Component, OnInit, signal } from '@angular/core';
import { AdminServices } from '../../../Core/service/Admin/admin-services';
import { DoctorsWithStats } from '../../../Core/interface/Doctor/idoctor';
import { ToastrService } from 'ngx-toastr';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { Chart, registerables } from 'chart.js';

Chart.register(...registerables);





@Component({
  selector: 'app-admin-dashboard-component',
  imports: [ReactiveFormsModule, CommonModule, FormsModule],
  templateUrl: './admin-dashboard-component.html',
  styleUrls: ['./admin-dashboard-component.css'],
})
export class AdminDashboardComponent implements OnInit {
  totalDoctors = signal(0);
  appointmentsToday = signal(0);
  appointmentsChart: any;
  totalPatients=signal(0)
    totalDepartments=signal(0)

  constructor(private _adminServices: AdminServices, private toastr: ToastrService) {}

  ngOnInit(): void {
    this.loadStatsAndDoctors();
    this.initAppointmentsChart();
  }

  loadStatsAndDoctors() {
    this._adminServices.getAllDoctorsWithStats().subscribe({
      next: (res: DoctorsWithStats) => {
        this.totalDoctors.set(res.totalDoctors);
        this.appointmentsToday.set(res.appointmentsToday);
        this.totalPatients.set(res.totalPatients)
        this.totalDepartments.set(res.totalDepartments)
        console.log(res.appointmentsToday);
console.log(res)
    
        if (this.appointmentsChart) {
          this.appointmentsChart.data.datasets[0].data = res.appointmentsToday; 
          this.appointmentsChart.update();
        }
      },
      error: (err) => {
        console.error(err);
        this.toastr.error('Failed to load doctors stats');
      },
    });
  }

  GetAllDepartments() {
    this._adminServices.GetAllDepartments().subscribe({
      next: (res) => {
        console.log('Departments', res);
      },
    });
  }

initAppointmentsChart() {
  const canvas = document.getElementById('appointmentsChart') as HTMLCanvasElement;
  const ctx = canvas.getContext('2d');

  new Chart(ctx!, {
    type: 'line',
    data: {
      labels: ['Sun','Mon','Tue','Wed','Thu','Fri','Sat'],
      datasets: [
        {
          label: 'Appointments',
          data: [5, 8, 6, 10, 4, 7, 3],
          backgroundColor: 'rgba(59,130,246,0.2)',
          borderColor: 'rgba(59,130,246,1)',
          fill: true,
        } as any
      ]
    },
    options: {
      responsive: true,
      plugins: { legend: { display: true, position: 'top' } },
      scales: {} as any
    }
  });
}


}
