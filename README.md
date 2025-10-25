MediCare - Online Healthcare Appointment System

An ASP.NET Core MVC web application designed to modernize the appointment booking process for MediCare Pvt Ltd, a private healthcare provider. This system allows patients to easily find doctors and book appointments online, while enabling doctors and administrators to manage schedules, patient records, and clinic operations more efficiently.

Problem Addressed

MediCare Pvt Ltd previously relied on manual phone calls and in-person visits for appointment scheduling, leading to inefficiencies like long waiting times, booking errors, and difficulties in managing patient records. This application aims to solve these issues by providing a centralized, user-friendly online platform.

Features

Role-Based Access Control: Distinct interfaces and functionalities for Patients, Doctors, and Administrators using ASP.NET Core Identity.

User Authentication: Secure user registration and login.

Doctor Directory: Patients can browse and search for doctors by name, specialty, or clinic location.

Online Appointment Booking: Patients can view doctor availability and book appointments online.

Appointment Management: Patients can view their upcoming and past appointments. Doctors can view their schedule and manage appointments (e.g., confirm, reschedule).

Doctor Schedule Management: Doctors can define their weekly availability slots.

Medical Records: Doctors can create and manage consultation notes (diagnosis, prescription) for appointments. Patients can view their own medical records.

Patient Feedback: Patients can leave ratings and comments for completed appointments.

Admin Dashboard: Administrators have an overview of system activity (total patients, doctors, appointments) and can manage clinics, specialties, doctors, and view all patients.

Tech Stack

Framework: ASP.NET Core MVC (.NET 8 or specify your version)

Language: C#

Database: Microsoft SQL Server

ORM: Entity Framework Core (Code-First)

Authentication: ASP.NET Core Identity

Frontend: HTML, CSS, Bootstrap 5, JavaScript (jQuery)

IDE: Visual Studio 2022 (or specify your version)

Database Schema

The application utilizes a relational database structure designed with Entity Framework Core Code-First. Key entities include Patients, Doctors, Appointments, Schedules, Specialties, Clinics, MedicalRecords, Feedback, Payments, and the standard ASP.NET Identity tables.

(Ensure you place your ER Diagram image at docs/images/MediCareERD.png)

Getting Started

Follow these instructions to get a copy of the project up and running on your local machine for development and testing purposes.

Prerequisites

.NET SDK (Version 8 or your project's target version)

Visual Studio 2022 (or compatible IDE/editor)

SQL Server (e.g., SQL Server Express LocalDB included with Visual Studio, or a full instance)

Installation & Setup

Clone the repository:

git clone https://github.com/SimonZarni/MediCare.git
cd your-repo-name


Configure Database Connection:

Open the appsettings.json file.

Modify the DefaultConnection string under ConnectionStrings to point to your local SQL Server instance and database name (e.g., MediCareDB_Dev).

"ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=MediCareDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
}

Apply Migrations:

Open the Package Manager Console (PMC) in Visual Studio (Tools > NuGet Package Manager > Package Manager Console).

Ensure your main web project is selected as the "Default project".

Run the following command to create the database and apply the schema:

Update-Database


(Optional) Seed Initial Data:

If you have a data seeding mechanism (like in Program.cs or a dedicated seeder class), it might run automatically or you might need to trigger it. Alternatively, you can run the INSERT scripts provided in your documentation against the database using SQL Server Management Studio (SSMS).

Run the Application:

Press F5 in Visual Studio or use the command line:

dotnet run


The application should launch in your default web browser.

Screenshots

(Optional but highly recommended: Add some key screenshots here)

Home Page:

Patient - Find Doctor:

Doctor Dashboard:

Admin Dashboard:

(Ensure you place your screenshot images in a docs/images/ folder relative to the README)

Contributing

Pull requests are welcome. For major changes, please open an issue first to discuss what you would like to change.

License

MIT (Choose a license if applicable, otherwise remove this section)
