using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Página inicial simples
app.MapGet("/", () => Results.Content(@"
<!DOCTYPE html>
<html lang='pt'>
<head>
  <meta charset='utf-8' />
  <meta name='viewport' content='width=device-width, initial-scale=1' />
  <title>Minha Web App .NET</title>
  <style>
    body {
      font-family: Arial, sans-serif;
      text-align: center;
      background-color: #f5f6fa;
      padding: 50px;
    }
    h1 {
      color: #0078d7;
    }
    p {
      color: #555;
    }
    footer {
      margin-top: 40px;
      font-size: 0.9em;
      color: #888;
    }
  </style>
</head>
<body>
  <h1>🚀 Olá, mundo!</h1>
  <p>Esta é uma web app simples em .NET 8.</p>
  <footer>Feito com ❤️ em ASP.NET Core Minimal API</footer>
</body>
</html>
", "text/html"));

app.Run();
