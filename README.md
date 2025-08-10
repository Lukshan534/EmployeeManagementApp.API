# ASP.NET Core JWT Authentication API

A secure REST API built with **ASP.NET Core** using **JWT Authentication** and **Entity Framework Core** (Code-First Approach) with support for **Refresh Tokens**.

---

## 🚀 Features
- **User Registration** (with password hashing)
- **Login & JWT Token Generation**
- **Refresh Token Support**
- **Role-Based Authorization**
- **Entity Framework Core** (Code-First)
- **SQL Server Database**
- **Swagger UI** for API documentation

---

## 📦 Technologies Used
- **.NET 8 **
- **ASP.NET Core Web API**
- **Entity Framework Core**
- **JWT Authentication**
- **SQL Server**
- **Swagger (Swashbuckle)**

---


## ⚙️ Setup Instructions

1️⃣ Clone the repository

git clone https://github.com/Lukshan534/EmployeeManagementApp.API.git
cd your-repo-name

2️⃣ Configure Database
Update your appsettings.json:

"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=JwtAuthDB;Trusted_Connection=True;MultipleActiveResultSets=true"
},
"Jwt": {
  "Key": "Your_Secret_Key_Here",
  "Issuer": "YourIssuer",
  "Audience": "YourAudience",
  "DurationInMinutes": 60
}

3️⃣ Run Migrations
Add-Migration InitialCreate
update-database

4️⃣ Run the API
dotnet run

🛡 JWT Authentication Flow
User registers or logs in.
API returns JWT Access Token and Refresh Token.
Access Token expires in a short time (e.g., 15 minutes).
Refresh Token can be used to get a new Access Token without logging in again.

🤝 Contributing
Pull requests are welcome! For major changes, please open an issue first to discuss what you would like to change.


👤 Author
Lukshan Nawodya
📧 lukshannawodya@gmail.com
