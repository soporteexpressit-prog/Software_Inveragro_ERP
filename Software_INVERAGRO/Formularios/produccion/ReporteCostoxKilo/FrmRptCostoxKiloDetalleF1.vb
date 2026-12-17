Imports System.ComponentModel
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

''' <summary>
''' Detalle del costo de vacunación de chanchillas (RP2) - etapa de reproducción.
''' Consume el PA w_costo_vacunacion_chanchillas (vía Cn_CostoxKiloLechonRP2Detallado).
''' El cálculo lo hace el PA; aquí solo se muestra y se explica al usuario.
'''
''' Result sets que devuelve el PA (se leen SIEMPRE por nombre de columna):
'''   0 Línea de tiempo (1 fila)
'''   1 Vacunas del protocolo con su precio y costo por dosis
'''   2 Total (1 fila): suma del costo por dosis
''' </summary>
Public Class FrmRptCostoxKiloDetalleF1
    Dim cn As New cnControlAnimal
    Dim ds As New DataSet
    Public idDetalle As String
    Public idCampaña As Integer

    Private ReadOnly colorVerdeOscuro As Color = Color.FromArgb(38, 64, 49)
    Private ReadOnly colorVerdeBarra As Color = Color.FromArgb(54, 89, 60)
    Private ReadOnly colorFondoOk As Color = Color.FromArgb(198, 239, 206)
    Private ReadOnly colorTextoOk As Color = Color.FromArgb(0, 97, 0)
    Private ReadOnly colorFondoAviso As Color = Color.FromArgb(255, 235, 156)
    Private ReadOnly colorTextoAviso As Color = Color.FromArgb(127, 96, 0)
    Private ReadOnly colorFondoAlerta As Color = Color.FromArgb(255, 199, 206)
    Private ReadOnly colorTextoAlerta As Color = Color.FromArgb(156, 0, 6)

    Private Const FMT_MONTO As String = "#,##0.00"
    Private Const FMT_PRECIO As String = "#,##0.0000"

    ' Nombres de columna del result set 1
    Private Const COL_PRODUCTO As String = "Producto"
    Private Const COL_DOSIS As String = "N° Dosis"
    Private Const COL_FUENTE As String = "Fuente"
    Private Const COL_PRECIO As String = "Precio Base"
    Private Const COL_COSTO As String = "Precio Final"
    ' Columna que agrega el formulario (solo para mostrar)
    Private Const COL_ORIGEN As String = "Origen del precio"

    Private Const ORIGEN_RANGO As String = "Precio promedio del rango"
    Private Const ORIGEN_ULTIMA As String = "Última compra anterior al rango"
    Private Const ORIGEN_SIN_PRECIO As String = "SIN PRECIO: suma S/ 0"
    Private Const ORIGEN_SIN_DOSIS As String = "SIN DOSIS POR FRASCO: suma el frasco entero"

    ' Tarjetas (se crean en tiempo de ejecución)
    Private lblTarjetaRango, lblTarjetaVacunas As Label
    ' Desglose
    Private lblDesgloseRango, lblDesgloseUltima, lblDesgloseTotal As Label

