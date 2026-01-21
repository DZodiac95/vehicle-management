import { ChangeDetectorRef, Component, inject, OnInit } from "@angular/core";
import { Person } from "../../models/person/person.model";
import { PersonService } from "../../services/person.service";
import { Router } from "@angular/router";
import { FormsModule } from "@angular/forms";

@Component({
  selector: 'app-person',
  templateUrl: './person.component.html',
  imports: [
        FormsModule
    ]
})
export class PersonComponent implements OnInit {
  persons: Person[] = [];
  searchText: string = "";
  private router = inject(Router);

  constructor(private personService: PersonService, private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    this.getAllPerson();
  }

  getAllPerson(){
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

  searchPerson(){
    this.personService.search(this.searchText).subscribe(persons => {
      this.persons = persons;
      this.cdr.detectChanges();
    });
  }
}