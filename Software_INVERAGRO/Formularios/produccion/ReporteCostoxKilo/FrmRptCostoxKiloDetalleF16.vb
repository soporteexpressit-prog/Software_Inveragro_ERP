Imports System.ComponentModel
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

''' <summary>
''' Detalle del costo de personal por cerdo vendido (RP30) - etapa de engorde.
''' Consume el PA w_costo_personal_area_engorde_detalle (vía Cn_CostoxKiloLechonRP22Detallado).
''' El resultado usa el mismo conteo de vendidos que el reporte (TotalVendidos_Reporte), así ambos muestran el mismo monto.
''' El cálculo lo hace el PA; aquí solo se muestra y se explica al usuario.
'''
''' Result sets que devuelve el PA (se leen SIEMPRE por nombre de columna):
'''   0 RS1 Línea de tiempo (1 fila)
'''   1 RS2 Personal considerado (una persona puede salir en varias filas)
'''   2 RS3 Detalle por planilla
'''   3 RS4 Totales (1 fila)
'''   4 RS5 Resumen por persona agregada   (solo si la campaña tiene añadidos)
'''   5 RS6 Detalle/avisos por agregado    (solo si la campaña tiene añadidos)
''' </summary>
Public Class FrmRptCostoxKiloDetalleF16
    Dim cn As New cnControlAnimal
    Dim ds As New DataSet
    Public idDetalle As String
    Public idCampaña As Integer

    ' Valores de Origen (RS2) y su color de etiqueta
    Private Const ORIGEN_AREA As String = "POR AREA - PLANILLA"
    Private Const ORIGEN_AGR_PLANILLA As String = "AGREGADO - PLANILLA"
    Private Const ORIGEN_AGR_EVENTUAL As String = "AGREGADO - EVENTUAL"

    Private ReadOnly colorVerdeOscuro As Color = Color.FromArgb(38, 64, 49)
    Private ReadOnly colorVerdeBarra As Color = Color.FromArgb(54, 89, 60)
    Private ReadOnly colorCrema As Color = Color.FromArgb(242, 242, 233)
    Private ReadOnly colorFondoArea As Color = Color.FromArgb(198, 239, 206)
    Private ReadOnly colorTextoArea As Color = Color.FromArgb(0, 97, 0)
    Private ReadOnly colorFondoAgrPlanilla As Color = Color.FromArgb(189, 215, 238)
    Private ReadOnly colorTextoAgrPlanilla As Color = Color.FromArgb(31, 78, 121)
    Private ReadOnly colorFondoEventual As Color = Color.FromArgb(252, 228, 214)
    Private ReadOnly colorTextoEventual As Color = Color.FromArgb(131, 60, 12)
    Private ReadOnly colorFondoAlerta As Color = Color.FromArgb(255, 199, 206)
    Private ReadOnly colorTextoAlerta As Color = Color.FromArgb(156, 0, 6)
    Private ReadOnly colorFondoNeutro As Color = Color.FromArgb(235, 235, 235)

    Private Const FMT_MONTO As String = "#,##0.00"

    ' Tarjetas de la línea de tiempo (se crean en tiempo de ejecución)
    Private lblTarjetaRango, lblTarjetaPlantel, lblTarjetaVendidos, lblTarjetaLotes As Label
    ' Desglose del total
    Private lblDesgloseBase, lblDesgloseAgrPlanilla, lblDesgloseAgrEventual, lblDesgloseTotal, lblDesgloseLechones, lblDesgloseCostoLechon As Label
    ' Conteo en la leyenda del personal
    Private lblConteoPersonal As Label

    Private dvDetalleAgregados As DataView

#Region "Carga"
    Private Sub FrmRptCostoxKiloDetalleF16_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            clsBasicas.Formato_Tablas_Grid_Sin_Ajustar(dtgPlanillas)
            clsBasicas.Formato_Tablas_Grid(dtgPersonal)
            clsBasicas.Formato_Tablas_Grid(dtgAgregados)
            clsBasicas.Formato_Tablas_Grid(dtgAgregadosDetalle)

            ConstruirLineaTiempo()
            ConstruirDesglose()
            ConstruirLeyendaOrigen()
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
            ' Nunca dejar en pantalla datos de una ejecución anterior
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
        Dim dsDatos As DataSet = cn.Cn_CostoxKiloLechonRP22Detallado(obj).Copy

        ' RS2: nombre legible del área (el PA devuelve solo el ID)
        If dsDatos.Tables.Count > 1 Then
            Dim dtPersonal As DataTable = dsDatos.Tables(1)
            If Not dtPersonal.Columns.Contains("Área") Then dtPersonal.Columns.Add("Área", GetType(String))
            For Each fila As DataRow In dtPersonal.Rows
                fila("Área") = NombreArea(Valor(fila, "Area"))
            Next
        End If

        ' RS5: persona inexistente -> Trabajador NULL
        If dsDatos.Tables.Count > 4 AndAlso dsDatos.Tables(4).Columns.Contains("Trabajador") Then
            For Each fila As DataRow In dsDatos.Tables(4).Rows
                If IsDBNull(fila("Trabajador")) Then fila("Trabajador") = "(ID no encontrado)"
            Next
        End If

        e.Result = dsDatos
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        DesbloquearControladores()
        Try
            If e.Error IsNot Nothing Then
                msj_advert("No se pudo cargar el costo de personal." & vbCrLf & e.Error.Message)
                Return
            End If
            If e.Cancelled Then Return

            ds = CType(e.Result, DataSet)
            If ds Is Nothing OrElse ds.Tables.Count < 4 Then
                msj_advert("El procedimiento no devolvió la información esperada para esta campaña.")
                Return
            End If

            MostrarLineaTiempo(PrimeraFila(ds.Tables(0)), PrimeraFila(ds.Tables(3)))
            MostrarTotales(PrimeraFila(ds.Tables(3)), ds)
            MostrarPersonal(ds.Tables(1))
            MostrarPlanillas(ds.Tables(2))

            ' RS5 y RS6 solo existen cuando la campaña tiene trabajadores añadidos
            If ds.Tables.Count >= 6 Then
                MostrarAgregados(ds.Tables(4), ds.Tables(5))
            End If
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub LimpiarResultados()
        LblSubtitulo.Text = "Campaña N° " & idCampaña & "  ·  Cargando..."
        For Each lbl As Label In {lblTarjetaRango, lblTarjetaPlantel, lblTarjetaVendidos, lblTarjetaLotes,
                                  lblDesgloseBase, lblDesgloseAgrPlanilla, lblDesgloseAgrEventual, lblDesgloseTotal, lblDesgloseLechones, lblDesgloseCostoLechon}
            If lbl IsNot Nothing Then lbl.Text = "-"
        Next
        LblCostoLechon.Text = "-"
        LblCostoLechonNota.Text = ""
        LblNotaBruto.Text = ""
        PnlCostoLechon.BackColor = colorVerdeBarra
        If lblConteoPersonal IsNot Nothing Then lblConteoPersonal.Text = ""

        dtgPlanillas.DataSource = Nothing
        dtgPersonal.DataSource = Nothing
        dtgAgregados.DataSource = Nothing
        dtgAgregadosDetalle.DataSource = Nothing
        dvDetalleAgregados = Nothing

        TabPlanillas.Text = "Detalle por planilla"
        TabPersonal.Text = "Personal considerado"
        If TabResultados.TabPages.Contains(TabAgregados) Then TabResultados.TabPages.Remove(TabAgregados)
    End Sub
