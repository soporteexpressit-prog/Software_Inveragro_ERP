Imports System.ComponentModel
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

''' <summary>
''' Detalle del costo de alimento por ración (RP22 en adelante) - etapa de engorde.
''' Consume el PA w_pa_detalle_alimento_x_id_engorde (vía Cn_CostoxKiloLechonRP20Detallado) con @idCampaña e @idRacion.
''' El cálculo lo hace el PA; aquí solo se muestra y se explica al usuario.
'''
''' Result sets que devuelve el PA (se leen SIEMPRE por nombre de columna):
'''   0 Cabecera (1 fila): fechas de campaña, si es ración, precio del producto pedido y lotes
'''   1 Una fila por producto del grupo (el pedido + sus relacionados), cada uno con su precio.
'''     La suma de "Costo x Cabeza (S/.)" es el monto de la fila del reporte.
''' </summary>
Public Class FrmRptCostoxKiloDetalleF14
    Dim cn As New cnControlAnimal
    Dim ds As New DataSet
    Public idDetalle As String
    Public idCampaña As Integer
    Public idRacion As Integer

    Private ReadOnly colorVerdeOscuro As Color = Color.FromArgb(38, 64, 49)
    Private ReadOnly colorVerdeBarra As Color = Color.FromArgb(54, 89, 60)
    Private ReadOnly colorFondoAlerta As Color = Color.FromArgb(255, 199, 206)
    Private ReadOnly colorTextoAlerta As Color = Color.FromArgb(156, 0, 6)

    Private Const FMT_MONTO As String = "#,##0.00"
    Private Const FMT_PRECIO As String = "#,##0.0000"

    ' Nombres de columna del result set 1
    Private Const COL_PRODUCTO As String = "Producto"
    Private Const COL_KILOS As String = "Total Alimento (kg)"
    Private Const COL_PRECIO As String = "Precio x Kilo Promedio"
    Private Const COL_VENDIDOS As String = "Total Vendidos"
    Private Const COL_CONSUMO As String = "Consumo x Cabeza (kg)"
    Private Const COL_COSTO_CERDO As String = "Costo x Cabeza (S/.)"
    ' Columna que agrega el formulario; solo se ve si algún producto tiene un dato faltante
    Private Const COL_OBSERVACION As String = "Observación"

    ' Tarjetas (se crean en tiempo de ejecución)
    Private lblTarjetaRacion, lblTarjetaPrecio, lblTarjetaLotes As Label
    ' Desglose
    Private lblDesgloseKilos, lblDesgloseVendidos, lblDesgloseConsumo, lblDesglosePrecio, lblDesgloseCerdo As Label
    Private lblConceptoPrecio As Label

