# Properties Management System

Sistema de gestión de propiedades desarrollado con .NET 8, React + TypeScript, y MongoDB, siguiendo arquitectura Clean Architecture y principios SOLID.

## 📁 Estructura del Proyecto

```
Properties/
├── Properties.API/              # API Web (Presentation Layer)
│   ├── Controllers/            # Controladores API REST
│   ├── Program.cs             # Configuración de la aplicación
│   ├── Dockerfile             # Contenedor para la API
│   └── appsettings.json       # Configuración de la aplicación
├── Properties.Application/      # Capa de Aplicación (Use Cases)
│   ├── Services/              # Servicios de aplicación
│   ├── DTOs/                  # Objetos de transferencia de datos
│   └── Interfaces/            # Contratos de servicios
├── Properties.Domain/           # Capa de Dominio (Entities & Business Rules)
│   ├── Entities/              # Entidades del dominio
│   ├── ValueObjects/          # Objetos de valor
│   └── Interfaces/            # Contratos del dominio
├── Properties.Infrastructure/   # Capa de Infraestructura (Data Access)
│   ├── Data/                  # Configuración de base de datos
│   ├── Repositories/          # Implementación de repositorios
│   └── Configurations/        # Configuración MongoDB
├── properties.client/           # Frontend React + TypeScript
│   ├── src/
│   │   ├── components/        # Componentes React
│   │   ├── pages/            # Páginas de la aplicación
│   │   ├── services/         # Servicios para consumir API
│   │   ├── hooks/            # Custom hooks
│   │   └── types/            # Definiciones TypeScript
│   ├── vite.config.ts        # Configuración Vite
│   └── package.json          # Dependencias del frontend
├── Properties.*.Tests/          # Proyectos de pruebas unitarias
├── mongo-seed/                 # Datos de semilla para MongoDB
├── docker-compose.yml          # Orquestación de contenedores
└── Properties.sln             # Solución de Visual Studio
```

## 🏗️ Arquitectura y Prácticas

### Arquitectura Clean Architecture
- **Capa de Dominio**: Entidades y reglas de negocio puras
- **Capa de Aplicación**: Casos de uso y servicios de aplicación
- **Capa de Infraestructura**: Acceso a datos y servicios externos
- **Capa de Presentación**: API REST y interfaz de usuario

### Tecnologías Utilizadas

**Backend (.NET 8)**
- ASP.NET Core Web API
- MongoDB Driver
- Entity Framework Core (si aplica)
- Swagger/OpenAPI

**Frontend (React + TypeScript)**
- React 18 con TypeScript
- Material-UI (MUI)
- Vite como bundler
- Vitest para testing

**Base de Datos**
- MongoDB 8.0.13
- Configuración con [`MongoDbConfiguration`](Properties.Infrastructure/Data/Configurations/MongoDbConfiguration.cs)

### Principios Aplicados
- **SOLID**: Principios de diseño orientado a objetos
- **DRY**: Don't Repeat Yourself
- **Separation of Concerns**: Separación clara de responsabilidades
- **Dependency Injection**: Inversión de control

## 🚀 Cómo Ejecutar el Proyecto

### Opción 1: Con Docker Compose (Recomendado)

```bash
# Clonar el repositorio
git clone <repository-url>
cd Properties

# Ejecutar con Docker Compose
docker-compose up --build

# La aplicación estará disponible en:
# - API: http://localhost:5000
# - MongoDB: localhost:27017
```

### Opción 2: Ejecución Manual

#### Prerrequisitos
- .NET 8 SDK
- Node.js 20+
- MongoDB 8.0+

#### Backend (.NET API)

```bash
# Restaurar dependencias
dotnet restore

# Ejecutar la API
cd Properties.API
dotnet run

# La API estará disponible en: http://localhost:5026
```

#### Frontend (React)

```bash
# Ir al directorio del cliente
cd properties.client

# Instalar dependencias
npm install

# Ejecutar en modo desarrollo
npm run dev

# La aplicación estará disponible en: https://localhost:61006
```

#### MongoDB

```bash
# Iniciar MongoDB (si no usas Docker)
mongod --dbpath /path/to/data

# Importar datos de semilla (opcional)
mongorestore --db PropertiesDB ./mongo-seed/PropertiesDB
```

### Variables de Entorno

Crear un archivo `appsettings.Development.json` en [`Properties.API/`](Properties.API/):

```json
{
  "MongoDb": {
    "ConnectionString": "mongodb://admin:Properties2025@localhost:27017",
    "DatabaseName": "PropertiesDB"
  },
  "Cors": {
    "AllowedOrigins": ["https://localhost:61006"]
  }
}
```

## 🧪 Ejecutar Pruebas

### Pruebas Backend (.NET)

```bash
# Ejecutar todas las pruebas
dotnet test

# Ejecutar pruebas con cobertura
dotnet test --collect:"XPlat Code Coverage"

# Ejecutar pruebas específicas por proyecto
dotnet test Properties.Domain.Tests/
dotnet test Properties.Application.Tests/
dotnet test Properties.Infrastructure.Tests/ # Importante tener corriendo MONGODB "mongodb://admin:Properties2025@localhost:27017"
```

### Pruebas Frontend (React)

```bash
# Ir al directorio del cliente
cd properties.client

# Ejecutar pruebas unitarias
npm test

# Ejecutar pruebas con cobertura
npm run test:coverage

# Ejecutar pruebas en modo watch
npm run test:watch
```

## 📊 Scripts Disponibles

### Backend
```bash
dotnet build                    # Compilar la solución
dotnet run --project Properties.API  # Ejecutar la API
dotnet test                     # Ejecutar pruebas
```

### Frontend
```bash
npm run dev                     # Servidor de desarrollo
npm run build                   # Compilar para producción
npm run preview                 # Vista previa de producción
npm run test                    # Ejecutar pruebas
```

## 🔧 Configuración de Desarrollo

### Base de Datos con Datos de Semilla

El proyecto incluye datos de semilla en [`mongo-seed/`](mongo-seed/) que se cargan automáticamente con Docker Compose. Para cargar manualmente:

```bash
mongorestore --username admin --password Properties2025 --authenticationDatabase admin --db PropertiesDB ./mongo-seed/PropertiesDB
```

### Puertos por Defecto
- **API**: 5000 (Docker) / 5026 (local)
- **Frontend**: 61006
- **MongoDB**: 27017

## 📝 Documentación API

Una vez ejecutada la API, la documentación Swagger estará disponible en:
- http://localhost:5026/swagger (local)
- http://localhost:5000/swagger (Docker)

## 👨‍💻 Autor

**Daniel Umbarila**
- GitHub: [@DUmOr22](https://github.com/DUmOr22)

## 📄 Licencia

Disponible en 'LICENSE'.