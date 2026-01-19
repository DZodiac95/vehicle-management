import { CanActivateFn, Routes } from '@angular/router';
import { PersonComponent } from './components/person/person.component';
import { VehicleComponent } from './components/vehicle/vehicle.component';
import { LoginComponent } from './components/login.component';
import { PersonDetailComponent } from './components/person/person-detail.component';
import { VehicleDetailComponent } from './components/vehicle/vehicle-detail.component';

export const authenticated: CanActivateFn = () => {
  return !! localStorage.getItem('access_token');
};

export const routes: Routes = [
    {
        path: '',
        component: LoginComponent,
        title: "Login"
    },
    {
        path: 'person',
        component: PersonComponent,
        title: 'Person',
        canActivate: [authenticated]
    },
    {
        path: 'person/add/:id',
        component: PersonDetailComponent,
        title: 'Update Person',
        canActivate: [authenticated]
    },
    {
        path: 'person/add',
        component: PersonDetailComponent,
        title: 'Add new Person',
        canActivate: [authenticated]
    },
    {
        path: 'vehicle',
        component: VehicleComponent,
        title: 'Vehicle',
        canActivate: [authenticated]
    },
    {
        path: 'vehicle/add/:id',
        component: VehicleDetailComponent,
        title: 'Vehicle',
        canActivate: [authenticated]
    },
    {
        path: 'vehicle/add',
        component: VehicleDetailComponent,
        title: 'Vehicle',
        canActivate: [authenticated]
    },
];
