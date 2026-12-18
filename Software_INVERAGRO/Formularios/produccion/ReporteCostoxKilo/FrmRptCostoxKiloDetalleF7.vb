Imports System.ComponentModel
Imports System.Globalization
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

''' <summary>
''' Detalle del costo de vacuna parvo (RP13) - etapa de maternidad.
''' Consume el PA w_pa_detalle_parvo_maternidad (vía Cn_CostoxKiloLechonRP13Detallado).
''' El cálculo lo hace el PA; aquí solo se muestra y se explica al usuario.
'''
''' Result sets que devuelve el PA (se leen SIEMPRE por nombre de columna):
'''   0 Línea de tiempo (1 fila)
'''   1 Costo por vacunación
'''   2 Lotes y animales de cada vacunación (se une al 1 para mostrar una sola tabla)
'''   3 Totales (1 fila)
''' </summary>
Public Class FrmRptCostoxKiloDetalleF7
    Dim cn As New cnControlAnimal
    Dim ds As New DataSet
    Public idDetalle As String
    Public idCampaña As Integer

    Private ReadOnly colorVerdeOscuro As Color = Color.FromArgb(38, 64, 49)
    Private ReadOnly colorVerdeBarra As Color = Color.FromArgb(54, 89, 60)
    Private ReadOnly colorFondoAviso As Color = Color.FromArgb(255, 235, 156)
    Private ReadOnly colorTextoAviso As Color = Color.FromArgb(127, 96, 0)
    Private ReadOnly colorFondoAlerta As Color = Color.FromArgb(255, 199, 206)
    Private ReadOnly colorTextoAlerta As Color = Color.FromArgb(156, 0, 6)

    Private Const FMT_MONTO As String = "#,##0.00"
    Private Const FMT_PRECIO As String = "#,##0.0000"

    ' Nombres de columna del result set 1
    Private Const COL_ID As String = "idControlTratamiento"
    Private Const COL_PRODUCTO As String = "Producto"
    Private Const COL_CANTIDAD As String = "Cantidad Total"
    Private Const COL_UNIDAD As String = "U.M."
    Private Const COL_PRECIO As String = "Precio Producto"
    Private Const COL_COSTO As String = "Costo Control"
    ' Columnas que agrega el formulario (solo para mostrar)
    Private Const COL_FECHA As String = "Fecha"
    Private Const COL_LOTE As String = "Lote"
    Private Const COL_ANIMALES As String = "Animales"
    Private Const COL_CALCULO As String = "Cálculo"
    Private Const COL_OBSERVACION As String = "Observación"

    Private Const NO_SUMA As String = "NO SUMA: "

    ' Tarjetas (se crean en tiempo de ejecución)
    Private lblTarjetaRango, lblTarjetaLotes As Label
    ' Desglose
    Private lblDesgloseCosto, lblDesgloseDestetados, lblDesgloseLechon As Label

#Region "Carga"
    Private Sub FrmRptCostoxKiloDetalleF7_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            clsBasicas.Formato_Tablas_Grid(dtgVacunaciones)

            lblTarjetaRango = CrearTarjeta("Rango de parto a destete", 240,
                                           "Desde el primer parto hasta el último destete de los lotes de la campaña." & vbCrLf &
                                           "De este rango se toman las vacunaciones y el precio de la vacuna.", True)
            lblTarjetaLotes = CrearTarjeta("Lotes de la campaña", 520, "Solo se toman las vacunaciones aplicadas a estos lotes.", False)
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
        e.Result = cn.Cn_CostoxKiloLechonRP13Detallado(obj).Copy
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        DesbloquearControladores()
        Try
            If e.Error IsNot Nothing Then
                msj_advert("No se pudo cargar el costo de vacuna parvo." & vbCrLf & e.Error.Message)
                Return
            End If
            If e.Cancelled Then Return

            ds = CType(e.Result, DataSet)
            If ds Is Nothing OrElse ds.Tables.Count < 4 Then
                msj_advert("El procedimiento no devolvió la información esperada para esta campaña.")
                Return
            End If
            MostrarResultado(ds)
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub MostrarResultado(datos As DataSet)
        Dim dtVacunaciones As DataTable = datos.Tables(1)
        PrepararVacunaciones(dtVacunaciones, datos.Tables(2))

        MostrarCabecera(PrimeraFila(datos.Tables(0)))
        MostrarTotales(PrimeraFila(datos.Tables(0)), PrimeraFila(datos.Tables(3)), dtVacunaciones, datos.Tables(2))

        dtgVacunaciones.DataSource = dtVacunaciones
        TabVacunaciones.Text = "Vacunaciones (" & dtVacunaciones.Rows.Count & ")"
    End Sub

    Private Sub LimpiarResultados()
        LblSubtitulo.Text = "Campaña N° " & idCampaña & "  ·  Cargando..."
        For Each lbl As Label In {lblTarjetaRango, lblTarjetaLotes, lblDesgloseCosto, lblDesgloseDestetados, lblDesgloseLechon}
            If lbl IsNot Nothing Then lbl.Text = "-"
        Next
        LblCostoLechon.Text = "-"
        LblCostoLechonNota.Text = ""
        LblNota.Text = ""
        LblNota.ForeColor = Color.Gray
        PnlCostoLechon.BackColor = colorVerdeBarra

        dtgVacunaciones.DataSource = Nothing
        TabVacunaciones.Text = "Vacunaciones"
    End Sub

    ''' <summary>
    ''' Completa cada vacunación con sus lotes y animales, la cuenta de su costo y un aviso si algo falta.
    ''' Usa los valores que devolvió el PA; no recalcula nada.
    ''' </summary>
    Private Shared Sub PrepararVacunaciones(dt As DataTable, dtLotes As DataTable)
        dt.Columns.Add(COL_FECHA, GetType(Date))
        dt.Columns.Add(COL_LOTE, GetType(String))
        dt.Columns.Add(COL_ANIMALES, GetType(Decimal))
        dt.Columns.Add(COL_CALCULO, GetType(String))
        dt.Columns.Add(COL_OBSERVACION, GetType(String))

        For Each fila As DataRow In dt.Rows
            Dim f As Date
            If Date.TryParseExact(Convert.ToString(Valor(fila, "Fecha Control")), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, f) Then
                fila(COL_FECHA) = f
            End If

            ' Lotes y animales (una vacunación puede tener más de un lote)
            Dim lotes As New List(Of String)
            Dim animales As Decimal = 0D
            For Each lote As DataRow In dtLotes.Rows
                If Convert.ToString(Valor(lote, "idVacunacionTratamiento")) = Convert.ToString(Valor(fila, COL_ID)) Then
                    Dim nombre As String = TextoValor(Valor(lote, "Lote"))
                    If Not lotes.Contains(nombre) Then lotes.Add(nombre)
                    animales += If(Dec(lote, "Num Animales"), 0D)
                End If
            Next
            fila(COL_LOTE) = String.Join(", ", lotes)
            fila(COL_ANIMALES) = animales

            ' Cuenta del costo
            Dim precio As Decimal = If(Dec(fila, COL_PRECIO), 0D)
            Dim cantidad As Decimal = If(Dec(fila, COL_CANTIDAD), 0D)
            Dim dosisFrasco As Decimal = If(Dec(fila, "Num Dosis"), 0D)
            Dim mlFrasco As Decimal = If(Dec(fila, "Ml"), 0D)
            Dim unidad As String = Convert.ToString(Valor(fila, COL_UNIDAD)).Trim().ToUpper()
            Select Case unidad
                Case "DOSIS"
                    fila(COL_CALCULO) = TextoMonto(precio) & " ÷ " & TextoCantidad(dosisFrasco) & " dosis por frasco × " & TextoCantidad(cantidad) & " dosis"
                Case "MILILITROS"
                    fila(COL_CALCULO) = TextoMonto(precio) & " ÷ " & TextoCantidad(mlFrasco) & " ml por frasco × " & TextoCantidad(cantidad) & " ml"
                Case "FRASCO"
                    fila(COL_CALCULO) = TextoMonto(precio) & " × " & TextoCantidad(cantidad) & " frascos"
                Case Else
                    fila(COL_CALCULO) = "-"
            End Select

            ' Aviso
            If precio <= 0 Then
                fila(COL_OBSERVACION) = NO_SUMA & "vacuna sin precio en el rango"
            ElseIf unidad = "DOSIS" AndAlso dosisFrasco <= 0 Then
                fila(COL_OBSERVACION) = NO_SUMA & "la vacuna no tiene dosis por frasco"
            ElseIf unidad = "MILILITROS" AndAlso mlFrasco <= 0 Then
                fila(COL_OBSERVACION) = NO_SUMA & "la vacuna no tiene ml por frasco"
            ElseIf unidad <> "DOSIS" AndAlso unidad <> "MILILITROS" AndAlso unidad <> "FRASCO" Then
                fila(COL_OBSERVACION) = NO_SUMA & "unidad de medida no reconocida"
            ElseIf unidad = "DOSIS" AndAlso animales > cantidad Then
                fila(COL_OBSERVACION) = "Revisar: " & TextoCantidad(animales) & " animales con " & TextoCantidad(cantidad) & " dosis"
            Else
                fila(COL_OBSERVACION) = ""
            End If
        Next
    End Sub
#End Region

#Region "Cabecera y resultado"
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
        Dim tlp As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 3, .RowCount = 3, .BackColor = Color.White}
        tlp.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(SizeType.Absolute, 28))
        tlp.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(SizeType.Percent, 100))
        tlp.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(SizeType.Absolute, 190))
        For i As Integer = 0 To 2
            tlp.RowStyles.Add(New System.Windows.Forms.RowStyle(SizeType.Absolute, 24))
        Next

        lblDesgloseCosto = AgregarFilaDesglose(tlp, 0, "", "Costo de las vacunaciones de parvo", False, Color.Empty,
                                               "Suma del costo de las vacunaciones de la tabla.")
        lblDesgloseDestetados = AgregarFilaDesglose(tlp, 1, "÷", "Lechones destetados de la campaña", False, Color.Empty,
                                                    "Machos y hembras destetados en los lotes de la campaña.")
        lblDesgloseLechon = AgregarFilaDesglose(tlp, 2, "=", "COSTO DE PARVO POR LECHÓN", True, Color.FromArgb(226, 242, 167),
                                                "Resultado final: Costo de las vacunaciones / Lechones destetados.")
        PnlDesglose.Controls.Add(tlp)
        tlp.BringToFront() ' para que el Fill respete la nota inferior
    End Sub

    Private Function AgregarFilaDesglose(tlp As TableLayoutPanel, fila As Integer, operador As String, concepto As String,
                                         negrita As Boolean, fondo As Color, ayuda As String) As Label
        Dim estilo As FontStyle = If(negrita, FontStyle.Bold, FontStyle.Regular)
        Dim lblOp As New Label With {.Text = operador, .Dock = DockStyle.Fill, .TextAlign = ContentAlignment.MiddleCenter,
                                     .Font = New Font("Verdana", 10.0!, FontStyle.Bold), .ForeColor = Color.DimGray, .Margin = New Padding(0)}
        Dim lblConcepto As New Label With {.Text = concepto, .Dock = DockStyle.Fill, .TextAlign = ContentAlignment.MiddleLeft,
                                           .Font = New Font("Verdana", 8.25!, estilo), .ForeColor = colorVerdeOscuro, .Margin = New Padding(0), .AutoEllipsis = True}
        Dim lblValor As New Label With {.Text = "-", .Dock = DockStyle.Fill, .TextAlign = ContentAlignment.MiddleRight,
                                        .Font = New Font("Verdana", If(negrita, 9.75!, 8.25!), estilo), .ForeColor = Color.Black, .Margin = New Padding(0),
                                        .Padding = New Padding(0, 0, 6, 0)}
        Dim col As Integer = 0
        For Each lbl As Label In {lblOp, lblConcepto, lblValor}
            If Not fondo.IsEmpty Then lbl.BackColor = fondo
            ToolTip1.SetToolTip(lbl, ayuda)
            tlp.Controls.Add(lbl, col, fila)
            col += 1
        Next
        Return lblValor
    End Function

    Private Sub MostrarCabecera(rs0 As DataRow)
        ' El PA filtra entre el primer y el último control de PARTO o DESTETE de los lotes
        Dim inicio As Date? = Nothing
        Dim fin As Date? = Nothing
        For Each columna As String In {"Maternidad_Inicio", "Maternidad_Fin", "Destete_Inicio", "Destete_Fin"}
            Dim v As Object = Valor(rs0, columna)
            If IsDBNull(v) Then Continue For
            Dim fecha As Date = Convert.ToDateTime(v)
            If Not inicio.HasValue OrElse fecha < inicio.Value Then inicio = fecha
            If Not fin.HasValue OrElse fecha > fin.Value Then fin = fecha
        Next
        lblTarjetaRango.Text = TextoFecha(inicio) & "  -  " & TextoFecha(fin)
        lblTarjetaLotes.Text = TextoValor(Valor(rs0, "LotesInvolucrados"))

        Dim dias As String = ""
        If inicio.HasValue AndAlso fin.HasValue Then dias = " (" & (CInt((fin.Value - inicio.Value).TotalDays) + 1) & " días)"
        LblSubtitulo.Text = "Campaña N° " & idCampaña & "   ·   Vacunaciones del " & TextoFecha(inicio) & " al " & TextoFecha(fin) & dias
    End Sub

    Private Sub MostrarTotales(rs0 As DataRow, rs3 As DataRow, dtVacunaciones As DataTable, dtLotes As DataTable)
        Dim costo As Decimal = If(Dec(rs3, "SubtotalParvo"), 0D)
        Dim destetados As Decimal = If(Dec(rs3, "TotalDestetados"), 0D)
        Dim costoLechon As Decimal = If(Dec(rs3, "CostoXLechon_RP13"), 0D)

        lblDesgloseCosto.Text = TextoMonto(costo)
        lblDesgloseDestetados.Text = destetados.ToString("#,##0")

        If costo > 0 AndAlso destetados > 0 Then
            lblDesgloseLechon.Text = TextoPrecio(costoLechon)
            LblCostoLechon.Text = TextoPrecio(costoLechon)
            LblCostoLechonNota.Text = TextoMonto(costo) & "  ÷  " & destetados.ToString("#,##0") & " lechones destetados"
        Else
            PnlCostoLechon.BackColor = Color.FromArgb(150, 90, 30)
            lblDesgloseLechon.Text = "No se puede calcular"
            LblCostoLechon.Text = "Sin dato"
            LblCostoLechonNota.Text = If(destetados <= 0, "No hay lechones destetados en los lotes de la campaña.",
                                                          "No hay vacunaciones de parvo con costo en el rango.")
        End If

        Dim noSuman As Integer = 0
        For Each fila As DataRow In dtVacunaciones.Rows
            If Convert.ToString(fila(COL_OBSERVACION)).StartsWith(NO_SUMA) Then noSuman += 1
        Next

        Dim sinVacuna As List(Of String) = LotesSinVacunacion(rs0, dtLotes)
        Dim nota As String = dtVacunaciones.Rows.Count & " vacunaciones en el rango."
        LblNota.ForeColor = Color.Gray
        If noSuman > 0 Then
            LblNota.ForeColor = colorTextoAlerta
            nota &= "  ATENCIÓN, " & noSuman & " NO suman al costo: ver filas en rojo."
        End If
        If sinVacuna.Count > 0 AndAlso dtVacunaciones.Rows.Count > 0 Then
            LblNota.ForeColor = colorTextoAlerta
            nota &= "  REVISAR: sin vacuna parvo registrada en el rango: " & String.Join(", ", sinVacuna) & "."
        End If
        LblNota.Text = nota
    End Sub

    ''' <summary>Lotes de la campaña que no aparecen en ninguna vacunación (el PA los escribe "LOTE9" y "LOTE 9").</summary>
    Private Shared Function LotesSinVacunacion(rs0 As DataRow, dtLotes As DataTable) As List(Of String)
        Dim vacunados As New HashSet(Of String)
        For Each fila As DataRow In dtLotes.Rows
            vacunados.Add(Convert.ToString(Valor(fila, "Lote")).Replace(" ", ""))
        Next
        Dim faltan As New List(Of String)
        For Each lote As String In Convert.ToString(Valor(rs0, "LotesInvolucrados")).Split(","c)
            Dim nombre As String = lote.Replace(" ", "")
            If nombre <> "" AndAlso Not vacunados.Contains(nombre) Then faltan.Add(nombre.Replace("LOTE", "LOTE "))
        Next
        Return faltan
    End Function
