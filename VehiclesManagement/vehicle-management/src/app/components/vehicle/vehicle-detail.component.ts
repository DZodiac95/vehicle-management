import { ChangeDetectorRef, Component, inject, OnInit } from "@angular/core";
import { FormsModule } from "@angular/forms";
import { ActivatedRoute, ParamMap, Router } from "@angular/router";
import { VehicleService } from "../../services/vehicle.service";
import { VehicleType } from "../../models/vehicleType/vehicleType.model";
import { VehicleTypeService } from "../../services/vehicleType.service";
import { Person } from "../../models/person/person.model";
import { PersonService } from "../../services/person.service";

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
    vehicleTypes: VehicleType[] = [];
    persons: Person[] = [];
    private router = inject(Router);
    private route = inject(ActivatedRoute);

    constructor(private vehicleService: VehicleService, 
        private vehicleTypeService: VehicleTypeService, 
        private personService: PersonService,
        private cdr: ChangeDetectorRef) {}

    getVehicleTypes(){
        this.vehicleTypeService.getAll().subscribe(types => {
            if(types){
                this.vehicleTypes = types;
                this.cdr.detectChanges();
            }
        });
    }

    getPersons(){
        this.personService.getAll().subscribe(persons => {
            if(persons){
                this.persons = persons;
                this.cdr.detectChanges();
            }
        });
    }

    addVehicle(){
        if(this.id){
            this.vehicleService.update({vehicleId: this.id, 
                personId: this.personId, 
                vehicleTypeId: this.vehicleTypeId, 
                vehicleLicensePlate: this.licensePlate}).subscribe(
                    () => {
                    alert("Vehicle updated!");
                    this.backToVehicle();
            }, 
            (error) => {
                alert(error.error);
            });
        }else{
            this.vehicleService.add({personId: this.personId, 
                vehicleTypeId: this.vehicleTypeId, 
                vehicleLicensePlate: this.licensePlate}).subscribe(() => {
                this.backToVehicle();
            }, 
            (error) => {
                alert(error.error);
            });
        }
    }

    backToVehicle(){
        this.router.navigate(['/vehicle']);
    }

    ngOnInit(): void {
        this.getVehicleTypes();
        this.getPersons();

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