# 🍔 Fast Food Kiosk Management System (.NET WinForms)

> A Windows Forms–based kiosk management system for fast food stores, supporting self-ordering, staff operations, and administrative management.

---

## 📌 Overview

The **Fast Food Kiosk Management System** is a comprehensive desktop application developed using **C# WinForms** and **SQL Server**, designed to support digital transformation in the fast food industry.

The system allows **customers** to place orders directly on a kiosk, **staff** to confirm orders and manage working shifts, and **administrators** to manage products, employees, and sales reports efficiently.

This project was developed as part of the **.NET Programming course** at **Electric Power University (EPU)**.

---

## 🎯 Objectives

- Automate the food ordering and payment process via kiosk
- Reduce workload and errors for staff during peak hours
- Centralize data management for orders, employees, and revenue
- Improve customer experience through a modern, intuitive interface

---

## 🚀 Main Features

### 1. Customer (Kiosk Interface)
- Browse menu by food categories
- Add / remove items from cart
- View order summary and total cost
- Support payment via:
  - QR Code
  - Cash at counter
- Print receipt after order confirmation

---

### 2. Staff Functions
- Login and attendance check-in/out
- Receive and confirm customer orders
- Track working sessions
- View assigned orders in real time

---

### 3. Admin / Manager Functions
- Manage food categories and menu items
- Update prices and inventory
- Manage staff accounts and roles
- Monitor sales revenue by:
  - Day / Month / Year
- View system activity and performance
- Backup database

---

## 🧩 System Actors

| Actor        | Responsibilities |
|-------------|------------------|
| Customer    | Order food, make payment |
| Staff       | Confirm orders, check attendance |
| Admin       | Manage system, staff, products, reports |

---

## 🏗️ System Architecture

- **Frontend & Business Logic**:  
  - Windows Forms (WinForms)
  - C# (.NET Framework / .NET 6+)

- **Database**:  
  - Microsoft SQL Server  
  - Relational model with PK–FK constraints

- **Data Access**:  
  - ADO.NET / Entity Framework (configurable)

---

## 🗄️ Database Design

Main tables include:
- `MON_AN` – Food items
- `LOAI_MON` – Food categories
- `HOA_DON` – Orders
- `CHI_TIET_HOA_DON` – Order details
- `NHAN_VIEN` – Employees
- `TAI_KHOAN` – User accounts
- `VAI_TRO` – Roles (Admin / Staff)
- `PHIEN_LAM` – Working sessions
- `PHIEN_ORDER` – Ordering sessions
- `MAY_ORDER` – Kiosk machines

The database follows a **1–N relational model**, ensuring data integrity and scalability.

---

## 🛠️ Technologies Used

| Category | Technology |
|--------|-----------|
| Programming Language | C# |
| UI Framework | Windows Forms |
| Database | Microsoft SQL Server |
| Data Access | ADO.NET / Entity Framework |
| IDE | Visual Studio 2022 |
| Version Control | Git, GitHub |
| OS | Windows |

---

## ⚙️ Installation & Setup

### Prerequisites
- Visual Studio 2022
- .NET Framework / .NET 6+
- Microsoft SQL Server + SSMS

### Steps
1. Clone the repository:
   ```bash
   git clone https://github.com/your-username/fast-food-kiosk-management.git
