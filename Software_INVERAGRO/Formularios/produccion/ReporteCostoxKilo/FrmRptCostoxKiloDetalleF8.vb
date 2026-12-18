Imports System.ComponentModel
Imports System.Globalization
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

''' <summary>
''' Detalle del costo de regalías (RP14) - etapa de maternidad.
''' Consume el PA w_pa_detalle_regalias_maternidad (vía Cn_CostoxKiloLechonRP14Detallado).
''' El cálculo lo hace el PA; aquí solo se muestra y se explica al usuario.
'''
''' Result sets que devuelve el PA (se leen SIEMPRE por nombre de columna):
'''   0 Línea de tiempo (1 fila): solo se usa el rango de destete
'''   1 Órdenes de regalías del rango
'''   2 Prorrateo por día y por lechón (1 fila)
''' </summary>
Public Class FrmRptCostoxKiloDetalleF8
    Dim cn As New cnControlAnimal
    Dim ds As New DataSet
    Public idDetalle As String
    Public idCampaña As Integer

    Private ReadOnly colorVerdeOscuro As Color = Color.FromArgb(38, 64, 49)
    Private ReadOnly colorVerdeBarra As Color = Color.FromArgb(54, 89, 60)
    Private ReadOnly colorTextoAlerta As Color = Color.FromArgb(156, 0, 6)

    Private Const FMT_MONTO As String = "#,##0.00"
    Private Const FMT_PRECIO As String = "#,##0.0000"

    ' Nombres de columna del result set 1
    Private Const COL_CODIGO As String = "Codigo"
    Private Const COL_FECHA As String = "Fecha Pedido"
    Private Const COL_PRODUCTO As String = "Producto"
    Private Const COL_CANTIDAD As String = "Cantidad"
    Private Const COL_PRECIO As String = "Precio"
    Private Const COL_MONEDA As String = "Moneda"
    Private Const COL_SUBTOTAL As String = "Subtotal Moneda Original"
    Private Const COL_IGV As String = "IGV Moneda Original"
    Private Const COL_TOTAL As String = "Total Moneda Original"
    Private Const COL_CAMBIO As String = "Tipo Cambio"
    Private Const COL_SOLES As String = "Total Soles"

    ' Tarjetas (se crean en tiempo de ejecución)
    Private lblTarjetaRango, lblTarjetaLotes As Label
    ' Desglose
    Private lblDesglosePagos, lblDesgloseDiasMes, lblDesgloseDiario, lblDesgloseDiasDestete,
            lblDesgloseCampana, lblDesgloseDestetados, lblDesgloseLechon As Label

