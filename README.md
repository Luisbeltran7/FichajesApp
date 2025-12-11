# FichajesApp

Aplicación ASP.NET Core para el control y gestión de fichajes de empleados.

## Descripción

FichajesApp es una solución web desarrollada con ASP.NET Core que permite gestionar los fichajes (entrada y salida) de empleados. La aplicación registra automáticamente la fecha y hora de cada fichaje y permite visualizar el historial completo.

## Requisitos

- .NET 9.0 o superior
- SQL Server
- Visual Studio o Visual Studio Code

## Instalación

1. **Clonar el repositorio**
   ```bash
   git clone <url-del-repositorio>
   cd FichajesApp
   ```

2. **Restaurar dependencias**
   ```bash
   dotnet restore
   ```

3. **Configurar la conexión a la base de datos**
   
   Editar `appsettings.json` con tu cadena de conexión a SQL Server:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=tu-servidor;Database=FichajesDB;User Id=usuario;Password=contraseña;"
     }
   }
   ```

4. **Crear la base de datos**
   ```bash
   dotnet ef database update
   ```

5. **Ejecutar la aplicación**
   ```bash
   dotnet run
   ```

La aplicación estará disponible en `http://localhost:5000`

## Estructura del Proyecto

```
FichajesApp/
├── Controllers/          # Controladores MVC
│   ├── FichajesController.cs
│   └── HomeController.cs
├── Models/              # Modelos de datos
│   ├── Empleado.cs
│   ├── Fichaje.cs
│   └── TipoEventoJornada.cs
├── Data/                # Contexto de base de datos
│   └── FichajesDBContext.cs
├── Views/               # Vistas Razor
│   ├── Fichajes/
│   ├── Home/
│   └── Shared/
├── wwwroot/             # Archivos estáticos
│   ├── css/
│   └── js/
└── appsettings.json     # Configuración
```

## Características

- ✅ Gestión de empleados
- ✅ Registro de fichajes con timestamp automático
- ✅ Tipos de eventos (entrada, salida, etc.)
- ✅ Historial de fichajes ordenado por fecha
- ✅ Interfaz web con Bootstrap

## Modelos principales

### Empleado
- ID, Nombre, Apellidos
- NIF, Código de empleado
- Estado (Activo/Inactivo)
- Fechas de alta y baja

### Fichaje
- ID, Fecha y hora
- Referencia a Empleado
- Tipo de evento (entrada/salida)

### TipoEventoJornada
- ID, Código, Descripción
- Tipos de eventos permitidos

## Desarrollo

Para desarrollo local, puedes usar:

```bash
# Compilar
dotnet build

# Ejecutar en modo desarrollo
dotnet run

# Ver logs
dotnet run --verbosity debug
```

## Autor

Felipe - Universidad

## Licencia

Proyecto educativo
