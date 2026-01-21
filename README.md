# Introduction 
 This is the demo web application Vehicle Management.

# Development
This project was developed using the following tools/framework:
- Visual studio 2026 Professtional
- SQL Server 2025
- .NET 10
- Angular 21.1.10

# Getting started
1. Clone this project from Github
2. Open the solution using your Visual Studio (VS 2022 or above recommended)
3. In the project VehiclesManagement.API, open file `appsettings.appsettings.Development.json.json`, and modify the following properties:
-  `DefaultConnection`: your SQL Server connection string.
```
"ConnectionStrings": {
    "DefaultConnection": "Server=YourSQLServer;Database=VehicleManagement;Trusted_Connection=True;MultipleActiveResultSets=true;User Id=YourUserId;Password=YourPassword;TrustServerCertificate=True"
  }
```

- `Jwt`: your JWT token, will be generated after logging in to the website, or running the Authentication API.
```
"Jwt": {
  "Key": "d36d7ea30cf0b75a154f3e8fdfd29ff0",
  "Issuer": "VehicleManagement",
  "Audience": "VehicleManagementClient",
  "ExpireMinutes": 60
}
```

- `LoginCredentials`: your username and password to log in to the website.
```
"LoginCredentials": {
  "Username": "admin",
  "Password": "123456"
}
```

4. After changing the above properties, you can now start the app. Press `Ctrl + F5` to run the app without debugger. Visual Studio runs the app and opens your default browser.
5. You can also run the app using debugger. Choose a debug profile that you want `(http/https/IIS Express)` and press `F5`. Visual Studio will also run the app and open your default browser.
6. Navigate to VehiclesManagement project, and vehicle-management. Open command promt and install Angular packages by running the command `npm install`.
7. To run and build the UI, use the command `ng serve`. The URL will be `http://localhost:4200`

# User guideline
- Login to the site using your Credential.

![Login](images/login.png)

- You will be navigated the the Person list. In there, you can `Update` or `Delete` an existing Person.
- Search a person by name using the search box and click `Search` button.
- Reset the result by clicking `Reset search results`.
- Add a new person by clicking `Add new Person`.

![Person](images/persons.png)

- To access Vehicle list, simply click `Go to Vehicle list`. All features will be similar to Person.

![Vehicle](images/vehicles.png)

# Testing API with POSTMAN
To test the API with POSTMAN, first, run the following end point to generate the access token:
```
POST /api/auth/login
{
  "username": "example",
  "password": "example"
}
```

The result would be:
```
"accessToken": "a-very-long-access-token",
"expiresAt": "datetime"
```

Then, in your POSTMAN window, navigate to Authorization tab, choose `Bearer Token` and add the above `accessToken`.
Or, add it in Headers manually
```
Authorization: Bearer <accessToken>
```

# Data
The database will be created automatically once you start the app.