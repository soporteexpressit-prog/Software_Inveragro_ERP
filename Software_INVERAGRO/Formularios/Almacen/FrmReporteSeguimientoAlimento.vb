Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

'Reporte de respaldo del alimento de cerdo. Toda la lógica está en la vista vw_alimento_cerdo:
'esta pantalla solo filtra y muestra.
Public Class FrmReporteSeguimientoAlimento
    Dim cn As New cnControlAlimento
    Dim idsEngorde As New HashSet(Of Integer)
    Dim unidadConsultada As String = "TN"
    Dim cargandoFiltros As Boolean = False

    Private Sub FrmReporteSeguimientoAlimento_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Inicializar()
            ListarPlanteles()
            Consultar()
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub Inicializar()
        'Semana actual, de domingo a sábado como las demás pantallas
        DtpDesde.Value = Date.Today.AddDays(-Date.Today.DayOfWeek)
        DtpHasta.Value = DtpDesde.Value.AddDays(6)

        CmbUnidad.Items.AddRange(New Object() {"TN", "KG"})
        CmbUnidad.SelectedIndex = 0

        clsBasicas.Formato_Tablas_Grid(DtgPedidos)
        clsBasicas.Formato_Tablas_Grid(DtgRaciones)
        clsBasicas.Filtrar_Tabla(DtgPedidos, True)
        clsBasicas.Filtrar_Tabla(DtgRaciones, True)
        MostrarCampaña(False)
    End Sub

    Private Sub ListarPlanteles()
        Dim cnUbi As New cnUbicacion

        For Each fila As DataRow In cnUbi.Cn_ListarPlantelesEngorde().Rows
            idsEngorde.Add(CInt(fila(0)))
        Next
        LlenarCombo(CmbUbicacion, cnUbi.Cn_ListarPlanteles(), "TODOS LOS PLANTELES")
    End Sub

    Private Sub ListarCampañas()
        Dim obj As New coControlAlimento With {.IdUbicacion = IdSeleccionado(CmbUbicacion)}
        LlenarCombo(CmbCampaña, cn.Cn_ListarCampañasPorPlantel(obj), "TODAS LAS CAMPAÑAS")
    End Sub

    'Llena el combo con código y nombre, y agrega la opción "todos" con código 0
    Private Sub LlenarCombo(cmb As ComboBox, origen As DataTable, textoTodos As String)
        Dim tb As New DataTable
        tb.Columns.Add("id", GetType(Integer))
        tb.Columns.Add("nombre", GetType(String))
        tb.Rows.Add(0, textoTodos)
        For Each fila As DataRow In origen.Rows
            tb.Rows.Add(CInt(fila(0)), fila(1).ToString())
        Next

        cargandoFiltros = True
        Try
            cmb.DisplayMember = "nombre"
            cmb.ValueMember = "id"
            cmb.DataSource = tb
            cmb.SelectedIndex = 0
        Finally
            cargandoFiltros = False
        End Try
    End Sub

    Private Function IdSeleccionado(cmb As ComboBox) As Integer
        If cmb.SelectedValue Is Nothing Then Return 0
        Return CInt(cmb.SelectedValue)
    End Function

    'La campaña solo aplica a los planteles de engorde
    Private Sub MostrarCampaña(visible As Boolean)
        LblCampaña.Visible = visible
        CmbCampaña.Visible = visible
        If Not visible Then CmbCampaña.DataSource = Nothing
        ActualizarTodaCampaña()
    End Sub

    Private Sub ActualizarTodaCampaña()
        Dim hayCampaña As Boolean = IdSeleccionado(CmbCampaña) > 0
        ChkTodaCampaña.Visible = hayCampaña
        ChkTodaCampaña.Checked = hayCampaña
        ActualizarFechas()
    End Sub

    Private Sub ActualizarFechas()
        DtpDesde.Enabled = Not ChkTodaCampaña.Checked
        DtpHasta.Enabled = Not ChkTodaCampaña.Checked
    End Sub

    Private Sub CmbUbicacion_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbUbicacion.SelectedIndexChanged
        If cargandoFiltros Then Return
        Try
            Dim esEngorde As Boolean = idsEngorde.Contains(IdSeleccionado(CmbUbicacion))
            If esEngorde Then ListarCampañas()
            MostrarCampaña(esEngorde)
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub CmbCampaña_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbCampaña.SelectedIndexChanged
        If cargandoFiltros Then Return
        ActualizarTodaCampaña()
    End Sub

    Private Sub ChkTodaCampaña_CheckedChanged(sender As Object, e As EventArgs) Handles ChkTodaCampaña.CheckedChanged
        ActualizarFechas()
    End Sub

    Private Sub BtnBuscar_Click(sender As Object, e As EventArgs) Handles BtnBuscar.Click
        If Not ChkTodaCampaña.Checked AndAlso DtpDesde.Value.Date > DtpHasta.Value.Date Then
            msj_advert("La fecha Desde no puede ser mayor que la fecha Hasta")
            Return
        End If
        Consultar()
    End Sub

    Private Sub Consultar()
        If BackgroundWorker1.IsBusy Then Return

        Dim obj As New coControlAlimento With {
            .IdUbicacion = IdSeleccionado(CmbUbicacion),
            .IdCampana = IdSeleccionado(CmbCampaña),
            .Unidad = CmbUnidad.Text
        }
        If Not ChkTodaCampaña.Checked Then
            obj.FechaDesde = DtpDesde.Value.Date
            obj.FechaHasta = DtpHasta.Value.Date
        End If

        unidadConsultada = obj.Unidad
        Bloquear(True)
        BackgroundWorker1.RunWorkerAsync(obj)
    End Sub

    Private Sub Bloquear(ocupado As Boolean)
        Ptbx_Cargando.Visible = ocupado
        GrupoFiltros.Enabled = Not ocupado
        BarraOpciones.Enabled = Not ocupado
    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        e.Result = cn.Cn_ReporteSeguimientoAlimento(CType(e.Argument, coControlAlimento))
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

    'Tablas del procedimiento: 0 totales, 1 pedidos, 2 viajes, 3 raciones
    Private Sub MostrarDatos(ds As DataSet)
        Dim totales As DataRow = ds.Tables(0).Rows(0)
        LblTotalPedido.Text = FormatearTotal(totales("Pedido"))
        LblTotalEnviado.Text = FormatearTotal(totales("Enviado"))
        LblTotalEnCamino.Text = FormatearTotal(totales("En Camino"))
        LblTotalRecepcionado.Text = FormatearTotal(totales("Recepcionado"))
        LblTotalDistribuido.Text = FormatearTotal(totales("Distribuido"))

        ds.Relations.Add(New DataRelation("Viajes", ds.Tables(1).Columns("N° Pedido"), ds.Tables(2).Columns("N° Pedido"), False))
        DtgPedidos.DataSource = ds.Tables(1)
        DtgRaciones.DataSource = ds.Tables(3)
    End Sub

    Private Function FormatoCantidad() As String
        Return If(unidadConsultada = "TN", "#,##0.000", "#,##0.###")
    End Function

    Private Function FormatearTotal(valor As Object) As String
        Return CDec(valor).ToString(FormatoCantidad()) & " " & unidadConsultada
    End Function

    Private Sub DtgPedidos_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles DtgPedidos.InitializeLayout
        FormatearGrilla(e, "N° Pedido", {"Pedido", "Enviado", "En Camino", "Recepcionado"})
        If e.Layout.Bands.Count > 1 Then
            'El número de pedido ya se ve en la fila principal
            e.Layout.Bands(1).Columns("N° Pedido").Hidden = True
            'Los totales van solo en la grilla principal
            e.Layout.Bands(1).Override.AllowRowFiltering = DefaultableBoolean.False
        End If
    End Sub

    Private Sub DtgRaciones_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles DtgRaciones.InitializeLayout
        FormatearGrilla(e, "Ración", {"Pedido", "Enviado", "En Camino", "Recepcionado", "Distribuido"})
    End Sub

    Private Sub FormatearGrilla(e As InitializeLayoutEventArgs, columnaConteo As String, columnasSuma As String())
        For Each banda As UltraGridBand In e.Layout.Bands
            For Each columna As UltraGridColumn In banda.Columns
                If columna.DataType Is GetType(Decimal) Then
                    columna.Format = If(columna.Key.StartsWith("Sacos"), "#,##0.##", FormatoCantidad())
                    columna.CellAppearance.TextHAlign = HAlign.Right
                ElseIf columna.DataType Is GetType(Date) Then
                    columna.Format = "dd/MM/yyyy"
                    columna.CellAppearance.TextHAlign = HAlign.Center
                ElseIf columna.Key = "Estado" Then
                    columna.CellAppearance.TextHAlign = HAlign.Center
                End If
            Next
        Next

        Dim principal As UltraGridBand = e.Layout.Bands(0)
        principal.Summaries.Clear()
        principal.SummaryFooterCaption = "Totales (" & unidadConsultada & ") :"
        principal.Summaries.Add(SummaryType.Count, principal.Columns(columnaConteo)).DisplayFormat = "{0}"
        For Each nombre As String In columnasSuma
            Dim suma As SummarySettings = principal.Summaries.Add(SummaryType.Sum, principal.Columns(nombre))
            suma.DisplayFormat = "{0:" & FormatoCantidad() & "}"
            suma.Appearance.TextHAlign = HAlign.Right
        Next
        e.Layout.Override.SummaryFooterAppearance.BackColor = Color.Khaki
        e.Layout.Override.SummaryValueAppearance.BackColor = Color.Khaki
        e.Layout.Override.SummaryValueAppearance.ForeColor = Color.Black
        e.Layout.Override.SummaryValueAppearance.FontData.Bold = DefaultableBoolean.True
    End Sub

    Private Sub DtgPedidos_InitializeRow(sender As Object, e As InitializeRowEventArgs) Handles DtgPedidos.InitializeRow
        If Not e.Row.Band.Columns.Exists("Estado") Then Return

        Dim fondo As Color
        Select Case e.Row.Cells("Estado").Value.ToString()
            Case "RECEPCIONADO" : fondo = Color.LightGreen
            Case "EN CAMINO" : fondo = Color.LightSkyBlue
            Case "ENVIO PARCIAL" : fondo = Color.Gold
            Case "SIN ENVIAR" : fondo = Color.LightCoral
            Case Else : Return
        End Select
        With e.Row.Cells("Estado")
            .Appearance.BackColor = fondo
            .Appearance.FontData.Bold = DefaultableBoolean.True
            .ActiveAppearance.BackColor = fondo
            .SelectedAppearance.BackColor = fondo
        End With
    End Sub

    Private Sub BtnExportar_Click(sender As Object, e As EventArgs) Handles BtnExportar.Click
        Try
            Dim esPedidos As Boolean = TabDetalle.SelectedTab Is TabPedidos
            Dim grilla As UltraGrid = If(esPedidos, DtgPedidos, DtgRaciones)
            If grilla.Rows.Count = 0 Then
                msj_advert(MensajesSistema.mensajesGenerales("SIN_RESULTADOS"))
                Return
            End If
            clsBasicas.ExportarExcel(If(esPedidos, "SEGUIMIENTO DE ALIMENTO - PEDIDOS ", "SEGUIMIENTO DE ALIMENTO - RACIONES "), grilla)
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub BtnCerrar_Click(sender As Object, e As EventArgs) Handles BtnCerrar.Click
        Close()
    End Sub
End Class
