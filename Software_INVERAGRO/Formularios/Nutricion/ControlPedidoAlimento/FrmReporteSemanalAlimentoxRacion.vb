Imports System.Windows.Forms.DataVisualization.Charting
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

'Las cantidades salen de la vista vw_alimento_cerdo: esta pantalla solo filtra y muestra.
Public Class FrmReporteSemanalAlimentoxRacion
    Const SEMANAS_INICIALES As Integer = 8
    ReadOnly columnasCantidad As String() = {"Pedido", "Enviado", "En Camino", "Recepcionado"}

    Dim cn As New cnControlAlimento
    Dim unidadConsultada As String = "TN"
    Dim dsReporte As DataSet

    Private Sub FrmReporteSemanalAlimentoxRacion_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Inicializar()
            ListarPlanteles(New cnUbicacion().Cn_ListarPlanteles())
            Consultar()
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub Inicializar()
        'Últimas semanas completas, de domingo a sábado, incluida la actual
        Dim domingo As Date = Date.Today.AddDays(-Date.Today.DayOfWeek)
        DtpDesde.Value = domingo.AddDays(-7 * (SEMANAS_INICIALES - 1))
        DtpHasta.Value = domingo.AddDays(6)

        CmbUnidad.Items.AddRange(New Object() {"TN", "KG"})
        CmbUnidad.SelectedIndex = 0
        CmbMostrar.Items.AddRange(columnasCantidad)
        CmbMostrar.SelectedIndex = 0

        clsBasicas.Formato_Tablas_Grid(DtgSemanas)
        clsBasicas.Formato_Tablas_Grid(DtgRaciones)
        PrepararGrafico()
    End Sub

    Private Sub ListarPlanteles(origen As DataTable)
        Dim tb As New DataTable
        tb.Columns.Add("id", GetType(Integer))
        tb.Columns.Add("nombre", GetType(String))
        tb.Rows.Add(0, "TODOS LOS PLANTELES")
        For Each fila As DataRow In origen.Rows
            tb.Rows.Add(CInt(fila(0)), fila(1).ToString())
        Next
        CmbUbicacion.DisplayMember = "nombre"
        CmbUbicacion.ValueMember = "id"
        CmbUbicacion.DataSource = tb
    End Sub

    Private Sub BtnBuscar_Click(sender As Object, e As EventArgs) Handles BtnBuscar.Click
        If DtpDesde.Value.Date > DtpHasta.Value.Date Then
            msj_advert("La fecha Desde no puede ser mayor que la fecha Hasta")
            Return
        End If
        Consultar()
    End Sub

    Private Sub Consultar()
        If BackgroundWorker1.IsBusy Then Return

        Dim obj As New coControlAlimento With {
            .FechaDesde = DtpDesde.Value.Date,
            .FechaHasta = DtpHasta.Value.Date,
            .IdUbicacion = CInt(CmbUbicacion.SelectedValue),
            .Unidad = CmbUnidad.Text
        }
        unidadConsultada = obj.Unidad
        Bloquear(True)
        BackgroundWorker1.RunWorkerAsync(obj)
    End Sub

    Private Sub Bloquear(ocupado As Boolean)
        Ptbx_Cargando.Visible = ocupado
        GrupoFiltros.Enabled = Not ocupado
        PanelMostrar.Enabled = Not ocupado
        BarraOpciones.Enabled = Not ocupado
    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        e.Result = cn.Cn_ReporteSemanalPedidoAlimento(CType(e.Argument, coControlAlimento))
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        If IsDisposed Then Return
        Bloquear(False)
        Try
            If e.Error IsNot Nothing Then
                msj_advert("Error al Cargar los Datos: " & e.Error.Message)
                Return
            End If
            MostrarDatos(CType(e.Result, DataSet))
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    'Tablas del procedimiento: 0 semanas, 1 semana por plantel, 2 semana por ración
    Private Sub MostrarDatos(ds As DataSet)
        dsReporte = ds
        LblTotalPedido.Text = Total("Pedido")
        LblTotalEnviado.Text = Total("Enviado")
        LblTotalEnCamino.Text = Total("En Camino")
        LblTotalRecepcionado.Text = Total("Recepcionado")

        ds.Relations.Add(New DataRelation("Planteles", ds.Tables(0).Columns("InicioSemana"), ds.Tables(1).Columns("InicioSemana"), False))
        DtgSemanas.DataSource = ds.Tables(0)
        MostrarGrafico(ds.Tables(0))
        MostrarRaciones()
    End Sub

    Private Function Total(columna As String) As String
        Dim suma As Decimal = dsReporte.Tables(0).AsEnumerable().Sum(Function(f) f.Field(Of Decimal)(columna))
        Return suma.ToString(FormatoCantidad()) & " " & unidadConsultada
    End Function

    Private Function FormatoCantidad() As String
        Return If(unidadConsultada = "TN", "#,##0.000", "#,##0.###")
    End Function