#End Region

#Region "Cabecera: línea de tiempo y resultado"
    Private Sub ConstruirLineaTiempo()
        lblTarjetaRango = CrearTarjeta("Campaña = rango personal",
                                       "RANGO QUE SE USA PARA EL COSTO DE PERSONAL." & vbCrLf &
                                       "De la apertura de llenado al fin de venta de la campaña." & vbCrLf &
                                       "Solo se carga lo pagado dentro de este rango.", True)
        lblTarjetaPlantel = CrearTarjeta("Plantel de engorde", "Plantel de la campaña: sus planillas forman el costo base y desde aquí se cuentan los vendidos.", False)
        lblTarjetaVendidos = CrearTarjeta("Cerdos vendidos", "Cerdos de los lotes de la campaña, sin partos, vendidos desde el plantel de la campaña. Es el mismo conteo del reporte.", False)
        lblTarjetaLotes = CrearTarjeta("Lotes involucrados", "Lotes de la campaña: sus cerdos vendidos reparten el costo.", False)
    End Sub

    Private Function CrearTarjeta(titulo As String, ayuda As String, destacada As Boolean) As Label
        Dim pnl As New Panel With {
            .Size = New Size(240, 64),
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
        Dim tlp As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 3,
            .RowCount = 6,
            .BackColor = Color.White
        }
        tlp.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(SizeType.Absolute, 28))
        tlp.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(SizeType.Percent, 100))
        tlp.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(SizeType.Absolute, 190))
        For i As Integer = 0 To 5
            tlp.RowStyles.Add(New System.Windows.Forms.RowStyle(SizeType.Absolute, 22))
        Next

        lblDesgloseBase = AgregarFilaDesglose(tlp, 0, "", "Planilla de Engorde  (costo base, entra siempre)", False, Color.Empty,
                                              "Parte proporcional de las planillas del plantel de la campaña que corresponde al personal de Engorde.")
        lblDesgloseAgrPlanilla = AgregarFilaDesglose(tlp, 1, "+", "Agregados de planilla  (trabajadores añadidos que cobran por planilla)", False, Color.Empty,
                                                     "Parte proporcional de la planilla donde cobra cada trabajador agregado (puede ser Oficina, Molino, etc.).")
        lblDesgloseAgrEventual = AgregarFilaDesglose(tlp, 2, "+", "Agregados eventuales  (días pagados como eventual)", False, Color.Empty,
                                                     "Pagos eventuales de los trabajadores agregados, según los días pagados dentro del rango.")
        lblDesgloseTotal = AgregarFilaDesglose(tlp, 3, "=", "COSTO TOTAL PRORRATEADO", True, colorCrema,
                                               "Suma de los tres conceptos anteriores. Es el costo de personal que se carga a la campaña.")
        lblDesgloseLechones = AgregarFilaDesglose(tlp, 4, "÷", "Cerdos vendidos desde el plantel de la campaña", False, Color.Empty,
                                                  "Cerdos de los lotes de la campaña, sin partos, vendidos desde su plantel: entre ellos se reparte el costo (igual que el reporte).")
        lblDesgloseCostoLechon = AgregarFilaDesglose(tlp, 5, "=", "COSTO DE PERSONAL POR CERDO VENDIDO", True, Color.FromArgb(226, 242, 167),
                                                     "Resultado final: Costo total prorrateado / Cerdos vendidos. Es el monto del reporte (PERSONAL EN AREA).")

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

    Private Sub MostrarLineaTiempo(rs1 As DataRow, rs4 As DataRow)
        If rs1 Is Nothing Then Return
        lblTarjetaRango.Text = RangoFechas(Valor(rs1, "Campaña_Inicio"), Valor(rs1, "Campaña_Fin"))
        Dim plantel As Object = Valor(rs1, "PlantelCampaña")
        lblTarjetaPlantel.Text = If(IsDBNull(plantel), "-", "Plantel " & Convert.ToInt32(plantel).ToString("00"))
        Dim vendidos As Decimal? = Dec(rs1, "TotalVendidos_Reporte")
        lblTarjetaVendidos.Text = If(vendidos.HasValue, vendidos.Value.ToString("#,##0"), "Sin dato")
        lblTarjetaLotes.Text = TextoValor(Valor(rs1, "LotesInvolucrados"))
        ToolTip1.SetToolTip(lblTarjetaLotes, "Lotes de la campaña considerados para el rango: " & lblTarjetaLotes.Text)

        ' Subtítulo: rango efectivo (RS4) con sus días
        Dim inicio As Object = If(rs4 IsNot Nothing, Valor(rs4, "RangoInicio"), Valor(rs1, "Campaña_Inicio"))
        Dim fin As Object = If(rs4 IsNot Nothing, Valor(rs4, "RangoFin"), Valor(rs1, "Campaña_Fin"))
        Dim dias As Object = Valor(rs1, "DiasRangoPersonal")
        If IsDBNull(dias) AndAlso rs4 IsNot Nothing Then dias = Valor(rs4, "DiasRango")
        LblSubtitulo.Text = "Campaña N° " & idCampaña &
                            "   ·   Rango del personal: " & TextoFecha(inicio, "dd/MM/yyyy") & " al " & TextoFecha(fin, "dd/MM/yyyy") &
                            If(IsDBNull(dias), "", " (" & dias.ToString() & " días)")
    End Sub

    Private Sub MostrarTotales(rs4 As DataRow, dsDatos As DataSet)
        If rs4 Is Nothing Then Return

        Dim total As Decimal? = Dec(rs4, "CostoTotal_Prorrateado")
        ' Si el PA no trajera las columnas nuevas, el total completo se toma como costo base
        Dim baseArea As Decimal? = If(rs4.Table.Columns.Contains("Costo_Base_PorArea"), Dec(rs4, "Costo_Base_PorArea"), total)
        Dim agrPlanilla As Decimal = If(Dec(rs4, "Costo_Agregados_Planilla"), 0D)
        Dim agrEventual As Decimal = If(Dec(rs4, "Costo_Agregados_Eventuales"), 0D)
        Dim lechones As Decimal? = Dec(rs4, "TotalVendidos_Reporte")
        Dim costoLechon As Decimal? = Dec(rs4, "CostoPersonal_XVendido_Reporte")

        lblDesgloseBase.Text = TextoMonto(baseArea)
        lblDesgloseAgrPlanilla.Text = TextoMonto(agrPlanilla)
        lblDesgloseAgrEventual.Text = TextoMonto(agrEventual)
        lblDesgloseAgrPlanilla.ForeColor = If(agrPlanilla = 0, Color.Gray, Color.Black)
        lblDesgloseAgrEventual.ForeColor = If(agrEventual = 0, Color.Gray, Color.Black)
        lblDesgloseTotal.Text = TextoMonto(total)
        lblDesgloseLechones.Text = If(lechones.HasValue, lechones.Value.ToString("#,##0"), "Sin dato")
        lblDesgloseCostoLechon.Text = If(costoLechon.HasValue, "S/ " & costoLechon.Value.ToString("#,##0.0000"), "No se puede calcular")

        ' Resultado principal
        Dim cantAgregados As Integer = If(dsDatos.Tables.Count >= 6, ContarIdsAgregadosIncluidos(dsDatos.Tables(4)), 0)
        If costoLechon.HasValue Then
            PnlCostoLechon.BackColor = colorVerdeBarra
            LblCostoLechon.Text = "S/ " & costoLechon.Value.ToString("#,##0.0000")
            LblCostoLechonNota.Text = TextoMonto(total) & "  ÷  " & lechones.Value.ToString("#,##0") & " cerdos vendidos" & vbCrLf & vbCrLf &
                                      If(cantAgregados > 0,
                                         "Incluye " & cantAgregados & " trabajador(es) agregado(s) a mano.",
                                         "Solo personal de Engorde (sin agregados).")
        Else
            PnlCostoLechon.BackColor = Color.FromArgb(150, 90, 30)
            LblCostoLechon.Text = "Sin dato"
            LblCostoLechonNota.Text = "No hay cerdos vendidos desde el plantel de la campaña, por eso no se puede dividir." & vbCrLf &
                                      "Costo total de personal: " & TextoMonto(total)
        End If

        ' Nota del costo bruto: informativo, NO es el costo de engorde
        Dim bruto As Decimal? = Dec(rs4, "CostoTotal_Bruto")
        Dim periodos As Object = Valor(rs4, "TotalPeriodosPago")
        LblNotaBruto.Text = "Solo referencia: las planillas completas involucradas suman " & TextoMonto(bruto) &
                            If(IsDBNull(periodos), "", " en " & periodos.ToString() & " pagos") &
                            "; NO es el costo de engorde, solo se carga la parte proporcional del área." &
                            TextoConPlantel(rs4)
    End Sub

    ' Referencia: lo que mostraba antes este detalle (solo lotes que pasaron por Plantel 01 o 02)
    Private Shared Function TextoConPlantel(rs4 As DataRow) As String
        Dim vendidos As Decimal? = Dec(rs4, "TotalVendidos_ConPlantel")
        Dim costo As Decimal? = Dec(rs4, "CostoPersonal_XVendido_ConPlantel")
        If Not vendidos.HasValue OrElse Not costo.HasValue Then Return ""
        Return "  Contando solo los " & vendidos.Value.ToString("#,##0") & " vendidos de lotes que pasaron por Plantel 01/02 saldría S/ " &
               costo.Value.ToString("#,##0.0000") & " (solo referencia)."
    End Function
