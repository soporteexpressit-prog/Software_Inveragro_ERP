Imports System.ComponentModel
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

''' <summary>
''' Detalle del costo de alimento de recría (RP18) - etapa de recría.
''' Consume el PA w_pa_detalle_alimento_recria (vía Cn_CostoxKiloLechonRP17Detallado).
''' El cálculo lo hace el PA; aquí solo se muestra y se explica al usuario.
'''
''' Result sets que devuelve el PA (se leen SIEMPRE por nombre de columna):
'''   0 Línea de tiempo (1 fila): rango de destete (+20 días) donde se promedia el precio, plantel y lotes
'''   1 Detalle por lote
'''   2 Resumen global (1 fila)
''' El resultado usa los vendidos "sin plantel" (todos los planteles de engorde), igual que el formulario anterior.
''' </summary>
Public Class FrmRptCostoxKiloDetalleF11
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
    Private Const COL_KILOS As String = "Recría (kg)"
    Private Const COL_PRECIO As String = "Precio x Kilo"
    Private Const COL_COSTO As String = "Costo Total Lote (S/)"
    Private Const COL_VEND_PLANTEL As String = "Vendidos (con plantel)"
    Private Const COL_VENDIDOS As String = "Vendidos (sin plantel)"
    Private Const COL_DIFERENCIA As String = "Diferencia"
    Private Const COL_COSTO_VEND_PLANTEL As String = "Costo x Vendido (con plantel)"
    Private Const COL_COSTO_VENDIDO As String = "Costo x Vendido (sin plantel)"
    ' Columna que agrega el formulario; solo se ve si algún lote tiene un dato faltante
    Private Const COL_OBSERVACION As String = "Observación"

    ' Tarjetas (se crean en tiempo de ejecución)
    Private lblTarjetaRango, lblTarjetaLotes As Label
    ' Desglose
    Private lblDesgloseKilos, lblDesglosePrecio, lblDesgloseCosto, lblDesgloseVendidos, lblDesgloseCerdo As Label

#Region "Carga"
    Private Sub FrmRptCostoxKiloDetalleF11_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            clsBasicas.Formato_Tablas_Grid(dtgLotes)

            lblTarjetaRango = CrearTarjeta("Rango del precio", 240,
                                           "Del primer destete de la campaña al último destete + 20 días." & vbCrLf &
                                           "El precio por kilo del alimento es el promedio de este rango.", True)
            lblTarjetaLotes = CrearTarjeta("Lotes de la campaña", 520, "Se toma el alimento de recría entregado a estos lotes y sus cerdos vendidos.", False)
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
        e.Result = cn.Cn_CostoxKiloLechonRP17Detallado(obj).Copy
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        DesbloquearControladores()
        Try
            If e.Error IsNot Nothing Then
                msj_advert("No se pudo cargar el costo de alimento de recría." & vbCrLf & e.Error.Message)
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
        Dim rs0 As DataRow = PrimeraFila(datos.Tables(0))
        Dim dtLotes As DataTable = datos.Tables(1)
        PrepararLotes(dtLotes)

        lblTarjetaRango.Text = TextoFecha(Valor(rs0, "Destete_Inicio")) & "  -  " & TextoFecha(Valor(rs0, "Destete_Fin"))
        lblTarjetaLotes.Text = TextoValor(Valor(rs0, "LotesInvolucrados"))
        LblSubtitulo.Text = "Campaña N° " & idCampaña & "   ·   " & dtLotes.Rows.Count & " lotes   ·   Alimento RECRÍA"
        MostrarTotales(PrimeraFila(datos.Tables(2)), dtLotes)

        dtgLotes.DataSource = dtLotes
        TabLotes.Text = "Costo por lote (" & dtLotes.Rows.Count & ")"
    End Sub

    Private Sub LimpiarResultados()
        LblSubtitulo.Text = "Campaña N° " & idCampaña & "  ·  Cargando..."
        For Each lbl As Label In {lblTarjetaRango, lblTarjetaLotes, lblDesgloseKilos, lblDesglosePrecio, lblDesgloseCosto, lblDesgloseVendidos, lblDesgloseCerdo}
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

    ''' <summary>Aviso de datos faltantes por lote (no recalcula nada).</summary>
    Private Shared Sub PrepararLotes(dt As DataTable)
        If Not dt.Columns.Contains(COL_OBSERVACION) Then dt.Columns.Add(COL_OBSERVACION, GetType(String))
        For Each fila As DataRow In dt.Rows
            If If(Dec(fila, COL_KILOS), 0D) <= 0 Then
                fila(COL_OBSERVACION) = "Sin alimento de recría registrado"
            ElseIf If(Dec(fila, COL_VENDIDOS), 0D) <= 0 Then
                fila(COL_OBSERVACION) = "Sin cerdos vendidos"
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

        lblDesgloseKilos = AgregarFilaDesglose(tlp, 0, "", "Alimento de recría entregado a los lotes (kg)", False, Color.Empty,
                                               "Kilos de alimento de recría entregados a los lotes de la campaña en Plantel 01 y 02.")
        lblDesglosePrecio = AgregarFilaDesglose(tlp, 1, "×", "Precio por kilo  (promedio del rango del precio)", False, Color.Empty,
                                                "Precio promedio del alimento entre el primer destete y el último destete + 20 días." & vbCrLf &
                                                "Si no hubo precio en ese rango, se usa el de la última compra anterior.")
        lblDesgloseCosto = AgregarFilaDesglose(tlp, 2, "=", "Costo total del alimento", False, Color.Empty,
                                               "Kilos totales × Precio por kilo.")
        lblDesgloseVendidos = AgregarFilaDesglose(tlp, 3, "÷", "Cerdos vendidos de la campaña  (planteles de engorde)", False, Color.Empty,
                                                  "Cerdos vendidos de los lotes de la campaña, desde cualquier plantel de engorde.")
        lblDesgloseCerdo = AgregarFilaDesglose(tlp, 4, "=", "COSTO DE RECRÍA POR CERDO VENDIDO", True, Color.FromArgb(226, 242, 167),
                                               "Resultado final: Costo total del alimento / Cerdos vendidos.")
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
        Dim kilos As Decimal = If(Dec(rs2, "Total Preinicio (kg)"), 0D) ' el PA lo llama Preinicio, pero es el alimento de recría
        Dim precio As Decimal = If(Dec(rs2, "Precio x Kilo Promedio"), 0D)
        Dim costo As Decimal = If(Dec(rs2, "Costo Total Global (S/)"), 0D)
        Dim vendidos As Decimal = If(Dec(rs2, "Total Vendidos (sin plantel)"), 0D)
        Dim costoCerdo As Decimal = If(Dec(rs2, "Costo x Vendido Global (sin plantel)"), 0D)

        lblDesgloseKilos.Text = kilos.ToString(FMT_MONTO) & " kg"
        lblDesglosePrecio.Text = If(precio > 0, TextoPrecio(precio), "Sin precio")
        lblDesgloseCosto.Text = TextoMonto(costo)
        lblDesgloseVendidos.Text = vendidos.ToString("#,##0")

        If vendidos > 0 AndAlso costo > 0 Then
            lblDesgloseCerdo.Text = TextoPrecio(costoCerdo)
            LblCostoLechon.Text = TextoPrecio(costoCerdo)
            LblCostoLechonNota.Text = TextoMonto(costo) & "  ÷  " & vendidos.ToString("#,##0") & " cerdos vendidos"
        Else
            PnlCostoLechon.BackColor = Color.FromArgb(150, 90, 30)
            lblDesgloseCerdo.Text = "No se puede calcular"
            LblCostoLechon.Text = "Sin dato"
            LblCostoLechonNota.Text = If(vendidos <= 0, "No hay cerdos vendidos en los lotes de la campaña.",
                                         If(precio <= 0, "El alimento de recría no tiene precio en el rango ni compras anteriores.",
                                                         "No hay alimento de recría entregado a los lotes de la campaña."))
        End If

        Dim avisos As New List(Of String)
        Dim otroPlantel As New List(Of String)
        For Each fila As DataRow In dtLotes.Rows
            Dim lote As String = TextoValor(Valor(fila, COL_LOTE))
            Dim obs As String = Convert.ToString(fila(COL_OBSERVACION))
            If obs <> "" Then avisos.Add(lote & " (" & obs.ToLower() & ")")
            Dim diferencia As Decimal = If(Dec(fila, COL_DIFERENCIA), 0D)
            If diferencia > 0 Then
                otroPlantel.Add(lote & ": " & diferencia.ToString("#,##0") & " de " & If(Dec(fila, COL_VENDIDOS), 0D).ToString("#,##0"))
            End If
        Next

        Dim nota As String = ""
        If otroPlantel.Count > 0 Then
            nota = "Vendidos desde un plantel de engorde distinto al de la campaña (se cuentan igual): " & String.Join(", ", otroPlantel) & "."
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
            ' El precio es el mismo en todos los lotes (va en el desglose). Lo "con plantel" no entra al resultado:
            ' solo se avisa en la nota cuando hay diferencia.
            OcultarColumnas(band, COL_PRECIO, COL_VEND_PLANTEL, COL_DIFERENCIA, COL_COSTO_VEND_PLANTEL)
            OrdenarColumnas(band, COL_LOTE, COL_KILOS, COL_COSTO, COL_VENDIDOS, COL_COSTO_VENDIDO, COL_OBSERVACION)
            Titulo(band, COL_COSTO, "Costo del lote")
            Titulo(band, COL_VENDIDOS, "Cerdos vendidos")
            Titulo(band, COL_COSTO_VENDIDO, "Costo por cerdo vendido")
            FormatoColumnas(band, FMT_MONTO, HAlign.Right, COL_KILOS, COL_COSTO)
            FormatoColumnas(band, FMT_PRECIO, HAlign.Right, COL_COSTO_VENDIDO)
            FormatoColumnas(band, "#,##0", HAlign.Right, COL_VENDIDOS)
            If band.Columns.Exists(COL_COSTO_VENDIDO) Then band.Columns(COL_COSTO_VENDIDO).CellAppearance.FontData.Bold = DefaultableBoolean.True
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
                AgregarSuma(band, COL_VENDIDOS, "#,##0")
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

