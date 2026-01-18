import { CanActivateFn, Routes } from '@angular/router';
import { PersonComponent } from './components/person.component';
import { VehicleComponent } from './components/vehicle.component';
import { LoginComponent } from './components/login.component';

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
        path: 'vehicle',
        component: VehicleComponent,
        title: 'Vehicle',
        canActivate: [authenticated]
    },
];