#Region "Carga"
    Private Sub FrmRptCostoxKiloDetalleF8_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            clsBasicas.Formato_Tablas_Grid(dtgPagos)

            lblTarjetaRango = CrearTarjeta("Rango de destete", 240,
                                           "Del primer al último destete de los lotes de la campaña." & vbCrLf &
                                           "Define qué pagos entran y cuántos días se cargan a la campaña.", True)
            lblTarjetaLotes = CrearTarjeta("Lotes de la campaña", 520, "Sus destetes definen el rango.", False)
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
        e.Result = cn.Cn_CostoxKiloLechonRP14Detallado(obj).Copy
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        DesbloquearControladores()
        Try
            If e.Error IsNot Nothing Then
                msj_advert("No se pudo cargar el costo de regalías." & vbCrLf & e.Error.Message)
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
        Dim dtPagos As DataTable = datos.Tables(1)
        Dim rs0 As DataRow = PrimeraFila(datos.Tables(0))
        Dim inicio As Date? = FechaDe(rs0, "DesteteInicio")
        Dim fin As Date? = FechaDe(rs0, "DesteteFin")

        MostrarTotales(PrimeraFila(datos.Tables(2)), MesesSinPago(inicio, fin, dtPagos))

        lblTarjetaRango.Text = TextoFecha(inicio) & "  -  " & TextoFecha(fin)
        lblTarjetaLotes.Text = TextoValor(Valor(rs0, "LotesInvolucrados"))
        LblSubtitulo.Text = "Campaña N° " & idCampaña & "   ·   Destetes del " & TextoFecha(inicio) & " al " & TextoFecha(fin) &
                            " (" & lblDesgloseDiasDestete.Text & ")"

        dtgPagos.DataSource = dtPagos
        TabPagos.Text = "Pagos de regalías (" & dtPagos.Rows.Count & ")"
    End Sub

    Private Sub LimpiarResultados()
        LblSubtitulo.Text = "Campaña N° " & idCampaña & "  ·  Cargando..."
        For Each lbl As Label In {lblTarjetaRango, lblTarjetaLotes, lblDesglosePagos, lblDesgloseDiasMes, lblDesgloseDiario,
                                  lblDesgloseDiasDestete, lblDesgloseCampana, lblDesgloseDestetados, lblDesgloseLechon}
            If lbl IsNot Nothing Then lbl.Text = "-"
        Next
        LblCostoLechon.Text = "-"
        LblCostoLechonNota.Text = ""
        LblNota.Text = ""
        LblNota.ForeColor = Color.Gray
        PnlCostoLechon.BackColor = colorVerdeBarra

        dtgPagos.DataSource = Nothing
        TabPagos.Text = "Pagos de regalías"
    End Sub

    ''' <summary>Meses del rango de destete que no tienen ninguna orden de regalías.</summary>
    Private Shared Function MesesSinPago(inicio As Date?, fin As Date?, dtPagos As DataTable) As List(Of String)
        Dim faltan As New List(Of String)
        If Not inicio.HasValue OrElse Not fin.HasValue Then Return faltan

        Dim conPago As New HashSet(Of String)
        For Each fila As DataRow In dtPagos.Rows
            Dim fecha As Date? = FechaDe(fila, COL_FECHA)
            If fecha.HasValue Then conPago.Add(fecha.Value.ToString("yyyyMM"))
        Next
        Dim mes As New Date(inicio.Value.Year, inicio.Value.Month, 1)
        While mes <= fin.Value
            If Not conPago.Contains(mes.ToString("yyyyMM")) Then faltan.Add(mes.ToString("MMMM yyyy", New CultureInfo("es-PE")))
            mes = mes.AddMonths(1)
        End While
        Return faltan
    End Function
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
        Dim tlp As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 3, .RowCount = 7, .BackColor = Color.White}
        tlp.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(SizeType.Absolute, 28))
        tlp.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(SizeType.Percent, 100))
        tlp.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(SizeType.Absolute, 190))
        For i As Integer = 0 To 6
            tlp.RowStyles.Add(New System.Windows.Forms.RowStyle(SizeType.Absolute, 22))
        Next

        lblDesglosePagos = AgregarFilaDesglose(tlp, 0, "", "Pagos de regalías del rango, con IGV", False, Color.Empty,
                                               "Suma en soles de las órdenes de la tabla.")
        lblDesgloseDiasMes = AgregarFilaDesglose(tlp, 1, "÷", "Días de los meses pagados", False, Color.Empty,
                                                 "Días completos de cada mes que tiene un pago (por ejemplo marzo 31 + abril 30).")
        lblDesgloseDiario = AgregarFilaDesglose(tlp, 2, "=", "Regalía por día", False, Color.Empty, "Pagos / Días de los meses pagados.")
        lblDesgloseDiasDestete = AgregarFilaDesglose(tlp, 3, "×", "Días del rango de destete", False, Color.Empty,
                                                     "Del primer al último destete, contando ambos días.")
        lblDesgloseCampana = AgregarFilaDesglose(tlp, 4, "=", "Regalías que corresponden a la campaña", False, Color.Empty,
                                                 "Regalía por día × Días del rango de destete.")
        lblDesgloseDestetados = AgregarFilaDesglose(tlp, 5, "÷", "Lechones destetados en el rango", False, Color.Empty,
                                                    "Todos los lechones destetados entre esas fechas.")
        lblDesgloseLechon = AgregarFilaDesglose(tlp, 6, "=", "REGALÍAS POR LECHÓN", True, Color.FromArgb(226, 242, 167),
                                                "Resultado final: Regalías de la campaña / Lechones destetados.")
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

    Private Sub MostrarTotales(rs2 As DataRow, sinPago As List(Of String))
        Dim pagos As Decimal = If(Dec(rs2, "Total_Soles_Sumado"), 0D)
        Dim regalias As Decimal = If(Dec(rs2, "Total_Regalias"), 0D)
        Dim destetados As Decimal = If(Dec(rs2, "Total_Destetados"), 0D)

        lblDesglosePagos.Text = TextoMonto(pagos)
        lblDesgloseDiasMes.Text = If(Dec(rs2, "Dias_Denominador"), 0D).ToString("#,##0") & " días"
        lblDesgloseDiario.Text = TextoMonto(If(Dec(rs2, "ValorPorDia"), 0D))
        lblDesgloseDiasDestete.Text = If(Dec(rs2, "Dias_RangoDestete"), 0D).ToString("#,##0") & " días"
        lblDesgloseCampana.Text = TextoMonto(regalias)
        lblDesgloseDestetados.Text = destetados.ToString("#,##0")

        If regalias > 0 AndAlso destetados > 0 Then
            Dim porLechon As String = TextoPrecio(If(Dec(rs2, "Regalias_x_Lechon"), 0D))
            lblDesgloseLechon.Text = porLechon
            LblCostoLechon.Text = porLechon
            LblCostoLechonNota.Text = TextoMonto(regalias) & "  ÷  " & destetados.ToString("#,##0") & " lechones destetados"
        Else
            PnlCostoLechon.BackColor = Color.FromArgb(150, 90, 30)
            lblDesgloseLechon.Text = "No se puede calcular"
            LblCostoLechon.Text = "Sin dato"
            LblCostoLechonNota.Text = If(destetados <= 0, "No hay lechones destetados en la campaña.",
                                                          "No hay pagos de regalías en el rango de destete.")
        End If

        If sinPago.Count > 0 AndAlso pagos > 0 Then
            LblNota.ForeColor = colorTextoAlerta
            LblNota.Text = "REVISAR: no hay pago de regalías dentro del rango en " & String.Join(", ", sinPago) &
                           ". Sus días se cobran con la regalía por día de los otros meses."
        Else
            LblNota.ForeColor = Color.Gray
            LblNota.Text = If(pagos > 0, "Todos los meses del rango tienen su pago registrado.", "")
        End If
    End Sub
#End Region

#Region "Grilla"
    Private Sub dtgPagos_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgPagos.InitializeLayout
        Try
            Dim band As UltraGridBand = e.Layout.Bands(0)
            OcultarColumnas(band, "FRecepcion", "Proveedor", "Cant. Recepcionada", "Estado")
            OrdenarColumnas(band, COL_CODIGO, COL_FECHA, COL_PRODUCTO, COL_CANTIDAD, COL_PRECIO, COL_MONEDA, COL_SUBTOTAL, COL_IGV, COL_TOTAL, COL_CAMBIO, COL_SOLES)
            Titulo(band, COL_CODIGO, "Código")
            Titulo(band, COL_FECHA, "Fecha de pedido")
            Titulo(band, COL_SUBTOTAL, "Subtotal")
            Titulo(band, COL_IGV, "IGV (18%)")
            Titulo(band, COL_TOTAL, "Total")
            Titulo(band, COL_CAMBIO, "Tipo de cambio")
            Titulo(band, COL_SOLES, "Total en soles")
            FormatoColumnas(band, Nothing, HAlign.Center, COL_CODIGO, COL_MONEDA)
            FormatoColumnas(band, "dd/MM/yyyy", HAlign.Center, COL_FECHA)
            FormatoColumnas(band, "#,##0.##", HAlign.Right, COL_CANTIDAD)
            FormatoColumnas(band, "0.000", HAlign.Right, COL_CAMBIO)
            FormatoColumnas(band, FMT_MONTO, HAlign.Right, COL_PRECIO, COL_SUBTOTAL, COL_IGV, COL_TOTAL, COL_SOLES)
            Ancho(band, COL_CODIGO, 70)
            Ancho(band, COL_FECHA, 110)
            Ancho(band, COL_PRODUCTO, 190)
            Ancho(band, COL_CANTIDAD, 80)
            If band.Columns.Exists(COL_SOLES) Then band.Columns(COL_SOLES).CellAppearance.FontData.Bold = DefaultableBoolean.True
            AplicarAyudaColumnas(band)

            If dtgPagos.Rows.Count > 0 AndAlso band.Columns.Exists(COL_PRODUCTO) Then
                clsBasicas.Totales_Formato(dtgPagos, e, band.Columns(COL_PRODUCTO).Index)
                AgregarSuma(band, COL_SOLES, FMT_MONTO)
                e.Layout.Override.SummaryValueAppearance.TextHAlign = HAlign.Right
            End If
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub
#End Region

#Region "Guía: ¿Cómo se calcula?"
    Private Sub ConstruirGuia()
        RtbGuia.Clear()
        GuiaTitulo("¿QUÉ MUESTRA ESTE REPORTE?")
        GuiaTexto("Cuánto se pagó de regalías genéticas por cada lechón destetado.")

        GuiaTitulo("1. QUÉ PAGOS ENTRAN")
        GuiaTexto("Las órdenes ACTIVAS de ""DOSIS GGP-SERVICIOS"" al proveedor de genética con fecha de pedido entre el primer y el último destete de la campaña. " &
                  "Se les suma 18% de IGV y, si están en dólares, se pasan a soles con su tipo de cambio.")

        GuiaTitulo("2. CUÁNTO LE TOCA A LA CAMPAÑA")
        GuiaTexto("Cada pago cubre un mes completo, pero el destete dura menos. Por eso se saca un costo por día:")
        GuiaFormula("Regalía por día         = Pagos / Días de los meses pagados")
        GuiaFormula("Regalías de la campaña  = Regalía por día × Días del rango de destete")

        GuiaTitulo("3. RESULTADO")
        GuiaFormula("Regalías por lechón     = Regalías de la campaña / Lechones destetados en el rango")

        GuiaTitulo("CASOS QUE SE PUEDEN PRESENTAR")
        GuiaItem("Pago pedido antes del primer destete o después del último: no entra, aunque sea del mismo mes.")
        GuiaItem("Mes sin pago en el rango: sus días se cobran con la regalía por día de los otros meses. El reporte lo avisa.")
        GuiaItem("Si en esas fechas destetaron lotes de otra campaña, esos lechones también cuentan en la división.")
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
        {COL_CODIGO, "Código de la orden."},
        {COL_FECHA, "Fecha que decide si el pago entra en el rango."},
        {COL_PRODUCTO, "Servicio de regalías."},
        {COL_CANTIDAD, "Cantidad de la orden."},
        {COL_PRECIO, "Precio por unidad, sin IGV, en la moneda de la orden."},
        {COL_MONEDA, "Moneda de la orden. Precio, subtotal, IGV y total están en esta moneda."},
        {COL_SUBTOTAL, "Cantidad × Precio."},
        {COL_IGV, "18% del subtotal."},
        {COL_TOTAL, "Subtotal + IGV."},
        {COL_CAMBIO, "Tipo de cambio de la orden (1 si está en soles)."},
        {COL_SOLES, "Total × Tipo de cambio. Es lo que entra al cálculo."}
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

    Private Shared Function FechaDe(fila As DataRow, columna As String) As Date?
        Dim v As Object = Valor(fila, columna)
        If IsDBNull(v) Then Return Nothing
        Return Convert.ToDateTime(v)
    End Function
#End Region

#Region "Barra de opciones"
    Private Sub BtnExportar_Click(sender As Object, e As EventArgs) Handles BtnExportar.Click
        Try
            If TabResultados.SelectedTab Is TabPagos Then
                clsBasicas.ExportarExcel("REGALIAS-CAMPANA-" & idCampaña & "-", dtgPagos)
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
