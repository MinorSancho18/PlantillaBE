-- Script para crear la tabla Profesor y un ejemplo de seed

CREATE TABLE Profesor (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(200) NOT NULL,
    Correo NVARCHAR(255) NOT NULL UNIQUE,
    Edad INT NOT NULL,
    Salario DECIMAL(18,2) NOT NULL,
    FechaCreacion DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);

-- Ejemplo de inserción
INSERT INTO Profesor (Nombre, Correo, Edad, Salario)
VALUES
('Ana Pérez', 'ana.perez@ejemplo.com', 35, 2500.00),
('Luis Gómez', 'luis.gomez@ejemplo.com', 42, 3200.50);
