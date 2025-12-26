-- Script para crear la tabla Curso

CREATE TABLE Curso (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(200) NOT NULL,
    FechaInicio DATETIME2 NOT NULL,
    FechaFin DATETIME2 NOT NULL,
    Codigo NVARCHAR(4) NOT NULL UNIQUE,
    Activo BIT NOT NULL DEFAULT 1,
    IdProfesor INT NOT NULL,
    FechaCreacion DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT FK_Curso_Profesor FOREIGN KEY (IdProfesor) REFERENCES Profesor(Id),
    CONSTRAINT CK_Curso_Codigo_Length CHECK (LEN(Codigo) = 4),
    CONSTRAINT CK_Curso_Fechas CHECK (FechaFin >= FechaInicio)
);

-- Índice para búsquedas por profesor
CREATE NONCLUSTERED INDEX IX_Curso_IdProfesor ON Curso(IdProfesor);

-- Índice para búsquedas por código
CREATE NONCLUSTERED INDEX IX_Curso_Codigo ON Curso(Codigo);

-- Ejemplo de inserción
INSERT INTO Curso (Nombre, FechaInicio, FechaFin, Codigo, Activo, IdProfesor)
VALUES
('Matemáticas Avanzadas', '2025-01-15', '2025-06-30', 'MA01', 1, 1),
('Programación en C#', '2025-02-01', '2025-07-15', 'PC01', 1, 2);
