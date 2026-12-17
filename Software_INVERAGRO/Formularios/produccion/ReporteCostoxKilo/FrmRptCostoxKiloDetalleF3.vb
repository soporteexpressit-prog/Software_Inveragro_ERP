Imports System.ComponentModel
Imports System.Globalization
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

''' <summary>
''' Detalle del costo de vacunas (RP7) - etapa de reproducción.
''' Consume el PA w_costo_vacunas_gestantes (vía Cn_CostoxKiloLechonRP7Detallado).
''' El cálculo lo hace el PA; aquí solo se muestra y se explica al usuario.
'''
''' Result sets que devuelve el PA (se leen SIEMPRE por nombre de columna):
'''   0 Línea de tiempo (1 fila)
'''   1 Registros de vacunación (no se muestra: su información ya está en 2 y 3)
'''   2 A qué lote/animal se aplicó cada vacunación
'''   3 Costo por vacunación según su unidad de medida
'''   4 Total (1 fila): subtotal, madres paridas y costo por madre
''' </summary>
Public Class FrmRptCostoxKiloDetalleF3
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

    ' Columnas que agrega el formulario (solo para mostrar, no cambian el cálculo)
    Private Const COL_FECHA As String = "Fecha"
    Private Const COL_CALCULO As String = "Cálculo"
    Private Const COL_SITUACION As String = "Situación"
    Private Const SITUACION_SUMA As String = "SUMA"

    ' Tarjetas (se crean en tiempo de ejecución)
    Private lblTarjetaMonta, lblTarjetaMadres, lblTarjetaLotes As Label
    ' Desglose
    Private lblDesgloseSubtotal, lblDesgloseMadres, lblDesgloseCostoMadre As Label