#Region "Carga"
    Private Sub FrmRptCostoxKiloDetalleF1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            clsBasicas.Formato_Tablas_Grid(dtgVacunas)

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
        e.Result = cn.Cn_CostoxKiloLechonRP2Detallado(obj).Copy
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        DesbloquearControladores()
        Try
            If e.Error IsNot Nothing Then
                msj_advert("No se pudo cargar el costo de vacunación de chanchillas." & vbCrLf & e.Error.Message)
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
        Dim dtVacunas As DataTable = datos.Tables(1)
        AgregarOrigen(dtVacunas)
        MostrarCabecera(PrimeraFila(datos.Tables(0)), dtVacunas.Rows.Count)
        MostrarTotales(PrimeraFila(datos.Tables(2)), dtVacunas)

        If dtVacunas.Columns.Contains(COL_COSTO) Then dtVacunas.DefaultView.Sort = "[" & COL_COSTO & "] DESC"
        dtgVacunas.DataSource = dtVacunas.DefaultView
        TabVacunas.Text = "Vacunas del protocolo (" & dtVacunas.Rows.Count & ")"
    End Sub

    Private Sub LimpiarResultados()
        LblSubtitulo.Text = "Campaña N° " & idCampaña & "  ·  Cargando..."
        For Each lbl As Label In {lblTarjetaRango, lblTarjetaVacunas, lblDesgloseRango, lblDesgloseUltima, lblDesgloseTotal}
            If lbl IsNot Nothing Then lbl.Text = "-"
        Next
        LblCostoChanchilla.Text = "-"
        LblCostoChanchillaNota.Text = ""
        LblNota.Text = ""
        LblNota.ForeColor = Color.Gray
        PnlCostoChanchilla.BackColor = colorVerdeBarra

        dtgVacunas.DataSource = Nothing
        TabVacunas.Text = "Vacunas del protocolo"
    End Sub

    ''' <summary>Explica de dónde salió el precio de cada vacuna con los valores que devolvió el PA (no recalcula nada).</summary>
    Private Shared Sub AgregarOrigen(dt As DataTable)
        If Not dt.Columns.Contains(COL_ORIGEN) Then dt.Columns.Add(COL_ORIGEN, GetType(String))
        For Each fila As DataRow In dt.Rows
            If If(Dec(fila, COL_PRECIO), 0D) <= 0 Then
                fila(COL_ORIGEN) = ORIGEN_SIN_PRECIO
            ElseIf If(Dec(fila, COL_DOSIS), 0D) <= 0 Then
                fila(COL_ORIGEN) = ORIGEN_SIN_DOSIS
            ElseIf EsPrecioDelRango(fila) Then
                fila(COL_ORIGEN) = ORIGEN_RANGO
            Else
                fila(COL_ORIGEN) = ORIGEN_ULTIMA
            End If
        Next
    End Sub

    Private Shared Function EsPrecioDelRango(fila As DataRow) As Boolean
        Return Convert.ToString(Valor(fila, COL_FUENTE)).Trim().ToUpper() = "PRECIO_EN_RANGO"
    End Function
#End Region

#Region "Cabecera y resultado"
    Private Sub ConstruirTarjetas()
        lblTarjetaRango = CrearTarjeta("Rango chanchilla (precios)", 240,
                                       "Fechas en que se busca el precio de las vacunas:" & vbCrLf &
                                       "los 45 días anteriores a la primera monta de la campaña.", True)
        lblTarjetaVacunas = CrearTarjeta("Vacunas del protocolo", 190,
                                         "Vacunas del protocolo sanitario activo de Chanchillas. Se cuenta una dosis de cada una.", False)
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
        Dim tlp As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 3, .RowCount = 3, .BackColor = Color.White}
        tlp.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(SizeType.Absolute, 28))
        tlp.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(SizeType.Percent, 100))
        tlp.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(SizeType.Absolute, 190))
        For i As Integer = 0 To 2
            tlp.RowStyles.Add(New System.Windows.Forms.RowStyle(SizeType.Absolute, 24))
        Next

        lblDesgloseRango = AgregarFilaDesglose(tlp, 0, "", "Vacunas con precio del rango", False, Color.Empty,
                                               "Suma del costo por dosis de las vacunas que tienen precio dentro del rango chanchilla.")
        lblDesgloseUltima = AgregarFilaDesglose(tlp, 1, "+", "Vacunas con precio de la última compra anterior", False, Color.Empty,
                                                "Suma del costo por dosis de las vacunas sin precio en el rango: se usa la última compra anterior.")
        lblDesgloseTotal = AgregarFilaDesglose(tlp, 2, "=", "COSTO DE VACUNAS POR CHANCHILLA", True, Color.FromArgb(226, 242, 167),
                                               "Resultado final: una dosis de cada vacuna del protocolo.")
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

    Private Sub MostrarCabecera(rs0 As DataRow, cantidadVacunas As Integer)
        Dim rango As String = TextoFecha(Valor(rs0, "Chanchilla_Inicio")) & "  -  " & TextoFecha(Valor(rs0, "Chanchilla_Fin"))
        lblTarjetaRango.Text = rango
        lblTarjetaVacunas.Text = cantidadVacunas.ToString("#,##0")
        LblSubtitulo.Text = "Campaña N° " & idCampaña & "   ·   Precios del rango chanchilla: " & rango &
                            "  (" & TextoNumero(Valor(rs0, "Chanchilla_Dias")) & " días antes de la primera monta)"
    End Sub

    Private Sub MostrarTotales(rs2 As DataRow, dtVacunas As DataTable)
        Dim total As Decimal? = Dec(rs2, "vacunas_chanchillas_TOTAL")
        Dim costoRango As Decimal = 0D
        Dim costoUltima As Decimal = 0D
        Dim nRango As Integer = 0
        Dim nUltima As Integer = 0
        Dim sinPrecio As New SortedSet(Of String)
        Dim sinDosis As New SortedSet(Of String)

        For Each fila As DataRow In dtVacunas.Rows
            Dim nombre As String = TextoValor(Valor(fila, COL_PRODUCTO)).Trim()
            Dim origen As String = Convert.ToString(fila(COL_ORIGEN))
            If origen = ORIGEN_SIN_PRECIO Then
                sinPrecio.Add(nombre)
                Continue For
            End If
            If origen = ORIGEN_SIN_DOSIS Then sinDosis.Add(nombre)
            If EsPrecioDelRango(fila) Then
                costoRango += If(Dec(fila, COL_COSTO), 0D)
                nRango += 1
            Else
                costoUltima += If(Dec(fila, COL_COSTO), 0D)
                nUltima += 1
            End If
        Next

        lblDesgloseRango.Text = TextoPrecio(costoRango)
        lblDesgloseUltima.Text = TextoPrecio(costoUltima)

        If total.HasValue Then
            lblDesgloseTotal.Text = TextoPrecio(total.Value)
            LblCostoChanchilla.Text = TextoPrecio(total.Value)
            LblCostoChanchillaNota.Text = "Una dosis de cada una de las " & dtVacunas.Rows.Count & " vacunas del protocolo"
        Else
            PnlCostoChanchilla.BackColor = Color.FromArgb(150, 90, 30)
            lblDesgloseTotal.Text = "No se puede calcular"
            LblCostoChanchilla.Text = "Sin dato"
            LblCostoChanchillaNota.Text = "No hay vacunas en el protocolo sanitario activo de Chanchillas."
        End If

        Dim nota As String = nRango & " vacunas con precio del rango y " & nUltima & " con la última compra anterior."
        LblNota.ForeColor = Color.Gray
        If sinPrecio.Count > 0 Then
            LblNota.ForeColor = colorTextoAlerta
            nota &= "  ATENCIÓN, sin precio (suman S/ 0): " & String.Join(", ", sinPrecio) & "."
        End If
        If sinDosis.Count > 0 Then
            LblNota.ForeColor = colorTextoAlerta
            nota &= "  ATENCIÓN, sin dosis por frasco (suman el frasco entero): " & String.Join(", ", sinDosis) & "."
        End If
        LblNota.Text = nota
    End Sub
#End Region

#Region "Grilla"
    Private Sub dtgVacunas_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgVacunas.InitializeLayout
        Try
            Dim band As UltraGridBand = e.Layout.Bands(0)
            OcultarColumnas(band, "idProducto", "Precio Promedio", "Último Precio Compra", COL_FUENTE)
            OrdenarColumnas(band, COL_PRODUCTO, COL_ORIGEN, COL_PRECIO, COL_DOSIS, COL_COSTO)
            Titulo(band, COL_PRODUCTO, "Vacuna")
            Titulo(band, COL_PRECIO, "Precio del frasco")
            Titulo(band, COL_DOSIS, "Dosis por frasco")
            Titulo(band, COL_COSTO, "Costo por dosis")
            FormatoColumnas(band, Nothing, HAlign.Center, COL_ORIGEN)
            FormatoColumnas(band, FMT_MONTO, HAlign.Right, COL_PRECIO)
            FormatoColumnas(band, "#,##0", HAlign.Right, COL_DOSIS)
            FormatoColumnas(band, FMT_PRECIO, HAlign.Right, COL_COSTO)
            If band.Columns.Exists(COL_PRODUCTO) Then band.Columns(COL_PRODUCTO).Width = 300
            If band.Columns.Exists(COL_ORIGEN) Then band.Columns(COL_ORIGEN).Width = 300
            If band.Columns.Exists(COL_COSTO) Then band.Columns(COL_COSTO).CellAppearance.FontData.Bold = DefaultableBoolean.True
            AplicarAyudaColumnas(band)

            If dtgVacunas.Rows.Count > 0 AndAlso band.Columns.Exists(COL_PRODUCTO) Then
                clsBasicas.Totales_Formato(dtgVacunas, e, band.Columns(COL_PRODUCTO).Index)
                AgregarSuma(band, COL_COSTO, FMT_PRECIO)
                e.Layout.Override.SummaryValueAppearance.TextHAlign = HAlign.Right
            End If
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub dtgVacunas_InitializeRow(sender As Object, e As InitializeRowEventArgs) Handles dtgVacunas.InitializeRow
        If Not e.Row.Cells.Exists(COL_ORIGEN) Then Return
        Dim celda As UltraGridCell = e.Row.Cells(COL_ORIGEN)
        Select Case Convert.ToString(celda.Value)
            Case ORIGEN_RANGO
                PintarCelda(celda, colorFondoOk, colorTextoOk)
            Case ORIGEN_ULTIMA
                PintarCelda(celda, colorFondoAviso, colorTextoAviso)
            Case Else
                e.Row.Appearance.BackColor = colorFondoAlerta
                e.Row.Appearance.ForeColor = colorTextoAlerta
                celda.Appearance.FontData.Bold = DefaultableBoolean.True
        End Select
    End Sub
#End Region

#Region "Guía: ¿Cómo se calcula?"
    Private Sub ConstruirGuia()
        RtbGuia.Clear()
        GuiaTitulo("¿QUÉ MUESTRA ESTE REPORTE?")
        GuiaTexto("Cuánto cuesta vacunar a una chanchilla según el protocolo sanitario. Es un costo por protocolo: " &
                  "no depende de cuántas chanchillas se vacunaron ni de las dosis aplicadas.")

        GuiaTitulo("1. QUÉ VACUNAS ENTRAN")
        GuiaTexto("Todas las del protocolo sanitario ACTIVO de Chanchillas. Se cuenta una dosis de cada una.")

        GuiaTitulo("2. QUÉ PRECIO SE USA")
        GuiaItem("Primero, el precio promedio del frasco dentro del rango chanchilla: los 45 días anteriores a la primera monta de la campaña.")
        GuiaItem("Si no hay precio en ese rango, el de la última compra anterior (incluye IGV, tipo de cambio y flete).")

        GuiaTitulo("3. RESULTADO")
        GuiaFormula("Costo por dosis = Precio del frasco / Dosis por frasco")
        GuiaFormula("Costo por chanchilla = Suma del costo por dosis de todas las vacunas")

        GuiaTitulo("CASOS QUE SE PUEDEN PRESENTAR")
        GuiaItem("Vacuna con última compra (amarillo): es válida, pero el precio puede ser antiguo.")
        GuiaItem("Vacuna sin ningún precio (rojo): suma S/ 0 y el costo sale menor al real. Hay que registrar su compra.")
        GuiaItem("Vacuna sin dosis por frasco (rojo): suma el frasco entero y el costo sale mayor al real. Hay que completar la ficha del producto.")
        GuiaItem("Vacuna repetida en el protocolo: aparece y suma tantas veces como esté registrada.")
        GuiaItem("Si se cambia el protocolo activo, cambia el resultado, también al consultar campañas anteriores.")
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
        {COL_PRODUCTO, "Vacuna del protocolo sanitario activo de Chanchillas."},
        {COL_ORIGEN, "De dónde se tomó el precio del frasco."},
        {COL_PRECIO, "Precio del frasco usado en el cálculo."},
        {COL_DOSIS, "Dosis que rinde un frasco, según la ficha del producto."},
        {COL_COSTO, "Precio del frasco / Dosis por frasco. Es lo que suma al total."}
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

    Private Shared Function TextoPrecio(valor As Decimal) As String
        Return "S/ " & valor.ToString(FMT_PRECIO)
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
            If TabResultados.SelectedTab Is TabVacunas Then
                clsBasicas.ExportarExcel("VACUNACION-CHANCHILLAS-CAMPANA-" & idCampaña & "-", dtgVacunas)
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
