import { ChangeDetectorRef, Component, inject, OnInit } from "@angular/core";
import { AuthService } from "../services/auth.service";
import { Router } from "@angular/router";
import { FormsModule } from "@angular/forms";

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  imports: [
         FormsModule      
    ]
})
export class LoginComponent implements OnInit{
    username: string = "";
    password: string = "";
    private router = inject(Router);

    constructor(private authService: AuthService, private cdr: ChangeDetectorRef) {}

    login() {
        this.authService.login({username: this.username, password: this.password}).subscribe(response => {
            this.authService.saveToken(response.accessToken);
            this.router.navigate(['/person']);
        });
    }

    ngOnInit(): void {
    
    }
}