#Region "Carga"
    Private Sub FrmRptCostoxKiloDetalleF3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            clsBasicas.Formato_Tablas_Grid(dtgVacunaciones)
            clsBasicas.Formato_Tablas_Grid(dtgAplicaciones)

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
        Dim dsDatos As DataSet = cn.Cn_CostoxKiloLechonRP7Detallado(obj).Copy

        If dsDatos.Tables.Count > 2 Then AgregarFecha(dsDatos.Tables(2))
        If dsDatos.Tables.Count > 3 Then
            AgregarFecha(dsDatos.Tables(3))
            AgregarCalculoYSituacion(dsDatos.Tables(3))
        End If

        e.Result = dsDatos
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        DesbloquearControladores()
        Try
            If e.Error IsNot Nothing Then
                msj_advert("No se pudo cargar el costo de vacunas." & vbCrLf & e.Error.Message)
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

            dtgVacunaciones.DataSource = ds.Tables(3)
            TabVacunaciones.Text = "Costo por vacunación (" & ds.Tables(3).Rows.Count & ")"

            dtgAplicaciones.DataSource = ds.Tables(2)
            TabAplicaciones.Text = "Lotes vacunados (" & ds.Tables(2).Rows.Count & ")"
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

        dtgVacunaciones.DataSource = Nothing
        dtgAplicaciones.DataSource = Nothing
        TabVacunaciones.Text = "Costo por vacunación"
        TabAplicaciones.Text = "Lotes vacunados"
    End Sub

    ''' <summary>FechaControl llega como texto dd/MM/yyyy; se agrega una columna fecha para ordenar bien.</summary>
    Private Shared Sub AgregarFecha(dt As DataTable)
        If Not dt.Columns.Contains("FechaControl") OrElse dt.Columns.Contains(COL_FECHA) Then Return
        dt.Columns.Add(COL_FECHA, GetType(Date))
        For Each fila As DataRow In dt.Rows
            Dim f As Date
            If Date.TryParseExact(Convert.ToString(fila("FechaControl")), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, f) Then
                fila(COL_FECHA) = f
            End If
        Next
    End Sub

    ''' <summary>
    ''' Explica cada fila con los valores que devolvió el PA (no recalcula nada):
    ''' Cálculo = la fórmula aplicada; Situación = si suma al costo o por qué no.
    ''' </summary>
    Private Shared Sub AgregarCalculoYSituacion(dt As DataTable)
        If Not dt.Columns.Contains(COL_CALCULO) Then dt.Columns.Add(COL_CALCULO, GetType(String))
        If Not dt.Columns.Contains(COL_SITUACION) Then dt.Columns.Add(COL_SITUACION, GetType(String))

        For Each fila As DataRow In dt.Rows
            Dim precio As Decimal = If(Dec(fila, "CostoProducto"), 0D)
            Dim cantidad As String = TextoCantidad(Valor(fila, "CantidadTotal"))
            Dim tipo As String = Convert.ToString(Valor(fila, "TipoCalculo")).Trim().ToUpper()
            Dim costo As Object = Valor(fila, "CostoTotalControl")
            Dim textoPrecio As String = "S/ " & precio.ToString(FMT_MONTO)

            Select Case tipo
                Case "DOSIS"
                    fila(COL_CALCULO) = textoPrecio & " ÷ " & TextoCantidad(Valor(fila, "NumDosisProducto")) & " dosis por frasco × " & cantidad & " dosis"
                Case "MILILITROS"
                    fila(COL_CALCULO) = textoPrecio & " ÷ " & TextoCantidad(Valor(fila, "MlProducto")) & " ml por frasco × " & cantidad & " ml"
                Case "FRASCO"
                    fila(COL_CALCULO) = textoPrecio & " × " & cantidad & " frascos"
                Case Else
                    fila(COL_CALCULO) = "-"
            End Select

            If precio <= 0 Then
                fila(COL_SITUACION) = "NO SUMA: producto sin precio en el rango"
            ElseIf tipo <> "DOSIS" AndAlso tipo <> "MILILITROS" AndAlso tipo <> "FRASCO" Then
                fila(COL_SITUACION) = "NO SUMA: unidad de medida no reconocida"
            ElseIf IsDBNull(costo) AndAlso tipo = "MILILITROS" Then
                fila(COL_SITUACION) = "NO SUMA: el producto no tiene ml por frasco registrados"
            ElseIf IsDBNull(costo) AndAlso tipo = "DOSIS" Then
                fila(COL_SITUACION) = "NO SUMA: el producto no tiene dosis por frasco registradas"
            ElseIf IsDBNull(costo) Then
                fila(COL_SITUACION) = "NO SUMA: no se pudo calcular el costo"
            Else
                fila(COL_SITUACION) = SITUACION_SUMA
            End If
        Next
    End Sub
#End Region

#Region "Cabecera y resultado"
    Private Sub ConstruirTarjetas()
        lblTarjetaMonta = CrearTarjeta("Rango de monta", 240,
                                       "Rango usado para tomar las vacunaciones y el precio de los productos." & vbCrLf &
                                       "Madres que parieron en los lotes de la campaña: de su último servicio antes del parto" & vbCrLf &
                                       "se toma la primera y la última fecha de monta.", True)
        lblTarjetaMadres = CrearTarjeta("Madres paridas", 160, "Madres que parieron en los lotes de la campaña. Entre ellas se reparte el costo.", False)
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
        Dim tlp As New TableLayoutPanel With {.Dock = DockStyle.Fill, .ColumnCount = 3, .RowCount = 3, .BackColor = Color.White}
        tlp.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(SizeType.Absolute, 28))
        tlp.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(SizeType.Percent, 100))
        tlp.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(SizeType.Absolute, 190))
        For i As Integer = 0 To 2
            tlp.RowStyles.Add(New System.Windows.Forms.RowStyle(SizeType.Absolute, 24))
        Next

        lblDesgloseSubtotal = AgregarFilaDesglose(tlp, 0, "", "Costo de las vacunas aplicadas en el rango  (solo las que suman)", False, Color.Empty,
                                                  "Suma del costo de cada vacunación que tiene precio y se pudo calcular.")
        lblDesgloseMadres = AgregarFilaDesglose(tlp, 1, "÷", "Madres paridas de la campaña", False, Color.Empty,
                                                "Cantidad de madres que parieron en los lotes de la campaña.")
        lblDesgloseCostoMadre = AgregarFilaDesglose(tlp, 2, "=", "COSTO DE VACUNAS POR MADRE PARIDA", True, Color.FromArgb(226, 242, 167),
                                                    "Resultado final: Costo de las vacunas / Madres paridas.")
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
        ToolTip1.SetToolTip(lblTarjetaLotes, "Lotes de parto de la campaña: " & lblTarjetaLotes.Text)

        Dim dias As String = ""
        If Not IsDBNull(inicio) AndAlso Not IsDBNull(fin) Then
            dias = " (" & (CInt((Convert.ToDateTime(fin) - Convert.ToDateTime(inicio)).TotalDays) + 1) & " días)"
        End If
        LblSubtitulo.Text = "Campaña N° " & idCampaña & "   ·   Rango de monta: " & TextoFecha(inicio) & " al " & TextoFecha(fin) & dias
    End Sub

    Private Sub MostrarTotales(rs4 As DataRow, dtVacunaciones As DataTable)
        Dim subtotal As Decimal? = Dec(rs4, "SubtotalVacunasGestantes_SinProrrateo")
        Dim madres As Decimal? = Dec(rs4, "MadresParidas")
        Dim costoMadre As Decimal? = Dec(rs4, "gastos_vacunas_gestantes_TOTAL")

        lblDesgloseSubtotal.Text = TextoMonto(subtotal)
        lblDesgloseMadres.Text = If(madres.HasValue, madres.Value.ToString("#,##0"), "Sin dato")
        lblDesgloseCostoMadre.Text = If(costoMadre.HasValue, "S/ " & costoMadre.Value.ToString(FMT_PRECIO), "No se puede calcular")

        If costoMadre.HasValue Then
            PnlCostoMadre.BackColor = colorVerdeBarra
            LblCostoMadre.Text = "S/ " & costoMadre.Value.ToString(FMT_PRECIO)
            LblCostoMadreNota.Text = TextoMonto(subtotal) & "  ÷  " & madres.Value.ToString("#,##0") & " madres paridas"
        Else
            PnlCostoMadre.BackColor = Color.FromArgb(150, 90, 30)
            LblCostoMadre.Text = "Sin dato"
            LblCostoMadreNota.Text = If(madres.HasValue AndAlso madres.Value = 0,
                                        "No hay madres paridas en la campaña: no se puede repartir el costo.",
                                        "No hay vacunaciones con costo dentro del rango de monta.")
        End If

        ' Resumen de qué suma y qué no (por motivo y producto)
        Dim total As Integer = dtVacunaciones.Rows.Count
        Dim suman As Integer = 0
        Dim motivos As New SortedDictionary(Of String, SortedSet(Of String))
        Dim conteoMotivo As New Dictionary(Of String, Integer)
        For Each fila As DataRow In dtVacunaciones.Rows
            Dim situacion As String = Convert.ToString(Valor(fila, COL_SITUACION))
            If situacion = SITUACION_SUMA Then
                suman += 1
            Else
                Dim motivo As String = situacion.Replace("NO SUMA: ", "")
                If Not motivos.ContainsKey(motivo) Then
                    motivos(motivo) = New SortedSet(Of String)
                    conteoMotivo(motivo) = 0
                End If
                motivos(motivo).Add(TextoValor(Valor(fila, "NombreProducto")).Trim())
                conteoMotivo(motivo) += 1
            End If
        Next

        Dim nota As String = total & " vacunaciones en el rango: " & suman & " suman al costo"
        If motivos.Count = 0 Then
            LblNota.ForeColor = Color.Gray
            LblNota.Text = nota & ". Todas tienen precio y se pudo calcular su costo."
        Else
            Dim partes As New List(Of String)
            For Each kv In motivos
                partes.Add(conteoMotivo(kv.Key) & " por " & kv.Key & " (" & String.Join(", ", kv.Value) & ")")
            Next
            LblNota.ForeColor = colorTextoAlerta
            LblNota.Text = nota & ".  ATENCIÓN, " & (total - suman) & " NO suman: " & String.Join("; ", partes) & ". Ver filas en rojo."
        End If
    End Sub
#End Region

#Region "Grillas"
    Private Sub dtgVacunaciones_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgVacunaciones.InitializeLayout
        Try
            Dim band As UltraGridBand = e.Layout.Bands(0)
            OcultarColumnas(band, "idControlTratamiento", "FechaControl", "idProducto", "idUnidadMedida", "UnidadMedida",
                            "NumDosisProducto", "MlProducto", "EstadoEnCalculo")
            OrdenarColumnas(band, COL_FECHA, "NombreProducto", "CantidadTotal", "TipoCalculo", "CostoProducto", COL_CALCULO, "CostoTotalControl", COL_SITUACION)
            Titulo(band, "NombreProducto", "Producto")
            Titulo(band, "CantidadTotal", "Cantidad aplicada")
            Titulo(band, "TipoCalculo", "Se mide en")
            Titulo(band, "CostoProducto", "Precio del frasco")
            Titulo(band, "CostoTotalControl", "Costo")
            FormatoColumnas(band, "dd/MM/yyyy", HAlign.Center, COL_FECHA)
            FormatoColumnas(band, "#,##0.##", HAlign.Right, "CantidadTotal")
            FormatoColumnas(band, Nothing, HAlign.Center, "TipoCalculo")
            FormatoColumnas(band, FMT_MONTO, HAlign.Right, "CostoProducto", "CostoTotalControl")
            If band.Columns.Exists("CostoTotalControl") Then band.Columns("CostoTotalControl").CellAppearance.FontData.Bold = DefaultableBoolean.True
            AplicarAyudaColumnas(band)

            If dtgVacunaciones.Rows.Count > 0 AndAlso band.Columns.Exists("NombreProducto") Then
                clsBasicas.Totales_Formato(dtgVacunaciones, e, band.Columns("NombreProducto").Index)
                AgregarSuma(band, "CostoTotalControl", FMT_MONTO)
                e.Layout.Override.SummaryValueAppearance.TextHAlign = HAlign.Right
            End If
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub dtgVacunaciones_InitializeRow(sender As Object, e As InitializeRowEventArgs) Handles dtgVacunaciones.InitializeRow
        If Not e.Row.Cells.Exists(COL_SITUACION) Then Return
        Dim celda As UltraGridCell = e.Row.Cells(COL_SITUACION)
        If Convert.ToString(celda.Value) = SITUACION_SUMA Then
            PintarCelda(celda, colorFondoOk, colorTextoOk)
        Else
            e.Row.Appearance.BackColor = colorFondoAlerta
            e.Row.Appearance.ForeColor = colorTextoAlerta
            celda.Appearance.FontData.Bold = DefaultableBoolean.True
            celda.ToolTipText = Convert.ToString(celda.Value) & ". Esta vacunación no se incluye en el costo."
        End If
    End Sub

    Private Sub dtgAplicaciones_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgAplicaciones.InitializeLayout
        Try
            Dim band As UltraGridBand = e.Layout.Bands(0)
            OcultarColumnas(band, "idVacunacionTratamiento", "FechaControl")
            OrdenarColumnas(band, COL_FECHA, "NombreProducto", "AplicadoA", "NumAfectados", "CantidadMedicamento")
            Titulo(band, "NombreProducto", "Producto")
            Titulo(band, "AplicadoA", "Aplicado a")
            Titulo(band, "NumAfectados", "Animales")
            Titulo(band, "CantidadMedicamento", "Cantidad aplicada")
            FormatoColumnas(band, "dd/MM/yyyy", HAlign.Center, COL_FECHA)
            FormatoColumnas(band, Nothing, HAlign.Center, "AplicadoA")
            FormatoColumnas(band, Nothing, HAlign.Right, "NumAfectados", "CantidadMedicamento")
            AplicarAyudaColumnas(band)

            If dtgAplicaciones.Rows.Count > 0 AndAlso band.Columns.Exists("NombreProducto") Then
                clsBasicas.Totales_Formato(dtgAplicaciones, e, band.Columns("NombreProducto").Index)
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
        GuiaTexto("Cuánto cuestan las vacunas aplicadas en el área Chanchillas durante el rango de monta, repartido entre las madres paridas de la campaña. " &
                  "El cálculo lo hace la base de datos; esta pantalla lo muestra y explica de dónde sale.")

        GuiaTitulo("1. RANGO DE MONTA")
        GuiaTexto("De cada madre que parió en los lotes de la campaña se toma su último servicio antes del parto. " &
                  "La primera y la última fecha de monta de esos servicios forman el rango (tarjeta resaltada en verde).")

        GuiaTitulo("2. QUÉ VACUNACIONES ENTRAN")
        GuiaTexto("Registros de VACUNACIÓN en estado APLICADO, del área Chanchillas, con fecha dentro del rango. " &
                  "Entran todas las del área en esas fechas, no solo las de los lotes de la campaña.")

        GuiaTitulo("3. COSTO DE CADA VACUNACIÓN")
        GuiaTexto("Se usa el precio promedio del frasco en el rango y la unidad con que se registró la vacunación:")
        GuiaFormula("Por dosis:      Precio ÷ dosis por frasco × dosis aplicadas")
        GuiaFormula("Por mililitros: Precio ÷ ml por frasco × ml aplicados")
        GuiaFormula("Por frasco:     Precio × frascos aplicados")
        GuiaTexto("La columna ""Cálculo"" muestra esta cuenta con los números de cada fila.")

        GuiaTitulo("4. RESULTADO")
        GuiaFormula("Costo por madre = Suma del costo de las vacunaciones que suman / Madres paridas")

        GuiaTitulo("CASOS QUE SE PUEDEN PRESENTAR")
        GuiaItem("Producto sin precio en el rango: la vacunación NO suma (fila en rojo). Para que entre, hay que registrar el costo del producto en ese período.")
        GuiaItem("Vacunación registrada en ml pero el producto no tiene ml por frasco (o en dosis sin dosis por frasco): no se puede calcular su costo y NO suma. " &
                 "Hay que completar la ficha del producto.")
        GuiaItem("Unidad de medida distinta de dosis, ml o frasco: NO suma.")
        GuiaItem("Los lotes vacunados pueden no coincidir con los lotes de la campaña, porque se toman todas las vacunaciones del área Chanchillas en el rango.")
        GuiaItem("El costo se reparte entre todas las madres paridas de la campaña.")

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
        {COL_FECHA, "Fecha de la vacunación."},
        {"NombreProducto", "Vacuna aplicada."},
        {"CantidadTotal", "Cantidad total aplicada en esta vacunación, en la unidad de la columna ""Se mide en""."},
        {"TipoCalculo", "Unidad con que se registró la vacunación: DOSIS, MILILITROS o FRASCO."},
        {"CostoProducto", "Precio promedio del frasco del producto dentro del rango de monta."},
        {COL_CALCULO, "Cuenta con la que se obtiene el costo de la fila."},
        {"CostoTotalControl", "Costo de esta vacunación."},
        {COL_SITUACION, "SUMA = entra al costo. NO SUMA = no entra, con el motivo."},
        {"AplicadoA", "Lote o animal al que se aplicó."},
        {"NumAfectados", "Cantidad de animales vacunados."},
        {"CantidadMedicamento", "Cantidad de producto aplicada."}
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

    Private Shared Function TextoCantidad(valor As Object) As String
        If valor Is Nothing OrElse IsDBNull(valor) Then Return "0"
        Return Convert.ToDecimal(valor).ToString("#,##0.##")
    End Function
#End Region

#Region "Barra de opciones"
    Private Sub BtnExportar_Click(sender As Object, e As EventArgs) Handles BtnExportar.Click
        Try
            Dim sufijo As String = "-CAMPANA-" & idCampaña & "-"
            If TabResultados.SelectedTab Is TabVacunaciones Then
                clsBasicas.ExportarExcel("COSTO-VACUNAS" & sufijo, dtgVacunaciones)
            ElseIf TabResultados.SelectedTab Is TabAplicaciones Then
                clsBasicas.ExportarExcel("COSTO-VACUNAS-LOTES" & sufijo, dtgAplicaciones)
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
