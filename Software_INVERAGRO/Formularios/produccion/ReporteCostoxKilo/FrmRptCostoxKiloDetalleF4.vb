Imports System.ComponentModel
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

''' <summary>
''' Detalle del costo de dosis de semen (RP8) - etapa de reproducción.
''' Consume el PA w_costo_dosis_semen (vía Cn_CostoxKiloLechonRP8Detallado).
''' El cálculo lo hace el PA; aquí solo se muestra y se explica al usuario.
'''
''' Result sets que devuelve el PA (se leen SIEMPRE por nombre de columna):
'''   0 Línea de tiempo (1 fila)
'''   1 Madres que parieron en la campaña
'''   2 Dosis aplicadas a esas madres dentro del rango de monta
'''   3 Costo por producto (Total Dosis x Precio Promedio)
'''   4 Total (1 fila): subtotal, madres paridas y costo por madre
''' </summary>
Public Class FrmRptCostoxKiloDetalleF4
    Dim cn As New cnControlAnimal
    Dim ds As New DataSet
    Public idDetalle As String
    Public idCampaña As Integer

    Private ReadOnly colorVerdeOscuro As Color = Color.FromArgb(38, 64, 49)
    Private ReadOnly colorVerdeBarra As Color = Color.FromArgb(54, 89, 60)
    Private ReadOnly colorCrema As Color = Color.FromArgb(242, 242, 233)
    Private ReadOnly colorFondoOk As Color = Color.FromArgb(198, 239, 206)
    Private ReadOnly colorTextoOk As Color = Color.FromArgb(0, 97, 0)
    Private ReadOnly colorFondoAlerta As Color = Color.FromArgb(255, 199, 206)
    Private ReadOnly colorTextoAlerta As Color = Color.FromArgb(156, 0, 6)

    Private Const FMT_MONTO As String = "#,##0.00"
    Private Const FMT_PRECIO As String = "#,##0.0000"

    ' Tarjetas (se crean en tiempo de ejecución)
    Private lblTarjetaMonta, lblTarjetaMadres, lblTarjetaLotes As Label
    ' Desglose
    Private lblDesgloseSubtotal, lblDesgloseMadres, lblDesgloseCostoMadre As Label

#Region "Carga"
    Private Sub FrmRptCostoxKiloDetalleF4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            clsBasicas.Formato_Tablas_Grid(dtgProductos)
            clsBasicas.Formato_Tablas_Grid(dtgInseminaciones)
            clsBasicas.Formato_Tablas_Grid(dtgMadres)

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
        e.Result = cn.Cn_CostoxKiloLechonRP8Detallado(obj).Copy
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        DesbloquearControladores()
        Try
            If e.Error IsNot Nothing Then
                msj_advert("No se pudo cargar el costo de dosis de semen." & vbCrLf & e.Error.Message)
                Return
            End If
            If e.Cancelled Then Return

            ds = CType(e.Result, DataSet)
            If ds Is Nothing OrElse ds.Tables.Count < 5 Then
                msj_advert("El procedimiento no devolvió la información esperada para esta campaña.")
                Return
            End If

            MostrarCabecera(PrimeraFila(ds.Tables(0)))
            MostrarTotales(PrimeraFila(ds.Tables(4)), ds.Tables(3))

            dtgProductos.DataSource = ds.Tables(3)
            TabProductos.Text = "Costo por producto (" & ds.Tables(3).Rows.Count & ")"

            dtgInseminaciones.DataSource = ds.Tables(2)
            TabInseminaciones.Text = "Dosis aplicadas (" & ds.Tables(2).Rows.Count & ")"

            dtgMadres.DataSource = ds.Tables(1)
            TabMadres.Text = "Madres paridas (" & ds.Tables(1).Rows.Count & ")"
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub LimpiarResultados()
        LblSubtitulo.Text = "Campaña N° " & idCampaña & "  ·  Cargando..."
        For Each lbl As Label In {lblTarjetaMonta, lblTarjetaMadres, lblTarjetaLotes, lblDesgloseSubtotal, lblDesgloseMadres, lblDesgloseCostoMadre}
            If lbl IsNot Nothing Then lbl.Text = "-"
        Next
        LblCostoMadre.Text = "-"
        LblCostoMadreNota.Text = ""
        LblNota.Text = ""
        LblNota.ForeColor = Color.Gray
        PnlCostoMadre.BackColor = colorVerdeBarra

        dtgProductos.DataSource = Nothing
        dtgInseminaciones.DataSource = Nothing
        dtgMadres.DataSource = Nothing
        TabProductos.Text = "Costo por producto"
        TabInseminaciones.Text = "Dosis aplicadas"
        TabMadres.Text = "Madres paridas"
    End Sub
