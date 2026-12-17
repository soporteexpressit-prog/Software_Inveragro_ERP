Imports System.ComponentModel
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

''' <summary>
''' Detalle de gastos veterinarios (RP6) - etapa de reproducción.
''' Consume el PA w_costo_gastos_veterinarios_detalle_reproduccion (vía Cn_CostoxKiloLechonRP6Detallado).
''' El cálculo lo hace el PA; aquí solo se muestra y se explica al usuario.
'''
''' Result sets que devuelve el PA (se leen SIEMPRE por nombre de columna):
'''   0 Línea de tiempo (1 fila)
'''   1 Productos despachados agrupados por producto + plantel
'''   2 Totales (1 fila): bruto, madres paridas, costo por madre y vacunas gestantes
''' </summary>
Public Class FrmRptCostoxKiloDetalleF2
    Dim cn As New cnControlAnimal
    Dim ds As New DataSet
    Public idDetalle As String
    Public idCampaña As Integer

    Private ReadOnly colorVerdeOscuro As Color = Color.FromArgb(38, 64, 49)
    Private ReadOnly colorVerdeBarra As Color = Color.FromArgb(54, 89, 60)
    Private ReadOnly colorFondoOk As Color = Color.FromArgb(198, 239, 206)
    Private ReadOnly colorTextoOk As Color = Color.FromArgb(0, 97, 0)
    Private ReadOnly colorFondoAlerta As Color = Color.FromArgb(255, 199, 206)
    Private ReadOnly colorTextoAlerta As Color = Color.FromArgb(156, 0, 6)

    Private Const FMT_MONTO As String = "#,##0.00"
    Private Const FMT_PRECIO As String = "#,##0.0000"

    ' Nombres de columna del result set 1 (vienen con espacios desde el PA)
    Private Const COL_PRODUCTO As String = "Producto"
    Private Const COL_CANTIDAD As String = "Cant. Total Despachada"
    Private Const COL_PRECIO As String = "Precio Promedio"
    Private Const COL_COSTO As String = "Costo Total"
    Private Const COL_ESTADO As String = "Estado en Calculo"
    ' Columna que agrega el formulario (solo para mostrar)
    Private Const COL_PORCENTAJE As String = "% del costo"

    ' Tarjetas (se crean en tiempo de ejecución)
    Private lblTarjetaRango, lblTarjetaMadres, lblTarjetaLotes As Label
    ' Desglose
    Private lblDesgloseBruto, lblDesgloseMadres, lblDesgloseCostoMadre, lblDesgloseVacunas, lblDesgloseTotal As Label
    Private WithEvents BtnVacGestantes As Button

