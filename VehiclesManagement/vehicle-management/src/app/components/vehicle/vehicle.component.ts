import { ChangeDetectorRef, Component, inject, OnInit } from "@angular/core";
import { VehicleService } from "../../services/vehicle.service";
import { Vehicle } from "../../models/vehicle/vehicle.model";
import { Router } from "@angular/router";

@Component({
  selector: 'app-vehicle',
  templateUrl: './vehicle.component.html',
})

export class VehicleComponent implements OnInit {
  vehicles: Vehicle[] | undefined;
  private router = inject(Router);

  constructor(private vehicleService: VehicleService, private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    this.vehicleService.getAll().subscribe(vehicles => {
      this.vehicles = vehicles;
      this.cdr.detectChanges();
    });
  }

  goToAddVehicle(){
    this.router.navigate(['/vehicle/add']);
  }

  goToUpdateVehicle(id: string){
    this.router.navigate(['/vehicle/add', id]);
  }

  deleteVehicle(id: string){
    this.vehicleService.delete(id).subscribe(() => {
      alert("Vehicle has been deleted!");
      window.location.reload();
    });
  }

  goToPerson(){
    this.router.navigate(['/person']);
  }
}