#End Region

#Region "Grilla"
    Private Sub dtgVacunaciones_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgVacunaciones.InitializeLayout
        Try
            Dim band As UltraGridBand = e.Layout.Bands(0)
            OcultarColumnas(band, COL_ID, "Fecha Control", COL_UNIDAD, "Num Dosis", "Ml", COL_PRECIO, "EstadoEnCalculo")
            OrdenarColumnas(band, COL_FECHA, COL_LOTE, COL_PRODUCTO, COL_ANIMALES, COL_CANTIDAD, COL_CALCULO, COL_COSTO, COL_OBSERVACION)
            Titulo(band, COL_PRODUCTO, "Vacuna")
            Titulo(band, COL_CANTIDAD, "Cantidad aplicada")
            Titulo(band, COL_COSTO, "Costo")
            FormatoColumnas(band, "dd/MM/yyyy", HAlign.Center, COL_FECHA)
            FormatoColumnas(band, "#,##0.##", HAlign.Right, COL_ANIMALES, COL_CANTIDAD)
            FormatoColumnas(band, FMT_MONTO, HAlign.Right, COL_COSTO)
            Ancho(band, COL_FECHA, 90)
            Ancho(band, COL_LOTE, 90)
            Ancho(band, COL_PRODUCTO, 290)
            Ancho(band, COL_ANIMALES, 80)
            Ancho(band, COL_CANTIDAD, 120)
            Ancho(band, COL_CALCULO, 300)
            Ancho(band, COL_COSTO, 90)
            Ancho(band, COL_OBSERVACION, 250)
            If band.Columns.Exists(COL_COSTO) Then band.Columns(COL_COSTO).CellAppearance.FontData.Bold = DefaultableBoolean.True
            If band.Columns.Exists(COL_OBSERVACION) Then
                Dim hayAvisos As Boolean = False
                For Each fila As UltraGridRow In dtgVacunaciones.Rows
                    If Convert.ToString(fila.Cells(COL_OBSERVACION).Value) <> "" Then hayAvisos = True
                Next
                band.Columns(COL_OBSERVACION).Hidden = Not hayAvisos
            End If
            AplicarAyudaColumnas(band)

            If dtgVacunaciones.Rows.Count > 0 AndAlso band.Columns.Exists(COL_LOTE) Then
                clsBasicas.Totales_Formato(dtgVacunaciones, e, band.Columns(COL_LOTE).Index)
                AgregarSuma(band, COL_COSTO, FMT_MONTO)
                e.Layout.Override.SummaryValueAppearance.TextHAlign = HAlign.Right
            End If
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub dtgVacunaciones_InitializeRow(sender As Object, e As InitializeRowEventArgs) Handles dtgVacunaciones.InitializeRow
        If Not e.Row.Cells.Exists(COL_OBSERVACION) Then Return
        Dim celda As UltraGridCell = e.Row.Cells(COL_OBSERVACION)
        Dim aviso As String = Convert.ToString(celda.Value)
        If aviso.StartsWith(NO_SUMA) Then
            e.Row.Appearance.BackColor = colorFondoAlerta
            e.Row.Appearance.ForeColor = colorTextoAlerta
        ElseIf aviso <> "" Then
            celda.Appearance.BackColor = colorFondoAviso
            celda.Appearance.ForeColor = colorTextoAviso
        End If
    End Sub
