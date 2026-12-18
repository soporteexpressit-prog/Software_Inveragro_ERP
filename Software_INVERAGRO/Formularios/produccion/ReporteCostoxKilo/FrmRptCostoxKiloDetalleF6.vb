Imports System.ComponentModel
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

''' <summary>
''' Detalle del costo de alimento lactancia (RP12) - etapa de maternidad.
''' Consume el PA w_pa_detalle_alimento_lactacion (vía Cn_CostoxKiloLechonRP12Detallado).
''' El cálculo lo hace el PA; aquí solo se muestra y se explica al usuario.
'''
''' Result sets que devuelve el PA (se leen SIEMPRE por nombre de columna):
'''   0 Línea de tiempo (1 fila): solo se usan los lotes; las fechas no intervienen en el cálculo
'''   1 Detalle por lote
'''   2 Resumen global (1 fila)
''' </summary>
Public Class FrmRptCostoxKiloDetalleF6
    Dim cn As New cnControlAnimal
    Dim ds As New DataSet
    Public idDetalle As String
    Public idCampaña As Integer

    Private ReadOnly colorVerdeOscuro As Color = Color.FromArgb(38, 64, 49)
    Private ReadOnly colorVerdeBarra As Color = Color.FromArgb(54, 89, 60)
    Private ReadOnly colorFondoAlerta As Color = Color.FromArgb(255, 199, 206)
    Private ReadOnly colorTextoAlerta As Color = Color.FromArgb(156, 0, 6)

    Private Const FMT_MONTO As String = "#,##0.00"
    Private Const FMT_PRECIO As String = "#,##0.0000"

    ' Nombres de columna del result set 1
    Private Const COL_LOTE As String = "Lote"
    Private Const COL_KILOS As String = "Lacta (kg)"
    Private Const COL_PRECIO As String = "Precio x Kilo"
    Private Const COL_COSTO As String = "Costo Total Lote (S/)"
    Private Const COL_DESTETADOS As String = "Lechones Destetados"
    Private Const COL_COSTO_LECHON As String = "Costo x Lechón"
    Private Const COL_CORREGIR As String = "Corregir Costo"
    ' Columna que agrega el formulario; solo se ve si algún lote tiene un dato faltante
    Private Const COL_OBSERVACION As String = "Observación"

    ' Tarjeta (se crea en tiempo de ejecución)
    Private lblTarjetaLotes As Label
    ' Desglose
    Private lblDesgloseKilos, lblDesglosePrecio, lblDesgloseCosto, lblDesgloseDestetados, lblDesgloseLechon As Label

