# Northwind Integral

Aplicación web CRUD completa construida con **ASP.NET Core MVC**, **Entity Framework Core** y **PostgreSQL**, sobre la base de datos clásica Northwind. Incluye dashboard con conteos en tiempo real, paginación de 5 registros por página, validaciones del lado servidor y cliente, y un diseño responsivo con Bootstrap 5.

Desarrollado como proyecto integrador de la materia de Desarrollo Web — **ESPE Sede Santo Domingo**.

---

## Requisitos

| Herramienta | Versión mínima |
|---|---|
| [.NET SDK](https://dotnet.microsoft.com/download) | 10.0 |
| [PostgreSQL](https://www.postgresql.org/download/) | 13 o superior |
| [pgAdmin](https://www.pgadmin.org/) | 4 (opcional, para restaurar con GUI) |
| [Git](https://git-scm.com/) | cualquier versión reciente |

---

## Restaurar la base de datos

### Opción A — pgAdmin (interfaz gráfica)

1. Abre pgAdmin y conéctate a tu servidor PostgreSQL.
2. Clic derecho en **Databases** → **Create** → **Database…** → nombra la base `northwind` → **Save**.
3. Clic derecho sobre la base `northwind` → **Restore…**
4. En **Format** selecciona **Custom or tar**.
5. En **Filename** navega hasta `database/Northwind_Postgres.backup`.
6. Haz clic en **Restore**.

### Opción B — línea de comandos

```bash
# Crear la base primero
createdb -U TU_USUARIO northwind

# Restaurar el backup
pg_restore -U TU_USUARIO -d northwind database/Northwind_Postgres.backup
```

---

## Configurar la cadena de conexión

### Opción A — `appsettings.Development.json` (local, no subir al repo)

Edita el archivo `appsettings.Development.json` y reemplaza los valores:

```json
{
  "ConnectionStrings": {
    "NorthwindConnection": "Host=localhost;Port=5432;Database=northwind;Username=TU_USUARIO;Password=TU_CLAVE"
  }
}
```

### Opción B — `dotnet user-secrets` (recomendado, nunca entra al repositorio)

```bash
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:NorthwindConnection" \
  "Host=localhost;Port=5432;Database=northwind;Username=TU_USUARIO;Password=TU_CLAVE"
```

> **Nota:** `appsettings.json` contiene un valor de ejemplo. El archivo `.gitignore` excluye `appsettings.Development.json` para que las credenciales reales no se suban al repositorio.

---

## Ejecutar la aplicación

```bash
# Restaurar dependencias NuGet
dotnet restore

# Compilar y ejecutar en modo desarrollo
dotnet run
```

La aplicación queda disponible en `https://localhost:5001` (o el puerto que indique la consola).

---

## Módulos disponibles

| # | Módulo | Ruta |
|---|---|---|
| 1 | Categorías | `/Categories` |
| 2 | Productos | `/Products` |
| 3 | Proveedores | `/Suppliers` |
| 4 | Clientes | `/Customers` |
| 5 | Pedidos | `/Orders` |
| 6 | Detalle de pedidos | `/OrderDetails` |
| 7 | Transportistas | `/Shippers` |
| 8 | Empleados | `/Employees` |
| 9 | Empleado-Territorio | `/EmployeeTerritories` |
| 10 | Territorios | `/Territories` |
| 11 | Regiones | `/Regions` |
| 12 | Estados de EE. UU. | `/UsStates` |

---

## Funcionalidades

### CRUD completo
Cada módulo tiene las cuatro operaciones: **Crear**, **Leer** (listado y detalle), **Editar** y **Eliminar**. Los formularios de eliminación muestran un mensaje de confirmación antes de proceder.

### Validaciones
- **Lado servidor:** `[Required]`, `[StringLength]`, `[Range]` y `[RegularExpression]` definidas en los modelos y en `Metadata/ModelMetadata.cs` (clases parciales separadas para no perderlas al regenerar el scaffold).
- **Lado cliente:** jQuery Validation + Unobtrusive Validation para feedback inmediato sin recarga.
- **Restricciones de FK:** los `DeleteConfirmed` capturan `DbUpdateException` y muestran un mensaje amigable en lugar de una página de error 500.
- **Claves duplicadas:** los `Create` de `OrderDetails` y `EmployeeTerritories` capturan `DbUpdateException` para evitar el error 500 cuando se intenta insertar una clave primaria ya existente.

### Dashboard
La página de inicio consulta `CountAsync()` sobre los 12 `DbSet` y muestra tarjetas con el número de registros de cada tabla, agrupadas por sección (Catálogo, Ventas, Personal y territorios). Cada tarjeta enlaza directamente al listado del módulo.

### Paginación
Todos los listados muestran **5 registros por página** mediante la clase genérica `PaginatedList<T>` (`Helpers/PaginatedList.cs`). El componente `_Pager.cshtml` muestra una ventana deslizante de ±2 páginas alrededor de la actual, con puntos suspensivos cuando hay salto, y los totales de página y registros.

### Diseño
- Navbar responsivo con menú agrupado en tres dropdowns.
- Paleta de color índigo/azul marino, tablas con cabecera de color y hover, botones Bootstrap con iconos Bootstrap Icons.
- Alertas de éxito/error mediante `TempData` renderizadas en el layout compartido.

---

## Notas técnicas

### Entidad `EmployeeTerritory` creada a mano
El scaffold de EF Core detecta la tabla `employee_territories` como una relación **muchos-a-muchos** entre `Employee` y `Territory`, y en lugar de generar un modelo explícito la representa internamente como `Dictionary<string, object>`. Eso impide hacer CRUD sobre ella.

Para resolverlo se creó manualmente `Models/EmployeeTerritory.cs` como clase `partial` con `[PrimaryKey(nameof(EmployeeId), nameof(TerritoryId))]`, se eliminó el bloque `HasMany(...).WithMany(...)` de `OnModelCreating` en `NorthwindContext.cs`, y se reemplazaron las colecciones de navegación `ICollection<Territory>` en `Employee` e `ICollection<Employee>` en `Territory` por `ICollection<EmployeeTerritory>`. De esta manera EF Core trata la tabla intermedia como una entidad de primer nivel con su propio `DbSet<EmployeeTerritory>`.

Como `EmployeeTerritory` no tiene campos editables fuera de sus dos claves primarias, la vista Edit muestra los datos en modo lectura con una nota que indica al usuario que debe eliminar el registro y crear uno nuevo para cambiar la asignación.

### Configuración de cultura `en-US`
El servidor se ejecuta en un sistema Windows configurado en español (Ecuador), donde el separador decimal del sistema operativo es la **coma**. Los formularios HTML envían los valores numéricos con **punto** decimal (`10.50`, `0.15`). Sin ajuste, el model binder de ASP.NET Core usa la cultura del hilo y falla al parsear esos valores.

Para resolverlo se fija `CultureInfo("en-US")` como cultura predeterminada de todos los hilos al inicio de `Program.cs`:

```csharp
var culture = new CultureInfo("en-US");
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;
```

Esto hace que el servidor interprete el punto como separador decimal en todos los formularios, sin afectar los textos de la interfaz.

### `SuppressImplicitRequiredAttributeForNonNullableReferenceTypes`
ASP.NET Core añade implícitamente `[Required]` a toda propiedad de referencia no anulable (`string`, clases de navegación). En los formularios de esta aplicación, propiedades como `OrderDetail.Order` o `Territory.Employee` no se envían desde el formulario, por lo que el model binder las deja `null` y la validación las rechaza incluso cuando el dato es válido en base de datos. Se desactiva ese comportamiento en `Program.cs` con:

```csharp
options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
```

Los `[Required]` declarados explícitamente en los modelos siguen funcionando con normalidad.
