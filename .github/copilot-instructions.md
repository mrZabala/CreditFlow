# Copilot Instructions

## Project Guidelines
- Para CreditFlow, conservar .NET 10/ASP.NET Core en lugar de migrar a .NET Framework 4.8/Web API 2; corregir la dependencia por capas eliminando DataAccess -> BussinesLogic y usando BussinesLogic -> DataAccess.
- Instalar y configurar Swagger/OpenAPI en CreditFlow respetando la arquitectura por capas y completar la validación del build antes de finalizar.