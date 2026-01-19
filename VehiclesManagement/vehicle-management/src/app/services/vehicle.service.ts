import { Injectable } from "@angular/core";
import { environment } from "../../environment/environment";
import { Vehicle } from "../models/vehicle/vehicle.model";
import { Observable } from "rxjs";
import { HttpClient } from "@angular/common/http";
import { AddVehicle } from "../models/vehicle/add-vehicle.model";
import { UpdateVehicle } from "../models/vehicle/update-vehicle.model";

@Injectable({ providedIn: 'root' })
export class VehicleService{
    private readonly baseUrl = `${environment.apiBaseUrl}/vehicle`;

    constructor(private http: HttpClient) {}

    getAll(): Observable<Vehicle[]> {
        return this.http.get<Vehicle[]>(`${this.baseUrl}/all`);
    }

    getById(id: string): Observable<Vehicle> {
        return this.http.get<Vehicle>(`${this.baseUrl}/${id}`);
    }

    search(input: string): Observable<Vehicle[]> {
        return this.http.get<Vehicle[]>(`${this.baseUrl}/search/${input}`);
    }

    add(request: AddVehicle): Observable<Vehicle> {
        return this.http.post<Vehicle>(this.baseUrl, request);
    }

    update(request: UpdateVehicle): Observable<Vehicle> {
        return this.http.put<Vehicle>(this.baseUrl, request);
    }

    delete(id: string): Observable<void> {
        return this.http.delete<void>(`${this.baseUrl}/${id}`);
    }
}