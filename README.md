# AA01 Autenticación Segura
Proyecto independiente .NET 10 MVC. Presentación: Controllers y Views. Negocio: Services. Datos: Data y EF Identity.

## Ejecutar en Windows
1. Abrir AutenticacionSegura.csproj en Visual Studio. Verificar que el servidor SQL de appsettings.json coincide con SSMS (por ejemplo localhost o .\\SQLEXPRESS; en JSON duplicar la barra invertida).
2. Abrir terminal en la carpeta del proyecto. Ejecutar `dotnet restore` y `dotnet build`.
3. Ejecutar `dotnet tool install --global dotnet-ef --version 10.0.0` (si ya existe, verificar versión con `dotnet ef --version`).
4. Ejecutar `dotnet ef migrations add Inicial` y `dotnet ef database update`. La migración se genera localmente porque este paquete no incluye una migración verificada. Conservar la carpeta Migrations para la entrega. Generar script completo con `dotnet ef migrations script -o identidad.sql`.
5. Configurar secretos con `dotnet user-secrets set "Admin:Correo" "admin@example.com"` y `dotnet user-secrets set "Admin:Clave" "TU_CLAVE_DE_PRUEBA"` (mínimo 8 caracteres, mayúscula, minúscula, número y símbolo). Usar datos ficticios, no publicar claves.
6. Para Gmail SMTP, usar una cuenta de prueba con contraseña de aplicación y configurar `dotnet user-secrets set "Smtp:Usuario" "TU_CORREO"` y `dotnet user-secrets set "Smtp:Clave" "TU_CLAVE_DE_APLICACION"`. No compartir secretos. Si el proveedor no admite SMTP con contraseña de aplicación, configurar otro proveedor compatible con puerto 587 y STARTTLS.
7. Ejecutar `dotnet dev-certs https --trust` y `dotnet run --launch-profile https` o iniciar perfil https en Visual Studio. Abrir https://localhost:7240.

## Pruebas pendientes de ejecutar
1. Registro válido y rol Cliente en SQL. 2. Duplicado/clave inválida. 3. Login/logout. 4. Cinco fallos y bloqueo de cinco minutos. 5. Correo real. 6. Token válido. 7. Token inválido, vencido (30 minutos) y reutilizado. 8. Cliente abre /Admin. 9. Admin cambia rol/estado y sesión anterior se invalida. 10. Cliente intenta POST administrativo. 11. Clave actual incorrecta. 12. Actualizar y abrir pestaña. 13. Incógnito. 14. Recordarme (8 horas) y logout. Verificar también protección del último administrador activo.

El enlace localhost solo funciona en el equipo que ejecuta la aplicación. Cookie de sesión sin Recordarme; persistente con Recordarme. La restauración del navegador puede conservar sesiones. Identity realiza hash y tokens. No se han ejecutado las pruebas ni compilación en el entorno de generación. Documentar evidencias propias y uso de IA antes de entregar.

Fuentes para revisar: https://learn.microsoft.com/aspnet/core/security/authentication/identity ; https://learn.microsoft.com/ef/core/managing-schemas/migrations/ ; https://learn.microsoft.com/aspnet/core/security/app-secrets