#Region "Carga"
    Private Sub FrmRptCostoxKiloDetalleF2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            clsBasicas.Formato_Tablas_Grid(dtgProductos)

            ConstruirTarjetas()
            ConstruirDesglose()
            ConstruirGuia()

            Consultar()
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub BloquearControladores()
        Ptbx_Cargando.Visible = True
        Ptbx_Cargando.BringToFront()
        BarraOpciones.Enabled = False
    End Sub

    Private Sub DesbloquearControladores()
        Ptbx_Cargando.Visible = False
        BarraOpciones.Enabled = True
    End Sub

    Sub Consultar()
        If Not BackgroundWorker1.IsBusy Then
            LimpiarResultados()
            BloquearControladores()

            Dim obj As New coControlAnimal With {
                .IdCampaña = idCampaña
            }

            BackgroundWorker1.RunWorkerAsync(obj)
        End If
    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        ' Sin Try/Catch: cualquier error llega a RunWorkerCompleted en e.Error con su mensaje real
        Dim obj As coControlAnimal = CType(e.Argument, coControlAnimal)
        Dim dsDatos As DataSet = cn.Cn_CostoxKiloLechonRP6Detallado(obj).Copy
        If dsDatos.Tables.Count > 1 Then AgregarPorcentaje(dsDatos.Tables(1))
        e.Result = dsDatos
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        DesbloquearControladores()
        Try
            If e.Error IsNot Nothing Then
                msj_advert("No se pudo cargar el gasto veterinario." & vbCrLf & e.Error.Message)
                Return
            End If
            If e.Cancelled Then Return

            ds = CType(e.Result, DataSet)
            If ds Is Nothing OrElse ds.Tables.Count < 3 Then
                msj_advert("El procedimiento no devolvió la información esperada para esta campaña.")
                Return
            End If

            Dim dtProductos As DataTable = ds.Tables(1)
            MostrarCabecera(PrimeraFila(ds.Tables(0)))
            MostrarTotales(PrimeraFila(ds.Tables(2)), dtProductos)

            ' Más caros primero; los sin precio (costo vacío) quedan al final
            If dtProductos.Columns.Contains(COL_COSTO) Then dtProductos.DefaultView.Sort = "[" & COL_COSTO & "] DESC"
            dtgProductos.DataSource = dtProductos.DefaultView
            TabProductos.Text = "Productos despachados (" & dtProductos.Rows.Count & ")"
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub LimpiarResultados()
        LblSubtitulo.Text = "Campaña N° " & idCampaña & "  ·  Cargando..."
        For Each lbl As Label In {lblTarjetaRango, lblTarjetaMadres, lblTarjetaLotes, lblDesgloseBruto, lblDesgloseMadres, lblDesgloseCostoMadre, lblDesgloseVacunas, lblDesgloseTotal}
            If lbl IsNot Nothing Then lbl.Text = "-"
        Next
        LblCostoMadre.Text = "-"
        LblCostoMadreNota.Text = ""
        LblNota.Text = ""
        LblNota.ForeColor = Color.Gray
        PnlCostoMadre.BackColor = colorVerdeBarra

        dtgProductos.DataSource = Nothing
        TabProductos.Text = "Productos despachados"
    End Sub

    ''' <summary>Participación de cada fila en el costo (solo para mostrar; no cambia el cálculo).</summary>
    Private Shared Sub AgregarPorcentaje(dt As DataTable)
        If Not dt.Columns.Contains(COL_COSTO) OrElse dt.Columns.Contains(COL_PORCENTAJE) Then Return
        dt.Columns.Add(COL_PORCENTAJE, GetType(Decimal))
        Dim total As Decimal = 0D
        For Each fila As DataRow In dt.Rows
            If Not IsDBNull(fila(COL_COSTO)) Then total += Convert.ToDecimal(fila(COL_COSTO))
        Next
        If total = 0D Then Return
        For Each fila As DataRow In dt.Rows
            If Not IsDBNull(fila(COL_COSTO)) Then fila(COL_PORCENTAJE) = Convert.ToDecimal(fila(COL_COSTO)) / total * 100D
        Next
    End Sub

    Private Shared Function EstaIncluido(fila As DataRow) As Boolean
        Dim estado As String = Convert.ToString(Valor(fila, COL_ESTADO)).Trim().ToUpper()
        If estado <> "" Then Return estado.StartsWith("INCLUIDO")
        Dim precio As Decimal? = Dec(fila, COL_PRECIO)
        Return precio.HasValue AndAlso precio.Value > 0
    End Function
#End Region

#Region "Cabecera y resultado"
    Private Sub ConstruirTarjetas()
        lblTarjetaRango = CrearTarjeta("Rango de despachos", 240,
                                       "Se toman los despachos de este rango: desde el inicio de chanchilla" & vbCrLf &
                                       "(45 días antes de la primera monta) hasta la última monta.", True)
        lblTarjetaMadres = CrearTarjeta("Madres paridas", 160, "Madres que parieron en los lotes de la campaña. Entre ellas se reparte el gasto.", False)
        lblTarjetaLotes = CrearTarjeta("Lotes de la campaña", 520, "Lotes de parto de la campaña.", False)
    End Sub

    Private Function CrearTarjeta(titulo As String, ancho As Integer, ayuda As String, destacada As Boolean) As Label
        Dim pnl As New Panel With {
            .Size = New Size(ancho, 64),
            .Margin = New Padding(0, 4, 10, 4),
            .Padding = New Padding(8, 6, 8, 4),
            .BackColor = If(destacada, Color.FromArgb(226, 242, 167), Color.White),
            .BorderStyle = If(destacada, BorderStyle.FixedSingle, BorderStyle.None)
        }
        Dim lblValor As New Label With {
            .Dock = DockStyle.Fill,
            .Font = New Font("Verdana", 9.0!, FontStyle.Bold),
            .ForeColor = colorVerdeOscuro,
            .TextAlign = ContentAlignment.MiddleLeft,
            .AutoEllipsis = True,
            .Text = "-"
        }
        Dim lblTitulo As New Label With {
            .Dock = DockStyle.Top,
            .Height = 18,
            .Font = New Font("Verdana", 6.75!, FontStyle.Bold),
            .ForeColor = Color.DimGray,
            .Text = titulo.ToUpper()
        }
        pnl.Controls.Add(lblValor)
        pnl.Controls.Add(lblTitulo)
        ToolTip1.SetToolTip(pnl, ayuda)
        ToolTip1.SetToolTip(lblValor, ayuda)
        ToolTip1.SetToolTip(lblTitulo, ayuda)
        FlpLineaTiempo.Controls.Add(pnl)
        Return lblValor
    End Function

    Private Sub ConstruirDesglose()
        Dim tlp As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 4, .RowCount = 5, .BackColor = Color.White}
        tlp.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(SizeType.Absolute, 28))
        tlp.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(SizeType.Percent, 100))
        tlp.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(SizeType.Absolute, 150))
        tlp.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(SizeType.Absolute, 150)) ' botón Vac. Gestantes
        For i As Integer = 0 To 4
            tlp.RowStyles.Add(New System.Windows.Forms.RowStyle(SizeType.Absolute, If(i = 3, 28, 24)))
        Next

        lblDesgloseBruto = AgregarFilaDesglose(tlp, 0, "", "Costo de los productos despachados en el rango  (solo los que tienen precio)", False, Color.Empty, Color.Empty,
                                               "Suma de cantidad despachada × precio promedio de cada producto con precio.")
        lblDesgloseMadres = AgregarFilaDesglose(tlp, 1, "÷", "Madres paridas de la campaña", False, Color.Empty, Color.Empty,
                                                "Cantidad de madres que parieron en los lotes de la campaña.")
        lblDesgloseCostoMadre = AgregarFilaDesglose(tlp, 2, "=", "Gasto veterinario por madre", False, Color.Empty, Color.Empty,
                                                    "Costo de los productos / Madres paridas.")
        lblDesgloseVacunas = AgregarFilaDesglose(tlp, 3, "+", "Vacunas gestantes por madre", False, Color.Empty, Color.Empty,
                                                 "Costo de las vacunas aplicadas en el rango de monta / Madres paridas. Use el botón ""Vac. Gestantes"" para ver su detalle.")
        lblDesgloseTotal = AgregarFilaDesglose(tlp, 4, "=", "TOTAL POR MADRE PARIDA", True, Color.FromArgb(226, 242, 167), Color.Empty,
                                               "Resultado final: Gasto veterinario por madre + Vacunas gestantes por madre.")

        BtnVacGestantes = New Button With {
            .Text = "Vac. Gestantes",
            .Image = My.Resources.Resources.buscar16px,
            .ImageAlign = ContentAlignment.MiddleLeft,
            .TextAlign = ContentAlignment.MiddleRight,
            .Font = New Font("Verdana", 8.25!),
            .Dock = DockStyle.Fill,
            .Margin = New Padding(8, 0, 0, 0),
            .Cursor = Cursors.Hand,
            .UseVisualStyleBackColor = True
        }
        ToolTip1.SetToolTip(BtnVacGestantes, "Ver el detalle del costo de vacunas gestantes")
        tlp.Controls.Add(BtnVacGestantes, 3, 3)

        PnlDesglose.Controls.Add(tlp)
        tlp.BringToFront() ' para que el Fill respete la nota inferior
    End Sub

    Private Function AgregarFilaDesglose(tlp As TableLayoutPanel, fila As Integer, operador As String, concepto As String,
                                         negrita As Boolean, fondo As Color, colorTexto As Color, ayuda As String) As Label
        Dim estilo As FontStyle = If(negrita, FontStyle.Bold, FontStyle.Regular)
        If Not colorTexto.IsEmpty Then estilo = FontStyle.Italic
        Dim lblOp As New Label With {.Text = operador, .Dock = DockStyle.Fill, .TextAlign = ContentAlignment.MiddleCenter,
                                     .Font = New Font("Verdana", 10.0!, FontStyle.Bold), .ForeColor = Color.DimGray, .Margin = New Padding(0)}
        Dim lblConcepto As New Label With {.Text = concepto, .Dock = DockStyle.Fill, .TextAlign = ContentAlignment.MiddleLeft,
                                           .Font = New Font("Verdana", 8.25!, estilo), .ForeColor = If(colorTexto.IsEmpty, colorVerdeOscuro, colorTexto),
                                           .Margin = New Padding(0), .AutoEllipsis = True}
        Dim lblValor As New Label With {.Text = "-", .Dock = DockStyle.Fill, .TextAlign = ContentAlignment.MiddleRight,
                                        .Font = New Font("Verdana", If(negrita, 9.75!, 8.25!), estilo), .ForeColor = If(colorTexto.IsEmpty, Color.Black, colorTexto),
                                        .Margin = New Padding(0), .Padding = New Padding(0, 0, 6, 0)}
        If Not fondo.IsEmpty Then
            lblOp.BackColor = fondo
            lblConcepto.BackColor = fondo
            lblValor.BackColor = fondo
        End If
        For Each lbl As Label In {lblOp, lblConcepto, lblValor}
            ToolTip1.SetToolTip(lbl, ayuda)
        Next
        tlp.Controls.Add(lblOp, 0, fila)
        tlp.Controls.Add(lblConcepto, 1, fila)
        tlp.Controls.Add(lblValor, 2, fila)
        Return lblValor
    End Function

    Private Sub MostrarCabecera(rs0 As DataRow)
        If rs0 Is Nothing Then Return
        Dim inicio As Object = Valor(rs0, "Chanchilla_Inicio")
        Dim fin As Object = Valor(rs0, "Monta_Fin")
        lblTarjetaRango.Text = TextoFecha(inicio) & "  -  " & TextoFecha(fin)
        ToolTip1.SetToolTip(lblTarjetaRango,
                            "Chanchilla: " & TextoFecha(Valor(rs0, "Chanchilla_Inicio")) & " al " & TextoFecha(Valor(rs0, "Chanchilla_Fin")) & vbCrLf &
                            "Monta: " & TextoFecha(Valor(rs0, "Monta_Inicio")) & " al " & TextoFecha(Valor(rs0, "Monta_Fin")))
        lblTarjetaMadres.Text = TextoNumero(Valor(rs0, "MadresParidas_Denominador"))
        lblTarjetaLotes.Text = TextoValor(Valor(rs0, "LotesInvolucrados"))
        ToolTip1.SetToolTip(lblTarjetaLotes, "Lotes de parto de la campaña: " & lblTarjetaLotes.Text)

        Dim dias As String = ""
        If Not IsDBNull(inicio) AndAlso Not IsDBNull(fin) Then
            dias = " (" & (CInt((Convert.ToDateTime(fin) - Convert.ToDateTime(inicio)).TotalDays) + 1) & " días)"
        End If
        LblSubtitulo.Text = "Campaña N° " & idCampaña & "   ·   Despachos del " & TextoFecha(inicio) & " al " & TextoFecha(fin) & dias &
                            "  =  chanchilla + monta"
    End Sub

    Private Sub MostrarTotales(rs2 As DataRow, dtProductos As DataTable)
        Dim bruto As Decimal? = Dec(rs2, "CostoVeterinario_Total_Bruto")
        Dim madres As Decimal? = Dec(rs2, "MadresParidas")
        Dim costoMadre As Decimal? = Dec(rs2, "GastosVeterinarios_XMadre")
        Dim vacunas As Decimal? = Dec(rs2, "vacunasGestantes")

        lblDesgloseBruto.Text = TextoMonto(bruto)
        lblDesgloseMadres.Text = If(madres.HasValue, madres.Value.ToString("#,##0"), "Sin dato")
        lblDesgloseCostoMadre.Text = If(costoMadre.HasValue, "S/ " & costoMadre.Value.ToString(FMT_PRECIO), "No se puede calcular")
        lblDesgloseVacunas.Text = If(vacunas.HasValue, "S/ " & vacunas.Value.ToString(FMT_PRECIO), "-")

        ' Total = gasto veterinario por madre + vacunas gestantes por madre
        Dim total As Decimal? = Nothing
        If costoMadre.HasValue Then total = costoMadre.Value + If(vacunas, 0D)
        lblDesgloseTotal.Text = If(total.HasValue, "S/ " & total.Value.ToString(FMT_PRECIO), "No se puede calcular")

        If total.HasValue Then
            PnlCostoMadre.BackColor = colorVerdeBarra
            LblCostoMadre.Text = "S/ " & total.Value.ToString(FMT_PRECIO)
            LblCostoMadreNota.Text = "Veterinario " & costoMadre.Value.ToString(FMT_PRECIO) & "  +  Vacunas " & If(vacunas, 0D).ToString(FMT_PRECIO)
        Else
            PnlCostoMadre.BackColor = Color.FromArgb(150, 90, 30)
            LblCostoMadre.Text = "Sin dato"
            LblCostoMadreNota.Text = If(madres.HasValue AndAlso madres.Value = 0,
                                        "No hay madres paridas en la campaña: no se puede repartir el gasto.",
                                        "No hay despachos con precio dentro del rango.")
        End If

        ' Se cuentan desde el detalle: el PA siempre devuelve 0 en ProductosSinPrecio_Excluidos
        Dim conPrecio As Integer = 0
        Dim sinPrecio As New SortedSet(Of String)
        Dim sumaDetalle As Decimal = 0D
        For Each fila As DataRow In dtProductos.Rows
            If EstaIncluido(fila) Then
                conPrecio += 1
                sumaDetalle += If(Dec(fila, COL_COSTO), 0D)
            Else
                sinPrecio.Add(TextoValor(Valor(fila, COL_PRODUCTO)).Trim())
            End If
        Next

        Dim nota As String = dtProductos.Rows.Count & " productos despachados: " & conPrecio & " suman al costo"
        If sinPrecio.Count = 0 Then
            LblNota.ForeColor = Color.Gray
            nota &= ". Todos tienen precio en el rango."
        Else
            LblNota.ForeColor = colorTextoAlerta
            nota &= ".  ATENCIÓN, " & sinPrecio.Count & " sin precio NO suman: " & String.Join(", ", sinPrecio) & "."
        End If
        ' Control: el detalle debe cuadrar con el total del PA
        If bruto.HasValue AndAlso Math.Abs(sumaDetalle - bruto.Value) > 0.05D Then
            LblNota.ForeColor = colorTextoAlerta
            nota &= "  La suma de la tabla (" & TextoMonto(sumaDetalle) & ") no cuadra con el total (" & TextoMonto(bruto) & ")."
        End If
        LblNota.Text = nota
    End Sub
#End Region

#Region "Grilla"
    Private Sub dtgProductos_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgProductos.InitializeLayout
        Try
            Dim band As UltraGridBand = e.Layout.Bands(0)
            OcultarColumnas(band, "idProducto", "idPlantel")
            OrdenarColumnas(band, COL_PRODUCTO, "Presentacion", "Plantel", COL_CANTIDAD, COL_PRECIO, COL_COSTO, COL_PORCENTAJE, COL_ESTADO)
            If band.Columns.Exists(COL_PRODUCTO) Then band.Columns(COL_PRODUCTO).Width = 300
            If band.Columns.Exists(COL_ESTADO) Then band.Columns(COL_ESTADO).Width = 160
            Titulo(band, "Presentacion", "Presentación")
            Titulo(band, COL_CANTIDAD, "Cantidad despachada")
            Titulo(band, COL_PRECIO, "Precio promedio")
            Titulo(band, COL_ESTADO, "¿Suma al costo?")
            FormatoColumnas(band, "#,##0.##", HAlign.Right, COL_CANTIDAD)
            FormatoColumnas(band, FMT_PRECIO, HAlign.Right, COL_PRECIO)
            FormatoColumnas(band, FMT_MONTO, HAlign.Right, COL_COSTO)
            FormatoColumnas(band, "0.0'%'", HAlign.Right, COL_PORCENTAJE)
            FormatoColumnas(band, Nothing, HAlign.Center, "Presentacion", "Plantel", COL_ESTADO)
            If band.Columns.Exists(COL_COSTO) Then band.Columns(COL_COSTO).CellAppearance.FontData.Bold = DefaultableBoolean.True
            AplicarAyudaColumnas(band)

            If dtgProductos.Rows.Count > 0 AndAlso band.Columns.Exists(COL_PRODUCTO) Then
                clsBasicas.Totales_Formato(dtgProductos, e, band.Columns(COL_PRODUCTO).Index)
                AgregarSuma(band, COL_COSTO, FMT_MONTO)
                e.Layout.Override.SummaryValueAppearance.TextHAlign = HAlign.Right
            End If
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub dtgProductos_InitializeRow(sender As Object, e As InitializeRowEventArgs) Handles dtgProductos.InitializeRow
        Dim fila As DataRow = TryCast(TryCast(e.Row.ListObject, DataRowView)?.Row, DataRow)
        If fila Is Nothing Then Return
        Dim celda As UltraGridCell = If(e.Row.Cells.Exists(COL_ESTADO), e.Row.Cells(COL_ESTADO), Nothing)
        If EstaIncluido(fila) Then
            If celda IsNot Nothing Then PintarCelda(celda, colorFondoOk, colorTextoOk)
        Else
            e.Row.Appearance.BackColor = colorFondoAlerta
            e.Row.Appearance.ForeColor = colorTextoAlerta
            e.Row.ToolTipText = "Producto sin precio en el rango: no se incluye en el costo."
            If celda IsNot Nothing Then celda.Appearance.FontData.Bold = DefaultableBoolean.True
        End If
    End Sub
#End Region

#Region "Guía: ¿Cómo se calcula?"
    Private Sub ConstruirGuia()
        RtbGuia.Clear()
        GuiaTitulo("¿QUÉ MUESTRA ESTE REPORTE?")
        GuiaTexto("Cuánto cuestan los productos veterinarios despachados a reproducción, repartido entre las madres paridas de la campaña. " &
                  "El cálculo lo hace la base de datos; esta pantalla lo muestra y explica de dónde sale.")

        GuiaTitulo("1. RANGO DE DESPACHOS")
        GuiaTexto("De cada madre que parió en los lotes de la campaña se toma su último servicio antes del parto; la primera y la última fecha de monta forman el rango de monta. " &
                  "A eso se le suman los 45 días de chanchilla previos. Se toman los despachos desde el inicio de chanchilla hasta la última monta (tarjeta resaltada).")

        GuiaTitulo("2. QUÉ DESPACHOS ENTRAN")
        GuiaItem("Salidas de almacén por gasto veterinario, en estado ACTIVO, con fecha dentro del rango.")
        GuiaItem("Solo productos de las categorías MEDICINA y ACCESORIOS VETERINARIOS.")
        GuiaItem("Solo los despachados al área de reproducción, con destino Plantel 1 o Plantel 2.")

        GuiaTitulo("3. COSTO DE CADA PRODUCTO")
        GuiaFormula("Costo = Cantidad despachada × Precio promedio del producto en el rango")

        GuiaTitulo("4. RESULTADO")
        GuiaFormula("Gasto veterinario por madre = Suma del costo de los productos con precio / Madres paridas")
        GuiaFormula("TOTAL por madre = Gasto veterinario por madre + Vacunas gestantes por madre")
        GuiaTexto("Las vacunas gestantes son las vacunas aplicadas en el área Chanchillas durante el rango de monta, repartidas entre las mismas madres. " &
                  "El botón ""Vac. Gestantes"" abre su detalle.")

        GuiaTitulo("CASOS QUE SE PUEDEN PRESENTAR")
        GuiaItem("Producto sin precio en el rango: NO suma (fila en rojo). Para que entre, hay que registrar el costo del producto en ese período.")
        GuiaItem("Un mismo producto puede aparecer dos veces si se despachó a Plantel 1 y a Plantel 2.")
        GuiaItem("Si hubo devoluciones, la cantidad es neta; los productos con cantidad neta 0 no aparecen.")
        GuiaItem("Se toma lo despachado, no lo aplicado: un producto despachado en el rango cuenta aunque se use después.")
        GuiaItem("El gasto se reparte entre todas las madres paridas de la campaña.")

        GuiaTitulo("CONSEJOS")
        GuiaItem("La columna ""% del costo"" muestra qué productos pesan más en el gasto.")
        GuiaItem("Pase el mouse sobre los títulos de las columnas y sobre las tarjetas para ver qué significa cada dato.")
        GuiaItem("Con ""Exportar pestaña"" se descarga a Excel la tabla de productos.")
        RtbGuia.SelectionStart = RtbGuia.TextLength
        RtbGuia.SelectionBullet = False ' evita una viñeta vacía al final
        RtbGuia.SelectionStart = 0
        RtbGuia.ScrollToCaret()
    End Sub

    Private Sub GuiaAgregar(texto As String, fuente As Font, color As Color, Optional viñeta As Boolean = False, Optional sangria As Integer = 0)
        RtbGuia.SelectionStart = RtbGuia.TextLength
        RtbGuia.SelectionLength = 0
        RtbGuia.SelectionFont = fuente
        RtbGuia.SelectionColor = color
        RtbGuia.SelectionBullet = viñeta
        RtbGuia.SelectionIndent = sangria
        RtbGuia.AppendText(texto & vbLf)
    End Sub

    Private Sub GuiaTitulo(texto As String)
        GuiaAgregar("", New Font("Verdana", 4.0!), Color.Black)
        GuiaAgregar(texto, New Font("Verdana", 10.0!, FontStyle.Bold), colorVerdeOscuro)
    End Sub

    Private Sub GuiaTexto(texto As String)
        GuiaAgregar(texto, New Font("Verdana", 9.0!), Color.Black, False, 12)
    End Sub

    Private Sub GuiaItem(texto As String)
        GuiaAgregar(texto, New Font("Verdana", 9.0!), Color.Black, True, 16)
    End Sub

    Private Sub GuiaFormula(texto As String)
        GuiaAgregar(texto, New Font("Consolas", 10.0!, FontStyle.Bold), Color.FromArgb(31, 78, 121), False, 28)
    End Sub
#End Region

#Region "Ayuda de columnas y formato de grillas"
    Private Shared ReadOnly AyudaColumnas As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase) From {
        {COL_PRODUCTO, "Producto despachado."},
        {"Presentacion", "Presentación en que se despacha (frasco, caja, unidad...)."},
        {"Plantel", "Plantel al que se despachó."},
        {COL_CANTIDAD, "Cantidad neta despachada en el rango, en la presentación del producto."},
        {COL_PRECIO, "Precio promedio del producto dentro del rango."},
        {COL_COSTO, "Cantidad despachada × Precio promedio."},
        {COL_PORCENTAJE, "Parte del costo total que representa este producto."},
        {COL_ESTADO, "INCLUIDO = suma al costo. EXCLUIDO = no tiene precio en el rango."}
    }

    Private Shared Sub AplicarAyudaColumnas(band As UltraGridBand)
        For Each col As UltraGridColumn In band.Columns
            Dim ayuda As String = Nothing
            If AyudaColumnas.TryGetValue(col.Key, ayuda) Then col.Header.ToolTipText = ayuda
        Next
    End Sub

    Private Shared Sub AgregarSuma(band As UltraGridBand, key As String, formato As String)
        If band.Columns.Exists(key) Then
            band.Summaries.Add(SummaryType.Sum, band.Columns(key)).DisplayFormat = "{0:" & formato & "}"
        End If
    End Sub

    Private Shared Sub OcultarColumnas(band As UltraGridBand, ParamArray keys() As String)
        For Each key As String In keys
            If band.Columns.Exists(key) Then band.Columns(key).Hidden = True
        Next
    End Sub

    Private Shared Sub OrdenarColumnas(band As UltraGridBand, ParamArray keys() As String)
        Dim pos As Integer = 0
        For Each key As String In keys
            If band.Columns.Exists(key) Then
                band.Columns(key).Header.VisiblePosition = pos
                pos += 1
            End If
        Next
    End Sub

    Private Shared Sub Titulo(band As UltraGridBand, key As String, texto As String)
        If band.Columns.Exists(key) Then band.Columns(key).Header.Caption = texto
    End Sub

    Private Shared Sub FormatoColumnas(band As UltraGridBand, formato As String, alineacion As HAlign, ParamArray keys() As String)
        For Each key As String In keys
            If band.Columns.Exists(key) Then
                If formato IsNot Nothing Then band.Columns(key).Format = formato
                band.Columns(key).CellAppearance.TextHAlign = alineacion
            End If
        Next
    End Sub

    Private Shared Sub PintarCelda(celda As UltraGridCell, fondo As Color, texto As Color)
        celda.Appearance.BackColor = fondo
        celda.Appearance.ForeColor = texto
        celda.Appearance.FontData.Bold = DefaultableBoolean.True
    End Sub
#End Region

#Region "Utilitarios de datos"
    Private Shared Function PrimeraFila(dt As DataTable) As DataRow
        If dt Is Nothing OrElse dt.Rows.Count = 0 Then Return Nothing
        Return dt.Rows(0)
    End Function

    ''' <summary>Valor de una columna por nombre; DBNull si la columna no existe.</summary>
    Private Shared Function Valor(fila As DataRow, columna As String) As Object
        If fila Is Nothing OrElse Not fila.Table.Columns.Contains(columna) Then Return DBNull.Value
        Return fila(columna)
    End Function

    Private Shared Function Dec(fila As DataRow, columna As String) As Decimal?
        Dim v As Object = Valor(fila, columna)
        If v Is Nothing OrElse IsDBNull(v) Then Return Nothing
        Return Convert.ToDecimal(v)
    End Function

    Private Shared Function TextoMonto(valor As Decimal?) As String
        If Not valor.HasValue Then Return "-"
        Return "S/ " & valor.Value.ToString(FMT_MONTO)
    End Function

    Private Shared Function TextoFecha(valor As Object) As String
        If valor Is Nothing OrElse IsDBNull(valor) Then Return "- / - / -"
        Return Convert.ToDateTime(valor).ToString("dd/MM/yyyy")
    End Function

    Private Shared Function TextoValor(valor As Object) As String
        If valor Is Nothing OrElse IsDBNull(valor) Then Return "-"
        Return valor.ToString()
    End Function

    Private Shared Function TextoNumero(valor As Object) As String
        If valor Is Nothing OrElse IsDBNull(valor) Then Return "-"
        Return Convert.ToDecimal(valor).ToString("#,##0")
    End Function
#End Region

#Region "Barra de opciones"
    Private Sub BtnExportar_Click(sender As Object, e As EventArgs) Handles BtnExportar.Click
        Try
            If TabResultados.SelectedTab Is TabProductos Then
                clsBasicas.ExportarExcel("GASTOS-VETERINARIOS-CAMPANA-" & idCampaña & "-", dtgProductos)
            Else
                msj_advert("Seleccione una pestaña con tabla para exportar.")
            End If
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub BtnComoSeCalcula_Click(sender As Object, e As EventArgs) Handles BtnComoSeCalcula.Click
        TabResultados.SelectedTab = TabGuia
    End Sub

    Private Sub BtnVacGestantes_Click(sender As Object, e As EventArgs) Handles BtnVacGestantes.Click
        Try
            Dim frm As New FrmRptCostoxKiloDetalleF3 With {
                .idDetalle = "RP7",
                .idCampaña = idCampaña
            }
            frm.ShowDialog()
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub BtnCerrar_Click(sender As Object, e As EventArgs) Handles BtnCerrar.Click
        Dispose()
    End Sub
#End Region
End Class
