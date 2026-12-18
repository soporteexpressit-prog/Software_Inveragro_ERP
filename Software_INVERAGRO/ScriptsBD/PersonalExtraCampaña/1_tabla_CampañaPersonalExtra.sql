USE [BDINVERAGRO]
GO
/* ================================================================
   1 DE 5. TABLA CampañaPersonalExtra
   Trabajadores AÑADIDOS a mano al costo de personal, por campaña y etapa.
   El personal fijo del área NO se guarda aquí: entra solo.
   No hace falta indicar si es de planilla o eventual: el cálculo lo detecta.
   Se puede ejecutar más de una vez sin perder datos.
   ================================================================ */
IF OBJECT_ID('dbo.CampañaPersonalExtra', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CampañaPersonalExtra (
        idCampaña     INT         NOT NULL,
        etapa         VARCHAR(20) NOT NULL,
        idPersona     INT         NOT NULL,
        idUsuario     INT         NULL,        -- quién lo añadió
        fechaRegistro DATETIME    NOT NULL
            CONSTRAINT DF_CampañaPersonalExtra_fecha DEFAULT (GETDATE()),
        CONSTRAINT PK_CampañaPersonalExtra PRIMARY KEY (idCampaña, etapa, idPersona),
        CONSTRAINT CK_CampañaPersonalExtra_etapa
            CHECK (etapa IN ('REPRODUCCION', 'MATERNIDAD', 'RECRIA', 'ENGORDE'))
    );
    PRINT 'Tabla CampañaPersonalExtra creada.';
END
ELSE
    PRINT 'La tabla CampañaPersonalExtra ya existía: no se tocó.';
GO
