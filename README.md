# Sistema de Control de Finanzas Personales

Proyecto programado del curso **Lenguajes Avanzados** — Universidad Católica de Costa Rica (UCAT), sede San Carlos.

- **Estudiante:** Luis Carlos Solís Rodríguez
- **Docente:** Allam Mauricio Fernández Rivera

Aplicación web para registrar cuentas, ingresos, gastos, presupuestos, metas de ahorro y deudas, y ver reportes de las finanzas de cada usuario.

## Tecnologías

| Tecnología | Uso en el proyecto |
|---|---|
| ASP.NET MVC 5 (.NET Framework 4.8) | Estructura Modelo-Vista-Controlador |
| Entity Framework 6 (Database First) | Acceso a la base de datos desde un modelo `.edmx` |
| SQL Server (SSMS) | Base de datos `FinanzasPersonales` |
| LINQ | Filtros, sumas y agrupaciones |
| Ajax (jQuery) | Filtro de transacciones y reportes sin recargar la página |
| WCF | Servicio `ServicioFinanzas` que calcula el saldo total |
| Bootstrap 5 y Chart.js | Diseño y gráficos |

## Seguridad

- La contraseña **nunca** se guarda en texto plano. Se guarda `PasswordHash = Base64(SHA256(contraseña + salt))` y un `PasswordSalt` aleatorio de 16 bytes por usuario (clase `Helpers/Seguridad.cs`).
- Sesión con `Session` (`UsuarioId`, `NombreUsuario`, `Rol`).
- El filtro `[AutorizarRol]` protege cada controlador según el rol.
- Cada consulta filtra por el usuario de la sesión, así nadie ve datos de otra persona.
- Nota: para sistemas reales se recomienda PBKDF2 o Argon2id (OWASP); aquí se usa SHA-256 con salt por el alcance del curso.

## Roles

| Rol | Puede hacer |
|---|---|
| Administrador | Mantenimiento de usuarios y de roles, y asignar el rol a cada usuario |
| Usuario | Todo el módulo de finanzas personales (con sus propios datos) |

## Requerimientos funcionales

| Código | Requerimiento | Controlador |
|---|---|---|
| RF-01 | Mantenimiento de cuentas | `CuentasController` |
| RF-02 | Mantenimiento de categorías | `CategoriasController` |
| RF-03 a RF-05 | Registrar, editar y eliminar ingresos y gastos | `TransaccionesController` |
| RF-06 | Filtro de transacciones (Ajax + LINQ) | `TransaccionesController.Buscar` |
| RF-07, RF-08 | Presupuesto mensual y alerta al excederlo | `PresupuestosController` |
| RF-09, RF-10 | Metas de ahorro y aportes | `MetasController` |
| RF-11, RF-12 | Deudas y pago de deudas | `DeudasController` |
| RF-13 | Reporte de gastos por categoría | `ReportesController.GastosPorCategoria` |
| RF-14 | Reporte de ingresos contra gastos | `ReportesController.IngresosVsGastos` |
| RF-15 | Panel principal con saldo total (WCF) | `HomeController` + `ServicioFinanzas.svc` |

Además: inicio de sesión, menú por rol, mantenimiento de usuarios y de roles (`AccesoController`, `UsuariosController`, `RolesController`).

## Base de datos

Ocho tablas: `Rol`, `Usuario`, `Cuenta`, `Categoria`, `Transaccion`, `Presupuesto`, `MetaAhorro`, `Deuda`. El script `FinanzasPersonales.sql` crea la base, las tablas (con llaves, restricciones `CHECK` y `UNIQUE`) y los datos iniciales.

## Estructura del proyecto

```
Controllers/   Lógica de cada módulo (un controlador por módulo)
Models/        ViewModels con validaciones (DataAnnotations)
Views/         Pantallas Razor (.cshtml), una carpeta por módulo
Helpers/       Seguridad (hash/salt), filtro AutorizarRol, nombres de meses
Scripts/       Chart.js (gráficos)
ModeloFinanzas.edmx   Modelo de Entity Framework
ServicioFinanzas.svc  Servicio WCF (contrato en IServicioFinanzas.cs)
```

## Cómo ejecutarlo

1. Abrir **SQL Server Management Studio** y ejecutar `FinanzasPersonales.sql`.
2. Abrir la solución en **Visual Studio** y revisar en `Web.config` que la cadena de conexión `FinanzasPersonalesEntities` apunte a su servidor (por ejemplo `.\SQLEXPRESS`).
3. Ejecutar con **F5**.
4. Usuarios de prueba: ver el script SQL (un administrador y un usuario).

## Servicio WCF

`ServicioFinanzas` expone un método:

```csharp
decimal ObtenerSaldoTotal(int usuarioId)
```

Calcula: saldos iniciales + ingresos − gastos de todas las cuentas del usuario. El panel principal lo llama con `ChannelFactory` y muestra el resultado.

## Flujo de trabajo en Git

Ramas: `main` (versión estable), `develop` y ramas `feature-*` por módulo. Se hizo commit y push por cada módulo terminado.