#Region "Gráfico"
    Private Sub PrepararGrafico()
        Dim gris As Color = Color.FromArgb(82, 81, 78)
        Dim fuente As New Font("Segoe UI", 8.5!)

        Dim area As New ChartArea("Semanas")
        area.AxisX.MajorGrid.Enabled = False
        area.AxisX.MajorTickMark.Enabled = False
        area.AxisX.LineColor = Color.Silver
        area.AxisX.LabelStyle.Font = fuente
        area.AxisX.LabelStyle.ForeColor = gris
        area.AxisY.MajorGrid.LineColor = Color.FromArgb(230, 230, 226)
        area.AxisY.MajorTickMark.Enabled = False
        area.AxisY.LineColor = Color.Transparent
        area.AxisY.LabelStyle.Font = fuente
        area.AxisY.LabelStyle.ForeColor = gris
        area.AxisY.LabelStyle.Format = "#,##0"
        GraficoSemanas.ChartAreas.Add(area)

        GraficoSemanas.Legends.Add(New Legend("Leyenda") With {
            .Docking = Docking.Top, .Alignment = StringAlignment.Near, .Font = fuente, .ForeColor = gris})
        GraficoSemanas.Titles.Add(New Title("", Docking.Top, New Font("Segoe UI", 9.0!, FontStyle.Bold), gris) With {
            .Alignment = ContentAlignment.MiddleLeft})

        AgregarSerie("Pedido", Color.FromArgb(42, 120, 214))
        AgregarSerie("Recepcionado", Color.FromArgb(0, 131, 0))
    End Sub

    Private Sub AgregarSerie(nombre As String, color As Color)
        Dim serie As New Series(nombre) With {
            .ChartArea = "Semanas", .Legend = "Leyenda", .ChartType = SeriesChartType.Column, .Color = color,
            .BorderColor = Drawing.Color.White, .BorderWidth = 1, .IsXValueIndexed = True}
        serie("PointWidth") = "0.6"
        serie("MaxPixelPointWidth") = "50"
        GraficoSemanas.Series.Add(serie)
    End Sub

    Private Sub MostrarGrafico(semanas As DataTable)
        GraficoSemanas.Titles(0).Text = "Pedido y recepcionado por semana (" & unidadConsultada & ")"
        For Each serie As Series In GraficoSemanas.Series
            serie.Points.Clear()
            For Each fila As DataRow In semanas.Select("", "InicioSemana ASC")
                Dim cantidad As Decimal = CDec(fila(serie.Name))
                Dim i As Integer = serie.Points.AddXY(CDate(fila("Del")).ToString("dd/MM"), cantidad)
                serie.Points(i).ToolTip = String.Format("{0} {1}, del {2:dd/MM/yyyy} al {3:dd/MM/yyyy}{4}{5}: {6} {7}",
                    fila("Semana"), fila("Año"), fila("Del"), fila("Al"), vbCrLf,
                    serie.Name, cantidad.ToString(FormatoCantidad()), unidadConsultada)
            Next
        Next
        GraficoSemanas.ChartAreas(0).RecalculateAxesScale()
    End Sub
#End Region