#Region "Carga"
    Private Sub FrmRptCostoxKiloDetalleF6_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            clsBasicas.Formato_Tablas_Grid(dtgLotes)

            lblTarjetaLotes = CrearTarjeta("Lotes de la campaña", 620, "Se toma el alimento LACTA entregado a estos lotes y sus lechones destetados.", True)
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
        e.Result = cn.Cn_CostoxKiloLechonRP12Detallado(obj).Copy
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        DesbloquearControladores()
        Try
            If e.Error IsNot Nothing Then
                msj_advert("No se pudo cargar el costo de alimento lactancia." & vbCrLf & e.Error.Message)
                Return
            End If
            If e.Cancelled Then Return

            ds = CType(e.Result, DataSet)
            If ds Is Nothing OrElse ds.Tables.Count < 3 Then
                msj_advert("El procedimiento no devolvió la información esperada para esta campaña.")
                Return
            End If
            MostrarResultado(ds)
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub MostrarResultado(datos As DataSet)
        Dim dtLotes As DataTable = datos.Tables(1)
        PrepararLotes(dtLotes)

        lblTarjetaLotes.Text = TextoValor(Valor(PrimeraFila(datos.Tables(0)), "LotesInvolucrados"))
        LblSubtitulo.Text = "Campaña N° " & idCampaña & "   ·   " & dtLotes.Rows.Count & " lotes   ·   Alimento LACTA"
        MostrarTotales(PrimeraFila(datos.Tables(2)), dtLotes)

        dtgLotes.DataSource = dtLotes
        TabLotes.Text = "Costo por lote (" & dtLotes.Rows.Count & ")"
    End Sub

    Private Sub LimpiarResultados()
        LblSubtitulo.Text = "Campaña N° " & idCampaña & "  ·  Cargando..."
        For Each lbl As Label In {lblTarjetaLotes, lblDesgloseKilos, lblDesglosePrecio, lblDesgloseCosto, lblDesgloseDestetados, lblDesgloseLechon}
            If lbl IsNot Nothing Then lbl.Text = "-"
        Next
        LblCostoLechon.Text = "-"
        LblCostoLechonNota.Text = ""
        LblNota.Text = ""
        LblNota.ForeColor = Color.Gray
        PnlCostoLechon.BackColor = colorVerdeBarra

        dtgLotes.DataSource = Nothing
        TabLotes.Text = "Costo por lote"
    End Sub

    ''' <summary>Texto del botón y aviso de datos faltantes por lote (no recalcula nada).</summary>
    Private Shared Sub PrepararLotes(dt As DataTable)
        If Not dt.Columns.Contains(COL_OBSERVACION) Then dt.Columns.Add(COL_OBSERVACION, GetType(String))
        For Each fila As DataRow In dt.Rows
            If dt.Columns.Contains(COL_CORREGIR) Then fila(COL_CORREGIR) = "Corregir"
            If If(Dec(fila, COL_KILOS), 0D) <= 0 Then
                fila(COL_OBSERVACION) = "Sin alimento LACTA registrado"
            ElseIf If(Dec(fila, COL_PRECIO), 0D) <= 0 Then
                fila(COL_OBSERVACION) = "Alimento sin precio"
            ElseIf If(Dec(fila, COL_DESTETADOS), 0D) <= 0 Then
                fila(COL_OBSERVACION) = "Sin lechones destetados"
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
        Dim tlp As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 3, .RowCount = 5, .BackColor = Color.White}
        tlp.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(SizeType.Absolute, 28))
        tlp.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(SizeType.Percent, 100))
        tlp.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(SizeType.Absolute, 190))
        For i As Integer = 0 To 4
            tlp.RowStyles.Add(New System.Windows.Forms.RowStyle(SizeType.Absolute, 24))
        Next

        lblDesgloseKilos = AgregarFilaDesglose(tlp, 0, "", "Alimento LACTA entregado a los lotes (kg)", False, Color.Empty,
                                               "Suma de los kilos de LACTA entregados a los lotes de la campaña.")
        lblDesglosePrecio = AgregarFilaDesglose(tlp, 1, "×", "Precio promedio por kilo  (promedio de los precios de los lotes)", False, Color.Empty,
                                                "Se suman los precios por kilo de los lotes y se divide entre la cantidad de lotes." & vbCrLf &
                                                "Se muestra con 4 decimales, pero el cálculo usa todos.")
        lblDesgloseCosto = AgregarFilaDesglose(tlp, 2, "=", "Costo total del alimento", False, Color.Empty,
                                               "Kilos totales × Precio promedio por kilo.")
        lblDesgloseDestetados = AgregarFilaDesglose(tlp, 3, "÷", "Lechones destetados de la campaña", False, Color.Empty,
                                                    "Machos y hembras destetados en los lotes de la campaña.")
        lblDesgloseLechon = AgregarFilaDesglose(tlp, 4, "=", "COSTO DE LACTA POR LECHÓN", True, Color.FromArgb(226, 242, 167),
                                                "Resultado final: Costo total del alimento / Lechones destetados.")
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

    Private Sub MostrarTotales(rs2 As DataRow, dtLotes As DataTable)
        Dim kilos As Decimal = If(Dec(rs2, "Total Lacta (kg)"), 0D)
        Dim precio As Decimal = If(Dec(rs2, "Precio x Kilo Promedio"), 0D)
        Dim costo As Decimal = If(Dec(rs2, "Costo Total Global (S/)"), 0D)
        Dim destetados As Decimal = If(Dec(rs2, "Total Destetados"), 0D)
        Dim costoLechon As Decimal = If(Dec(rs2, "Costo x Lechón Global"), 0D)

        lblDesgloseKilos.Text = kilos.ToString(FMT_MONTO) & " kg"
        lblDesglosePrecio.Text = TextoPrecio(precio)
        lblDesgloseCosto.Text = TextoMonto(costo)
        lblDesgloseDestetados.Text = destetados.ToString("#,##0")

        If destetados > 0 AndAlso costo > 0 Then
            lblDesgloseLechon.Text = TextoPrecio(costoLechon)
            LblCostoLechon.Text = TextoPrecio(costoLechon)
            LblCostoLechonNota.Text = TextoMonto(costo) & "  ÷  " & destetados.ToString("#,##0") & " lechones destetados"
        Else
            PnlCostoLechon.BackColor = Color.FromArgb(150, 90, 30)
            lblDesgloseLechon.Text = "No se puede calcular"
            LblCostoLechon.Text = "Sin dato"
            LblCostoLechonNota.Text = If(destetados <= 0, "No hay lechones destetados en los lotes de la campaña.",
                                                          "No hay alimento LACTA con precio en los lotes de la campaña.")
        End If

        ' La suma de la tabla no tiene por qué dar el costo total: el PA usa el promedio simple de precios
        Dim sumaLotes As Decimal = 0D
        Dim avisos As New List(Of String)
        For Each fila As DataRow In dtLotes.Rows
            sumaLotes += If(Dec(fila, COL_COSTO), 0D)
            Dim obs As String = Convert.ToString(fila(COL_OBSERVACION))
            If obs <> "" Then avisos.Add(TextoValor(Valor(fila, COL_LOTE)) & " (" & obs.ToLower() & ")")
        Next

        Dim nota As String = ""
        If Math.Abs(costo - sumaLotes) >= 1D Then
            nota = "Sumando lote por lote el costo es " & TextoMonto(sumaLotes) & ". No es igual porque aquí se usa el precio promedio de los lotes, no el de cada uno."
        End If
        LblNota.ForeColor = Color.Gray
        If avisos.Count > 0 Then
            LblNota.ForeColor = colorTextoAlerta
            nota = "ATENCIÓN, faltan datos en: " & String.Join(", ", avisos) & ". El resultado puede no ser correcto.  " & nota
        End If
        LblNota.Text = nota
    End Sub
#End Region

#Region "Grilla"
    Private Sub dtgLotes_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgLotes.InitializeLayout
        Try
            Dim band As UltraGridBand = e.Layout.Bands(0)
            OcultarColumnas(band, "idLote", "idProducto")
            OrdenarColumnas(band, COL_LOTE, COL_KILOS, COL_PRECIO, COL_COSTO, COL_DESTETADOS, COL_COSTO_LECHON, COL_OBSERVACION, COL_CORREGIR)
            Titulo(band, COL_PRECIO, "Precio por kilo")
            Titulo(band, COL_COSTO, "Costo del lote")
            Titulo(band, COL_DESTETADOS, "Lechones destetados")
            Titulo(band, COL_COSTO_LECHON, "Costo por lechón")
            Titulo(band, COL_CORREGIR, "Corregir precio")
            FormatoColumnas(band, FMT_MONTO, HAlign.Right, COL_KILOS, COL_COSTO)
            FormatoColumnas(band, FMT_PRECIO, HAlign.Right, COL_PRECIO, COL_COSTO_LECHON)
            FormatoColumnas(band, "#,##0", HAlign.Right, COL_DESTETADOS)
            FormatoColumnas(band, Nothing, HAlign.Center, COL_CORREGIR)
            If band.Columns.Exists(COL_COSTO_LECHON) Then band.Columns(COL_COSTO_LECHON).CellAppearance.FontData.Bold = DefaultableBoolean.True
            If band.Columns.Exists(COL_CORREGIR) Then
                band.Columns(COL_CORREGIR).Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
                band.Columns(COL_CORREGIR).ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
            End If
            If band.Columns.Exists(COL_OBSERVACION) Then
                Dim hayAvisos As Boolean = False
                For Each fila As UltraGridRow In dtgLotes.Rows
                    If Convert.ToString(fila.Cells(COL_OBSERVACION).Value) <> "" Then hayAvisos = True
                Next
                band.Columns(COL_OBSERVACION).Hidden = Not hayAvisos
                band.Columns(COL_OBSERVACION).Width = 220
            End If
            AplicarAyudaColumnas(band)

            If dtgLotes.Rows.Count > 0 AndAlso band.Columns.Exists(COL_LOTE) Then
                clsBasicas.Totales_Formato(dtgLotes, e, band.Columns(COL_LOTE).Index)
                AgregarSuma(band, COL_KILOS, FMT_MONTO)
                AgregarSuma(band, COL_COSTO, FMT_MONTO)
                AgregarSuma(band, COL_DESTETADOS, "#,##0")
                e.Layout.Override.SummaryValueAppearance.TextHAlign = HAlign.Right
            End If
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub dtgLotes_InitializeRow(sender As Object, e As InitializeRowEventArgs) Handles dtgLotes.InitializeRow
        If Not e.Row.Cells.Exists(COL_OBSERVACION) Then Return
        If Convert.ToString(e.Row.Cells(COL_OBSERVACION).Value) <> "" Then
            e.Row.Appearance.BackColor = colorFondoAlerta
            e.Row.Appearance.ForeColor = colorTextoAlerta
        End If
    End Sub

    Private Sub dtgLotes_ClickCellButton(sender As Object, e As CellEventArgs) Handles dtgLotes.ClickCellButton
        Try
            If e.Cell.Column.Key <> COL_CORREGIR Then Return
            Dim valLote As Object = e.Cell.Row.Cells("idLote").Value
            Dim valProducto As Object = e.Cell.Row.Cells("idProducto").Value

            If valLote Is Nothing OrElse IsDBNull(valLote) OrElse valProducto Is Nothing OrElse IsDBNull(valProducto) Then
                msj_advert("La fila seleccionada no tiene lote o producto asociado.")
                Return
            End If

            Dim frm As New FrmCorregirCostorRacion With {
                .idCampaña = idCampaña,
                .idLote = Convert.ToInt32(valLote),
                .idProducto = Convert.ToInt32(valProducto)
            }
            frm.ShowDialog()

            If frm.CostosActualizados Then Consultar()
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub
#End Region

#Region "Guía: ¿Cómo se calcula?"
    Private Sub ConstruirGuia()
        RtbGuia.Clear()
        GuiaTitulo("¿QUÉ MUESTRA ESTE REPORTE?")
        GuiaTexto("Cuánto costó el alimento LACTA por cada lechón destetado de la campaña.")

        GuiaTitulo("1. QUÉ ALIMENTO ENTRA")
        GuiaTexto("Todas las salidas activas de alimento LACTA entregadas a los lotes de la campaña. Se toman por lote, sin importar la fecha.")

        GuiaTitulo("2. COSTO DE CADA LOTE (tabla)")
        GuiaFormula("Costo del lote   = Kilos × Precio por kilo del lote")
        GuiaFormula("Costo por lechón = Costo del lote / Lechones destetados del lote")

        GuiaTitulo("3. RESULTADO DE LA CAMPAÑA")
        GuiaFormula("Precio promedio  = Suma de los precios de los lotes / Cantidad de lotes")
        GuiaFormula("Costo total      = Kilos de todos los lotes × Precio promedio")
        GuiaFormula("Costo por lechón = Costo total / Lechones destetados de la campaña")
        GuiaTexto("El costo total no es igual a la suma de la tabla porque usa el precio promedio: todos los lotes pesan lo mismo, aunque unos consuman más que otros.")

        GuiaTitulo("CASOS QUE SE PUEDEN PRESENTAR")
        GuiaItem("Precio de un lote equivocado: use el botón ""Corregir"" de su fila.")
        GuiaItem("Lote sin alimento o sin precio (rojo): cuenta como precio 0, baja el promedio y el costo sale menor al real.")
        GuiaItem("Lote sin lechones destetados (rojo): su alimento suma, pero no aporta lechones, y el costo por lechón sale mayor.")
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
        {COL_LOTE, "Lote de la campaña."},
        {COL_KILOS, "Kilos de alimento LACTA entregados al lote."},
        {COL_PRECIO, "Precio promedio por kilo del lote, según los kilos de cada entrega."},
        {COL_COSTO, "Kilos × Precio por kilo del lote."},
        {COL_DESTETADOS, "Machos y hembras destetados en el lote."},
        {COL_COSTO_LECHON, "Costo del lote / Lechones destetados del lote."},
        {COL_OBSERVACION, "Dato que falta en el lote y afecta el resultado."},
        {COL_CORREGIR, "Abre la ventana para corregir el costo del alimento de este lote."}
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
#End Region

#Region "Barra de opciones"
    Private Sub BtnExportar_Click(sender As Object, e As EventArgs) Handles BtnExportar.Click
        Try
            If TabResultados.SelectedTab Is TabLotes Then
                clsBasicas.ExportarExcel("ALIMENTO-LACTANCIA-CAMPANA-" & idCampaña & "-", dtgLotes)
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