#End Region

#Region "Cabecera y resultado"
    Private Sub ConstruirTarjetas()
        lblTarjetaMonta = CrearTarjeta("Rango de monta", 240,
                                       "Rango usado para contar las dosis y tomar el precio." & vbCrLf &
                                       "Madres que parieron en los lotes de la campaña: de su último servicio antes del parto" & vbCrLf &
                                       "se toma la primera y la última fecha de monta.", True)
        lblTarjetaMadres = CrearTarjeta("Madres paridas", 160, "Madres que parieron en los lotes de la campaña. Entre ellas se reparte el costo.", False)
        lblTarjetaLotes = CrearTarjeta("Lotes involucrados", 520, "Lotes de la campaña.", False)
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
            tlp.RowStyles.Add(New System.Windows.Forms.RowStyle(SizeType.Absolute, 26))
        Next

        lblDesgloseSubtotal = AgregarFilaDesglose(tlp, 0, "", "Costo de las dosis usadas en el rango  (solo productos con precio)", False, Color.Empty,
                                                  "Suma del costo de cada producto: Total dosis x Precio promedio en el rango.")
        lblDesgloseMadres = AgregarFilaDesglose(tlp, 1, "÷", "Madres paridas de la campaña", False, Color.Empty,
                                                "Cantidad de madres que parieron en los lotes de la campaña.")
        lblDesgloseCostoMadre = AgregarFilaDesglose(tlp, 2, "=", "COSTO DE SEMEN POR MADRE PARIDA", True, Color.FromArgb(226, 242, 167),
                                                    "Resultado final: Costo de las dosis / Madres paridas.")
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
        Dim inicio As Object = Valor(rs0, "Monta_Inicio")
        Dim fin As Object = Valor(rs0, "Monta_Fin")
        lblTarjetaMonta.Text = TextoFecha(inicio) & "  -  " & TextoFecha(fin)
        lblTarjetaMadres.Text = TextoNumero(Valor(rs0, "Madres_Paridas"))
        lblTarjetaLotes.Text = TextoValor(Valor(rs0, "LotesInvolucrados"))
        ToolTip1.SetToolTip(lblTarjetaLotes, "Lotes de la campaña: " & lblTarjetaLotes.Text)

        Dim dias As String = ""
        If Not IsDBNull(inicio) AndAlso Not IsDBNull(fin) Then
            dias = " (" & (CInt((Convert.ToDateTime(fin) - Convert.ToDateTime(inicio)).TotalDays) + 1) & " días)"
        End If
        LblSubtitulo.Text = "Campaña N° " & idCampaña & "   ·   Rango de monta: " & TextoFecha(inicio) & " al " & TextoFecha(fin) & dias
    End Sub

    Private Sub MostrarTotales(rs4 As DataRow, dtProductos As DataTable)
        Dim subtotal As Decimal? = Dec(rs4, "SubtotalDosisGestantes_SinProrrateo")
        Dim madres As Decimal? = Dec(rs4, "MadresParidas")
        Dim costoMadre As Decimal? = Dec(rs4, "gastos_dosis_gestantes_TOTAL")

        lblDesgloseSubtotal.Text = TextoMonto(subtotal)
        lblDesgloseMadres.Text = If(madres.HasValue, madres.Value.ToString("#,##0"), "Sin dato")
        lblDesgloseCostoMadre.Text = If(costoMadre.HasValue, "S/ " & costoMadre.Value.ToString(FMT_PRECIO), "No se puede calcular")

        ' Dosis totales y productos excluidos (precio 0), solo para informar
        Dim totalDosis As Decimal = 0, dosisExcluidas As Decimal = 0
        Dim excluidos As New List(Of String)
        If dtProductos IsNot Nothing AndAlso dtProductos.Columns.Contains("Total Dosis") Then
            For Each fila As DataRow In dtProductos.Rows
                Dim dosis As Decimal = If(Dec(fila, "Total Dosis"), 0D)
                totalDosis += dosis
                If EsExcluido(Valor(fila, "Estado En Calculo")) Then
                    dosisExcluidas += dosis
                    excluidos.Add(TextoValor(Valor(fila, "Producto")))
                End If
            Next
        End If

        If costoMadre.HasValue Then
            PnlCostoMadre.BackColor = colorVerdeBarra
            LblCostoMadre.Text = "S/ " & costoMadre.Value.ToString(FMT_PRECIO)
            LblCostoMadreNota.Text = TextoMonto(subtotal) & "  ÷  " & madres.Value.ToString("#,##0") & " madres paridas"
        Else
            PnlCostoMadre.BackColor = Color.FromArgb(150, 90, 30)
            LblCostoMadre.Text = "Sin dato"
            LblCostoMadreNota.Text = If(madres.HasValue AndAlso madres.Value = 0,
                                        "No hay madres paridas en la campaña: no se puede repartir el costo.",
                                        "No hay dosis con precio dentro del rango de monta.")
        End If

        Dim nota As String = totalDosis.ToString("#,##0") & " dosis aplicadas en el rango" &
                             If(madres.HasValue AndAlso madres.Value > 0, "  (≈ " & (totalDosis / madres.Value).ToString("0.0") & " dosis por madre)", "") & "."
        If excluidos.Count > 0 Then
            LblNota.ForeColor = colorTextoAlerta
            LblNota.Text = nota & "  ATENCIÓN: " & excluidos.Count & " producto(s) sin precio en el rango NO suman al costo (" &
                           dosisExcluidas.ToString("#,##0") & " dosis): " & String.Join(", ", excluidos) & ". Ver pestaña 'Costo por producto'."
        Else
            LblNota.ForeColor = Color.Gray
            LblNota.Text = nota & "  Todos los productos usados tienen precio en el rango."
        End If
    End Sub
