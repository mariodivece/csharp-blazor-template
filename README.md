# C# Blazor WebAssembly Landing Page Template

A modern, responsive landing page template built with **Blazor WebAssembly** and **ASP.NET Core Minimal APIs**. Features newsletter subscription and contact form functionality with email notifications.

## 🚀 Features

- **Blazor WebAssembly**: Client-side web application with C#
- **Minimal APIs**: Lightweight ASP.NET Core backend
- **Tailwind CSS**: Modern, utility-first styling
- **SQLite Database**: Lightweight database for development
- **Email Integration**: SMTP email notifications
- **Newsletter Subscription**: Collect and store email subscribers
- **Contact Form**: Handle customer inquiries
- **Responsive Design**: Mobile-first responsive layout
- **Code-Behind Pattern**: Clean separation of markup and logic
- **EditorConfig**: Consistent code formatting across editors

## 📁 Project Structure

```
📦 CsharpBlazorTemplate/
├── 📂 Client/                          # Blazor WebAssembly App
│   ├── 📂 Layout/
│   │   ├── MainLayout.razor            # Main layout component
│   │   └── MainLayout.razor.css        # Layout-specific styles
│   ├── 📂 Pages/
│   │   ├── Home.razor                  # Landing page markup
│   │   ├── Home.razor.cs              # Landing page logic
│   │   ├── Error.razor                 # Error page markup
│   │   └── Error.razor.cs             # Error page logic
│   ├── 📂 wwwroot/
│   │   ├── index.html                  # Main HTML template
│   │   └── app.css                     # Global styles
│   ├── App.razor                       # Router configuration
│   ├── Program.cs                      # Client startup
│   └── _Imports.razor                  # Global using statements
├── 📂 Server/                          # ASP.NET Core API
│   ├── 📂 Api/
│   │   ├── ContactApi.cs              # Contact form endpoints
│   │   └── NewsletterApi.cs           # Newsletter endpoints
│   ├── 📂 Data/
│   │   └── ApplicationDbContext.cs     # Entity Framework context
│   ├── 📂 Models/
│   │   ├── ContactForm.cs             # Contact form entity
│   │   ├── NewsletterSubscription.cs  # Newsletter entity
│   │   └── SmtpSettings.cs            # Email configuration
│   ├── 📂 Services/
│   │   ├── EmailService.cs            # Email service implementation
│   │   └── IEmailService.cs           # Email service interface
│   ├── appsettings.json               # Production configuration
│   ├── appsettings.Development.json   # Development configuration
│   └── Program.cs                     # Server startup
├── 📂 Shared/                          # Shared DTOs
│   ├── ContactFormDto.cs              # Contact form data transfer
│   └── NewsletterSubscriptionDto.cs   # Newsletter data transfer
├── .editorconfig                       # Code formatting rules
├── .gitignore                         # Git ignore patterns
├── CsharpBlazorTemplate.sln           # Solution file
├── LICENSE                            # MIT License
└── README.md                          # This file
```

## 🛠️ Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) or later
- A modern web browser
- (Optional) [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)

## 🚦 Getting Started

### 1. Clone the Repository
```bash
git clone <your-repository-url>
cd csharp-blazor-template
```

### 2. Configure Email Settings
Update the SMTP settings in `Server/appsettings.Development.json`:

```json
{
  "SmtpSettings": {
    "Host": "smtp.gmail.com",
    "Port": 587,
    "EnableSsl": true,
    "Username": "your-email@gmail.com",
    "Password": "your-app-password",
    "FromEmail": "your-email@gmail.com",
    "FromName": "Your Landing Page"
  }
}
```

**For Gmail:**
1. Enable 2-Factor Authentication
2. Generate an [App Password](https://support.google.com/accounts/answer/185833)
3. Use the App Password (not your regular password)

### 3. Build and Run

```bash
# Restore dependencies
dotnet restore

# Build the solution
dotnet build

# Run the application
dotnet run --project Server
```

The application will be available at:
- **HTTPS**: https://localhost:7154
- **HTTP**: http://localhost:5154

## 📧 Email Configuration

The application supports various SMTP providers. Update `appsettings.json` accordingly:

### Gmail
```json
{
  "SmtpSettings": {
    "Host": "smtp.gmail.com",
    "Port": 587,
    "EnableSsl": true
  }
}
```

### Outlook/Hotmail
```json
{
  "SmtpSettings": {
    "Host": "smtp-mail.outlook.com",
    "Port": 587,
    "EnableSsl": true
  }
}
```

### Custom SMTP
```json
{
  "SmtpSettings": {
    "Host": "your-smtp-server.com",
    "Port": 587,
    "EnableSsl": true
  }
}
```

## 🎨 Customization

### Styling
- The project uses **Tailwind CSS** via CDN in `Client/wwwroot/index.html`
- Custom styles are in `Client/wwwroot/app.css`
- Component-specific styles use scoped CSS (`.razor.css` files)

### Colors
Update the color scheme in `Client/wwwroot/app.css`:

```css
:root {
    --color-primary: #3b82f6;      /* Blue */
    --color-secondary: #8b5cf6;    /* Purple */
    /* Add your custom colors */
}
```

### Database
- Development uses SQLite (`app.db`)
- For production, update the connection string in `appsettings.json`
- Supports SQL Server, PostgreSQL, MySQL, and other EF Core providers

## 🔧 Development

### Adding New Pages
1. Create `YourPage.razor` in `Client/Pages/`
2. Create `YourPage.razor.cs` for code-behind logic
3. Add routing with `@page "/your-route"`

### Adding New APIs
1. Create endpoint in `Server/Api/YourApi.cs`
2. Register in `Server/Program.cs`
3. Create corresponding DTOs in `Shared/`

### Database Migrations
```bash
# Add migration
dotnet ef migrations add YourMigrationName --project Server

# Update database
dotnet ef database update --project Server
```

## 📦 Deployment

### Building for Production
```bash
# Build in release mode
dotnet publish -c Release -o ./publish
```

### Deploy to Azure
1. Create an Azure App Service
2. Set environment variables for production
3. Deploy the `publish` folder

### Deploy to IIS
1. Install the [ASP.NET Core Runtime](https://dotnet.microsoft.com/download/dotnet/9.0)
2. Configure IIS for ASP.NET Core
3. Deploy the published files

## 🧪 Testing

```bash
# Run tests (if you add them)
dotnet test

# Run specific test project
dotnet test YourTestProject/
```

## 📄 API Endpoints

### Newsletter API
- `POST /api/newsletter/subscribe` - Subscribe to newsletter

### Contact API
- `POST /api/contact/send` - Send contact form

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- [Blazor](https://blazor.net/) - Microsoft's web framework
- [Tailwind CSS](https://tailwindcss.com/) - Utility-first CSS framework
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/) - Object-relational mapping
- [MailKit](https://github.com/jstedfast/MailKit) - Cross-platform mail client library

## 📞 Support

If you have questions or need help:

1. Check the [Issues](https://github.com/your-repo/issues) page
2. Create a new issue with detailed information
3. Provide code samples and error messages when applicable

---

**Happy coding!** 🎉
