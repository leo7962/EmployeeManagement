# 🏢 Sistema de Gestión de Empleados (SGE)

Una aplicación web completa para la gestión centralizada de información de empleados, desarrollada con **.NET 8** y **Angular 20**.

## 🎯 Descripción del Proyecto

Este proyecto fue desarrollado como prueba técnica para demostrar habilidades en el desarrollo de aplicaciones web full-stack utilizando tecnologías modernas y mejores prácticas.

### 📋 Requisitos Cumplidos

#### Funcionales
- ✅ **CRUD completo** de empleados (Crear, Leer, Actualizar, Eliminar)
- ✅ **Campos del empleado**: ID, Nombre Completo, Fecha de Contratación, Cargo, Salario, Departamento
- ✅ **Búsqueda** por nombre completo o ID
- ✅ **Interfaz web** responsive y user-friendly

#### No Funcionales
- ✅ **Arquitectura Clean Architecture** con separación de responsabilidades
- ✅ **Backend**: .NET 8, C#, Entity Framework Core, SQL Server
- ✅ **Frontend**: Angular 20, TypeScript, Bootstrap
- ✅ **Código modular y extensible**
- ✅ **Pruebas unitarias** implementadas
- ✅ **Logging y monitoring** con Serilog

## 🏗️ Arquitectura y Patrones de Diseño

### Clean Architecture + CQRS
```
EmployeeManagement/
├── 📁 Domain/ # Entidades y reglas de negocio
├── 📁 Application/ # Casos de uso (Commands & Queries)
├── 📁 Infrastructure/ # Implementaciones externas (EF Core)
├── 📁 API/ # Web API (Controllers)
└── 📁 Tests/ # Pruebas unitarias
```

### Patrones Implementados
- **CQRS**: Separación de operaciones de lectura y escritura
- **Repository**: Abstracción del acceso a datos
- **Mediator**: Mediación entre componentes
- **Dependency Injection**: Inversión de dependencias

## 🚀 Guía de Instalación y Ejecución

### Prerrequisitos
- **.NET 8 SDK**
- **Node.js 18+** 
- **Angular CLI 20+**
- **SQL Server** (LocalDB incluido con Visual Studio)
- **Visual Studio 2022** (recomendado) o VS Code

### 📥 1. Clonar y Configurar el Proyecto

```bash
# Clonar el repositorio
git clone <url-del-repositorio>
cd EmployeeManagement
```

### 🖥️ 2. Ejecutar el Backend (.NET API)

**Opción A: Visual Studio 2022**  
1. Abrir `EmployeeManagement.sln` en Visual Studio 2022  
2. Establecer `EmployeeManagement.API` como proyecto de inicio  
3. Presionar **F5** o **Ctrl+F5** para ejecutar  

**Opción B: CLI**
```bash
cd EmployeeManagement.API
dotnet restore
dotnet run
```
El backend estará disponible en: https://localhost:7112  

Verificar Backend:  
✅ Swagger UI: https://localhost:7112/swagger  
✅ Health Check: https://localhost:7112/health  
✅ Métricas: https://localhost:7112/metrics  

### 🌐 3. Ejecutar el Frontend (Angular)
```bash
# En una nueva terminal/tab
cd employee-management-frontend

# Instalar dependencias (solo primera vez)
npm install

# Ejecutar aplicación
ng serve
```
El frontend estará disponible en: http://localhost:4200

### 🗄️ 4. Configuración de Base de Datos

La aplicación usa **Entity Framework Code First** con **SQL Server LocalDB**.  
Las migraciones se aplican automáticamente al iniciar la aplicación.

Comandos útiles de EF Core:
```bash
Add-Migration InitialCreate -Project EmployeeManagement.Infrastructure -StartupProject EmployeeManagement.API
Update-Database -Project EmployeeManagement.Infrastructure -StartupProject EmployeeManagement.API
```

### 🧪 Pruebas Unitarias
```bash
dotnet test
```

**Estructura de Pruebas**
- Unit Tests: Lógica de negocio y handlers  
- Integration Tests: Acceso a datos y API controllers  
- Frameworks: xUnit, Moq, FluentAssertions  

## 📊 Estructura del Frontend
```
employee-management-frontend/
├── 📁 src/app/
│   ├── 📁 components/
│   │   ├── employee-list/      # Lista y búsqueda
│   │   ├── employee-form/      # Crear/editar empleados
│   │   └── employee-details/   # Vista detallada
│   ├── 📁 services/            # EmployeeService
│   └── 📁 models/              # Interfaces TypeScript
```

## 🔧 Configuración y Personalización

### Cadena de Conexión a BD
Modificar en `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=EmployeeManagementDB;Trusted_Connection=true"
  }
}
```

### Configuración de CORS
El backend acepta requests desde:
- http://localhost:4200
- https://localhost:4200

### Logging
- **Consola**: Logs estructurados en desarrollo  
- **Archivo**: Logs diarios en `/logs/`  
- **Seq**: Opcional en http://localhost:5341  

## 🎯 Decisiones Técnicas Implementadas

### Backend (.NET 8)
- Clean Architecture
- CQRS
- EF Core con migraciones automáticas
- MediatR
- AutoMapper
- Serilog
- FluentValidation

### Frontend (Angular 20)
- Standalone Components
- Bootstrap 5
- RxJS
- TypeScript

## 📝 Uso de la Aplicación
Flujo principal:
1. Listar empleados
2. Buscar por nombre o ID
3. Crear, editar o eliminar empleados
4. Ver detalles

Ejemplo de datos:
```json
{
  "fullName": "Juan Pérez García",
  "hireDate": "2024-01-15",
  "position": "Desarrollador Senior",
  "salary": 75000,
  "department": "IT"
}
```

## 🚀 Endpoints de la API
| Método | Endpoint | Descripción |
|--------|-----------|-------------|
| GET | /api/employees | Obtener todos los empleados |
| GET | /api/employees?search=term | Buscar empleados |
| GET | /api/employees/{id} | Obtener empleado por ID |
| POST | /api/employees | Crear nuevo empleado |
| PUT | /api/employees/{id} | Actualizar empleado |
| DELETE | /api/employees/{id} | Eliminar empleado |

## 🔮 Próximas Mejoras Posibles
- Autenticación y autorización (JWT)
- Paginación
- Exportación a Excel/PDF
- Dashboard con métricas
- Dockerización
- CI/CD pipeline
- Cache distribuido
- Background jobs

## 🐛 Solución de Problemas Comunes
**Error de CORS**  
- Verificar que el frontend esté en http://localhost:4200  
- Revisar configuración en `Program.cs`

**Error de Base de Datos**  
- Ejecutar `Update-Database`  
- Verificar instalación de SQL Server LocalDB

**Angular No Inicia**  
- Ejecutar `npm install`  
- Verificar versión de Node.js (>=18)

## 👨‍💻 Desarrollado por
**Leonardo Fabián Hernández Peña**  
Full Stack Developer  
[LinkedIn](https://www.linkedin.com/in/leo7962/) | [GitHub](https://github.com/leo7962)

📅 Fecha de Entrega: Noviembre 2025  
🧠 Tecnologías: .NET 8, Angular 20, SQL Server, Entity Framework Core