#End Region

#Region "Personal considerado (RS2)"
    Private Sub ConstruirLeyendaOrigen()
        FlpLeyendaOrigen.Controls.Add(CrearEtiquetaLeyenda(ORIGEN_AREA, "entra siempre por su área", colorFondoArea, colorTextoArea))
        FlpLeyendaOrigen.Controls.Add(CrearEtiquetaLeyenda(ORIGEN_AGR_PLANILLA, "añadido, cobra por planilla", colorFondoAgrPlanilla, colorTextoAgrPlanilla))
        FlpLeyendaOrigen.Controls.Add(CrearEtiquetaLeyenda(ORIGEN_AGR_EVENTUAL, "añadido, pago eventual", colorFondoEventual, colorTextoEventual))
        lblConteoPersonal = New Label With {.AutoSize = True, .Font = New Font("Verdana", 8.25!, FontStyle.Bold), .ForeColor = colorVerdeOscuro,
                                            .Margin = New Padding(16, 6, 0, 0)}
        FlpLeyendaOrigen.Controls.Add(lblConteoPersonal)
    End Sub

    Private Function CrearEtiquetaLeyenda(origen As String, explicacion As String, fondo As Color, texto As Color) As Label
        Return New Label With {
            .AutoSize = True,
            .Text = " " & origen & ": " & explicacion & " ",
            .BackColor = fondo,
            .ForeColor = texto,
            .Font = New Font("Verdana", 7.5!, FontStyle.Bold),
            .Padding = New Padding(4),
            .Margin = New Padding(0, 2, 8, 0)
        }
    End Function

    Private Sub MostrarPersonal(dt As DataTable)
        dtgPersonal.DataSource = dt

        ' Una persona puede salir en más de una fila (planilla y eventual): se cuentan IDs distintos
        Dim distintos As Integer = 0
        If dt.Columns.Contains("idPersona") Then
            distintos = dt.DefaultView.ToTable(True, "idPersona").Rows.Count
        Else
            distintos = dt.Rows.Count
        End If
        TabPersonal.Text = "Personal considerado (" & distintos & ")"
        lblConteoPersonal.Text = distintos & " trabajador(es) distinto(s)" &
                                 If(dt.Rows.Count <> distintos, "  ·  " & dt.Rows.Count & " filas: una persona puede figurar como planilla y como eventual", "")
    End Sub

    Private Sub dtgPersonal_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgPersonal.InitializeLayout
        Try
            Dim band As UltraGridBand = e.Layout.Bands(0)
            OcultarColumnas(band, "idPersona", "Area")
            OrdenarColumnas(band, "Origen", "Trabajador", "Plantel", "Área")
            Titulo(band, "Plantel", "Cobra en planilla de")
            Titulo(band, "Área", "Área asignada")
            If band.Columns.Exists("Origen") Then
                band.Columns("Origen").CellAppearance.FontData.Bold = DefaultableBoolean.True
                band.Columns("Origen").CellAppearance.TextHAlign = HAlign.Center
            End If
            AplicarAyudaColumnas(band)
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub dtgPersonal_InitializeRow(sender As Object, e As InitializeRowEventArgs) Handles dtgPersonal.InitializeRow
        If Not e.Row.Cells.Exists("Origen") Then Return
        Dim celda As UltraGridCell = e.Row.Cells("Origen")
        Select Case Convert.ToString(celda.Value).Trim().ToUpper()
            Case ORIGEN_AREA
                PintarCelda(celda, colorFondoArea, colorTextoArea)
            Case ORIGEN_AGR_PLANILLA
                PintarCelda(celda, colorFondoAgrPlanilla, colorTextoAgrPlanilla)
            Case ORIGEN_AGR_EVENTUAL
                PintarCelda(celda, colorFondoEventual, colorTextoEventual)
        End Select
        If e.Row.Cells.Exists("Plantel") AndAlso Not EsPlantelReproduccion(e.Row.Cells("Plantel").Value) Then
            e.Row.Cells("Plantel").ToolTipText = "Cobra en una planilla que no es de plantel: solo se considera su parte proporcional."
        End If
    End Sub