#End Region

#Region "Guía: ¿Cómo se calcula?"
    Private Sub ConstruirGuia()
        RtbGuia.Clear()
        GuiaTitulo("¿QUÉ MUESTRA ESTE REPORTE?")
        GuiaTexto("Cuánto costó el alimento de recría por cada cerdo vendido de la campaña.")

        GuiaTitulo("1. QUÉ ALIMENTO ENTRA")
        GuiaTexto("Todas las salidas activas de alimento de recría entregadas en Plantel 01 y 02 a los lotes de la campaña. Se toman por lote, sin importar la fecha.")

        GuiaTitulo("2. PRECIO POR KILO (uno solo para toda la campaña)")
        GuiaTexto("Es el precio promedio del alimento entre el primer destete de la campaña y el último destete + 20 días (tarjeta ""Rango del precio"").")
        GuiaTexto("Si en ese rango no hubo precio, se usa el de la última compra anterior al primer destete, con IGV y flete.")

        GuiaTitulo("3. RESULTADO")
        GuiaFormula("Costo total           = Kilos de todos los lotes × Precio por kilo")
        GuiaFormula("Costo por cerdo       = Costo total / Cerdos vendidos de la campaña")
        GuiaTexto("Cerdos vendidos: los de los lotes de la campaña vendidos desde cualquier plantel de engorde.")
        GuiaTexto("En la tabla, cada lote se calcula igual: Costo del lote / Cerdos vendidos del lote.")

        GuiaTitulo("CASOS QUE SE PUEDEN PRESENTAR")
        GuiaItem("Cerdos vendidos desde otro plantel de engorde distinto al de la campaña: se cuentan igual. La nota bajo el desglose dice en qué lotes pasó.")
        GuiaItem("Lote sin alimento de recría (rojo): no suma costo, pero sus cerdos vendidos sí cuentan, y el costo por cerdo sale menor.")
        GuiaItem("Lote sin cerdos vendidos (rojo): su alimento suma al costo, pero no aporta cerdos, y el costo por cerdo sale mayor. Pasa si el lote aún no se vende.")
        GuiaItem("Como se divide entre los VENDIDOS, los cerdos que murieron en recría o engorde también quedan cargados al costo de los que se vendieron.")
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
        {COL_KILOS, "Kilos de alimento de recría entregados al lote en Plantel 01 y 02."},
        {COL_COSTO, "Kilos × Precio por kilo (el mismo para todos los lotes)."},
        {COL_VENDIDOS, "Cerdos del lote vendidos desde cualquier plantel de engorde."},
        {COL_COSTO_VENDIDO, "Costo del lote / Cerdos vendidos del lote."},
        {COL_OBSERVACION, "Dato que falta en el lote y afecta el resultado."}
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

    Private Shared Function TextoFecha(valor As Object) As String
        If valor Is Nothing OrElse IsDBNull(valor) Then Return "- / - / -"
        Return Convert.ToDateTime(valor).ToString("dd/MM/yyyy")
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
                clsBasicas.ExportarExcel("ALIMENTO-RECRIA-CAMPANA-" & idCampaña & "-", dtgLotes)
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
