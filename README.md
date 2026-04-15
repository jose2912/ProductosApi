## 👨‍💻 Autor
Desarrollado por **Jose Luis Guzman Arias**  
Evaluación técnica Back End - .NET - 2026

# Product API - Evaluación .NET

## 📌 Descripción
Este proyecto implementa un servicio REST API en **.NET Core** para la gestión de productos.  
Se aplican principios SOLID, Clean Code, y patrones como CQRS, Mediator y Repository.  
Además, se incluye Swagger para documentación y pruebas unitarias siguiendo TDD.

## 🚀 Funcionalidades
- Insertar productos (POST)
- Actualizar productos (PUT)
- Obtener producto por ID (GET)
- Cachear estados de producto por 5 minutos
- Loguear tiempos de respuesta en archivo plano
- Calcular `FinalPrice` usando descuentos de un servicio externo

## 🛠️ Arquitectura
El proyecto está estructurado en N-capas:
- API Layer: Controladores y endpoints.
- Application Layer: CQRS (Commands & Queries), Mediator, validaciones.
- Domain Layer: Entidades y lógica de negocio.
- Infrastructure Layer: Persistencia, repositorios, caché y logging.

## 📦 Requisitos
- .NET 8 SDK
- Visual Studio 2022 o VS Code
- SQL Server LocalDB (o persistencia en memoria)

## ▶️ Pasos para ejecutar
1. Clonar el repositorio:
   ``bash
   git clone https://github.com/tuusuario/product-api.git

2. Restaurar dependencias:
dotnet restore
3. Ejecutar migraciones (si aplica):
dotnet ef database update
4. Levantar el proyecto:
dotnet run
5. Acceder a Swagger:
https://localhost:5001/swagger

Pruebas
Las pruebas unitarias se encuentran en el proyecto ProductApi.Tests.
Ejecutar con:
dotnet test

## Pruebas Unitarias

El proyecto incluye pruebas unitarias en el proyecto **ProductosApi.Tests**, desarrolladas con **xUnit** siguiendo TDD.  
Estas pruebas validan:

- Cálculo correcto de `FinalPrice` aplicando descuentos.
- Traducción de `Status` a `StatusName` ("Active"/"Inactive").

### Ejecución
Para correr las pruebas:
dotnet test

Resultado esperado
Passed! - Failed:0, Passed:3, Skipped:0, Total:3, Duration: 505 ms - ProductosApi.Tests.dll (net9.0)

Esto confirma que las 3 pruebas unitarias fueron descubiertas y ejecutadas correctamente, todas en verde

Notas
Los tiempos de respuesta se registran en logs/requests.log.
El caché de estados expira cada 5 minutos.
El descuento se obtiene de un servicio externo mock (ej. mockapi.io)

Autor
Desarrollado por Jose Luis Guzman Arias  
Evaluación técnica Back End - .NET - 2026

