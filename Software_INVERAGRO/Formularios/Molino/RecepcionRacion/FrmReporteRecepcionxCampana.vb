Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class FrmReporteRecepcionxCampana
    ReadOnly colorViajes As Color = Color.FromArgb(110, 110, 105)
    ReadOnly colorEnviado As Color = Color.FromArgb(42, 120, 214)
    ReadOnly colorRecibido As Color = Color.FromArgb(54, 89, 60)
    ReadOnly colorCamino As Color = Color.FromArgb(214, 110, 0)

    'Ancho de cada columna de viajes; la tabla los ajusta en proporción al espacio
    ReadOnly anchosViajes As New Dictionary(Of String, Integer) From {
        {"Fecha", 92}, {"Comentario", 105}, {"Punto de Partida", 95}, {"Punto de Llegada", 98}, {"Conductor", 150},
        {"Transporte", 75}, {"Estado", 106}, {"Enviado (KG)", 84}, {"Recibido (KG)", 84}
    }

    Dim cn As New cnControlRecepcionAlimento
    Dim ds As New DataSet

    Public Sub New()
        InitializeComponent()
        Dim pantalla As Rectangle = Screen.PrimaryScreen.WorkingArea
        StartPosition = FormStartPosition.CenterScreen
        Size = New Size(Math.Min(1400, pantalla.Width), Math.Min(800, pantalla.Height))
    End Sub

    Private Sub FrmReporteRecepcionxCampana_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Inicializar()
            ListarPlanteles()
            If CmbCampaña.Value IsNot Nothing Then Consultar()
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Sub Inicializar()
        clsBasicas.Formato_Tablas_Grid(dtgListadoPreparacionRacion)
        clsBasicas.Formato_Tablas_Grid(DtgListadoConsolidadoRacion)
        clsBasicas.LlenarComboAnios(CmbAnios)
    End Sub

#Region "Filtros"
    Sub ListarPlanteles()
        Dim cnPlantel As New cnUbicacion
        LlenarCombo(CmbUbicacion, cnPlantel.Cn_ListarPlantelesEngorde().Copy(), "Seleccione un Plantel")
    End Sub

    Sub ListarCampañas()
        Dim cnPlantel As New cnUbicacion
        Dim obj As New coUbicacion With {.Codigo = CmbUbicacion.Value, .Anio = CmbAnios.Text}
        LlenarCombo(CmbCampaña, cnPlantel.Cn_ListarCampañas(obj).Copy(), "Seleccione una Campaña")
    End Sub

    Private Sub LlenarCombo(combo As UltraCombo, tb As DataTable, titulo As String)
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = titulo
        combo.DataSource = tb
        combo.DisplayMember = titulo
        combo.ValueMember = tb.Columns(0).ColumnName
        combo.Value = If(tb.Rows.Count > 0, tb.Rows(0)(0), Nothing)
    End Sub

    Private Sub Filtros_Cambiaron(sender As Object, e As EventArgs) Handles CmbAnios.SelectedIndexChanged, CmbUbicacion.ValueChanged
        If CmbUbicacion.Value Is Nothing OrElse String.IsNullOrEmpty(CmbAnios.Text) Then Return
        Try
            ListarCampañas()
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub
#End Region