#Region "Raciones por semana"
    Private Sub CmbMostrar_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbMostrar.SelectedIndexChanged
        If dsReporte Is Nothing Then Return
        Try
            MostrarRaciones()
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    'Una fila por semana y una columna por ración, con la cantidad elegida en "Mostrar"
    Private Sub MostrarRaciones()
        Dim columnaCantidad As String = CmbMostrar.Text
        Dim matriz As New DataTable
        For Each nombre As String In {"Año", "Semana", "Del", "Al"}
            matriz.Columns.Add(nombre, dsReporte.Tables(0).Columns(nombre).DataType)
        Next

        Dim filas As New Dictionary(Of Date, DataRow)
        For Each semana As DataRow In dsReporte.Tables(0).Rows
            filas(CDate(semana("InicioSemana"))) = matriz.Rows.Add(semana("Año"), semana("Semana"), semana("Del"), semana("Al"))
        Next
        For Each detalle As DataRow In dsReporte.Tables(2).Rows
            If CDec(detalle(columnaCantidad)) = 0 Then Continue For
            Dim racion As String = detalle("Ración").ToString()
            If Not matriz.Columns.Contains(racion) Then
                matriz.Columns.Add(racion, GetType(Decimal))
            End If
            filas(CDate(detalle("InicioSemana")))(racion) = detalle(columnaCantidad)
        Next

        Dim columnaTotal As DataColumn = matriz.Columns.Add("Total (" & unidadConsultada & ")", GetType(Decimal))
        For Each semana As DataRow In dsReporte.Tables(0).Rows
            filas(CDate(semana("InicioSemana")))(columnaTotal) = semana(columnaCantidad)
        Next
        DtgRaciones.DataSource = matriz
    End Sub

    Private Sub DtgRaciones_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles DtgRaciones.InitializeLayout
        FormatearGrilla(e, "Semana")

        'Con muchas raciones la grilla se desplaza y la semana y el total quedan fijos
        e.Layout.AutoFitStyle = AutoFitStyle.None
        e.Layout.UseFixedHeaders = True
        e.Layout.Override.FixedHeaderIndicator = FixedHeaderIndicator.None
        e.Layout.Override.WrapHeaderText = DefaultableBoolean.True
        Dim banda As UltraGridBand = e.Layout.Bands(0)
        banda.ColHeaderLines = 3
        For Each columna As UltraGridColumn In banda.Columns
            columna.Width = If(columna.DataType Is GetType(Decimal), 108, 82)
        Next
        banda.Columns("Año").Width = 50

        Dim total As UltraGridColumn = banda.Columns(banda.Columns.Count - 1)
        total.Header.VisiblePosition = 4
        total.Width = 100
        total.CellAppearance.BackColor = Color.FromArgb(234, 239, 239)
        total.CellAppearance.FontData.Bold = DefaultableBoolean.True
        For Each columna As UltraGridColumn In {banda.Columns("Año"), banda.Columns("Semana"), banda.Columns("Del"), banda.Columns("Al"), total}
            columna.Header.Fixed = True
        Next
    End Sub
#End Region

    Private Sub DtgSemanas_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles DtgSemanas.InitializeLayout
        FormatearGrilla(e, "Semana")
        For Each banda As UltraGridBand In e.Layout.Bands
            banda.Columns("InicioSemana").Hidden = True
        Next
    End Sub

    Private Sub FormatearGrilla(e As InitializeLayoutEventArgs, columnaConteo As String)
        Dim principal As UltraGridBand = e.Layout.Bands(0)
        principal.Summaries.Clear()
        principal.SummaryFooterCaption = "Totales (" & unidadConsultada & ") :"
        principal.Summaries.Add(SummaryType.Count, principal.Columns(columnaConteo)).DisplayFormat = "{0} semanas"

        For Each banda As UltraGridBand In e.Layout.Bands
            For Each columna As UltraGridColumn In banda.Columns
                If columna.DataType Is GetType(Decimal) Then
                    columna.Format = FormatoCantidad()
                    columna.CellAppearance.TextHAlign = HAlign.Right
                ElseIf columna.DataType Is GetType(Date) Then
                    columna.Format = "dd/MM/yyyy"
                    columna.CellAppearance.TextHAlign = HAlign.Center
                ElseIf columna.DataType Is GetType(Integer) Then
                    columna.CellAppearance.TextHAlign = HAlign.Center
                End If

                If banda Is principal AndAlso columna.DataType Is GetType(Decimal) Then
                    Dim suma As SummarySettings = principal.Summaries.Add(SummaryType.Sum, columna)
                    suma.DisplayFormat = "{0:" & FormatoCantidad() & "}"
                    suma.Appearance.TextHAlign = HAlign.Right
                End If
            Next
        Next
        e.Layout.Override.SummaryDisplayArea = SummaryDisplayAreas.BottomFixed
        e.Layout.Override.SummaryFooterAppearance.BackColor = Color.Khaki
        e.Layout.Override.SummaryValueAppearance.BackColor = Color.Khaki
        e.Layout.Override.SummaryValueAppearance.ForeColor = Color.Black
        e.Layout.Override.SummaryValueAppearance.FontData.Bold = DefaultableBoolean.True
    End Sub

    Private Sub BtnExportar_Click(sender As Object, e As EventArgs) Handles BtnExportar.Click
        Try
            Dim esSemanas As Boolean = TabDetalle.SelectedTab Is TabSemanas
            Dim grilla As UltraGrid = If(esSemanas, DtgSemanas, DtgRaciones)
            If grilla.Rows.Count = 0 Then
                msj_advert(MensajesSistema.mensajesGenerales("SIN_RESULTADOS"))
                Return
            End If
            clsBasicas.ExportarExcel(If(esSemanas, "REPORTE SEMANAL DE ALIMENTO - RESUMEN ", "REPORTE SEMANAL DE ALIMENTO - RACIONES " & CmbMostrar.Text.ToUpper() & " "), grilla)
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub BtnCerrar_Click(sender As Object, e As EventArgs) Handles BtnCerrar.Click
        Close()
    End Sub
End Class
