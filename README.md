
# SeLoChaneo - Car Wash Management System

A web application built with **.NET 8 MVC** and **Web API** to manage vehicle washes, customers, employees, and reports.  
The project demonstrates CRUD operations with persistent storage in **SQL Server Express**.

---

## 📌 Features
- **Customers Module** – Add, edit, delete, and list customers.
- **Vehicles Module** – Manage vehicle records.
- **Washes Module** – Track car washes with type, price, and tax calculation.
- **Employees Module** – Manage employee details.
- **Reports** – Basic report generation for operations.

---

## 🛠 Technologies Used
- **Backend API:** ASP.NET Core Web API (.NET 8)
- **Frontend MVC App:** ASP.NET Core MVC (.NET 8)
- **Database:** SQL Server Express
- **Entity Framework Core** for ORM
- **Bootstrap 5** for responsive UI

---

## 📂 Project Structure
```
/SeLoChaneo.sln        # Solution file
/SeLoChaneoAPI         # REST API backend
/SeLoChaneoMVC         # MVC frontend consuming the API
```

---

## ⚙️ How to Run Locally
1. **Clone the repository:**
   ```bash
   git clone https://github.com/AnaRecio/SeLoChaneo.git
   cd SeLoChaneo
   ```

2. **Open the solution in Visual Studio**  
   - Make sure both `SeLoChaneoAPI` and `SeLoChaneoMVC` projects are set up.

3. **Set SQL Server connection string in `appsettings.json`** (API project):
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost\SQLEXPRESS;Database=SeLoChaneoDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
   }
   ```

4. **Apply migrations and create the database**:
   ```bash
   cd SeLoChaneoAPI
   dotnet ef database update
   ```

5. **Run the API** (it should start on `https://localhost:7126` by default):
   ```bash
   dotnet run
   ```

6. **Run the MVC frontend** (it should start on `https://localhost:7180`):
   ```bash
   dotnet run
   ```

---

## 📜 License
This project is for educational purposes and part of a university assignment.
