import { Injectable } from "@angular/core";
import { environment } from "../../environment/environment";
import { HttpClient } from "@angular/common/http";
import { VehicleType } from "../models/vehicleType/vehicleType.model";
import { Observable } from "rxjs";

@Injectable({ providedIn: 'root' })
export class VehicleTypeService{
    private readonly baseUrl = `${environment.apiBaseUrl}/vehicle-type`;

    constructor(private http: HttpClient) {}

    getAll(): Observable<VehicleType[]> {
        return this.http.get<VehicleType[]>(`${this.baseUrl}/all`);
    }
}