# README - PersonasSolution

## 1. Requisitos del entorno

Para ejecutar el proyecto correctamente, se requiere lo siguiente:

* Visual Studio 2022 o superior (con .NET 8 instalado)
* SQL Server (SQL Server Express o superior)
* SQL Server Management Studio (SSMS)
* Node.js (v18 o superior)
* NPM (incluido con Node.js)

---

## 2. Instrucciones para crear la base de datos

1. Abrir SQL Server Management Studio (SSMS).

2. Conectarse a su instancia de SQL Server.

3. Abrir el archivo ubicado en:

   /db/database.sql

4. Ejecutar el script completo.

Nota:
El script crea automáticamente la base de datos PersonasDB, así como las tablas, índices y datos de prueba necesarios.

---

## 3. Configuración de Connection String

1. Abrir la solución en Visual Studio:

   /solución visual studio/PersonasSolution.sln

2. Dentro del proyecto Personas.API, abrir el archivo:

   appsettings.json

3. Modificar la cadena de conexión según su entorno:

   "ConnectionStrings": {
   "DefaultConnection": "Server=TU_SERVIDOR;Database=PersonasDB;Trusted_Connection=True;TrustServerCertificate=True;"
   }

Nota:
Reemplace TU_SERVIDOR por su instancia de SQL Server.

Ejemplos:

* localhost
* localhost\SQLEXPRESS
* NOMBREPC\SQLEXPRESS

---

## 4. Cómo ejecutar el API

1. Abrir la solución en Visual Studio:

   /solución visual studio/PersonasSolution.sln

2. Establecer Personas.API como proyecto de inicio.

3. Ejecutar el proyecto (F5 o botón "Start").

4. El API se abrirá en el navegador con Swagger en una URL similar a:

   http://localhost:5000/swagger

Desde Swagger se pueden probar todos los endpoints disponibles.

---

## 5. Cómo ejecutar el Frontend

1. Abrir una terminal dentro de la carpeta:

   /solución visual studio/frontend/personas-frontend

2. Instalar dependencias:

   npm install

3. Ejecutar el proyecto:

   npm run dev

4. Abrir en el navegador la URL mostrada, normalmente:

   http://localhost:5173/personas

Nota:
El frontend se encuentra dentro de la carpeta "personas-frontend".

---

## 6. Notas adicionales

* El backend está desarrollado con arquitectura en capas:
  API, Business, Repository y Data.
* El frontend está desarrollado en Vue 3 utilizando Vite.
* Es necesario que el API esté ejecutándose para que el frontend funcione correctamente.
