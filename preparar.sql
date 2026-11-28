IF DB_ID('AutenticacionSegura') IS NULL
    CREATE DATABASE AutenticacionSegura;
GO
-- Las tablas de Identity se crean con dotnet ef database update.
