-- =========================================
-- CREAR BASE DE DATOS
-- =========================================
CREATE DATABASE PersonasDB;
GO

USE PersonasDB;
GO

-- =========================================
-- TABLA PERSONAS
-- =========================================
CREATE TABLE Personas (
    persona_id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    identificacion VARCHAR(50) NOT NULL,
    nombre NVARCHAR(100) NOT NULL,
    apellidos NVARCHAR(150) NOT NULL,
    fecha_nacimiento DATE NOT NULL,
    correo NVARCHAR(150) NOT NULL,
    telefono NVARCHAR(50) NOT NULL,
    activo BIT NOT NULL CONSTRAINT DF_Personas_Activo DEFAULT(1),
    eliminado BIT NOT NULL CONSTRAINT DF_Personas_Eliminado DEFAULT(0),
    fecha_registro DATETIME NOT NULL CONSTRAINT DF_Personas_FechaRegistro DEFAULT(GETDATE()),
    fecha_eliminacion DATETIME NULL
);
GO

CREATE UNIQUE INDEX UX_Personas_Identificacion
ON Personas(identificacion);
GO

CREATE INDEX IX_Personas_Nombre
ON Personas(nombre);
GO

CREATE INDEX IX_Personas_Apellidos
ON Personas(apellidos);
GO

CREATE INDEX IX_Personas_Eliminado
ON Personas(eliminado);
GO

-- =========================================
-- TABLA DIRECCIONES
-- =========================================
CREATE TABLE Direcciones (
    direccion_id INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    persona_id INT NOT NULL,
    provincia NVARCHAR(100) NOT NULL,
    canton NVARCHAR(100) NOT NULL,
    distrito NVARCHAR(100) NOT NULL,
    direccion_exacta NVARCHAR(300) NOT NULL,
    es_principal BIT NOT NULL CONSTRAINT DF_Direcciones_EsPrincipal DEFAULT(0),
    CONSTRAINT FK_Direcciones_Personas
        FOREIGN KEY (persona_id) REFERENCES Personas(persona_id)
        ON DELETE NO ACTION
        ON UPDATE NO ACTION
);
GO

CREATE INDEX IX_Direcciones_PersonaId
ON Direcciones(persona_id);
GO

CREATE UNIQUE INDEX UX_Direcciones_Persona_Principal
ON Direcciones(persona_id)
WHERE es_principal = 1;
GO

-- =========================================
-- DATOS DE PRUEBA
-- =========================================
INSERT INTO Personas (
    identificacion,
    nombre,
    apellidos,
    fecha_nacimiento,
    correo,
    telefono,
    activo,
    eliminado,
    fecha_registro,
    fecha_eliminacion
)
VALUES
('101010101', 'Juan', 'Pérez', '1990-01-15', 'juan.perez@test.com', '88881111', 1, 0, GETDATE(), NULL),
('202020202', 'María', 'López', '1995-06-20', 'maria.lopez@test.com', '88882222', 1, 0, GETDATE(), NULL),
('303030303', 'Carlos', 'Ramírez', '1988-09-10', 'carlos.ramirez@test.com', '88883333', 0, 0, GETDATE(), NULL),
('404040404', 'Ana', 'Durán', '1999-12-05', 'ana.duran@test.com', '88884444', 1, 0, GETDATE(), NULL);
GO

INSERT INTO Direcciones (
    persona_id,
    provincia,
    canton,
    distrito,
    direccion_exacta,
    es_principal
)
VALUES
(1, 'San José', 'Central', 'Carmen', '100 metros norte del parque central', 1),
(1, 'San José', 'Goicoechea', 'Guadalupe', 'Residencial Las Flores, casa 12', 0),

(2, 'Alajuela', 'Central', 'Alajuela', 'Urbanización El Bosque, casa 8', 1),

(3, 'Heredia', 'Central', 'Heredia', 'Del supermercado 200 metros este', 1),

(4, 'Guanacaste', 'Liberia', 'Liberia', 'Barrio La Victoria, frente a la escuela', 1),
(4, 'Guanacaste', 'Santa Cruz', 'Santa Cruz', 'Condominio Las Palmas, apartamento 3', 0);
GO

-- =========================================
-- CONSULTAS DE VERIFICACIÓN
-- =========================================
SELECT * FROM Personas;
SELECT * FROM Direcciones;
GO