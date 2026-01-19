import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { Person } from "../models/person/person.model";
import { AddPerson } from "../models/person/add-person.model";
import { environment } from "../../environment/environment";
import { UpdatePerson } from "../models/person/update-person.model";

@Injectable({ providedIn: 'root' })
export class PersonService{
    private readonly baseUrl = `${environment.apiBaseUrl}/person`;

    constructor(private http: HttpClient) {}

    getAll(): Observable<Person[]> {
        return this.http.get<Person[]>(`${this.baseUrl}/all`);
    }

    getById(id: string): Observable<Person> {
        return this.http.get<Person>(`${this.baseUrl}/${id}`);
    }

    add(request: AddPerson): Observable<Person> {
        return this.http.post<Person>(this.baseUrl, request);
    }

    update(request: UpdatePerson): Observable<Person> {
        return this.http.put<Person>(this.baseUrl, request);
    }

    delete(id: string): Observable<void> {
        return this.http.delete<void>(`${this.baseUrl}/${id}`);
    }
}