#Region "Consulta"
    Private Sub Bloquear(ocupado As Boolean)
        Ptbx_Cargando.Visible = ocupado
        PanelEncabezado.Enabled = Not ocupado
        BarraOpciones.Enabled = Not ocupado
    End Sub

    Sub Consultar()
        If BackgroundWorker1.IsBusy Then Return
        Bloquear(True)
        BackgroundWorker1.RunWorkerAsync(New coControlRecepcionAlimento With {
            .IdUbicacion = CmbUbicacion.Value,
            .IdCampaña = CmbCampaña.Value
        })
    End Sub

    Private Sub btnBuscar_Click(sender As Object, e As EventArgs) Handles btnBuscar.Click
        If CmbCampaña.Value Is Nothing OrElse String.IsNullOrEmpty(CmbCampaña.Text) Then
            msj_advert("Seleccione una Campaña")
            Return
        End If
        Consultar()
    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        e.Result = PrepararDatos(cn.Cn_ReporteRecepcionesxIdUbicacion(CType(e.Argument, coControlRecepcionAlimento)))
    End Sub

    Private Function PrepararDatos(origen As DataSet) As DataSet
        Dim datos As DataSet = origen.Copy()
        datos.DataSetName = "tmp"
        FechaComoFecha(datos.Tables(0))
        datos.Relations.Add(New DataRelation("tb_relacion1", datos.Tables(0).Columns(0), datos.Tables(1).Columns(0), False))
        For i As Integer = 0 To 1
            datos.Tables(0).Columns(i).ColumnMapping = MappingType.Hidden
            datos.Tables(1).Columns(i).ColumnMapping = MappingType.Hidden
        Next
        Return datos
    End Function

    'El procedimiento envía la fecha como texto; como fecha se ordena bien
    Private Shared Sub FechaComoFecha(tabla As DataTable)
        Dim posicion As Integer = tabla.Columns("Fecha").Ordinal
        Dim nueva As DataColumn = tabla.Columns.Add("FechaViaje", GetType(Date))
        For Each fila As DataRow In tabla.Rows
            Dim fecha As Date
            If Date.TryParseExact(fila("Fecha").ToString(), "dd/MM/yyyy", Globalization.CultureInfo.InvariantCulture, Globalization.DateTimeStyles.None, fecha) Then
                fila(nueva) = fecha
            End If
        Next
        tabla.Columns.Remove("Fecha")
        nueva.ColumnName = "Fecha"
        nueva.SetOrdinal(posicion)
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        If IsDisposed Then Return
        Bloquear(False)
        If e.Error IsNot Nothing Then
            msj_advert("Error al Cargar los Datos: " & e.Error.Message)
            Return
        End If
        Try
            ds = CType(e.Result, DataSet)
            dtgListadoPreparacionRacion.DataSource = ds.Tables(0)
            DtgListadoConsolidadoRacion.DataSource = ds.Tables(2)
            FormatearViajes()
            FormatearConsolidado()
            MostrarTotales()
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub
#End Region