#End Region

#Region "Grillas"
    Private Sub dtgProductos_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgProductos.InitializeLayout
        Try
            Dim band As UltraGridBand = e.Layout.Bands(0)
            OcultarColumnas(band, "idProducto")
            OrdenarColumnas(band, "Producto", "Total Dosis", "Precio Promedio", "Costo Total Producto", "Estado En Calculo")
            Titulo(band, "Precio Promedio", "Precio promedio por dosis")
            Titulo(band, "Costo Total Producto", "Costo del producto")
            Titulo(band, "Estado En Calculo", "¿Entra al costo?")
            FormatoColumnas(band, "#,##0", HAlign.Right, "Total Dosis")
            FormatoColumnas(band, FMT_PRECIO, HAlign.Right, "Precio Promedio")
            FormatoColumnas(band, FMT_MONTO, HAlign.Right, "Costo Total Producto")
            FormatoColumnas(band, Nothing, HAlign.Center, "Estado En Calculo")
            If band.Columns.Exists("Costo Total Producto") Then band.Columns("Costo Total Producto").CellAppearance.FontData.Bold = DefaultableBoolean.True
            AplicarAyudaColumnas(band)

            If dtgProductos.Rows.Count > 0 AndAlso band.Columns.Exists("Producto") Then
                clsBasicas.Totales_Formato(dtgProductos, e, band.Columns("Producto").Index)
                AgregarSuma(band, "Total Dosis", "#,##0")
                AgregarSuma(band, "Costo Total Producto", FMT_MONTO)
                e.Layout.Override.SummaryValueAppearance.TextHAlign = HAlign.Right
            End If
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub dtgProductos_InitializeRow(sender As Object, e As InitializeRowEventArgs) Handles dtgProductos.InitializeRow
        If Not e.Row.Cells.Exists("Estado En Calculo") Then Return
        Dim celda As UltraGridCell = e.Row.Cells("Estado En Calculo")
        If EsExcluido(celda.Value) Then
            e.Row.Appearance.BackColor = colorFondoAlerta
            e.Row.Appearance.ForeColor = colorTextoAlerta
            celda.Appearance.FontData.Bold = DefaultableBoolean.True
            celda.ToolTipText = "Este producto no tiene precio registrado en el rango de monta: sus dosis no suman al costo."
        Else
            PintarCelda(celda, colorFondoOk, colorTextoOk)
        End If
    End Sub

    Private Sub dtgInseminaciones_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgInseminaciones.InitializeLayout
        Try
            Dim band As UltraGridBand = e.Layout.Bands(0)
            OcultarColumnas(band, "idAnimal", "idMaterialGenetico", "idProducto")
            OrdenarColumnas(band, "Arete", "Fecha Monta", "Producto", "Dosis Usadas")
            Titulo(band, "Arete", "Arete de la madre")
            FormatoColumnas(band, "dd/MM/yyyy", HAlign.Center, "Fecha Monta")
            FormatoColumnas(band, "#,##0", HAlign.Right, "Dosis Usadas")
            AplicarAyudaColumnas(band)

            If dtgInseminaciones.Rows.Count > 0 AndAlso band.Columns.Exists("Arete") Then
                clsBasicas.Totales_Formato(dtgInseminaciones, e, band.Columns("Arete").Index)
                AgregarSuma(band, "Dosis Usadas", "#,##0")
                e.Layout.Override.SummaryValueAppearance.TextHAlign = HAlign.Right
            End If
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub dtgMadres_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgMadres.InitializeLayout
        Try
            Dim band As UltraGridBand = e.Layout.Bands(0)
            OcultarColumnas(band, "idAnimal", "idCampaña")
            OrdenarColumnas(band, "Arete", "Fecha Parto", "Lote")
            FormatoColumnas(band, "dd/MM/yyyy", HAlign.Center, "Fecha Parto")
            FormatoColumnas(band, Nothing, HAlign.Center, "Lote")
            AplicarAyudaColumnas(band)

            If dtgMadres.Rows.Count > 0 AndAlso band.Columns.Exists("Arete") Then
                clsBasicas.Totales_Formato(dtgMadres, e, band.Columns("Arete").Index)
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
        GuiaTexto("Cuánto cuesta el semen (dosis) usado para preñar a las madres que parieron en la campaña, repartido por madre parida. " &
                  "El cálculo lo hace la base de datos; esta pantalla lo muestra y explica de dónde sale.")

        GuiaTitulo("1. QUÉ MADRES SE CONSIDERAN")
        GuiaTexto("Las que tuvieron parto en los lotes de la campaña (pestaña ""Madres paridas"").")

        GuiaTitulo("2. RANGO DE MONTA")
        GuiaTexto("De cada una de esas madres se toma su último servicio antes del parto. La primera y la última fecha de monta de esos servicios forman el rango (tarjeta resaltada en verde).")

        GuiaTitulo("3. DOSIS Y PRECIO")
        GuiaTexto("Se cuentan las dosis aplicadas a esas madres con fecha de monta dentro del rango (pestaña ""Dosis aplicadas""). Por cada producto:")
        GuiaFormula("Costo del producto = Total de dosis x Precio promedio por dosis en el rango")

        GuiaTitulo("4. RESULTADO")
        GuiaFormula("Costo por madre = Suma del costo de los productos con precio / Madres paridas")

        GuiaTitulo("CASOS QUE SE PUEDEN PRESENTAR")
        GuiaItem("Producto sin precio en el rango (fila en rojo, EXCLUIDO): sus dosis no suman al costo. Para que entre, hay que registrar su costo en ese período.")
        GuiaItem("La misma madre aparece varias veces el mismo día: cada fila es una dosis; un servicio suele llevar 2.")
        GuiaItem("Si una madre repitió servicio dentro del rango, se cuentan todas sus dosis de ese rango.")
        GuiaItem("El costo se reparte entre todas las madres paridas, aunque alguna no tenga dosis registradas dentro del rango.")

        GuiaTitulo("CONSEJOS")
        GuiaItem("Pase el mouse sobre los títulos de las columnas y sobre las tarjetas para ver qué significa cada dato.")
        GuiaItem("Con ""Exportar pestaña"" se descarga a Excel la tabla de la pestaña que está viendo.")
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
        {"Producto", "Producto de semen (línea genética)."},
        {"Total Dosis", "Dosis de este producto aplicadas a las madres paridas dentro del rango de monta."},
        {"Precio Promedio", "Precio promedio por dosis del producto dentro del rango de monta."},
        {"Costo Total Producto", "Total Dosis x Precio promedio."},
        {"Estado En Calculo", "INCLUIDO = suma al costo. EXCLUIDO = sin precio en el rango, no suma."},
        {"Arete", "Arete de la madre."},
        {"Fecha Monta", "Fecha en que se aplicó la dosis."},
        {"Dosis Usadas", "Dosis aplicadas en esta fila."},
        {"Fecha Parto", "Fecha del parto de la madre en la campaña."},
        {"Lote", "Lote de la campaña donde parió."}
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

    Private Shared Function EsExcluido(estado As Object) As Boolean
        Return Convert.ToString(estado).Trim().ToUpper().StartsWith("EXCLUIDO")
    End Function
#End Region

#Region "Barra de opciones"
    Private Sub BtnExportar_Click(sender As Object, e As EventArgs) Handles BtnExportar.Click
        Try
            Dim sufijo As String = "-CAMPANA-" & idCampaña & "-"
            If TabResultados.SelectedTab Is TabProductos Then
                clsBasicas.ExportarExcel("COSTO-SEMEN-PRODUCTOS" & sufijo, dtgProductos)
            ElseIf TabResultados.SelectedTab Is TabInseminaciones Then
                clsBasicas.ExportarExcel("COSTO-SEMEN-DOSIS" & sufijo, dtgInseminaciones)
            ElseIf TabResultados.SelectedTab Is TabMadres Then
                clsBasicas.ExportarExcel("COSTO-SEMEN-MADRES" & sufijo, dtgMadres)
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
