import { ChangeDetectorRef, Component, inject, OnInit } from "@angular/core";
import { VehicleService } from "../../services/vehicle.service";
import { Vehicle } from "../../models/vehicle/vehicle.model";
import { Router } from "@angular/router";
import { FormsModule } from "@angular/forms";

@Component({
  selector: 'app-vehicle',
  templateUrl: './vehicle.component.html',
    imports: [
        FormsModule
    ]
})

export class VehicleComponent implements OnInit {
  vehicles: Vehicle[] | undefined;
  searchText: string = "";
  private router = inject(Router);

  constructor(private vehicleService: VehicleService, private cdr: ChangeDetectorRef) {}

  getAllVehicle(){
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

  searchVehicle(){
    this.vehicleService.search(this.searchText).subscribe(vehicles => {
      this.vehicles = vehicles;
      this.cdr.detectChanges();
    });
  }

  goToPerson(){
    this.router.navigate(['/person']);
  }

  ngOnInit(): void {
    this.getAllVehicle();
  }
}