#Region "Totales"
    Private Shared Function Numero(valor As Object) As Decimal
        If valor Is Nothing OrElse IsDBNull(valor) OrElse Not IsNumeric(valor) Then Return 0
        Return CDec(valor)
    End Function

    Private Sub MostrarTotales()
        For Each indicador As IndicadorLote In CrearIndicadores()
            Dim valor As Label = Nothing
            Dim titulo As Label = Nothing
            Select Case indicador.Nombre
                Case "Total de viajes" : valor = LblViajes : titulo = TitViajes
                Case "Entregados" : valor = LblEntregados : titulo = TitEntregados
                Case "Anulados" : valor = LblAnulados : titulo = TitAnulados
                Case "Total enviado" : valor = LblEnviado : titulo = TitEnviado
                Case "Raciones distintas" : valor = LblRaciones : titulo = TitRaciones
                Case "Total recibido" : valor = LblRecibido : titulo = TitRecibido
                Case "% de lo enviado" : valor = LblPorcRecibido : titulo = TitPorcRecibido
                Case "Merma" : valor = LblMerma : titulo = TitMerma
                Case "En camino" : valor = LblEnCamino : titulo = TitEnCamino
                Case "Viajes en camino" : valor = LblPendientes : titulo = TitPendientes
            End Select
            If valor Is Nothing Then Continue For
            valor.Text = indicador.Resultado
            Ayuda.SetToolTip(valor, indicador.TextoAyuda())
            Ayuda.SetToolTip(titulo, indicador.TextoAyuda())
        Next
    End Sub

    'Única lista de datos y explicaciones: la usan las tarjetas, los mensajes y la ventana de ayuda
    Private Function CrearIndicadores() As List(Of IndicadorLote)
        Dim viajes As List(Of DataRow) = ds.Tables(0).Rows.Cast(Of DataRow)().ToList()
        Dim raciones As List(Of DataRow) = ds.Tables(2).Rows.Cast(Of DataRow)().ToList()
        Dim contar = Function(estado As String) viajes.Where(Function(fila) fila("Estado").ToString() = estado).Count()
        Dim suma = Function(columna As String) raciones.Sum(Function(fila) Numero(fila(columna)))

        Dim entregados As Integer = contar("ENTREGADO")
        Dim pendientes As Integer = contar("PENDIENTE")
        Dim enviado As Decimal = suma("Total Enviado (KG)")
        Dim recibido As Decimal = suma("Total Recibido (KG)")
        'La columna la agrega el procedimiento actualizado; con el anterior no se puede calcular
        Dim enCamino As String = If(ds.Tables(2).Columns.Contains("En Camino (KG)"), suma("En Camino (KG)").ToString("N2") & " kg", "-")

        Dim lista As New List(Of IndicadorLote)
        Dim grupo As String = "VIAJES"
        Dim colorGrupo As Color = colorViajes
        Dim agregar = Sub(nombre As String, resultado As String, explicacion As String, cuenta As String, nota As String)
                          lista.Add(New IndicadorLote With {.Grupo = grupo, .ColorGrupo = colorGrupo, .Nombre = nombre, .Resultado = resultado,
                                                            .Explicacion = explicacion, .Cuenta = cuenta, .Nota = nota})
                      End Sub

        agregar("Total de viajes", (entregados + pendientes).ToString("N0"), "Viajes de alimento que el molino hizo para esta campaña, sin los anulados.",
                "Entregados + En camino  =  " & entregados.ToString("N0") & " + " & pendientes.ToString("N0"), "")
        agregar("Entregados", entregados.ToString("N0"), "Viajes que el plantel ya recepcionó.", "", "")
        agregar("Anulados", contar("ANULADO").ToString("N0"), "Viajes anulados. Se ven en la tabla, pero no suman en ningún total.", "", "")

        grupo = "ENVIADO POR MOLINO" : colorGrupo = colorEnviado
        agregar("Total enviado", enviado.ToString("N2") & " kg", "Kilos que salieron del molino: viajes en camino y entregados. Ya incluye los sacos extra.", "", "Si el saco extra no tiene tamaño registrado, se toma como de 50 kg.")
        agregar("Raciones distintas", raciones.Count.ToString("N0"), "Tipos de alimento enviados a la campaña.", "", "")

        grupo = "RECIBIDO EN PLANTEL" : colorGrupo = colorRecibido
        agregar("Total recibido", recibido.ToString("N2") & " kg", "Kilos que el plantel registró como recibidos: sin la merma y con los sacos extra que contó.", "", "Los viajes en camino no se cuentan aquí.")
        agregar("% de lo enviado", If(enviado <= 0, "-", (recibido * 100 / enviado).ToString("N1") & " %"), "De cada 100 kg enviados, cuántos ya recibió el plantel.",
                "Recibido ÷ Enviado × 100  =  " & recibido.ToString("N2") & " ÷ " & enviado.ToString("N2") & " × 100", "")
        agregar("Merma", suma("Total Merma (KG)").ToString("N2") & " kg", "Kilos perdidos que registró el plantel al recibir.", "", "")

        grupo = "EN CAMINO" : colorGrupo = colorCamino
        agregar("En camino", enCamino, "Kilos que salieron del molino y el plantel todavía no recepciona.", "", "")
        agregar("Viajes en camino", pendientes.ToString("N0"), "Viajes con estado PENDIENTE en la tabla.", "", "Si el alimento ya llegó, falta registrar la recepción.")
        Return lista
    End Function

    Private Sub BtnConsulta_Click(sender As Object, e As EventArgs) Handles BtnConsulta.Click
        If ds.Tables.Count < 3 Then Return
        Try
            Using frm As New FrmConsultarCalculoRpteLote With {
                .Indicadores = CrearIndicadores(),
                .Subtitulo = "Las cuentas usan los números de la campaña consultada."
            }
                frm.ShowDialog(Me)
            End Using
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub
#End Region

