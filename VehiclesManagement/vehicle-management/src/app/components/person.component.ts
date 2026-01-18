import { ChangeDetectorRef, Component, OnInit } from "@angular/core";
import { Person } from "../models/person/person.model";
import { PersonService } from "../services/person.service";

@Component({
  selector: 'app-person',
  templateUrl: './person.component.html',
})
export class PersonComponent implements OnInit {
  person: Person | undefined;

  constructor(private personService: PersonService, private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    this.personService.getById("094D1395-49A1-4B97-BF1E-0E9624E52B65").subscribe(person => {
      this.person = person;
      this.cdr.detectChanges();
    });
  }
}