#End Region

#Region "Detalle por planilla (RS3)"
    Private Sub MostrarPlanillas(dt As DataTable)
        dtgPlanillas.DataSource = dt
        TabPlanillas.Text = "Detalle por planilla (" & dt.Rows.Count & ")"
    End Sub

    Private Sub dtgPlanillas_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgPlanillas.InitializeLayout
        Try
            Dim band As UltraGridBand = e.Layout.Bands(0)
            OrdenarColumnas(band, "Tipo", "Planilla De", "Periodo", "Periodo Inicio", "Periodo Fin",
                            "Dias Totales Periodo", "Dias en Rango", "% Dias", "Total Personas", "Personas Area", "% Area",
                            "Monto Original", "Base Prorraterada", "ExtraProrrateada", "Monto Prorrateado", "idPago")
            Titulo(band, "Planilla De", "Planilla de")
            Titulo(band, "Dias Totales Periodo", "Días Periodo")
            Titulo(band, "Dias en Rango", "Días en Rango")
            Titulo(band, "% Dias", "% Días")
            Titulo(band, "Personas Area", "Personas Área")
            Titulo(band, "% Area", "% Área")
            Titulo(band, "Base Prorraterada", "Base Prorrateada")
            Titulo(band, "ExtraProrrateada", "Extra Prorrateado")
            Titulo(band, "idPago", "N° Pago")

            FormatoColumnas(band, FMT_MONTO, HAlign.Right, "Monto Original", "Base Prorraterada", "ExtraProrrateada", "Monto Prorrateado")
            FormatoColumnas(band, "dd/MM/yyyy", HAlign.Center, "Periodo Inicio", "Periodo Fin")
            FormatoColumnas(band, Nothing, HAlign.Right, "Dias Totales Periodo", "Dias en Rango", "% Dias", "Total Personas", "Personas Area", "% Area")
            If band.Columns.Exists("Monto Prorrateado") Then
                band.Columns("Monto Prorrateado").CellAppearance.FontData.Bold = DefaultableBoolean.True
                band.Columns("Monto Prorrateado").CellAppearance.BackColor = Color.FromArgb(244, 250, 230)
            End If
            AplicarAyudaColumnas(band)

            ' Totales: solo montos (sumar porcentajes o personas no tiene sentido)
            If dtgPlanillas.Rows.Count > 0 AndAlso band.Columns.Exists("Periodo") Then
                clsBasicas.Totales_Formato(dtgPlanillas, e, band.Columns("Periodo").Index)
                For Each key As String In {"Monto Original", "Base Prorraterada", "ExtraProrrateada", "Monto Prorrateado"}
                    If band.Columns.Exists(key) Then
                        band.Summaries.Add(SummaryType.Sum, band.Columns(key)).DisplayFormat = "{0:" & FMT_MONTO & "}"
                    End If
                Next
                e.Layout.Override.SummaryValueAppearance.BackColor = Color.Khaki
                e.Layout.Override.SummaryValueAppearance.FontData.Bold = DefaultableBoolean.True
                e.Layout.Override.SummaryValueAppearance.TextHAlign = HAlign.Right
            End If

            band.PerformAutoResizeColumns(False, PerformAutoSizeType.AllRowsInBand)
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub dtgPlanillas_InitializeRow(sender As Object, e As InitializeRowEventArgs) Handles dtgPlanillas.InitializeRow
        Dim esEventual As Boolean = e.Row.Cells.Exists("Tipo") AndAlso Convert.ToString(e.Row.Cells("Tipo").Value).Trim().ToUpper() = "EVENTUAL"
        If esEventual Then
            e.Row.Appearance.BackColor = colorFondoEventual
            e.Row.Cells("Tipo").Appearance.ForeColor = colorTextoEventual
            e.Row.Cells("Tipo").Appearance.FontData.Bold = DefaultableBoolean.True
            e.Row.Cells("Tipo").ToolTipText = "Pago eventual: los días son días PAGADOS a la persona agregada, no días calendario."
        End If

        If e.Row.Cells.Exists("Monto Prorrateado") Then
            Dim monto As Decimal = 0
            Decimal.TryParse(Convert.ToString(e.Row.Cells("Monto Prorrateado").Value), monto)
            If monto = 0 Then
                e.Row.Appearance.ForeColor = Color.Gray
                e.Row.Cells("Monto Prorrateado").ToolTipText = "Esta planilla cruza el rango pero no tiene personas del área: aporta 0."
            End If
        End If

        If e.Row.Cells.Exists("Planilla De") AndAlso Not EsPlantelReproduccion(e.Row.Cells("Planilla De").Value) Then
            PintarCelda(e.Row.Cells("Planilla De"), colorFondoAgrPlanilla, colorTextoAgrPlanilla)
            e.Row.Cells("Planilla De").ToolTipText = "Planilla de otra ubicación: solo entra la parte proporcional del trabajador agregado, no el resto de la planilla."
        End If
    End Sub
