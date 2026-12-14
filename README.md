# 🏥 Automated Patient Doctor Handling System

A Windows Forms desktop application designed to manage hospital operations efficiently, including patients, doctors, appointments, medical records, payments, and reports.

## 📌 Project Overview

The Automated Patient Doctor Handling System is developed using C# and Windows Forms with SQL Server as its database.

The system provides an easy-to-use interface that helps organize hospital data, manage daily operations, and generate useful reports.

## ✨ Main Features

### 1. Dashboard
- Display total patients.
- Display total doctors.
- Display total appointments.
- Show today's visits.
- Display upcoming appointments.

### 2. Patient Management
- Add new patients.
- View patient information.
- Edit patient details.
- Delete patient records.
- Search for patients.

### 3. Doctor Management
- Add new doctors.
- View doctor information.
- Edit doctor details.
- Delete doctor records.
- Search for doctors.

### 4. Appointment Management
- Create new appointments.
- View appointment details.
- Edit appointments.
- Delete appointments.
- Search and filter appointments.

### 5. Medical Records
- Add medical records.
- Store patient diagnoses.
- Record treatments.
- Link medical records with patients and doctors.

### 6. Payment Management
- Record patient payments.
- Manage payment methods.
- Track payment dates and statuses.
- View payment information.

### 7. Reports
- Generate detailed reports.
- Display appointments per doctor.
- Generate monthly payment summaries.
- Filter reports by date.

## 🛠️ Technologies Used

- C#
- Windows Forms
- .NET 8
- SQL Server
- Entity Framework Core 8
- Visual Studio

## 🗄️ Database Design

The system uses SQL Server with the database name:

`MedicalManagementDB`

The database contains five main tables:

- Patients
- Doctors
- Appointments
- MedicalRecords
- Payments

The tables are connected through foreign key relationships to maintain data consistency.

## 📂 Project Structure

```text
AutomatedPatientDoctorSystem/
│
├── Controls/
│   └── SidebarControl.cs
│
├── Data/
│   └── MedicalDbContext.cs
│
├── Forms/
│   ├── DashboardForm.cs
│   ├── PatientsForm.cs
│   ├── DoctorsForm.cs
│   ├── AppointmentsForm.cs
│   ├── MedicalRecordsForm.cs
│   ├── PaymentsForm.cs
│   └── ReportsForm.cs
│
├── Migrations/
│
├── Models/
│   ├── Patient.cs
│   ├── Doctor.cs
│   ├── Appointment.cs
│   ├── MedicalRecord.cs
│   └── Payment.cs
│
├── Program.cs
└── AutomatedPatientDoctorSystem.sln
```

## 🚀 How to Run the Project

### Requirements

- Visual Studio
- .NET 8 SDK
- SQL Server
- Entity Framework Core

### Installation Steps

1. Clone or download the repository.
2. Open `AutomatedPatientDoctorSystem.sln` in Visual Studio.
3. Make sure SQL Server is running.
4. Check the connection string in `Data/MedicalDbContext.cs`.
5. Open **Tools → NuGet Package Manager → Package Manager Console**.
6. Run the following command:

```powershell
Update-Database
```

7. Build the solution.
8. Run the application.

## 🔒 Data Validation

The application includes input validation to help prevent invalid data entry.

It also handles database errors and displays understandable messages to users.

## 🎯 Project Objectives

- Apply Object-Oriented Programming concepts.
- Design and manage a relational database.
- Implement CRUD operations.
- Build a Windows Forms desktop application.
- Use Entity Framework Core for database operations.
- Generate reports using aggregate queries.
- Improve data validation and error handling.

## 👥 Team Project

Developed as an academic team project to demonstrate practical skills in software development, database management, and desktop application design.

---

**Automated Patient Doctor Handling System**

*Organizing Healthcare Management Through Technology.*
