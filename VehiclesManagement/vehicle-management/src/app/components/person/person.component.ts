import { ChangeDetectorRef, Component, inject, OnInit } from "@angular/core";
import { Person } from "../../models/person/person.model";
import { PersonService } from "../../services/person.service";
import { Router } from "@angular/router";

@Component({
  selector: 'app-person',
  templateUrl: './person.component.html',
})
export class PersonComponent implements OnInit {
  persons: Person[] = [];
  private router = inject(Router);

  constructor(private personService: PersonService, private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    this.personService.getAll().subscribe(persons => {
      this.persons = persons;
      this.cdr.detectChanges();
    });
  }

  goToAddPerson(){
    this.router.navigate(['/person/add']);
  }

  goToUpdatePerson(id: string){
    this.router.navigate(['/person/add', id]);
  }

  deletePerson(id: string){
    this.personService.delete(id).subscribe(() => {
      alert("Person has been deleted!");
      window.location.reload();
    });
  }

  goToVehicle(){
    this.router.navigate(['/vehicle']);
  }
}