import { ChangeDetectorRef, Component, inject, Input, OnInit } from "@angular/core";
import { FormsModule } from "@angular/forms";
import { PersonService } from "../../services/person.service";
import { ActivatedRoute, ParamMap, Router } from "@angular/router";

@Component({
  selector: 'app-person-detail',
  templateUrl: './person-detail.component.html',
  imports: [
         FormsModule      
    ]
})

export class PersonDetailComponent implements OnInit{
    id: string | null = "";
    name: string = "";
    private router = inject(Router);
    private route = inject(ActivatedRoute);

    constructor(private personService: PersonService, private cdr: ChangeDetectorRef) {}

    addPerson(){
        if(this.id){
            this.personService.update({personId: this.id, personName: this.name}).subscribe(
                () => {
                    alert("Person updated!");
                    this.backToPerson();
                }, 
                (error) => {
                    alert(error.error);
                });
        }else{
            this.personService.add({personName: this.name}).subscribe(() => {
                this.backToPerson();
            }, 
            (error) => {
                alert(error.error);
            });
        }
    }

    backToPerson(){
        this.router.navigate(['/person']);
    }

    ngOnInit(): void {
        this.route.paramMap.subscribe((params: ParamMap) => {
            this.id = params.get('id');
            if(this.id){
                this.personService.getById(this.id).subscribe(person => {
                    this.name = person.personName;
                    this.cdr.detectChanges();
                });
            }
        });
    }
}