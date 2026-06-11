# MiniProject_APPDB - Library Borrowing System

MiniProject_APPDB is a desktop-based library borrowing application developed using C# Windows Forms. This application is designed to help manage book data, member data, borrowing transactions, book returns, and top-up balance features in a simple library system.

## Features

- User registration and login
- Book data management
- Book category management
- Author data management
- Member data management
- Book borrowing transaction
- Book return transaction
- Booking form
- Balance top-up feature
- Transaction report
- Database connection using C#

## Technologies Used

- C#
- Windows Forms
- .NET Framework
- SQL Server / Local Database
- Visual Studio

## Project Structure

```bash
MiniProject_APPDB/
├── Entity/
│   ├── Booking.cs
│   ├── Buku.cs
│   ├── Kategori.cs
│   ├── Koneksi.cs
│   ├── Member.cs
│   ├── Penulis.cs
│   ├── Pinjam.cs
│   └── Topup.cs
│
├── FormLogin.cs
├── FormRegister.cs
├── FormMenu.cs
├── FormBuku.cs
├── FormPinjam.cs
├── FormPengembalian.cs
├── FormBooking.cs
├── FormLaporan.cs
└── App.config