#End Region

#Region "Personas agregadas (RS5 + RS6)"
    Private Sub MostrarAgregados(dtResumen As DataTable, dtDetalle As DataTable)
        If Not TabResultados.TabPages.Contains(TabAgregados) Then
            TabResultados.TabPages.Insert(Math.Min(2, TabResultados.TabPages.Count), TabAgregados)
        End If
        TabAgregados.Text = "Personas agregadas (" & dtResumen.Rows.Count & ")"

        dvDetalleAgregados = New DataView(dtDetalle)
        dvDetalleAgregados.RowFilter = "1 = 0"
        dtgAgregadosDetalle.DataSource = dvDetalleAgregados

        dtgAgregados.DataSource = dtResumen
        If dtgAgregados.Rows.Count > 0 Then
            dtgAgregados.ActiveRow = dtgAgregados.Rows(0)
            FiltrarDetalleAgregado(dtgAgregados.Rows(0))
        Else
            LblDetalleAgregado.Text = "No hay personas agregadas"
        End If
    End Sub

    Private Sub dtgAgregados_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgAgregados.InitializeLayout
        Try
            Dim band As UltraGridBand = e.Layout.Bands(0)
            OrdenarColumnas(band, "idPersona", "Trabajador", "Estado", "Clasificacion", "Planillas Consideradas", "Monto Planilla", "Monto Eventual", "Mensaje")
            Titulo(band, "idPersona", "ID")
            Titulo(band, "Clasificacion", "Clasificación")
            FormatoColumnas(band, FMT_MONTO, HAlign.Right, "Monto Planilla", "Monto Eventual")
            FormatoColumnas(band, Nothing, HAlign.Center, "idPersona", "Planillas Consideradas")
            If band.Columns.Exists("Clasificacion") Then band.Columns("Clasificacion").CellAppearance.FontData.Bold = DefaultableBoolean.True
            If band.Columns.Exists("Mensaje") Then band.Columns("Mensaje").Width = 420
            AplicarAyudaColumnas(band)
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub dtgAgregados_InitializeRow(sender As Object, e As InitializeRowEventArgs) Handles dtgAgregados.InitializeRow
        Dim clasif As String = If(e.Row.Cells.Exists("Clasificacion"), Convert.ToString(e.Row.Cells("Clasificacion").Value).Trim().ToUpper(), "")
        If clasif.StartsWith("NO SE INCLUYE") Then
            e.Row.Appearance.BackColor = colorFondoAlerta
            e.Row.Appearance.ForeColor = colorTextoAlerta
        ElseIf clasif.StartsWith("YA ESTABA") Then
            e.Row.Appearance.BackColor = colorFondoNeutro
            ' La parte de planilla ya está dentro del costo base: se muestra solo como referencia
            If e.Row.Cells.Exists("Monto Planilla") Then
                e.Row.Cells("Monto Planilla").Appearance.ForeColor = Color.Gray
                e.Row.Cells("Monto Planilla").Appearance.FontData.Italic = DefaultableBoolean.True
                e.Row.Cells("Monto Planilla").ToolTipText = "Ya está incluido en el costo base por su área: NO se vuelve a sumar."
            End If
        ElseIf clasif.StartsWith("AGREGADO") Then
            e.Row.Appearance.BackColor = colorFondoArea
        End If
        If e.Row.Cells.Exists("Mensaje") Then e.Row.Cells("Mensaje").ToolTipText = Convert.ToString(e.Row.Cells("Mensaje").Value)
    End Sub

    Private Sub dtgAgregados_AfterRowActivate(sender As Object, e As EventArgs) Handles dtgAgregados.AfterRowActivate
        FiltrarDetalleAgregado(dtgAgregados.ActiveRow)
    End Sub

    Private Sub FiltrarDetalleAgregado(fila As UltraGridRow)
        If dvDetalleAgregados Is Nothing OrElse fila Is Nothing OrElse Not fila.IsDataRow Then Return
        If Not fila.Cells.Exists("idPersona") OrElse Not dvDetalleAgregados.Table.Columns.Contains("idPersona") Then Return

        Dim idPersona As String = Convert.ToString(fila.Cells("idPersona").Value)
        Dim idNumero As Long
        If dvDetalleAgregados.Table.Columns("idPersona").DataType Is GetType(String) Then
            dvDetalleAgregados.RowFilter = "idPersona = '" & idPersona.Replace("'", "''") & "'"
        ElseIf Long.TryParse(idPersona, idNumero) Then
            dvDetalleAgregados.RowFilter = "idPersona = " & idNumero
        Else
            dvDetalleAgregados.RowFilter = "1 = 0"
        End If

        Dim consideradas As Integer = 0, omitidas As Integer = 0
        Dim tieneSituacion As Boolean = dvDetalleAgregados.Table.Columns.Contains("Situacion")
        For Each r As DataRowView In dvDetalleAgregados
            If tieneSituacion AndAlso Convert.ToString(r("Situacion")).Trim().ToUpper() = "OMITIDA" Then omitidas += 1 Else consideradas += 1
        Next
        Dim nombre As String = If(fila.Cells.Exists("Trabajador"), Convert.ToString(fila.Cells("Trabajador").Value), "")
        LblDetalleAgregado.Text = "Planillas de " & nombre & " (ID " & idPersona & "):  " &
                                  If(dvDetalleAgregados.Count = 0, "sin pagos dentro del rango",
                                     consideradas & " considerada(s)" & If(omitidas > 0, "  ·  " & omitidas & " OMITIDA(S) - ver aviso en rojo", ""))
    End Sub

    Private Sub dtgAgregadosDetalle_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgAgregadosDetalle.InitializeLayout
        Try
            Dim band As UltraGridBand = e.Layout.Bands(0)
            OcultarColumnas(band, "idPersona", "Trabajador")
            OrdenarColumnas(band, "Situacion", "Tipo", "Planilla De", "Periodo", "Inicio", "Fin", "Monto", "idPago", "Aviso")
            Titulo(band, "Situacion", "Situación")
            Titulo(band, "Planilla De", "Planilla de")
            Titulo(band, "idPago", "N° Pago")
            FormatoColumnas(band, FMT_MONTO, HAlign.Right, "Monto")
            FormatoColumnas(band, "dd/MM/yyyy", HAlign.Center, "Inicio", "Fin")
            If band.Columns.Exists("Situacion") Then band.Columns("Situacion").CellAppearance.FontData.Bold = DefaultableBoolean.True
            If band.Columns.Exists("Aviso") Then band.Columns("Aviso").Width = 420
            AplicarAyudaColumnas(band)
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub dtgAgregadosDetalle_InitializeRow(sender As Object, e As InitializeRowEventArgs) Handles dtgAgregadosDetalle.InitializeRow
        If Not e.Row.Cells.Exists("Situacion") Then Return
        If Convert.ToString(e.Row.Cells("Situacion").Value).Trim().ToUpper() = "OMITIDA" Then
            e.Row.Appearance.BackColor = colorFondoAlerta
            e.Row.Appearance.ForeColor = colorTextoAlerta
            If e.Row.Cells.Exists("Monto") Then
                e.Row.Cells("Monto").Appearance.FontData.Strikeout = DefaultableBoolean.True
                e.Row.Cells("Monto").ToolTipText = "Monto OMITIDO: no se suma al costo."
            End If
            If e.Row.Cells.Exists("Aviso") Then
                e.Row.Cells("Aviso").Appearance.FontData.Bold = DefaultableBoolean.True
                e.Row.Cells("Aviso").ToolTipText = Convert.ToString(e.Row.Cells("Aviso").Value)
            End If
        Else
            PintarCelda(e.Row.Cells("Situacion"), colorFondoArea, colorTextoArea)
        End If
    End Sub
