USE [BDINVERAGRO]
GO
/****** Object:  StoredProcedure [dbo].[w_pa_costo_x_kilo_lechon_reproduccion]    Script Date: 17/12/2026 04:17:42 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

ALTER PROCEDURE [dbo].[w_pa_costo_x_kilo_lechon_reproduccion]
    @idCampaña INT
AS
BEGIN
    SET NOCOUNT ON;

    -- ============================================================
    -- BLOQUE 1: CÁLCULO DE FECHAS
    -- ============================================================
    DECLARE @diasChanchilla        INT  = 45;
    DECLARE @idProtocolo           INT;

    DECLARE @fechaInicio           DATE;
    DECLARE @fechaFin              DATE;
    DECLARE @fechaInicioMonta      DATE;
    DECLARE @fechaFinMonta         DATE;
    DECLARE @fechaInicioChanchilla DATE;
    DECLARE @fechaFinChanchilla    DATE;

    SELECT TOP 1
        @idProtocolo = idProtocoloSanitario
    FROM HistoricoProtocoloSanitario
    WHERE idArea = 11
      AND estado = 'ACTIVO';

    SELECT
        @fechaInicio = fAperturaLlenado,
        @fechaFin    = fFinVenta
    FROM campañas
    WHERE idCampaña = @idCampaña;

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

    SET @fechaFinChanchilla    = @fechaInicioMonta;
    SET @fechaInicioChanchilla = DATEADD(DAY, -@diasChanchilla, @fechaFinChanchilla);

    -- ============================================================
    -- RESULTADO 0: Línea de tiempo — verificación de fechas
    -- ============================================================
    SELECT
        @fechaInicio           AS Campaña_Inicio,
        @fechaFin              AS Campaña_Fin,
        @fechaInicioChanchilla AS Chanchilla_Inicio,
        @fechaFinChanchilla    AS Chanchilla_Fin,
        @fechaInicioMonta      AS Monta_Inicio,
        @fechaFinMonta         AS Monta_Fin,
        (
            SELECT STRING_AGG('LOTE' + CAST(l.numLote AS VARCHAR(20)), ', ')
            FROM LoteCampaña lc
            INNER JOIN Lote l ON l.idLote = lc.idLote
            WHERE lc.idCampaña = @idCampaña
        ) AS LotesInvolucrados;

    -- ============================================================
    -- AUXILIAR: madres paridas en la campaña
    -- ============================================================
    DECLARE @madresParidas INT;

    SELECT @madresParidas = COUNT(*)
    FROM ControlFicha
    WHERE tipoControl = 'PARTO'
      AND idLote IN (
            SELECT idLote FROM LoteCampaña WHERE idCampaña = @idCampaña
      );

    -- ============================================================
    -- BLOQUE 2: VACUNAS CHANCHILLA
    -- ============================================================
    DECLARE @reproduccion_vacunas DECIMAL(18, 4);

    SELECT @reproduccion_vacunas = SUM(PrecioPorProducto)
    FROM (
        SELECT
            dhp.idProducto,
            CASE
                WHEN ISNULL(p.numDosis, 0) > 0
                THEN COALESCE(
                        (SELECT AVG(f.ResultadoTotalSoles)
                         FROM dbo.fn_costo_producto_rango(
                                  dhp.idProducto,
                                  @fechaInicioChanchilla,
                                  @fechaFinChanchilla) f),
                        (SELECT TOP 1
                             (di.precio
                              + CASE WHEN ISNULL(i.igv, 0) > 0 THEN di.precio * 0.18 ELSE 0 END)
                             * ISNULL(i.tipocambio, 1)
                             + CASE WHEN ISNULL(i.flete_interno, 0) > 0
                                    THEN i.flete_interno
                                         / NULLIF((SELECT SUM(d2.cantidad)
                                                   FROM DetalleIngreso d2
                                                   WHERE d2.idIngreso = i.idIngreso), 0)
                                    ELSE 0 END
                         FROM ingreso i
                         INNER JOIN DetalleIngreso di ON i.idIngreso = di.idIngreso
                         WHERE di.idProducto        = dhp.idProducto
                           AND i.idmotivotransaccion = 1
                           AND i.estado              = 'ACTIVO'
                           AND i.fEmision            < @fechaInicioChanchilla
                         ORDER BY i.fEmision DESC),
                        0
                     ) / p.numDosis
                ELSE COALESCE(
                        (SELECT AVG(f.ResultadoTotalSoles)
                         FROM dbo.fn_costo_producto_rango(
                                  dhp.idProducto,
                                  @fechaInicioChanchilla,
                                  @fechaFinChanchilla) f),
                        (SELECT TOP 1
                             (di.precio
                              + CASE WHEN ISNULL(i.igv, 0) > 0 THEN di.precio * 0.18 ELSE 0 END)
                             * ISNULL(i.tipocambio, 1)
                             + CASE WHEN ISNULL(i.flete_interno, 0) > 0
                                    THEN i.flete_interno
                                         / NULLIF((SELECT SUM(d2.cantidad)
                                                   FROM DetalleIngreso d2
                                                   WHERE d2.idIngreso = i.idIngreso), 0)
                                    ELSE 0 END
                         FROM ingreso i
                         INNER JOIN DetalleIngreso di ON i.idIngreso = di.idIngreso
                         WHERE di.idProducto        = dhp.idProducto
                           AND i.idmotivotransaccion = 1
                           AND i.estado              = 'ACTIVO'
                           AND i.fEmision            < @fechaInicioChanchilla
                         ORDER BY i.fEmision DESC),
                        0
                     )
            END AS PrecioPorProducto
        FROM DetalleHistorialProtocolo dhp
        INNER JOIN Producto p ON p.idProducto = dhp.idProducto
        WHERE dhp.idProtocoloSanitario = @idProtocolo
    ) AS CostosPorProducto;

    -- ============================================================
    -- BLOQUE 3: GASTOS VETERINARIOS
    -- ============================================================
    DECLARE @gastos_veterinarios DECIMAL(18, 4);

    SELECT @gastos_veterinarios =
        SUM(ISNULL(PrecioPromedio, 0) * CantidadDespachada)
        / NULLIF(@madresParidas, 0)
    FROM (
        SELECT
            ds.idProducto,
            SUM(ds.cantidad_recepcionada) AS CantidadDespachada,
            (SELECT AVG(f.ResultadoTotalSoles)
             FROM dbo.fn_costo_producto_rango(
                      ds.idProducto,
                      @fechaInicioChanchilla,
                      @fechaFinMonta) f
            ) AS PrecioPromedio
        FROM Salida s
        INNER JOIN DetalleSalida ds ON ds.idSalida = s.idSalida
        INNER JOIN Producto pr      ON pr.idProducto = ds.idProducto
        INNER JOIN Marca ma         ON ma.idMarca = pr.idMarca
        INNER JOIN CategoriaProducto cp ON ma.idCategoriaProducto = cp.idCategoriaProducto
        WHERE s.idMotivoTransaccion = 42
          AND s.estado              = 'ACTIVO'
          AND CAST(s.fpedido AS DATE) BETWEEN @fechaInicioChanchilla AND @fechaFinMonta
          AND cp.idCategoriaProducto IN (2, 19)
		  AND s.idPlantel IN (2) -- idPlantel realiza el rol de Area 
		  AND s.idubicacion_destino IN (1,2)
        GROUP BY ds.idProducto
    ) AS GastosVet
    WHERE ISNULL(PrecioPromedio, 0) > 0;

    -- ============================================================
    -- BLOQUE 4: VACUNAS GESTANTES
    -- ============================================================
    DECLARE @gastos_dosis_gestantes DECIMAL(18, 4);

    SELECT @gastos_dosis_gestantes =
        SUM(CostoTotal) / NULLIF(@madresParidas, 0)
    FROM (
        SELECT
            cf.idControlTratamiento,
            cf.idMedicamento,
            cf.cantidadTotal,
            cf.idUnidadMedida,
            p.numDosis,
            p.ml,
            CASE cf.idUnidadMedida
                WHEN 1026 THEN
                    COALESCE(
                        (SELECT AVG(f.ResultadoTotalSoles)
                         FROM dbo.fn_costo_producto_rango(
                                  cf.idMedicamento,
                                  @fechaInicioMonta,
                                  @fechaFinMonta) f),
                        0
                    ) * cf.cantidadTotal
                WHEN 1025 THEN
                    (COALESCE(
                        (SELECT AVG(f.ResultadoTotalSoles)
                         FROM dbo.fn_costo_producto_rango(
                                  cf.idMedicamento,
                                  @fechaInicioMonta,
                                  @fechaFinMonta) f),
                        0
                    ) / NULLIF(p.numDosis, 0)) * cf.cantidadTotal
                WHEN 2 THEN
                    (COALESCE(
                        (SELECT AVG(f.ResultadoTotalSoles)
                         FROM dbo.fn_costo_producto_rango(
                                  cf.idMedicamento,
                                  @fechaInicioMonta,
                                  @fechaFinMonta) f),
                        0
                    ) / NULLIF(p.ml, 0)) * cf.cantidadTotal
                ELSE 0
            END AS CostoTotal
        FROM ControlVacunacionTratamiento cf
        INNER JOIN Producto p ON p.idProducto = cf.idMedicamento
        WHERE cf.tipoControl = 'VACUNACIÓN'
          AND cf.estado      = 'APLICADO'
          AND cf.idArea      IN (11) --solo dejamos el area de chanchilla el de gestacion lo estamos omitiendo
          AND CAST(cf.fControl AS DATE) BETWEEN @fechaInicioMonta AND @fechaFinMonta
    ) AS VacunasGestantes
    WHERE CostoTotal > 0;

    -- ============================================================
    -- BLOQUE 5: DOSIS SEMEN
    -- ============================================================
    DECLARE @totalInseminadas   INT;
    DECLARE @gastos_dosis_semen DECIMAL(18, 4);

    SELECT @gastos_dosis_semen =
        SUM(TotalDosis * ISNULL(PrecioPromedio, 0)) / NULLIF(@madresParidas, 0)
    FROM (
        SELECT
            mg.idProducto,
            SUM(di.numDosis) AS TotalDosis,
            (
                SELECT AVG(f.ResultadoTotalSoles)
                FROM dbo.fn_costo_producto_rango(
                         mg.idProducto,
                         @fechaInicioMonta,
                         @fechaFinMonta) f
            ) AS PrecioPromedio
        FROM DetalleInseminacion di
        INNER JOIN MaterialGenetico mg
            ON mg.idMaterialGenetico = di.idMaterialGenetico
        INNER JOIN ControlFicha cf
            ON cf.idControlFicha = di.idControlFicha
        WHERE cf.idAnimal IN (
                SELECT cf2.idAnimal
                FROM ControlFicha cf2
                INNER JOIN LoteCampaña lc ON lc.idLote = cf2.idLote
                WHERE cf2.tipoControl = 'PARTO'
                  AND lc.idCampaña   = @idCampaña
        )
          AND CAST(di.fMonta AS DATE) BETWEEN @fechaInicioMonta AND @fechaFinMonta
        GROUP BY mg.idProducto
    ) AS DosisPorProducto
    WHERE ISNULL(PrecioPromedio, 0) > 0;

	-- ============================================================
	-- BLOQUE 6: COSTO PERSONAL ÁREA REPRODUCCIÓN
	-- Lo calcula el PA del detalle, que ya incluye a los trabajadores añadidos.
	-- Así el reporte y su detalle [+] muestran siempre el mismo monto.
	-- ============================================================
	DECLARE @costo_personal_area DECIMAL(18, 4);

	EXEC dbo.w_costo_personal_area_reproduccion_detalle
		@idCampaña    = @idCampaña,
		@soloTotal    = 1,
		@costoXLechon = @costo_personal_area OUTPUT;

    -- ============================================================
    -- RESULTADO FINAL: leer montos manuales de costo_kilo_cerdo
    -- (no-calculados + respaldo para calculados en 0)
    -- ============================================================
    DECLARE @RP1  DECIMAL(18,4) = 0;
    DECLARE @RP2  DECIMAL(18,4) = 0;
    DECLARE @RP3  DECIMAL(18,4) = 0;
    DECLARE @RP4  DECIMAL(18,4) = 0;
    DECLARE @RP5  DECIMAL(18,4) = 0;
    DECLARE @RP6  DECIMAL(18,4) = 0;
    DECLARE @RP7  DECIMAL(18,4) = 0;
    DECLARE @RP8  DECIMAL(18,4) = 0;
    DECLARE @RP9  DECIMAL(18,4) = 0;
    DECLARE @RP10 DECIMAL(18,4) = 0;
    DECLARE @RP11 DECIMAL(18,4) = 0;

    SELECT
        @RP1  = ISNULL(MAX(CASE WHEN codigo = 'RP1'  THEN monto END), 0),
        @RP2  = ISNULL(MAX(CASE WHEN codigo = 'RP2'  THEN monto END), 0),
        @RP3  = ISNULL(MAX(CASE WHEN codigo = 'RP3'  THEN monto END), 0),
        @RP4  = ISNULL(MAX(CASE WHEN codigo = 'RP4'  THEN monto END), 0),
        @RP5  = ISNULL(MAX(CASE WHEN codigo = 'RP5'  THEN monto END), 0),
        @RP6  = ISNULL(MAX(CASE WHEN codigo = 'RP6'  THEN monto END), 0),
        @RP7  = ISNULL(MAX(CASE WHEN codigo = 'RP7'  THEN monto END), 0),
        @RP8  = ISNULL(MAX(CASE WHEN codigo = 'RP8'  THEN monto END), 0),
        @RP9  = ISNULL(MAX(CASE WHEN codigo = 'RP9'  THEN monto END), 0),
        @RP10 = ISNULL(MAX(CASE WHEN codigo = 'RP10' THEN monto END), 0),
        @RP11 = ISNULL(MAX(CASE WHEN codigo = 'RP11' THEN monto END), 0)
    FROM [dbo].[costo_kilo_cerdo]
    WHERE idCampania = @idCampaña
      AND codigo IN ('RP1','RP2','RP3','RP4','RP5','RP6','RP7','RP8','RP9','RP10','RP11');

    -- Si el calculado vino en 0, usar el valor guardado manualmente (si existe)
    IF ISNULL(@reproduccion_vacunas, 0) = 0
        SET @reproduccion_vacunas = @RP2;

    IF ISNULL(@gastos_veterinarios, 0) = 0
        SET @gastos_veterinarios = @RP6;

    IF ISNULL(@gastos_dosis_gestantes, 0) = 0
        SET @gastos_dosis_gestantes = @RP7;

    IF ISNULL(@gastos_dosis_semen, 0) = 0
        SET @gastos_dosis_semen = @RP8;

    IF ISNULL(@costo_personal_area, 0) = 0
        SET @costo_personal_area = @RP10;

    -- ============================================================
    -- RESULTADO FINAL: Presentación de costos
    -- ============================================================
    SELECT
        'RP1'      AS Id,
        'COSTO S/.' AS Concepto,
        @RP1        AS Monto,
        ''          AS '[+]',
        0           AS Calculado

    UNION ALL SELECT
        'RP2',
        'VACUNAS S/.',
        ISNULL(@reproduccion_vacunas, 0),
        '',
        1

    UNION ALL SELECT
        'RP3',
        'ALIMENTO CHANCHILLA 140-211 S/.',
        @RP3,
        '',
        0

    UNION ALL SELECT
        'RP4',
        'SUBTOTAL S/.',
        @RP4,
        '',
        0

    UNION ALL SELECT
        'RP5',
        'ALIMENTO GESTANTE S/.',
        @RP5,
        '',
        0

    --UNION ALL SELECT
    --    'RP6',
    --    'GASTOS VETERINARIOS VACUNAS GESTANTES S/',
    --    ISNULL(@gastos_veterinarios, 0),
    --    '',
    --    1

    --UNION ALL SELECT
    --    'RP7',
    --    'VACUNAS GESTANTES S/.',
    --    ISNULL(@gastos_dosis_gestantes, 0),
    --    '',
    --    1
	UNION ALL SELECT
		'RP6',
		'GASTOS VETERINARIOS S/.',
		ISNULL(@gastos_veterinarios, 0) + ISNULL(@gastos_dosis_gestantes, 0),
		'',
		1

    UNION ALL SELECT
        'RP8',
        'DOSIS SEMEN S/.',
        ISNULL(@gastos_dosis_semen, 0),
        '',
        1

    UNION ALL SELECT
        'RP9',
        'SUBTOTAL S/.',
        @RP9,
        '',
        0

    UNION ALL SELECT
        'RP10',
        'PERSONAL EN AREA S/.',
        ISNULL(@costo_personal_area, 0),
        '',
        1

    UNION ALL SELECT
        'RP11',
        'COSTO DE LECHON NACIDO',
        @RP11,
        '',
        0;

END;
GO
