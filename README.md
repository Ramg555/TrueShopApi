# TrueShop API 👔

API REST para una **tienda en línea de camisas para hombre**, construida con **.NET 10** y
**Vertical Slice Architecture**. Lista para que conectes tu front-end y empieces a consumirla.

## ✨ Características

- **Vertical Slice Architecture**: cada operación es un archivo autónomo en `Features/`.
- **MySQL** (vía Pomelo EF Core) con flujo de **migraciones**.
- **Datos sembrados** automáticamente: 4 categorías, 8 productos con tallas y colores.
- **Autenticación JWT** con roles `Admin` y `Customer`.
- **Carrito** y **pedidos** (checkout) con control de stock por talla/color.
- **CORS abierto** para desarrollo del front.
- **Swagger UI** para explorar y probar todos los endpoints.

## 🚀 Cómo ejecutar

1. **Configura la conexión** en `src/TrueShop.Api/appsettings.json`
   (`ConnectionStrings:Default`) con los datos de tu servidor MySQL. Si tu versión de MySQL
   no es 8.0.x, ajusta también `MySqlServerVersion` en `Program.cs`.

2. **Crea la migración inicial** (necesitas la herramienta: `dotnet tool install --global dotnet-ef`):
   ```bash
   cd src/TrueShop.Api
   dotnet ef migrations add Inicial
   ```

3. **Ejecuta la API:**
   ```bash
   dotnet run
   ```

Al arrancar aplica las migraciones pendientes (`Database.Migrate()`), siembra los datos de
ejemplo y abre Swagger en: **http://localhost:5150/swagger**

> La base de datos y sus tablas se crean solas al aplicar la migración; solo necesitas que el
> servidor MySQL esté accesible con la cadena de conexión configurada.

## 🔑 Usuarios de prueba

| Rol      | Email                   | Contraseña    |
|----------|-------------------------|---------------|
| Admin    | `admin@trueshop.com`    | `Admin123!`   |
| Cliente  | `cliente@trueshop.com`  | `Cliente123!` |

**Cómo autenticarte:** haz `POST /api/auth/login`, copia el `token`, y en Swagger pulsa
**Authorize** y pégalo (solo el token, sin "Bearer"). Desde tu front, envíalo en el header
`Authorization: Bearer <token>`.

## 📚 Endpoints (base `/api`)

| Método | Ruta                       | Acceso    | Descripción                              |
|--------|----------------------------|-----------|------------------------------------------|
| POST   | `/auth/register`           | Público   | Registrar cliente                        |
| POST   | `/auth/login`              | Público   | Iniciar sesión (devuelve JWT)            |
| GET    | `/categories`              | Público   | Listar categorías                        |
| GET    | `/categories/{id}`         | Público   | Obtener categoría                        |
| POST   | `/categories`              | Admin     | Crear categoría                          |
| PUT    | `/categories/{id}`         | Admin     | Actualizar categoría                     |
| DELETE | `/categories/{id}`         | Admin     | Eliminar categoría                       |
| GET    | `/products`                | Público   | Listar productos (paginado + filtros)    |
| GET    | `/products/{id}`           | Público   | Obtener producto                         |
| POST   | `/products`                | Admin     | Crear producto con variantes             |
| PUT    | `/products/{id}`           | Admin     | Actualizar producto                      |
| DELETE | `/products/{id}`           | Admin     | Eliminar producto                        |
| GET    | `/cart`                    | Cliente   | Ver carrito                              |
| POST   | `/cart/items`              | Cliente   | Agregar variante al carrito              |
| PUT    | `/cart/items/{itemId}`     | Cliente   | Cambiar cantidad                         |
| DELETE | `/cart/items/{itemId}`     | Cliente   | Quitar ítem                              |
| DELETE | `/cart`                    | Cliente   | Vaciar carrito                           |
| POST   | `/orders`                  | Cliente   | Checkout (crea pedido desde el carrito)  |
| GET    | `/orders`                  | Cliente   | Mis pedidos                              |
| GET    | `/orders/{id}`             | Cliente*  | Detalle de pedido (Admin ve cualquiera)  |
| GET    | `/orders/all`              | Admin     | Todos los pedidos (filtro por estado)    |
| PUT    | `/orders/{id}/status`      | Admin     | Cambiar estado del pedido                |

### Filtros de `/products`
`search`, `categoryId`, `size`, `minPrice`, `maxPrice`, `sort`
(`newest` | `price_asc` | `price_desc` | `name`), `page`, `pageSize`.

Ejemplo: `GET /api/products?search=polo&categoryId=3&size=M&sort=price_asc&page=1&pageSize=12`

## 🗂️ Estructura

```
src/TrueShop.Api/
├── Program.cs              # Configuración (DI, JWT, CORS, Swagger, seed)
├── Domain/                 # Entidades y enums
├── Database/               # DbContext + DbSeeder
│   └── Configurations/     # IEntityTypeConfiguration<T> por entidad
├── Common/                 # IEndpoint, helpers, Auth (JWT)
└── Features/               # Slices verticales
    ├── Auth/  Categories/  Products/  Cart/  Orders/
```

Cada slice implementa `IEndpoint` y se **auto-registra por reflexión** (`Common/EndpointExtensions.cs`).
Para agregar una operación nueva: crea una clase que implemente `IEndpoint` dentro de la feature
correspondiente — no hay que tocar `Program.cs`.

## 🧪 Probar rápido

Abre `src/TrueShop.Api/TrueShop.Api.http` en VS Code o Visual Studio (extensión REST Client)
y lanza las peticiones de ejemplo en orden (login → carrito → checkout).

## 🗄️ Base de datos y migraciones

Usa **MySQL** mediante `Pomelo.EntityFrameworkCore.MySql`. El mapeo de cada entidad vive en
clases separadas dentro de `Database/Configurations/` (una por entidad), aplicadas con
`ApplyConfigurationsFromAssembly` en `TrueShopDbContext`.

Comandos útiles de EF Core:
```bash
cd src/TrueShop.Api
dotnet ef migrations add Inicial      # crea la primera migración
dotnet ef database update             # aplica migraciones manualmente (opcional; la app ya lo hace al arrancar)
```

> Para cambiar a SQL Server: instala `Microsoft.EntityFrameworkCore.SqlServer`, cambia
> `UseMySql(...)` por `UseSqlServer(...)` en `Program.cs` y ajusta la cadena de conexión.

> ⚠️ La llave JWT en `appsettings.json` es **solo para desarrollo**. En producción muévela a
> variables de entorno / user-secrets y usa un valor largo y aleatorio.

## 🛠️ Stack

.NET 10 · Minimal APIs · EF Core 9 · MySQL (Pomelo) · JWT Bearer · BCrypt · Swashbuckle (Swagger)