#Region "Carga"
    Private Sub FrmRptCostoxKiloDetalleF14_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            clsBasicas.Formato_Tablas_Grid(dtgLotes)

            lblTarjetaRacion = CrearTarjeta("Ración", 300, "Producto de la fila del reporte.", True)
            lblTarjetaPrecio = CrearTarjeta("Origen del precio", 300, "De dónde sale el precio por kilo de la ración.", False)
            lblTarjetaLotes = CrearTarjeta("Lotes de la campaña", 320, "Sus cerdos vendidos desde el plantel de la campaña reparten el costo.", False)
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
                .IdCampaña = idCampaña,
                .IdProducto = idRacion
            }

            BackgroundWorker1.RunWorkerAsync(obj)
        End If
    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        ' Sin Try/Catch: cualquier error llega a RunWorkerCompleted en e.Error con su mensaje real
        Dim obj As coControlAnimal = CType(e.Argument, coControlAnimal)
        e.Result = cn.Cn_CostoxKiloLechonRP20Detallado(obj).Copy
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        DesbloquearControladores()
        Try
            If e.Error IsNot Nothing Then
                msj_advert("No se pudo cargar el costo de alimento de la ración." & vbCrLf & e.Error.Message)
                Return
            End If
            If e.Cancelled Then Return

            ds = CType(e.Result, DataSet)
            If ds Is Nothing OrElse ds.Tables.Count < 2 Then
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
        Dim dtProductos As DataTable = datos.Tables(1)
        PrepararProductos(dtProductos)

        Dim racion As String = If(dtProductos.Rows.Count > 0, TextoValor(Valor(dtProductos.Rows(0), COL_PRODUCTO)).Trim(), "Sin alimento en el costo")
        lblTarjetaRacion.Text = racion
        If Convert.ToString(Valor(rs0, "EsRacion")) = "1" Then
            lblTarjetaPrecio.Text = "Promedio de sus salidas"
        Else
            lblTarjetaPrecio.Text = "Compras " & TextoFecha(Valor(rs0, "Campaña_Inicio")) & " - " & TextoFecha(Valor(rs0, "Campaña_Fin"))
        End If
        lblTarjetaLotes.Text = TextoValor(Valor(rs0, "LotesInvolucrados"))
        LblSubtitulo.Text = "Campaña N° " & idCampaña & "   ·   " & racion &
                            If(dtProductos.Rows.Count > 1, "   ·   " & dtProductos.Rows.Count & " productos", "")
        MostrarTotales(dtProductos)

        dtgLotes.DataSource = dtProductos
        TabLotes.Text = "Productos (" & dtProductos.Rows.Count & ")"
    End Sub

    Private Sub LimpiarResultados()
        LblSubtitulo.Text = "Campaña N° " & idCampaña & "  ·  Cargando..."
        For Each lbl As Label In {lblTarjetaRacion, lblTarjetaPrecio, lblTarjetaLotes, lblDesgloseKilos, lblDesgloseVendidos, lblDesgloseConsumo, lblDesglosePrecio, lblDesgloseCerdo}
            If lbl IsNot Nothing Then lbl.Text = "-"
        Next
        LblCostoLechon.Text = "-"
        LblCostoLechonNota.Text = ""
        LblNota.Text = ""
        LblNota.ForeColor = Color.Gray
        PnlCostoLechon.BackColor = colorVerdeBarra

        dtgLotes.DataSource = Nothing
        TabLotes.Text = "Productos"
    End Sub

    ''' <summary>Aviso de datos faltantes por producto (no recalcula nada).</summary>
    Private Shared Sub PrepararProductos(dt As DataTable)
        If Not dt.Columns.Contains(COL_OBSERVACION) Then dt.Columns.Add(COL_OBSERVACION, GetType(String))
        For Each fila As DataRow In dt.Rows
            If If(Dec(fila, COL_PRECIO), 0D) <= 0 Then
                fila(COL_OBSERVACION) = "Sin precio: no suma al costo"
            ElseIf If(Dec(fila, COL_KILOS), 0D) <= 0 Then
                fila(COL_OBSERVACION) = "Sin kilos entregados"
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
        Dim tlp As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 3, .RowCount = 6, .BackColor = Color.White}
        tlp.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(SizeType.Absolute, 28))
        tlp.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(SizeType.Percent, 100))
        tlp.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(SizeType.Absolute, 170))
        For i As Integer = 0 To 4
            tlp.RowStyles.Add(New System.Windows.Forms.RowStyle(SizeType.Absolute, 24))
        Next
        tlp.RowStyles.Add(New System.Windows.Forms.RowStyle(SizeType.Percent, 100)) ' relleno: las filas no se estiran

        lblDesgloseKilos = AgregarFilaDesglose(tlp, 0, "", "Alimento consumido en la campaña (kg)", False, Color.Empty,
                                               "Kilos de la ración (y sus productos relacionados) despachados a la campaña.")
        lblDesgloseVendidos = AgregarFilaDesglose(tlp, 1, "÷", "Cerdos vendidos  (desde el plantel de la campaña)", False, Color.Empty,
                                                  "Cerdos de engorde de los lotes de la campaña vendidos desde el plantel de la campaña.")
        lblDesgloseConsumo = AgregarFilaDesglose(tlp, 2, "=", "Consumo por cerdo (kg)", False, Color.Empty,
                                                 "Kilos / Cerdos vendidos.")
        lblDesglosePrecio = AgregarFilaDesglose(tlp, 3, "×", "Precio por kilo", False, Color.Empty,
                                                "Precio por kilo de la ración. Si hay varios productos, es el promedio según lo que comió cada cerdo.")
        lblDesgloseCerdo = AgregarFilaDesglose(tlp, 4, "=", "COSTO POR CERDO VENDIDO", True, Color.FromArgb(226, 242, 167),
                                               "Resultado final: Consumo por cerdo × Precio por kilo (suma de todos los productos).")
        lblConceptoPrecio = CType(tlp.GetControlFromPosition(1, 3), Label)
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

    Private Sub MostrarTotales(dtProductos As DataTable)
        Dim kilos, consumo, costoCerdo As Decimal
        Dim vendidos As Decimal = 0D
        For Each fila As DataRow In dtProductos.Rows
            kilos += If(Dec(fila, COL_KILOS), 0D)
            consumo += If(Dec(fila, COL_CONSUMO), 0D)
            costoCerdo += If(Dec(fila, COL_COSTO_CERDO), 0D)
            vendidos = Math.Max(vendidos, If(Dec(fila, COL_VENDIDOS), 0D)) ' es el mismo en todas las filas
        Next

        lblDesgloseKilos.Text = kilos.ToString(FMT_MONTO) & " kg"
        lblDesgloseVendidos.Text = If(dtProductos.Rows.Count > 0, vendidos.ToString("#,##0"), "-")
        lblDesgloseConsumo.Text = consumo.ToString(FMT_PRECIO) & " kg"
        If dtProductos.Rows.Count = 1 Then
            Dim precio As Decimal? = Dec(dtProductos.Rows(0), COL_PRECIO)
            lblDesglosePrecio.Text = If(precio.HasValue AndAlso precio.Value > 0, TextoPrecio(precio.Value), "Sin precio")
            lblConceptoPrecio.Text = "Precio por kilo"
        ElseIf dtProductos.Rows.Count = 0 Then
            lblDesglosePrecio.Text = "-"
            lblConceptoPrecio.Text = "Precio por kilo"
        Else
            lblDesglosePrecio.Text = If(consumo > 0, TextoPrecio(costoCerdo / consumo), "-")
            lblConceptoPrecio.Text = "Precio por kilo  (promedio de los " & dtProductos.Rows.Count & " productos, ver tabla)"
        End If

        If costoCerdo > 0 Then
            lblDesgloseCerdo.Text = TextoPrecio(costoCerdo)
            LblCostoLechon.Text = TextoPrecio(costoCerdo)
            LblCostoLechonNota.Text = consumo.ToString("#,##0.0000") & " kg por cerdo  ×  " & lblDesglosePrecio.Text & " por kilo"
        ElseIf dtProductos.Rows.Count = 0 Then
            ' Sin plan de alimentación activo o sin entregas: el reporte también muestra 0
            lblDesgloseCerdo.Text = TextoPrecio(0D)
            LblCostoLechon.Text = TextoPrecio(0D)
            LblCostoLechonNota.Text = "Sin plan de alimentación activo o sin entregas de esta ración."
        Else
            PnlCostoLechon.BackColor = Color.FromArgb(150, 90, 30)
            lblDesgloseCerdo.Text = "No se puede calcular"
            LblCostoLechon.Text = "Sin dato"
            LblCostoLechonNota.Text = If(vendidos <= 0, "No hay cerdos vendidos desde el plantel de la campaña.",
                                                          "La ración no tiene precio por kilo.")
        End If

        Dim avisos As New List(Of String)
        For Each fila As DataRow In dtProductos.Rows
            Dim obs As String = Convert.ToString(fila(COL_OBSERVACION))
            If obs <> "" Then avisos.Add(TextoValor(Valor(fila, COL_PRODUCTO)).Trim() & " (" & obs.ToLower() & ")")
        Next
        If avisos.Count > 0 Then
            LblNota.ForeColor = colorTextoAlerta
            LblNota.Text = "ATENCIÓN, faltan datos en: " & String.Join(", ", avisos) & ". El resultado puede no ser correcto."
        ElseIf dtProductos.Rows.Count = 0 Then
            LblNota.ForeColor = Color.Gray
            LblNota.Text = "El costo solo cuenta raciones que estén en el plan de alimentación activo de la campaña y que se hayan entregado."
        Else
            LblNota.ForeColor = Color.Gray
            LblNota.Text = If(dtProductos.Rows.Count > 1,
                              "La ración tiene " & (dtProductos.Rows.Count - 1) & " producto(s) relacionado(s); se suman al costo, cada uno con su precio.",
                              "La ración no tiene productos relacionados: solo se toma este producto.")
        End If
    End Sub
#End Region

#Region "Grilla"
    Private Sub dtgLotes_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgLotes.InitializeLayout
        Try
            Dim band As UltraGridBand = e.Layout.Bands(0)
            OcultarColumnas(band, COL_VENDIDOS) ' es el mismo para todos (va en el desglose)
            OrdenarColumnas(band, COL_PRODUCTO, COL_KILOS, COL_PRECIO, COL_CONSUMO, COL_COSTO_CERDO, COL_OBSERVACION)
            Titulo(band, COL_KILOS, "Alimento (kg)")
            Titulo(band, COL_PRECIO, "Precio por kilo")
            Titulo(band, COL_CONSUMO, "Consumo por cerdo (kg)")
            Titulo(band, COL_COSTO_CERDO, "Costo por cerdo")
            FormatoColumnas(band, FMT_MONTO, HAlign.Right, COL_KILOS)
            FormatoColumnas(band, FMT_PRECIO, HAlign.Right, COL_PRECIO, COL_CONSUMO, COL_COSTO_CERDO)
            If band.Columns.Exists(COL_PRODUCTO) Then band.Columns(COL_PRODUCTO).Width = 260
            If band.Columns.Exists(COL_COSTO_CERDO) Then band.Columns(COL_COSTO_CERDO).CellAppearance.FontData.Bold = DefaultableBoolean.True
            If band.Columns.Exists(COL_OBSERVACION) Then
                Dim hayAvisos As Boolean = False
                For Each fila As UltraGridRow In dtgLotes.Rows
                    If Convert.ToString(fila.Cells(COL_OBSERVACION).Value) <> "" Then hayAvisos = True
                Next
                band.Columns(COL_OBSERVACION).Hidden = Not hayAvisos
                band.Columns(COL_OBSERVACION).Width = 200
            End If
            AplicarAyudaColumnas(band)

            If dtgLotes.Rows.Count > 1 AndAlso band.Columns.Exists(COL_PRODUCTO) Then
                clsBasicas.Totales_Formato(dtgLotes, e, band.Columns(COL_PRODUCTO).Index)
                AgregarSuma(band, COL_KILOS, FMT_MONTO)
                AgregarSuma(band, COL_CONSUMO, FMT_PRECIO)
                AgregarSuma(band, COL_COSTO_CERDO, FMT_PRECIO)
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
        GuiaTexto("Cuánto costó esta ración de engorde por cada cerdo vendido de la campaña.")

        GuiaTitulo("1. QUÉ ALIMENTO ENTRA")
        GuiaItem("Salidas ACTIVAS de alimento registradas a la campaña, sin importar la fecha.")
        GuiaItem("La ración de la fila del reporte y sus productos relacionados (agrupamiento ración - producto). Si no tiene relacionados, solo ella.")
        GuiaItem("Solo cuenta si la ración está en el plan de alimentación ACTIVO de la campaña. Sin plan activo, el costo es 0, igual que en el reporte.")
        GuiaItem("Los productos en toneladas se pasan a kilos (× 1000).")

        GuiaTitulo("2. PRECIO POR KILO (cada producto el suyo)")
        GuiaItem("Si el producto es ración: promedio ponderado del costo de sus salidas.")
        GuiaItem("Si no lo es: promedio de sus compras entre el inicio y el fin de la campaña; si no hubo, la última compra anterior.")

        GuiaTitulo("3. RESULTADO")
        GuiaFormula("Consumo por cerdo = Kilos entregados / Cerdos vendidos")
        GuiaFormula("Costo por cerdo   = Consumo por cerdo × Precio por kilo")
        GuiaTexto("Con varios productos se calcula cada uno y se suman. Esa suma es el monto de la fila del reporte.")
        GuiaTexto("Cerdos vendidos: cerdos de engorde (sin partos) de los lotes de la campaña vendidos desde el plantel de la campaña.")

        GuiaTitulo("CASOS QUE SE PUEDEN PRESENTAR")
        GuiaItem("Producto sin precio (rojo): su costo sale 0 y el resultado queda menor al real.")
        GuiaItem("Cerdos vendidos desde otro plantel: no se cuentan, y el costo por cerdo sale mayor.")
        GuiaItem("Como se divide entre los VENDIDOS, el alimento de los cerdos que murieron queda cargado a los vendidos.")
        GuiaItem("Si la ración no tiene salidas en la campaña o no está en el plan activo, el costo es 0.")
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
        {COL_PRODUCTO, "Ración o producto relacionado."},
        {COL_KILOS, "Kilos despachados a la campaña."},
        {COL_PRECIO, "Precio por kilo de este producto."},
        {COL_CONSUMO, "Kilos / Cerdos vendidos."},
        {COL_COSTO_CERDO, "Consumo por cerdo × Precio por kilo."},
        {COL_OBSERVACION, "Dato que falta y afecta el resultado."}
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
                clsBasicas.ExportarExcel("ALIMENTO-ENGORDE-RACION-" & idRacion & "-CAMPANA-" & idCampaña & "-", dtgLotes)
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
