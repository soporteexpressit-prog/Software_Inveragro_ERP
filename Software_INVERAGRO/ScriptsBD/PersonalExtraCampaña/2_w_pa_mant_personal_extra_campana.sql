USE [BDINVERAGRO]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
/* ================================================================
   2 DE 5. AGREGAR O QUITAR TRABAJADORES AÑADIDOS
   @accion    : 'AGREGAR' o 'QUITAR'
   @idsPersona: uno o varios IDs separados por coma ('150' o '150,200')
   @coderror  : 0 = correcto, 1 = no se hizo (el motivo va en @msj)
   ================================================================ */
CREATE OR ALTER PROCEDURE [dbo].[w_pa_mant_personal_extra_campana]
    @idCampaña  INT,
    @etapa      VARCHAR(20),
    @idsPersona VARCHAR(MAX),
    @accion     VARCHAR(10),
    @idUsuario  INT,
    @msj        VARCHAR(200) OUTPUT,
    @coderror   INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @filas INT, @pedidos INT;
    DECLARE @ids TABLE (idPersona INT PRIMARY KEY);

    SET @coderror = 1;
    SET @msj      = '';

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM campañas WHERE idCampaña = @idCampaña)
        BEGIN
            SET @msj = 'La campaña no existe.';
            RETURN;
        END;

        IF ISNULL(@etapa, '') NOT IN ('REPRODUCCION', 'MATERNIDAD', 'RECRIA', 'ENGORDE')
        BEGIN
            SET @msj = 'La etapa no es válida.';
            RETURN;
        END;

        INSERT INTO @ids (idPersona)
        SELECT DISTINCT TRY_CAST(LTRIM(RTRIM(value)) AS INT)
        FROM STRING_SPLIT(ISNULL(@idsPersona, ''), ',')
        WHERE LTRIM(RTRIM(value)) <> ''
          AND TRY_CAST(LTRIM(RTRIM(value)) AS INT) IS NOT NULL;

        SELECT @pedidos = COUNT(*) FROM @ids;

        IF @pedidos = 0
        BEGIN
            SET @msj = 'Debe seleccionar al menos un trabajador.';
            RETURN;
        END;

        IF @accion = 'AGREGAR'
        BEGIN
            IF EXISTS (SELECT 1 FROM @ids i
                       WHERE NOT EXISTS (SELECT 1 FROM Persona p WHERE p.idPersona = i.idPersona))
            BEGIN
                SET @msj = 'Uno de los trabajadores no existe. No se agregó a nadie.';
                RETURN;
            END;

            INSERT INTO dbo.CampañaPersonalExtra (idCampaña, etapa, idPersona, idUsuario)
            SELECT @idCampaña, @etapa, i.idPersona, @idUsuario
            FROM @ids i
            WHERE NOT EXISTS (
                SELECT 1 FROM dbo.CampañaPersonalExtra x
                WHERE x.idCampaña = @idCampaña
                  AND x.etapa     = @etapa
                  AND x.idPersona = i.idPersona);

            SET @filas    = @@ROWCOUNT;
            SET @coderror = 0;
            SET @msj = 'Trabajadores agregados: ' + CAST(@filas AS VARCHAR(10)) + '.'
                     + CASE WHEN @filas < @pedidos
                            THEN ' Ya estaban añadidos: ' + CAST(@pedidos - @filas AS VARCHAR(10)) + '.'
                            ELSE '' END;
        END
        ELSE IF @accion = 'QUITAR'
        BEGIN
            DELETE x
            FROM dbo.CampañaPersonalExtra x
            INNER JOIN @ids i ON i.idPersona = x.idPersona
            WHERE x.idCampaña = @idCampaña
              AND x.etapa     = @etapa;

            SET @filas = @@ROWCOUNT;

            IF @filas = 0
                SET @msj = 'Esos trabajadores no estaban añadidos en esta campaña y etapa.';
            ELSE
            BEGIN
                SET @coderror = 0;
                SET @msj = 'Trabajadores quitados: ' + CAST(@filas AS VARCHAR(10)) + '.';
            END;
        END
        ELSE
            SET @msj = 'La acción no es válida.';
    END TRY
    BEGIN CATCH
        SET @coderror = 1;
        SET @msj      = LEFT(ERROR_MESSAGE(), 200);
    END CATCH;
END;
GO
