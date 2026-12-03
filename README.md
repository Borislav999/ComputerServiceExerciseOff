# Computer Service

Конзолно приложение за сервиз на компютърна техника, разработено с C#, .NET 10 и Entity Framework Core.

## Стартиране

Необходими са .NET 10 SDK и SQL Server. Задайте променливата `TECHSERVICE_CONNECTION_STRING` със собствените си настройки за връзка. Например в macOS терминал:

```bash
export TECHSERVICE_CONNECTION_STRING='Server=localhost,1433;Database=TechServiceDB;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True'
cd ComputerServiceExerciseOff
dotnet ef database update
dotnet run
```

За миграциите е необходим инструментът `dotnet-ef` версия 10. Настройката за доверяване на сертификата в примера е за локален учебен сървър.