#End Region

#Region "Guía: ¿Cómo se calcula?"
    Private Sub ConstruirGuia()
        RtbGuia.Clear()
        GuiaTitulo("¿QUÉ MUESTRA ESTE REPORTE?")
        GuiaTexto("Cuánto cuesta el personal de Engorde por cada cerdo vendido de la campaña. " &
                  "El cálculo lo hace la base de datos; esta pantalla lo muestra y explica de dónde sale cada sol.")

        GuiaTitulo("1. RANGO DE FECHAS DEL PERSONAL")
        GuiaTexto("Va desde la APERTURA DE LLENADO hasta el FIN DE VENTA de la campaña " &
                  "(el mismo rango que usan los gastos veterinarios de Engorde). " &
                  "Solo se carga el personal pagado dentro de ese rango (tarjeta resaltada en verde).")

        GuiaTitulo("2. COSTO BASE (entra siempre)")
        GuiaTexto("Planillas del plantel de la campaña (quincena o mensual), enviadas y aprobadas, que crucen el rango. De cada planilla se toma solo la parte que le corresponde al área:")
        GuiaFormula("Monto prorrateado = (Base + Extra) x % Área x % Días")
        GuiaItem("% Área = personas de Engorde del plantel / personas de la planilla")
        GuiaItem("% Días = días de la planilla dentro del rango / días de la planilla")
        GuiaTexto("Ejemplo: quincena de S/ 20,000 con 30 personas, 6 del área, y 10 de sus 15 días dentro del rango:  20,000 x 6/30 x 10/15 = S/ 2,666.67")
        GuiaTexto("Importante: las planillas son por UBICACIÓN (Plantel 03, Oficina...), no por área. El área de cada persona se toma de su asignación.")

        GuiaTitulo("3. TRABAJADORES AGREGADOS (solo si se agregan)")
        GuiaTexto("Se agregan o quitan con el botón de trabajadores de la etapa Engorde, en el reporte principal. Quedan guardados solo para esa campaña y esa etapa.")
        GuiaItem("Agregado de planilla: se abre la planilla donde cobra (puede ser Oficina, Molino, etc.) y se suma SU parte proporcional con la misma fórmula. " &
                 "No es su sueldo individual, y los demás de esa planilla no entran.")
        GuiaItem("Agregado eventual: Monto de la planilla eventual x días pagados a la persona dentro del rango / días pagados en la planilla. " &
                 "Solo cuentan los días con horas trabajadas.")
        GuiaItem("Ningún eventual entra por defecto, aunque sea del área.")

        GuiaTitulo("4. RESULTADO")
        GuiaFormula("Costo total = Costo base + Agregados de planilla + Agregados eventuales")
        GuiaFormula("Costo por cerdo vendido = Costo total / Cerdos vendidos desde el plantel de la campaña")
        GuiaTexto("Se cuentan los cerdos de los lotes de la campaña, sin partos, vendidos desde el plantel de la campaña: el mismo conteo del reporte " &
                  "(y de alimento y gastos veterinarios). Por eso este detalle y PERSONAL EN AREA del reporte muestran siempre el mismo monto. " &
                  "Como referencia, la nota inferior muestra cuánto saldría contando solo los lotes que pasaron por Plantel 01/02.")

        GuiaTitulo("CASOS QUE SE PUEDEN PRESENTAR")
        GuiaItem("Dónde está asignada una persona y dónde cobra pueden ser distintos: alguien de Engorde puede cobrar en la planilla de Oficina. " &
                 "Esa planilla no entra en el costo base; si se le añade, se suma su parte proporcional y figura como AGREGADO - PLANILLA.")
        GuiaItem("Una persona puede aparecer dos veces en ""Personal considerado"" (como planilla y como eventual, en fechas distintas). " &
                 "El conteo de trabajadores cuenta personas distintas.")
        GuiaItem("Planillas en gris con monto 0: cruzan el rango pero no tienen a nadie del área. Se muestran para que se vea que se revisaron.")
        GuiaItem("Filas en naranja (EVENTUAL): en esas filas los ""días"" son días pagados a la persona, no días calendario.")
        GuiaItem("Sin doble conteo: si alguien cobró en dos planillas en las mismas fechas se toma una (prioridad: la del plantel de la campaña) y la otra aparece como OMITIDA con su aviso. " &
                 "Un día eventual ya cubierto por una planilla contada tampoco se suma.")
        GuiaItem("""YA ESTABA - PLANILLA"": se agregó a alguien que ya entraba por su área. Su monto se muestra en gris solo como referencia: ya está dentro del costo base y no se suma otra vez.")
        GuiaItem("""NO SE INCLUYE"": el ID no existe o la persona no tiene pagos en el rango. El mensaje explica el motivo y el total no cambia.")
        GuiaItem("Si no hay cerdos vendidos desde el plantel de la campaña se muestra el costo total, pero no se puede calcular el costo por cerdo.")
        GuiaItem("""Planillas completas involucradas"" (costo bruto) es solo referencia: suma todo lo pagado en esas planillas, incluido personal de otras áreas. NO es el costo de engorde.")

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
        GuiaAgregar(texto, New Font("Consolas", 10.0!, FontStyle.Bold), colorTextoAgrPlanilla, False, 28)
    End Sub
#End Region

#Region "Ayuda de columnas y formato de grillas"
    Private Shared ReadOnly AyudaColumnas As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase) From {
        {"Tipo", "PLANILLA = quincena o mensual. EVENTUAL = pago semanal de eventuales (solo entra si se agregó a la persona)."},
        {"Planilla De", "Ubicación de la planilla (Plantel 03, Oficina...). Las planillas son por ubicación, no por área."},
        {"Periodo", "Nombre del período de pago."},
        {"Periodo Inicio", "Fecha de inicio del período de pago."},
        {"Periodo Fin", "Fecha de fin del período de pago."},
        {"Dias Totales Periodo", "Días que dura el período. En filas EVENTUAL: días pagados que se le cuentan a la persona."},
        {"Dias en Rango", "Días del período dentro del rango del personal. En filas EVENTUAL: días pagados dentro del rango."},
        {"% Dias", "Días en Rango / Días Periodo."},
        {"Total Personas", "Personas pagadas en la planilla."},
        {"Personas Area", "Personas de Engorde en la planilla (incluye a los agregados contados en ella)."},
        {"% Area", "Personas Área / Total Personas."},
        {"Monto Original", "Base total de la planilla, SIN el extra. Es lo pagado a todas sus personas."},
        {"Base Prorraterada", "Base(Original) x % Área x % Días."},
        {"ExtraProrrateada", "Extra (horas extra, bonos) x % Área x % Días."},
        {"Monto Prorrateado", "Lo que esta planilla aporta al costo de engorde = Base prorrateada + Extra prorrateado."},
        {"idPago", "Número de la planilla en el sistema."},
        {"Origen", "POR AREA = entra siempre por su área. AGREGADO = añadido al cálculo (por planilla o eventual)."},
        {"Trabajador", "Nombre del trabajador."},
        {"Plantel", "Ubicación de la planilla donde cobra (puede ser Oficina aunque esté asignado a un plantel)."},
        {"Área", "Área asignada en el plantel de la campaña (Engorde...)."},
        {"idPersona", "ID de la persona."},
        {"Estado", "Estado del trabajador en el sistema."},
        {"Clasificacion", "Cómo se trató a la persona agregada: AGREGADO (suma), YA ESTABA (ya entraba por su área) o NO SE INCLUYE."},
        {"Planillas Consideradas", "Cantidad de planillas en las que se le consideró."},
        {"Monto Planilla", "Su parte proporcional en planillas. En YA ESTABA ya está dentro del costo base y no se vuelve a sumar."},
        {"Monto Eventual", "Lo que suma por pagos eventuales dentro del rango."},
        {"Mensaje", "Explicación de cómo se trató a la persona."},
        {"Situacion", "CONSIDERADA = suma al costo. OMITIDA = no suma (esas fechas ya estaban cubiertas por otra planilla)."},
        {"Aviso", "Motivo por el que la planilla fue omitida."},
        {"Monto", "Monto que aporta esta planilla para la persona."},
        {"Inicio", "Inicio del período."},
        {"Fin", "Fin del período."}
    }

    Private Shared Sub AplicarAyudaColumnas(band As UltraGridBand)
        For Each col As UltraGridColumn In band.Columns
            Dim ayuda As String = Nothing
            If AyudaColumnas.TryGetValue(col.Key, ayuda) Then col.Header.ToolTipText = ayuda
        Next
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
        If IsDBNull(v) OrElse v Is Nothing Then Return Nothing
        Return Convert.ToDecimal(v)
    End Function

    Private Shared Function TextoMonto(valor As Decimal?) As String
        If Not valor.HasValue Then Return "-"
        Return "S/ " & valor.Value.ToString(FMT_MONTO)
    End Function

    Private Shared Function TextoFecha(valor As Object, formato As String) As String
        If valor Is Nothing OrElse IsDBNull(valor) Then Return "- / - / -"
        Return Convert.ToDateTime(valor).ToString(formato)
    End Function

    Private Shared Function RangoFechas(inicio As Object, fin As Object) As String
        Return TextoFecha(inicio, "dd/MM/yyyy") & "  -  " & TextoFecha(fin, "dd/MM/yyyy")
    End Function

    Private Shared Function TextoValor(valor As Object) As String
        If valor Is Nothing OrElse IsDBNull(valor) Then Return "-"
        Return valor.ToString()
    End Function

    Private Shared Function NombreArea(idArea As Object) As String
        If idArea Is Nothing OrElse IsDBNull(idArea) Then Return "(sin área en el plantel)"
        Select Case Convert.ToString(idArea).Trim()
            Case "1" : Return "MATERNIDAD"
            Case "2" : Return "GESTACIÓN"
            Case "3" : Return "RECRÍA"
            Case "4" : Return "ENGORDE"
            Case "11" : Return "CHANCHILLAS"
            Case "" : Return "(sin área en el plantel)"
            Case Else : Return "Área " & Convert.ToString(idArea).Trim()
        End Select
    End Function

    Private Shared Function EsPlantelReproduccion(planilla As Object) As Boolean
        Dim texto As String = Convert.ToString(planilla).Trim().ToUpper()
        Return texto = "" OrElse texto.Contains("PLANTEL")
    End Function

    ''' <summary>Personas agregadas que efectivamente suman al costo (excluye YA ESTABA - PLANILLA y NO SE INCLUYE).</summary>
    Private Shared Function ContarIdsAgregadosIncluidos(dtResumen As DataTable) As Integer
        If Not dtResumen.Columns.Contains("Clasificacion") Then Return 0
        Dim total As Integer = 0
        For Each fila As DataRow In dtResumen.Rows
            Dim c As String = Convert.ToString(fila("Clasificacion")).Trim().ToUpper()
            If c.StartsWith("AGREGADO") OrElse c.Contains("AGREGADO EVENTUAL") Then total += 1
        Next
        Return total
    End Function
#End Region

#Region "Barra de opciones"
    Private Sub BtnExportar_Click(sender As Object, e As EventArgs) Handles BtnExportar.Click
        Try
            Dim sufijo As String = "-ENGORDE-CAMPANA-" & idCampaña & "-"
            If TabResultados.SelectedTab Is TabPlanillas Then
                clsBasicas.ExportarExcel("COSTO-PERSONAL-PLANILLAS" & sufijo, dtgPlanillas)
            ElseIf TabResultados.SelectedTab Is TabPersonal Then
                clsBasicas.ExportarExcel("COSTO-PERSONAL-TRABAJADORES" & sufijo, dtgPersonal)
            ElseIf TabResultados.SelectedTab Is TabAgregados Then
                clsBasicas.ExportarExcel("COSTO-PERSONAL-AGREGADOS" & sufijo, dtgAgregados)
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