#End Region

#Region "Guía: ¿Cómo se calcula?"
    Private Sub ConstruirGuia()
        RtbGuia.Clear()
        GuiaTitulo("¿QUÉ MUESTRA ESTE REPORTE?")
        GuiaTexto("Cuánto costó la vacuna parvo aplicada en Maternidad por cada lechón destetado de la campaña.")

        GuiaTitulo("1. QUÉ VACUNACIONES ENTRAN")
        GuiaItem("Vacunaciones APLICADAS en el área Maternidad con la vacuna ERYSENG PARVOLEPTO.")
        GuiaItem("Aplicadas a lotes de la campaña, entre el primer parto y el último destete.")

        GuiaTitulo("2. COSTO DE CADA VACUNACIÓN")
        GuiaTexto("Se usa el precio promedio del frasco en ese mismo rango y la unidad con que se registró:")
        GuiaFormula("Por dosis:      Precio ÷ dosis por frasco × dosis aplicadas")
        GuiaFormula("Por mililitros: Precio ÷ ml por frasco × ml aplicados")
        GuiaFormula("Por frasco:     Precio × frascos aplicados")

        GuiaTitulo("3. RESULTADO")
        GuiaFormula("Costo por lechón = Suma del costo de las vacunaciones / Lechones destetados")

        GuiaTitulo("CASOS QUE SE PUEDEN PRESENTAR")
        GuiaItem("Vacuna sin precio, o sin dosis o ml por frasco en su ficha (rojo): NO suma y el costo sale menor al real.")
        GuiaItem("Más animales que dosis (amarillo): revise el registro. No cambia el costo, que sale de las dosis.")
        GuiaItem("Lote sin vacunación registrada: sus lechones igual cuentan en la división y el costo sale menor.")
        GuiaItem("Vacunación compartida con un lote de otra campaña: se cuenta completa, no solo la parte de esta campaña.")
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
        {COL_FECHA, "Fecha de la vacunación."},
        {COL_LOTE, "Lote de la campaña al que se aplicó."},
        {COL_PRODUCTO, "Vacuna aplicada."},
        {COL_ANIMALES, "Animales vacunados según el registro. Es informativo: el costo sale de la cantidad aplicada."},
        {COL_CANTIDAD, "Cantidad aplicada, en la unidad que se ve en la columna Cálculo."},
        {COL_CALCULO, "Cuenta con la que se obtiene el costo de la fila."},
        {COL_COSTO, "Costo de esta vacunación."},
        {COL_OBSERVACION, "Dato que falta o que conviene revisar."}
    }

    Private Shared Sub Ancho(band As UltraGridBand, key As String, pixeles As Integer)
        If band.Columns.Exists(key) Then band.Columns(key).Width = pixeles
    End Sub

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

    Private Shared Function TextoMonto(valor As Decimal) As String
        Return "S/ " & valor.ToString(FMT_MONTO)
    End Function

    Private Shared Function TextoPrecio(valor As Decimal) As String
        Return "S/ " & valor.ToString(FMT_PRECIO)
    End Function

    Private Shared Function TextoValor(valor As Object) As String
        If valor Is Nothing OrElse IsDBNull(valor) Then Return "-"
        Return valor.ToString()
    End Function

    Private Shared Function TextoFecha(valor As Date?) As String
        If Not valor.HasValue Then Return "- / - / -"
        Return valor.Value.ToString("dd/MM/yyyy")
    End Function

    Private Shared Function TextoCantidad(valor As Decimal) As String
        Return valor.ToString("#,##0.##")
    End Function
#End Region

#Region "Barra de opciones"
    Private Sub BtnExportar_Click(sender As Object, e As EventArgs) Handles BtnExportar.Click
        Try
            If TabResultados.SelectedTab Is TabVacunaciones Then
                clsBasicas.ExportarExcel("VACUNA-PARVO-CAMPANA-" & idCampaña & "-", dtgVacunaciones)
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

    Private Sub BtnCerrar_Click(sender As Object, e As EventArgs) Handles BtnCerrar.Click
        Dispose()
    End Sub
#End Region
End Class
