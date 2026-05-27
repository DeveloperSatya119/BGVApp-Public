# eDrushti IT Services — Background Verification Portal

## 🚀 Quick Setup

### Prerequisites
- .NET 8 SDK
- SQL Server (LocalDB or full instance)
- Visual Studio 2022 / VS Code

### 1. Clone / Extract the project

### 2. Configure Database
Edit `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=BGVAppDb;Trusted_Connection=True"
}
```
For full SQL Server: `"Server=YOUR_SERVER;Database=BGVAppDb;User Id=sa;Password=YOUR_PASS;TrustServerCertificate=True"`

### 3. Run Migrations
```bash
cd BGVApp
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### 4. Run the App
```bash
dotnet run
```
Navigate to `https://localhost:5001`

## 🔑 Default Login
| Role | Email | Password |
|------|-------|----------|
| Admin | admin@edrushti.com | Admin@123 |

Admin creates candidate accounts from the Dashboard.

## 👥 Roles

### Admin
- Dashboard with stats & candidate list
- Add / Edit / Delete candidates
- Toggle Active/Inactive status
- View all submitted documents
- Update BGV verification status
- Download Excel report of all data
- Download individual files

### Candidate
- Fill & save BGV form (5 sections)
- Upload documents per section
- Download BGV templates
- Submit completed form
- Track submission status

## 📋 Form Sections
1. **ID Documents** — PAN, Aadhar, DL (O), Passport (O), Voter ID (O)
2. **Employment History** — Relieving+Joining letters, Payslip, Bank Statement, Form 26A, Form 16, Service Passbook
3. **Personal & Bank Details** — Bank account, IFSC, Branch + Cancelled Cheque
4. **Educational Documents** — 10th, 12th, B.Tech/BS/BE, +3/MCA
5. **BGV Templates** — BGV Form + BGV Consent Form

## 📁 File Storage
Uploads saved to: `wwwroot/uploads/{section}/`
Templates at: `wwwroot/templates/`
Max file size: 10MB | Allowed: PDF, JPG, PNG, DOC, DOCX

## 🛠 Tech Stack
- ASP.NET Core 8 MVC
- Entity Framework Core 8 + SQL Server
- ASP.NET Core Identity (Roles: Admin, Candidate)
- Bootstrap 5.3 + Bootstrap Icons
- ClosedXML (Excel export)
- Custom CSS with CSS Variables
