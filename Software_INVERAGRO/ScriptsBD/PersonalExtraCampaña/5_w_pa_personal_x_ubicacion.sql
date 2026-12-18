USE [BDINVERAGRO]
GO
/****** Object:  StoredProcedure [dbo].[w_pa_personal_x_ubicacion]    Script Date: 17/12/2026 04:18:34 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[w_pa_personal_x_ubicacion]
    @idCampana INT,
    @idArea VARCHAR(MAX),          -- viene en formato '3,5,6'
    @etapa VARCHAR(20) = NULL      -- REPRODUCCION, MATERNIDAD, RECRIA, ENGORDE: suma los añadidos
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @idUbicacion INT;
    DECLARE @plantel1 INT = 1;
    DECLARE @plantel2 INT = 2;

    DECLARE @areaMaternidad  INT = 1;
    DECLARE @areaGestacion   INT = 2;
    DECLARE @areaRecria      INT = 3;
    DECLARE @areaChanchillas INT = 11;

    SELECT @idUbicacion = idPlantel
    FROM campañas
    WHERE idCampaña = @idCampana;

    SELECT [Ubicación], [DNI], [Datos], [Área], [Tipo], [idPersona]
    FROM (
        -- Personal fijo: entra por su área
        SELECT
            ubi.descripcion  AS [Ubicación],
            per.numDocumento AS [DNI],
            per.datos        AS [Datos],
            area.descripcion AS [Área],
            'FIJO DEL ÁREA'  AS [Tipo],
            per.idPersona    AS [idPersona]
        FROM Persona per
        INNER JOIN UbicacionPersona ubiper ON ubiper.idPersona = per.idPersona
        INNER JOIN Ubicacion        ubi    ON ubi.idUbicacion  = ubiper.idUbicacion
        INNER JOIN Area             area   ON area.idArea      = ubiper.idArea
        WHERE ubiper.idArea IN (
                SELECT TRY_CAST(LTRIM(RTRIM(value)) AS INT)
                FROM STRING_SPLIT(@idArea, ',')
                WHERE LTRIM(RTRIM(value)) <> ''
          )
          AND (
                -- Áreas de reproducción y recría: plantel 1 y 2
                (ubiper.idArea IN (@areaMaternidad, @areaGestacion, @areaRecria, @areaChanchillas)
                 AND ubiper.idUbicacion IN (@plantel1, @plantel2))
                OR
                -- Resto de áreas: plantel de la campaña
                (ubiper.idArea NOT IN (@areaMaternidad, @areaGestacion, @areaRecria, @areaChanchillas)
                 AND ubiper.idUbicacion = @idUbicacion)
          )
          AND per.estado = 'ACTIVO'
          AND per.idPersona <> 1

        UNION ALL

        -- Personal añadido a mano en esta campaña y etapa
        SELECT
            ISNULL(asig.Ubicacion, 'SIN UBICACIÓN'),
            per.numDocumento,
            per.datos,
            ISNULL(asig.Area, 'SIN ÁREA'),
            'AÑADIDO',
            per.idPersona
        FROM dbo.CampañaPersonalExtra ext
        INNER JOIN Persona per ON per.idPersona = ext.idPersona
        OUTER APPLY (
            SELECT TOP 1 u.descripcion AS Ubicacion, a.descripcion AS Area
            FROM UbicacionPersona up
            LEFT JOIN Ubicacion u ON u.idUbicacion = up.idUbicacion
            LEFT JOIN Area      a ON a.idArea      = up.idArea
            WHERE up.idPersona = per.idPersona
            ORDER BY up.idUbicacion, up.idArea
        ) asig
        WHERE ext.idCampaña = @idCampana
          AND ext.etapa     = @etapa
    ) lista
    ORDER BY CASE WHEN [Tipo] = 'AÑADIDO' THEN 0 ELSE 1 END, [Área], [Ubicación], [Datos];
END;
GO