#Region "Tablas"
    Private Sub FormatearViajes()
        Dim banda As UltraGridBand = dtgListadoPreparacionRacion.DisplayLayout.Bands(0)
        banda.Columns("Fecha").Format = "dd/MM/yyyy"
        banda.Columns("Fecha").CellAppearance.TextHAlign = HAlign.Center
        banda.Columns("Estado").CellAppearance.TextHAlign = HAlign.Center
        For Each columna As UltraGridColumn In banda.Columns
            If anchosViajes.ContainsKey(columna.Key) Then columna.Width = anchosViajes(columna.Key)
        Next
        FormatearNumeros(banda, "N2")
        FormatearNumeros(dtgListadoPreparacionRacion.DisplayLayout.Bands(1), "N3")

        Dim estado As Integer = banda.Columns("Estado").Index
        clsBasicas.Colorear_SegunValor(dtgListadoPreparacionRacion, Color.FromArgb(220, 240, 220), Color.FromArgb(54, 89, 60), "ENTREGADO", estado)
        clsBasicas.Colorear_SegunValor(dtgListadoPreparacionRacion, Color.FromArgb(255, 236, 205), Color.FromArgb(176, 84, 0), "PENDIENTE", estado)
        clsBasicas.Colorear_SegunValor(dtgListadoPreparacionRacion, Color.FromArgb(200, 60, 50), Color.White, "ANULADO", estado)
    End Sub

    Private Sub FormatearConsolidado()
        Dim banda As UltraGridBand = DtgListadoConsolidadoRacion.DisplayLayout.Bands(0)
        FormatearNumeros(banda, "N2")
        banda.Columns("Ración").CellAppearance.FontData.Bold = DefaultableBoolean.True
        For Each columna As UltraGridColumn In banda.Columns
            columna.Header.Caption = columna.Key.Replace("Total ", "").Replace(" (KG)", "")
        Next
    End Sub

    Private Shared Sub FormatearNumeros(banda As UltraGridBand, formato As String)
        For Each columna As UltraGridColumn In banda.Columns
            If columna.DataType Is GetType(Decimal) OrElse columna.DataType Is GetType(Integer) Then
                columna.Format = If(columna.Key.Contains("Extra") OrElse columna.Key.Contains("Saco"), "#,##0.##", formato)
                columna.CellAppearance.TextHAlign = HAlign.Right
            End If
        Next
    End Sub

    Private Sub dtgListadoPreparacionRacion_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgListadoPreparacionRacion.InitializeLayout
        PonerTotales(dtgListadoPreparacionRacion, e, "Fecha")
    End Sub

    Private Sub DtgListadoConsolidadoRacion_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles DtgListadoConsolidadoRacion.InitializeLayout
        PonerTotales(DtgListadoConsolidadoRacion, e, "Ración")
    End Sub

    'Cuenta las filas en la columna indicada y suma todas las columnas en KG
    Private Sub PonerTotales(tabla As UltraGrid, e As InitializeLayoutEventArgs, columnaConteo As String)
        Try
            Dim banda As UltraGridBand = e.Layout.Bands(0)
            banda.Summaries.Clear()
            If tabla.Rows.Count = 0 Then Return
            clsBasicas.Totales_Formato(tabla, e, banda.Columns(columnaConteo).Index)
            For Each columna As UltraGridColumn In banda.Columns
                If Not columna.Key.Contains("(KG)") Then Continue For
                clsBasicas.SumarTotales_Formato(tabla, e, columna.Index)
                banda.Summaries(banda.Summaries.Count - 1).DisplayFormat = "{0:N2}"
            Next
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btnExportar_Click(sender As Object, e As EventArgs) Handles btnExportar.Click
        Try
            If dtgListadoPreparacionRacion.Rows.Count = 0 Then
                msj_advert(MensajesSistema.mensajesGenerales("SIN_RESULTADOS"))
                Return
            End If
            clsBasicas.ExportarExcel("RECEPCION POR CAMPAÑA", dtgListadoPreparacionRacion)
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub
#End Region

    Private Sub btncerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        Dispose()
    End Sub
End Class
