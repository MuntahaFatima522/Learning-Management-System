# Learning Management System 📚
A Windows desktop application built in C# as a Database Systems
and OOP final project. It centralizes and automates academic operations
for educational institutions — covering student enrollment,
attendance, assignments, exams, fee management, and certificate
generation — across three user roles.

## Overview
The LMS replaces manual spreadsheet-based academic management
with a fully integrated desktop system. Admins manage users and
finances, teachers handle courses and evaluations, and students
track their own progress. All data flows through a normalized
MySQL database backed by stored procedures, views, and triggers
that automate key workflows like payment creation on enrollment
and certificate generation after final exams.

## User Roles & Features

**Admin**
- Add, update, and delete courses and assign them to teachers
- Manage student and teacher records
- Approve student fee payments and pay teacher salaries
- Send notifications to students and teachers
- Generate institutional business reports

**Teacher**
- Manage assignments and exams per course
- Mark and update student attendance
- Grade assignments, quizzes, and exams
- Issue or reject completion certificates
- View student rankings by course and exam type
- View teacher reviews submitted by students

**Student**
- Enroll in courses and view course materials
- Submit, update, and unsubmit assignments
- Attend lectures and view attendance by date or course
- Generate and print fee challans for pending payments
- View exam results and grades
- Participate in course discussion forums
- Review teachers with a star rating and comment
- View and mark notifications as read

## Business Reports
| Report | Description |
|---|---|
| Finances Report | Income from student fees vs. teacher salary expenses with net profit/loss |
| Enrollments Report | All enrolled students per course with contact details |
| Result Report | Exam results grouped by course, type, and student with grades |
| Attendance Report | Student attendance per course and date with present/absent status |
| Payments Report | Fee payment records with status (Paid, Accepted, Pending) |
| Fee Challan | Printable three-copy challan for student fee submission |

## Database Highlights
- **18 tables** covering users, courses, enrollments, exams,
  attendance, results, certificates, payments, and more
- **14 stored procedures** for filtered queries and CRUD operations
- **14 views** for reports including profit/loss, attendance
  summaries, and unapproved reviews
- **11 triggers** automating payments on enrollment, certificate
  generation after final exams, exam result insertion on attendance,
  and user action logging

## How to Run
1. Open the solution in **Visual Studio**
2. Set up a **MySQL** database and run the provided schema scripts
3. Configure the connection string in the project
4. Build and run — the app launches as a Windows desktop window

> Requires Windows, .NET, and a running MySQL instance.

## Tech Stack
![C#](https://img.shields.io/badge/C%23-239120?style=flat&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-512BD4?style=flat&logo=dotnet&logoColor=white)
![MySQL](https://img.shields.io/badge/MySQL-4479A1?style=flat&logo=mysql&logoColor=white)
![Visual Studio](https://img.shields.io/badge/Visual%20Studio-5C2D91?style=flat&logo=visualstudio&logoColor=white)

## About
Built as a final project for Database Systems and Object Oriented Programming.The project was developed to demonstrate
relational database design, normalization, stored procedures,
triggers, views, and full-stack integration with a C# desktop
frontend.
