import { ChangeDetectorRef, Component, inject, OnInit } from "@angular/core";
import { FormsModule } from "@angular/forms";
import { ActivatedRoute, ParamMap, Router } from "@angular/router";
import { VehicleService } from "../../services/vehicle.service";

@Component({
  selector: 'app-vehicle-detail',
  templateUrl: './vehicle-detail.component.html',
  imports: [
         FormsModule      
    ]
})

export class VehicleDetailComponent implements OnInit{
    id: string | null = "";
    personId: string = "";
    vehicleTypeId: string = "";
    licensePlate: string = "";
    private router = inject(Router);
    private route = inject(ActivatedRoute);

    constructor(private vehicleService: VehicleService, private cdr: ChangeDetectorRef) {}

    addVehicle(){
        if(this.id){
            this.vehicleService.update({vehicleId: this.id, 
                personId: this.personId, 
                vehicleTypeId: this.vehicleTypeId, 
                vehicleLicensePlate: this.licensePlate}).subscribe(vehicle => {
                if(vehicle){
                    alert("Vehicle updated!")
                    this.backToVehicle();
                }
            });
        }else{
            this.vehicleService.add({personId: this.personId, 
                vehicleTypeId: this.vehicleTypeId, 
                vehicleLicensePlate: this.licensePlate}).subscribe(person => {
                if(person){
                    this.backToVehicle();
                }
            });
        }
    }

    backToVehicle(){
        this.router.navigate(['/vehicle']);
    }

    ngOnInit(): void {
        this.route.paramMap.subscribe((params: ParamMap) => {
            this.id = params.get('id');
            if(this.id){
                this.vehicleService.getById(this.id).subscribe(v => {
                    this.personId = v.personId;
                    this.vehicleTypeId = v.vehicleTypeId;
                    this.licensePlate = v.vehicleLicensePlate;
                    this.cdr.detectChanges();
                });
            }
        });
    }
}