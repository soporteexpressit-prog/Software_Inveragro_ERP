USE [BDINVERAGRO]
GO
/****** Object:  StoredProcedure [dbo].[w_costo_personal_area_reproduccion_detalle]    Script Date: 17/12/2026 04:16:45 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
ALTER PROCEDURE [dbo].[w_costo_personal_area_reproduccion_detalle]
    @idCampaña INT,
    -- NULL (lo normal): toma los añadidos guardados en CampañaPersonalExtra.
    -- '150,200': usa esos IDs en vez de la tabla (solo para probar).
    -- '': calcula sin ningún añadido.
    @idsPersonaExtra VARCHAR(MAX) = NULL,
    -- Para que otro PA pida solo el valor final, sin resultados en pantalla
    @soloTotal BIT = 0,
    @costoXLechon DECIMAL(18, 4) = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    /* ================================================================
       COMO SE LLEGA A CostoPersonal_XLechon
       ================================================================

       PASO 1. Rango de fechas
         Madres que parieron en los lotes de la campaña -> ultimo servicio
         de cada una antes del parto -> primera y ultima fecha de monta.

       PASO 2. Costo base (entra SIEMPRE)
         Planillas enviadas y aprobadas, de plantel 1 y 2, quincena o mensual,
         que crucen el rango. Por cada planilla:

           (Base + Extra)
           x (personas de Gestacion y Chanchillas / personas de la planilla)
           x (dias de la planilla dentro del rango / dias de la planilla)

         Por defecto NO entra ningun eventual, sea del area que sea.

       PASO 3. Agregados de planilla (solo si estan añadidos a la campaña)
         Se abre la planilla donde cobro, de cualquier ubicacion, y se aplica
         la misma formula del PASO 2 contando a esa persona.
         Si cobro en dos planillas en las mismas fechas se toma una y se avisa
         (ver @sumarPlanillasDuplicadas).

       PASO 4. Agregados eventuales (solo si estan añadidos a la campaña)
         Dia pagado = marcacion con horasTrabajadas > 0. Por cada planilla:

           (Base + Extra)
           x (dias pagados a la persona dentro del rango / dias pagados en la planilla)

       PASO 5. Total
           CostoTotal_Prorrateado = PASO 2 + PASO 3 + PASO 4

       PASO 6. Valor final (uno solo)
           CostoPersonal_XLechon = CostoTotal_Prorrateado / LechonesDestetados
         LechonesDestetados sale del BLOQUE 7.

       Ejemplo, campaña 17:
         Sin extras:  35,224.28 / 13,625 = 2.5853
         Con 3098:   (35,224.28 + 440.00) / 13,625 = 2.6176

       Los añadidos de los pasos 3 y 4 salen de la tabla CampañaPersonalExtra
       (campaña + etapa REPRODUCCION). Si no hay ninguno, esos pasos valen 0.
       ================================================================ */

    -- ============================================================
    -- BLOQUE 1: VARIABLES
    -- ============================================================
    DECLARE @fechaInicio           DATE;
    DECLARE @fechaFin              DATE;
    DECLARE @fechaInicioMonta      DATE;
    DECLARE @fechaFinMonta         DATE;
    DECLARE @fechaInicioChanchilla DATE;
    DECLARE @fechaFinChanchilla    DATE;
    DECLARE @fechaFinDestete       DATE;
    DECLARE @diasChanchilla        INT = 45;
    DECLARE @madresParidas         INT;
    DECLARE @costo_personal        DECIMAL(18, 4);
    DECLARE @criasDestetadas       INT;
	DECLARE @plantel1 INT = 1;
	DECLARE @plantel2 INT = 2;
	DECLARE @areaChanchilla INT = 11;
	DECLARE @areaGestacion INT = 2;

    -- REGLA: si una persona AGREGADA cobró en dos planillas del mismo periodo,
    -- se toma solo una (primero la de plantel 1 o 2; si no, donde marcó más días)
    -- y la otra se avisa en el Resultado 6.
    -- >>> SI TE PIDEN QUE SE SUMEN LAS DOS: cambia este 0 por 1. Nada más. <<<
    DECLARE @sumarPlanillasDuplicadas BIT = 0;

    -- ============================================================
    -- BLOQUE 1.1: PERSONAS AGREGADAS A ESTA ETAPA (opcional)
    -- Sin añadidos la tabla queda vacía y el cálculo es el original
    -- ============================================================
    IF OBJECT_ID('tempdb..#Extras') IS NOT NULL
        DROP TABLE #Extras;

    CREATE TABLE #Extras (idPersona INT PRIMARY KEY);

    IF @idsPersonaExtra IS NULL
        INSERT INTO #Extras (idPersona)
        SELECT idPersona
        FROM dbo.CampañaPersonalExtra
        WHERE idCampaña = @idCampaña
          AND etapa     = 'REPRODUCCION';
    ELSE
        INSERT INTO #Extras (idPersona)
        SELECT DISTINCT TRY_CAST(LTRIM(RTRIM(value)) AS INT)
        FROM STRING_SPLIT(@idsPersonaExtra, ',')
        WHERE LTRIM(RTRIM(value)) <> ''
          AND TRY_CAST(LTRIM(RTRIM(value)) AS INT) IS NOT NULL;

    -- ============================================================
    -- BLOQUE 2: FECHAS DE LA CAMPAÑA
    -- ============================================================
    SELECT
        @fechaInicio = fAperturaLlenado,
        @fechaFin    = fFinVenta
    FROM campañas
    WHERE idCampaña = @idCampaña;

    -- ============================================================
    -- BLOQUE 3: FECHAS DE MONTA
    -- ============================================================
    SELECT
        @fechaInicioMonta = MIN(di.fMonta),
        @fechaFinMonta    = MAX(di.fMonta)
    FROM DetalleInseminacion di
    INNER JOIN ControlFicha cf_servicio
        ON cf_servicio.idControlFicha = di.idControlFicha
    WHERE cf_servicio.tipoControl = 'SERVICIO'
      AND cf_servicio.idAnimal IN (
            SELECT cf_parto.idAnimal
            FROM ControlFicha cf_parto
            INNER JOIN LoteCampaña lc ON lc.idLote = cf_parto.idLote
            WHERE cf_parto.tipoControl = 'PARTO'
              AND lc.idCampaña         = @idCampaña
      )
      AND cf_servicio.idControlFicha = (
            SELECT TOP 1 cf_s2.idControlFicha
            FROM ControlFicha cf_s2
            INNER JOIN ControlFicha cf_parto2
                ON cf_parto2.idAnimal = cf_s2.idAnimal
            INNER JOIN LoteCampaña lc2
                ON lc2.idLote = cf_parto2.idLote
            WHERE cf_s2.tipoControl    = 'SERVICIO'
              AND cf_parto2.tipoControl = 'PARTO'
              AND lc2.idCampaña         = @idCampaña
              AND cf_s2.idAnimal         = cf_servicio.idAnimal
              AND cf_s2.fControl         < cf_parto2.fControl
            ORDER BY cf_s2.fControl DESC
      );

    -- ============================================================
    -- BLOQUE 4: FECHAS CHANCHILLA
    -- ============================================================
    SET @fechaFinChanchilla    = @fechaInicioMonta;
    SET @fechaInicioChanchilla = DATEADD(DAY, -@diasChanchilla, @fechaFinChanchilla);

    -- ============================================================
    -- BLOQUE 5: FECHA FIN DESTETE
    -- ============================================================
    SELECT @fechaFinDestete = MAX(CAST(cf.fControl AS DATE))
    FROM ControlFicha cf
    INNER JOIN LoteCampaña lc ON lc.idLote = cf.idLote
    WHERE cf.tipoControl = 'DESTETE'
      AND lc.idCampaña   = @idCampaña;

    -- ============================================================
    -- BLOQUE 6: MADRES PARIDAS
    -- ============================================================
    SELECT @madresParidas = COUNT(*)
    FROM ControlFicha
    WHERE tipoControl = 'PARTO'
      AND idLote IN (
            SELECT idLote FROM LoteCampaña WHERE idCampaña = @idCampaña
      );

    -- ============================================================
    -- BLOQUE 7: CRÍAS DESTETADAS EN EL RANGO DE MONTA
    -- ============================================================
    SELECT @criasDestetadas =
        SUM(ISNULL(cf.totalNacidosMachos, 0)
          + ISNULL(cf.totalNacidosHembras, 0))
    FROM ControlFicha cf
    WHERE cf.tipoControl = 'DESTETE'
      AND CAST(cf.fControl AS DATE)
              BETWEEN @fechaInicioMonta AND @fechaFinMonta;

    -- ============================================================
    -- BLOQUE 7.1: PLANILLAS NORMALES DE LAS PERSONAS AGREGADAS
    -- De cualquier ubicación. Considerada = 0 es una duplicada del periodo.
    -- ============================================================
    IF OBJECT_ID('tempdb..#Cand') IS NOT NULL DROP TABLE #Cand;

    SELECT
        m.idPersona,
        hpa.idPago,
        CAST(hpa.fInicio AS DATE) AS fInicio,
        CAST(hpa.fFin    AS DATE) AS fFin,
        CASE WHEN h.idUbicacion IN (@plantel1,@plantel2) THEN 1 ELSE 0 END AS EsRepro,
        COUNT(*) AS Dias
    INTO #Cand
    FROM HistorialPagoAsistencia hpa
    INNER JOIN Horario   h  ON h.idHorario  = hpa.idHorario
    INNER JOIN Marcacion m  ON m.idPago     = hpa.idPago
    INNER JOIN #Extras   e  ON e.idPersona  = m.idPersona
    WHERE hpa.estado  = 'ENVIADO'
      AND hpa.Enviado = 'APROBADO'
      AND ISNULL(hpa.tipo, '') <> 'EVENTUAL'
      AND hpa.tipoPeriodo IN ('QUINCENA 1', 'QUINCENA 2', 'MENSUAL')
      AND CAST(hpa.fInicio AS DATE) <= @fechaFinMonta
      AND CAST(hpa.fFin    AS DATE) >= @fechaInicioMonta
    GROUP BY m.idPersona, hpa.idPago, hpa.fInicio, hpa.fFin, h.idUbicacion;

    IF OBJECT_ID('tempdb..#CandSel') IS NOT NULL DROP TABLE #CandSel;

    SELECT
        c.idPersona, c.idPago, c.fInicio, c.fFin, c.EsRepro, c.Dias,
        CASE
            WHEN @sumarPlanillasDuplicadas = 1 THEN 1
            WHEN EXISTS (
                SELECT 1 FROM #Cand o
                WHERE o.idPersona = c.idPersona
                  AND o.idPago   <> c.idPago
                  AND o.fInicio  <= c.fFin
                  AND o.fFin     >= c.fInicio
                  AND (   o.EsRepro > c.EsRepro
                       OR (o.EsRepro = c.EsRepro AND o.Dias > c.Dias)
                       OR (o.EsRepro = c.EsRepro AND o.Dias = c.Dias AND o.idPago < c.idPago))
            ) THEN 0
            ELSE 1
        END AS Considerada
    INTO #CandSel
    FROM #Cand c;

    -- ============================================================
    -- BLOQUE 8: TABLA TEMPORAL DE PRORRATEO CON DÍAS EXACTOS
    -- Se incluyen períodos que solapan con el rango de monta
    -- El monto se ajusta por: (PersonasArea/TotalPersonas) * (DiasEnRango/DiasTotales)
    -- ============================================================
    IF OBJECT_ID('tempdb..#ProrrateoArea') IS NOT NULL
        DROP TABLE #ProrrateoArea;

    SELECT
        hpa.idPago,
        hpa.fInicio,
        hpa.fFin,
        hpa.tipoPeriodo,
        hpa.tipo,
        hpa.estado,
        hpa.idHorario,
        ISNULL(hpa.MontototalBase,  0)                                  AS MontoBaseOriginal,
        ISNULL(hpa.MontototalExtra, 0)                                  AS MontoExtraOriginal,

        -- Días totales del período de pago
        DATEDIFF(DAY, hpa.fInicio, hpa.fFin) + 1                       AS DiasTotalesPeriodo,

        -- Días del período que efectivamente caen dentro del rango de monta
        DATEDIFF(DAY,
            CASE WHEN CAST(hpa.fInicio AS DATE) < @fechaInicioMonta
                 THEN @fechaInicioMonta
                 ELSE CAST(hpa.fInicio AS DATE) END,
            CASE WHEN CAST(hpa.fFin AS DATE) > @fechaFinMonta
                 THEN @fechaFinMonta
                 ELSE CAST(hpa.fFin AS DATE) END
        ) + 1                                                           AS DiasEnRango,

        -- Proporción días exactos sobre total del período
        CAST(
            DATEDIFF(DAY,
                CASE WHEN CAST(hpa.fInicio AS DATE) < @fechaInicioMonta
                     THEN @fechaInicioMonta
                     ELSE CAST(hpa.fInicio AS DATE) END,
                CASE WHEN CAST(hpa.fFin AS DATE) > @fechaFinMonta
                     THEN @fechaFinMonta
                     ELSE CAST(hpa.fFin AS DATE) END
            ) + 1
        AS DECIMAL(18,4))
        / NULLIF(DATEDIFF(DAY, hpa.fInicio, hpa.fFin) + 1, 0)         AS ProporcionDias,

        -- Conteos de personas
        COUNT(DISTINCT m.idPersona)                                     AS [Total Personas],
        COUNT(DISTINCT CASE
            WHEN (h.idUbicacion IN (@plantel1,@plantel2) AND up.idArea IN (@areaChanchilla,@areaGestacion)) OR ex.idPersona IS NOT NULL THEN m.idPersona
        END)                                                            AS [Personas Area],

        -- Proporción de personas del área sobre total
        CAST(COUNT(DISTINCT CASE
            WHEN (h.idUbicacion IN (@plantel1,@plantel2) AND up.idArea IN (@areaChanchilla,@areaGestacion)) OR ex.idPersona IS NOT NULL THEN m.idPersona
        END) AS DECIMAL(18,4))
        / NULLIF(COUNT(DISTINCT m.idPersona), 0)                       AS ProporcionPersonas,

        -- BASE prorrateada: área × días
        ISNULL(hpa.MontototalBase, 0)
        * (CAST(COUNT(DISTINCT CASE
                WHEN (h.idUbicacion IN (@plantel1,@plantel2) AND up.idArea IN (@areaChanchilla,@areaGestacion)) OR ex.idPersona IS NOT NULL THEN m.idPersona
            END) AS DECIMAL(18,4))
           / NULLIF(COUNT(DISTINCT m.idPersona), 0))
        * (CAST(
                DATEDIFF(DAY,
                    CASE WHEN CAST(hpa.fInicio AS DATE) < @fechaInicioMonta
                         THEN @fechaInicioMonta
                         ELSE CAST(hpa.fInicio AS DATE) END,
                    CASE WHEN CAST(hpa.fFin AS DATE) > @fechaFinMonta
                         THEN @fechaFinMonta
                         ELSE CAST(hpa.fFin AS DATE) END
                ) + 1
           AS DECIMAL(18,4))
           / NULLIF(DATEDIFF(DAY, hpa.fInicio, hpa.fFin) + 1, 0))    AS [Base Prorraterada],

        -- EXTRA prorrateada: área × días
        ISNULL(hpa.MontototalExtra, 0)
        * (CAST(COUNT(DISTINCT CASE
                WHEN (h.idUbicacion IN (@plantel1,@plantel2) AND up.idArea IN (@areaChanchilla,@areaGestacion)) OR ex.idPersona IS NOT NULL THEN m.idPersona
            END) AS DECIMAL(18,4))
           / NULLIF(COUNT(DISTINCT m.idPersona), 0))
        * (CAST(
                DATEDIFF(DAY,
                    CASE WHEN CAST(hpa.fInicio AS DATE) < @fechaInicioMonta
                         THEN @fechaInicioMonta
                         ELSE CAST(hpa.fInicio AS DATE) END,
                    CASE WHEN CAST(hpa.fFin AS DATE) > @fechaFinMonta
                         THEN @fechaFinMonta
                         ELSE CAST(hpa.fFin AS DATE) END
                ) + 1
           AS DECIMAL(18,4))
           / NULLIF(DATEDIFF(DAY, hpa.fInicio, hpa.fFin) + 1, 0))    AS ExtraProrrateada,

        -- TOTAL prorrateado: (base + extra) × proporción área × proporción días
        (ISNULL(hpa.MontototalBase, 0) + ISNULL(hpa.MontototalExtra, 0))
        * (CAST(COUNT(DISTINCT CASE
                WHEN (h.idUbicacion IN (@plantel1,@plantel2) AND up.idArea IN (@areaChanchilla,@areaGestacion)) OR ex.idPersona IS NOT NULL THEN m.idPersona
            END) AS DECIMAL(18,4))
           / NULLIF(COUNT(DISTINCT m.idPersona), 0))
        * (CAST(
                DATEDIFF(DAY,
                    CASE WHEN CAST(hpa.fInicio AS DATE) < @fechaInicioMonta
                         THEN @fechaInicioMonta
                         ELSE CAST(hpa.fInicio AS DATE) END,
                    CASE WHEN CAST(hpa.fFin AS DATE) > @fechaFinMonta
                         THEN @fechaFinMonta
                         ELSE CAST(hpa.fFin AS DATE) END
                ) + 1
           AS DECIMAL(18,4))
           / NULLIF(DATEDIFF(DAY, hpa.fInicio, hpa.fFin) + 1, 0))    AS [Monto Prorrateado],

        -- Parte que corresponde solo al personal por área (PASO 2),
        -- sin los agregados. Sirve para mostrar los totales separados.
        (ISNULL(hpa.MontototalBase, 0) + ISNULL(hpa.MontototalExtra, 0))
        * (CAST(COUNT(DISTINCT CASE
                WHEN h.idUbicacion IN (@plantel1,@plantel2)
                     AND up.idArea IN (@areaChanchilla,@areaGestacion) THEN m.idPersona
            END) AS DECIMAL(18,4))
           / NULLIF(COUNT(DISTINCT m.idPersona), 0))
        * (CAST(
                DATEDIFF(DAY,
                    CASE WHEN CAST(hpa.fInicio AS DATE) < @fechaInicioMonta
                         THEN @fechaInicioMonta
                         ELSE CAST(hpa.fInicio AS DATE) END,
                    CASE WHEN CAST(hpa.fFin AS DATE) > @fechaFinMonta
                         THEN @fechaFinMonta
                         ELSE CAST(hpa.fFin AS DATE) END
                ) + 1
           AS DECIMAL(18,4))
           / NULLIF(DATEDIFF(DAY, hpa.fInicio, hpa.fFin) + 1, 0))    AS [Monto Por Area]

    INTO #ProrrateoArea
    FROM HistorialPagoAsistencia hpa
    INNER JOIN Horario          h  ON h.idHorario   = hpa.idHorario
    INNER JOIN Marcacion        m  ON m.idPago       = hpa.idPago
    LEFT JOIN  UbicacionPersona up ON up.idPersona   = m.idPersona
                                  AND up.idUbicacion  IN (@plantel1,@plantel2)
    LEFT JOIN  #CandSel         ex ON ex.idPersona   = m.idPersona
                                  AND ex.idPago      = hpa.idPago
                                  AND ex.Considerada = 1
    WHERE (h.idUbicacion IN (@plantel1,@plantel2)
           OR hpa.idPago IN (SELECT idPago FROM #CandSel WHERE Considerada = 1))
      AND ISNULL(hpa.tipo, '') <> 'EVENTUAL'
      AND hpa.estado     = 'ENVIADO'
      AND hpa.Enviado    = 'APROBADO'
      AND hpa.tipoPeriodo IN ('QUINCENA 1', 'QUINCENA 2', 'MENSUAL')
      -- Solapamiento: el período toca aunque sea un día el rango de monta
      AND CAST(hpa.fInicio AS DATE) <= @fechaFinMonta
      AND CAST(hpa.fFin    AS DATE) >= @fechaInicioMonta
    GROUP BY
        hpa.idPago,
        hpa.fInicio,
        hpa.fFin,
        hpa.tipoPeriodo,
        hpa.tipo,
        hpa.estado,
        hpa.idHorario,
        hpa.MontototalBase,
        hpa.MontototalExtra;

    -- ============================================================
    -- BLOQUE 9: PERSONAS CONTADAS EN PLANILLAS NORMALES
    -- ============================================================
    IF OBJECT_ID('tempdb..#Contados') IS NOT NULL DROP TABLE #Contados;

    SELECT DISTINCT
        pa.idPago, m.idPersona,
        CAST(pa.fInicio AS DATE) AS fInicio,
        CAST(pa.fFin    AS DATE) AS fFin
    INTO #Contados
    FROM #ProrrateoArea pa
    INNER JOIN Horario   h ON h.idHorario = pa.idHorario
    INNER JOIN Marcacion m ON m.idPago    = pa.idPago
    WHERE (h.idUbicacion IN (@plantel1,@plantel2)
           AND EXISTS (
                SELECT 1 FROM UbicacionPersona up
                WHERE up.idPersona = m.idPersona
                  AND up.idUbicacion IN (@plantel1,@plantel2)
                  AND up.idArea      IN (@areaChanchilla,@areaGestacion)))
       OR EXISTS (
                SELECT 1 FROM #CandSel c
                WHERE c.idPersona = m.idPersona
                  AND c.idPago    = pa.idPago
                  AND c.Considerada = 1);

    -- ============================================================
    -- BLOQUE 10: EVENTUALES
    -- Día pagado = marcación con horasTrabajadas > 0
    -- Por defecto no entra ninguno. Solo los agregados por ID,
    -- de cualquier ubicación y de cualquier área.
    -- ============================================================
    IF OBJECT_ID('tempdb..#EvDias') IS NOT NULL DROP TABLE #EvDias;

    SELECT DISTINCT
        hpa.idPago,
        m.idPersona,
        h.idUbicacion,
        CASE WHEN m.dia >= DAY(hpa.fInicio)
             THEN DATEADD(DAY, m.dia - DAY(hpa.fInicio), CAST(hpa.fInicio AS DATE))
             ELSE DATEADD(DAY, m.dia, EOMONTH(hpa.fInicio))
        END AS Fecha
    INTO #EvDias
    FROM HistorialPagoAsistencia hpa
    INNER JOIN Horario   h ON h.idHorario = hpa.idHorario
    INNER JOIN Marcacion m ON m.idPago    = hpa.idPago
    WHERE hpa.tipo    = 'EVENTUAL'
      AND hpa.estado  = 'ENVIADO'
      AND hpa.Enviado = 'APROBADO'
      AND CAST(hpa.fInicio AS DATE) <= @fechaFinMonta
      AND CAST(hpa.fFin    AS DATE) >= @fechaInicioMonta
      AND TRY_CAST(m.horasTrabajadas AS DECIMAL(10,2)) > 0;

    IF OBJECT_ID('tempdb..#EvSel') IS NOT NULL DROP TABLE #EvSel;

    SELECT
        d.idPago, d.idPersona, d.idUbicacion, d.Fecha,
        CASE WHEN d.Fecha BETWEEN @fechaInicioMonta AND @fechaFinMonta
             THEN 1 ELSE 0 END AS EnRango,
        CASE
            WHEN NOT EXISTS (SELECT 1 FROM #Extras e WHERE e.idPersona = d.idPersona) THEN 0
            WHEN @sumarPlanillasDuplicadas = 1 THEN 1
            -- ese día ya está cubierto por una planilla normal que se le contó
            WHEN EXISTS (
                SELECT 1 FROM #Contados k
                WHERE k.idPersona = d.idPersona
                  AND d.Fecha BETWEEN k.fInicio AND k.fFin) THEN 0
            -- ese mismo día está en otra planilla eventual con prioridad
            WHEN EXISTS (
                SELECT 1 FROM #EvDias o
                WHERE o.idPersona = d.idPersona
                  AND o.Fecha     = d.Fecha
                  AND o.idPago   <> d.idPago
                  AND (   (o.idUbicacion IN (@plantel1,@plantel2)
                           AND d.idUbicacion NOT IN (@plantel1,@plantel2))
                       OR (o.idPago < d.idPago
                           AND (   (o.idUbicacion IN (@plantel1,@plantel2) AND d.idUbicacion IN (@plantel1,@plantel2))
                                OR (o.idUbicacion NOT IN (@plantel1,@plantel2) AND d.idUbicacion NOT IN (@plantel1,@plantel2)))))
            ) THEN 0
            ELSE 1
        END AS Cuenta
    INTO #EvSel
    FROM #EvDias d;

    INSERT INTO #ProrrateoArea
        (idPago, fInicio, fFin, tipoPeriodo, tipo, estado, idHorario,
         MontoBaseOriginal, MontoExtraOriginal, DiasTotalesPeriodo, DiasEnRango, ProporcionDias,
         [Total Personas], [Personas Area], ProporcionPersonas,
         [Base Prorraterada], ExtraProrrateada, [Monto Prorrateado], [Monto Por Area])
    SELECT
        hpa.idPago, hpa.fInicio, hpa.fFin, hpa.tipoPeriodo, hpa.tipo, hpa.estado, hpa.idHorario,
        ISNULL(hpa.MontototalBase, 0),
        ISNULL(hpa.MontototalExtra, 0),
        x.DiasCuentan,
        x.DiasRango,
        CAST(x.DiasRango AS DECIMAL(18,4)) / x.DiasCuentan,
        x.PersTotal,
        x.PersCuentan,
        CAST(x.DiasCuentan AS DECIMAL(18,4)) / x.DiasTotal,
        ISNULL(hpa.MontototalBase, 0)  * x.DiasRango / x.DiasTotal,
        ISNULL(hpa.MontototalExtra, 0) * x.DiasRango / x.DiasTotal,
        (ISNULL(hpa.MontototalBase, 0) + ISNULL(hpa.MontototalExtra, 0)) * x.DiasRango / x.DiasTotal,
        0
    FROM HistorialPagoAsistencia hpa
    INNER JOIN (
        SELECT
            idPago,
            COUNT(*)                                                AS DiasTotal,
            SUM(Cuenta)                                             AS DiasCuentan,
            SUM(Cuenta * EnRango)                                   AS DiasRango,
            COUNT(DISTINCT idPersona)                               AS PersTotal,
            COUNT(DISTINCT CASE WHEN Cuenta = 1 THEN idPersona END) AS PersCuentan
        FROM #EvSel
        GROUP BY idPago
    ) x ON x.idPago = hpa.idPago
    WHERE x.DiasRango > 0;

    -- ============================================================
    -- BLOQUE 11: VALOR FINAL
    -- Con @soloTotal = 1 termina aquí y lo devuelve en @costoXLechon.
    -- Así lo usa w_pa_costo_x_kilo_lechon_reproduccion (RP10).
    -- ============================================================
    SELECT @costo_personal =
        SUM(pa.[Monto Prorrateado])
        / NULLIF(@criasDestetadas, 0)
    FROM #ProrrateoArea pa;

    SET @costoXLechon = @costo_personal;

    IF @soloTotal = 1
        RETURN;

    -- ============================================================
    -- RESULTADO 1: Línea de tiempo de la campaña
    -- ============================================================
    SELECT
        @idCampaña             AS idCampaña,
        @fechaInicio           AS Campaña_Inicio,
        @fechaFin              AS Campaña_Fin,
        @fechaInicioChanchilla AS Chanchilla_Inicio,
        @fechaFinChanchilla    AS Chanchilla_Fin,
        @fechaInicioMonta      AS Monta_Inicio,
        @fechaFinMonta         AS Monta_Fin,
        @fechaFinDestete       AS Destete_UltimoRegistro,
        DATEDIFF(DAY,
            @fechaInicioMonta,
            @fechaFinMonta)    AS DiasRangoPersonal,
        @madresParidas         AS MadresParidas,
        (
            SELECT STRING_AGG('LOTE' + CAST(l.numLote AS VARCHAR(20)), ', ')
            FROM LoteCampaña lc
            INNER JOIN Lote l ON l.idLote = lc.idLote
            WHERE lc.idCampaña = @idCampaña
        )                      AS LotesInvolucrados;

    -- ============================================================
    -- RESULTADO 2: Personal considerado en el cálculo
    -- ============================================================
    SELECT DISTINCT
        p.idPersona,
        p.nombre + ' ' + p.apellidoPaterno
            + ' ' + ISNULL(p.apellidoMaterno, '')              AS Trabajador,
        up.idArea                                              AS Area,
        u.descripcion                                          AS Plantel,
        CASE
            WHEN pa.tipo = 'EVENTUAL' THEN 'AGREGADO - EVENTUAL'
            WHEN up.idArea IN (@areaChanchilla,@areaGestacion)
                 AND h.idUbicacion IN (@plantel1,@plantel2) THEN 'POR AREA - PLANILLA'
            ELSE 'AGREGADO - PLANILLA'
        END                                                    AS Origen
    FROM (
        SELECT idPago, idPersona FROM #Contados
        UNION
        SELECT idPago, idPersona FROM #EvSel WHERE Cuenta = 1 AND EnRango = 1
    ) c
    INNER JOIN #ProrrateoArea   pa ON pa.idPago     = c.idPago
    INNER JOIN Persona          p  ON p.idPersona   = c.idPersona
    LEFT JOIN  UbicacionPersona up ON up.idPersona  = p.idPersona
                                  AND up.idUbicacion IN (@plantel1,@plantel2)
    INNER JOIN Horario          h  ON h.idHorario   = pa.idHorario
    LEFT JOIN  Ubicacion        u  ON u.idUbicacion = h.idUbicacion
    WHERE up.idArea IN (@areaChanchilla,@areaGestacion)
       OR NOT EXISTS (
                SELECT 1 FROM UbicacionPersona upa
                WHERE upa.idPersona = p.idPersona
                  AND upa.idUbicacion IN (@plantel1,@plantel2)
                  AND upa.idArea      IN (@areaChanchilla,@areaGestacion)
           )
    ORDER BY Area, Trabajador;

    -- ============================================================
    -- RESULTADO 3: Detalle por período con prorrateo de días exactos
    -- ============================================================
    SELECT
        pa.tipoPeriodo                                          AS Periodo,
        CAST(pa.fInicio AS DATE)                                AS [Periodo Inicio],
        CAST(pa.fFin    AS DATE)                                AS [Periodo Fin],
        pa.DiasTotalesPeriodo                                   AS [Dias Totales Periodo],
        pa.DiasEnRango                                          AS [Dias en Rango],                      
        pa.[Total Personas],
        pa.[Personas Area],
        CAST(pa.ProporcionPersonas * 100 AS DECIMAL(5,2))       AS [% Area],
        CAST(pa.ProporcionDias     * 100 AS DECIMAL(5,2))       AS [% Dias],
        pa.MontoBaseOriginal                                    AS [Monto Original],
        pa.[Base Prorraterada],
        pa.ExtraProrrateada,
        pa.[Monto Prorrateado],
        pa.idPago,
        pa.tipo                                                 AS [Tipo],
        u.descripcion                                           AS [Planilla De]
    FROM #ProrrateoArea pa
    LEFT JOIN Horario   h ON h.idHorario   = pa.idHorario
    LEFT JOIN Ubicacion u ON u.idUbicacion = h.idUbicacion
    ORDER BY pa.fFin;

    -- ============================================================
    -- RESULTADO 4: Totales consolidados
    -- ============================================================
    SELECT
        @fechaInicioMonta                       AS RangoInicio,
        @fechaFinMonta                          AS RangoFin,
        DATEDIFF(DAY,
            @fechaInicioMonta,
            @fechaFinMonta)                     AS DiasRango,
        SUM(pa.MontoBaseOriginal
          + pa.MontoExtraOriginal)              AS CostoTotal_Bruto,
        SUM(pa.[Monto Prorrateado])             AS CostoTotal_Prorrateado,
        COUNT(DISTINCT pa.idPago)               AS TotalPeriodosPago,
        CAST(AVG(CASE WHEN ISNULL(pa.tipo,'') <> 'EVENTUAL' THEN pa.ProporcionPersonas * 100 END)
            AS DECIMAL(5,2))                    AS ProporcionPersonasPromedio_Pct,
        CAST(AVG(CASE WHEN ISNULL(pa.tipo,'') <> 'EVENTUAL' THEN pa.ProporcionDias * 100 END)
            AS DECIMAL(5,2))                    AS ProporcionDiasPromedio_Pct,
        @criasDestetadas                        AS LechonesDestetados,
        @costo_personal                         AS CostoPersonal_XLechon,
        ISNULL(SUM(pa.[Monto Por Area]), 0)                                                          AS Costo_Base_PorArea,
        ISNULL(SUM(CASE WHEN ISNULL(pa.tipo,'') <> 'EVENTUAL'
                        THEN pa.[Monto Prorrateado] - pa.[Monto Por Area] END), 0)                   AS Costo_Agregados_Planilla,
        ISNULL(SUM(CASE WHEN pa.tipo = 'EVENTUAL' THEN pa.[Monto Prorrateado] END), 0)               AS Costo_Agregados_Eventuales
    FROM #ProrrateoArea pa;

    -- ============================================================
    -- RESULTADOS 5 y 6: solo aparecen si hay personas añadidas
    -- 5 = resumen por persona   6 = detalle por planilla, con avisos
    -- ============================================================
    IF EXISTS (SELECT 1 FROM #Extras)
    BEGIN
        IF OBJECT_ID('tempdb..#DetExtra') IS NOT NULL DROP TABLE #DetExtra;

        SELECT
            c.idPersona, c.idPago, c.fInicio, c.fFin,
            c.Considerada,
            CAST(
                (ISNULL(hpa.MontototalBase,0) + ISNULL(hpa.MontototalExtra,0)) * 1.0
                / NULLIF(n.Personas, 0)
                * (DATEDIFF(DAY,
                       CASE WHEN c.fInicio < @fechaInicioMonta THEN @fechaInicioMonta ELSE c.fInicio END,
                       CASE WHEN c.fFin    > @fechaFinMonta    THEN @fechaFinMonta    ELSE c.fFin    END) + 1)
                / (DATEDIFF(DAY, c.fInicio, c.fFin) + 1)
            AS DECIMAL(18,2)) AS Monto
        INTO #DetExtra
        FROM #CandSel c
        INNER JOIN HistorialPagoAsistencia hpa ON hpa.idPago = c.idPago
        CROSS APPLY (
            SELECT COUNT(DISTINCT idPersona) AS Personas
            FROM Marcacion WHERE idPago = c.idPago
        ) n;

        INSERT INTO #DetExtra (idPersona, idPago, fInicio, fFin, Considerada, Monto)
        SELECT
            s.idPersona, s.idPago, CAST(hpa.fInicio AS DATE), CAST(hpa.fFin AS DATE),
            s.Cuenta,
            CAST((ISNULL(hpa.MontototalBase,0) + ISNULL(hpa.MontototalExtra,0))
                 * SUM(s.EnRango) / t.DiasTotal AS DECIMAL(18,2))
        FROM #EvSel s
        INNER JOIN #Extras e ON e.idPersona = s.idPersona
        INNER JOIN HistorialPagoAsistencia hpa ON hpa.idPago = s.idPago
        INNER JOIN (SELECT idPago, COUNT(*) AS DiasTotal FROM #EvSel GROUP BY idPago) t
            ON t.idPago = s.idPago
        GROUP BY s.idPersona, s.idPago, s.Cuenta, hpa.fInicio, hpa.fFin,
                 hpa.MontototalBase, hpa.MontototalExtra, t.DiasTotal
        HAVING SUM(s.EnRango) > 0;

        -- RESULTADO 5: resumen
        SELECT
            ex.idPersona,
            p.datos   AS Trabajador,
            p.estado  AS Estado,
            CASE
                WHEN p.idPersona IS NULL OR v.Planillas = 0 THEN 'NO SE INCLUYE'
                WHEN a.PorArea = 1 AND v.NPlanilla > 0 AND v.NEventual > 0 THEN 'YA ESTABA - PLANILLA + AGREGADO EVENTUAL'
                WHEN a.PorArea = 1 AND v.NPlanilla > 0      THEN 'YA ESTABA - PLANILLA'
                WHEN v.NPlanilla > 0 AND v.NEventual > 0    THEN 'AGREGADO - PLANILLA Y EVENTUAL'
                WHEN v.NEventual > 0                        THEN 'AGREGADO - EVENTUAL'
                ELSE 'AGREGADO - PLANILLA'
            END AS Clasificacion,
            v.Planillas     AS [Planillas Consideradas],
            v.MontoPlanilla AS [Monto Planilla],
            v.MontoEventual AS [Monto Eventual],
            CASE
                WHEN p.idPersona IS NULL
                    THEN 'El ID no existe en la tabla Persona. Verifique el numero.'
                WHEN @fechaInicioMonta IS NULL OR @fechaFinMonta IS NULL
                    THEN 'La campaña no tiene rango de monta calculado.'
                WHEN v.Planillas = 0
                    THEN 'No tiene pagos enviados y aprobados entre '
                       + CONVERT(VARCHAR(10), @fechaInicioMonta, 103) + ' y '
                       + CONVERT(VARCHAR(10), @fechaFinMonta, 103) + '.'
                WHEN a.PorArea = 1 AND v.NPlanilla > 0 AND v.NEventual = 0
                    THEN 'Es personal de planilla de Gestacion o Chanchillas. Se cuenta una sola vez.'
                WHEN v.NPlanilla > 0 AND v.NEventual > 0
                    THEN 'Tiene pagos de planilla por S/ ' + CAST(v.MontoPlanilla AS VARCHAR(30))
                       + ' y como eventual por S/ ' + CAST(v.MontoEventual AS VARCHAR(30)) + '.'
                WHEN v.NEventual > 0
                    THEN 'Es eventual. Se toman solo sus dias pagados dentro del rango: S/ '
                       + CAST(v.MontoEventual AS VARCHAR(30)) + '.'
                ELSE 'Es de planilla. Se aplica el calculo normal sobre su planilla: S/ '
                       + CAST(v.MontoPlanilla AS VARCHAR(30)) + '.'
            END AS Mensaje
        FROM #Extras ex
        LEFT JOIN Persona p ON p.idPersona = ex.idPersona
        CROSS APPLY (
            SELECT
                COUNT(*) AS Planillas,
                COUNT(CASE WHEN ISNULL(t.tipo,'') <> 'EVENTUAL' THEN 1 END) AS NPlanilla,
                COUNT(CASE WHEN t.tipo = 'EVENTUAL' THEN 1 END)             AS NEventual,
                ISNULL(SUM(CASE WHEN ISNULL(t.tipo,'') <> 'EVENTUAL' THEN d.Monto END), 0) AS MontoPlanilla,
                ISNULL(SUM(CASE WHEN t.tipo = 'EVENTUAL' THEN d.Monto END), 0)             AS MontoEventual
            FROM #DetExtra d
            INNER JOIN HistorialPagoAsistencia t ON t.idPago = d.idPago
            WHERE d.idPersona = ex.idPersona AND d.Considerada = 1
        ) v
        CROSS APPLY (
            SELECT CASE WHEN EXISTS (
                SELECT 1 FROM UbicacionPersona upa
                WHERE upa.idPersona = ex.idPersona
                  AND upa.idUbicacion IN (@plantel1,@plantel2)
                  AND upa.idArea      IN (@areaChanchilla,@areaGestacion)
            ) THEN 1 ELSE 0 END AS PorArea
        ) a
        ORDER BY ex.idPersona;

        -- RESULTADO 6: detalle y avisos
        SELECT
            d.idPersona,
            p.datos          AS Trabajador,
            d.idPago,
            u.descripcion    AS [Planilla De],
            hpa.tipo         AS Tipo,
            hpa.tipoPeriodo  AS Periodo,
            d.fInicio        AS Inicio,
            d.fFin           AS Fin,
            d.Monto,
            CASE WHEN d.Considerada = 1 THEN 'CONSIDERADA' ELSE 'OMITIDA' END AS Situacion,
            CASE WHEN d.Considerada = 1 THEN ''
                 ELSE 'AVISO: ya se le conto otro pago en esas fechas. No se sumo de esta planilla: S/ '
                      + CAST(d.Monto AS VARCHAR(30))
            END AS Aviso
        FROM #DetExtra d
        INNER JOIN Persona                 p   ON p.idPersona   = d.idPersona
        INNER JOIN HistorialPagoAsistencia hpa ON hpa.idPago    = d.idPago
        LEFT JOIN  Horario                 h   ON h.idHorario   = hpa.idHorario
        LEFT JOIN  Ubicacion               u   ON u.idUbicacion = h.idUbicacion
        ORDER BY d.idPersona, d.fInicio, d.Considerada DESC;

        DROP TABLE #DetExtra;
    END;

    -- ============================================================
    -- LIMPIEZA
    -- ============================================================
    DROP TABLE #ProrrateoArea;
    DROP TABLE #Extras;
    DROP TABLE #Cand;
    DROP TABLE #CandSel;
    DROP TABLE #Contados;
    DROP TABLE #EvDias;
    DROP TABLE #EvSel;

END;
GO
