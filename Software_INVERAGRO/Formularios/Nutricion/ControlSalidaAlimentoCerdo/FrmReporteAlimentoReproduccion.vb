Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class FrmReporteAlimentoReproduccion
    'Nombres de las columnas del procedimiento; la diferencia la calcula la pantalla
    Private Const PERIODO As String = "Total Período (KG)"
    Private Const MOLINO As String = "Total Molino (KG)"
    Private Const DIFERENCIA As String = "Diferencia (KG)"
    Private Const CONSUMO_TN As String = "Consumo (tn)"
    Private Const CONSUMO_KG As String = "Consumo (kg)"

    ReadOnly colorPeriodo As Color = Color.FromArgb(54, 89, 60)
    ReadOnly colorMolino As Color = Color.FromArgb(42, 120, 214)
    ReadOnly colorDiferencia As Color = Color.FromArgb(214, 110, 0)
    ReadOnly colorExceso As Color = Color.FromArgb(200, 60, 50)

    Dim cn As New cnControlAlimento
    Dim ds As New DataSet
    Dim modalidad As String = "LOTE"
    Dim filtraArea As Boolean = False
    Public idUbicacion As Integer = 0

    Public Sub New()
        InitializeComponent()
        Dim pantalla As Rectangle = Screen.PrimaryScreen.WorkingArea
        StartPosition = FormStartPosition.CenterScreen
        Size = New Size(Math.Min(1300, pantalla.Width), Math.Min(740, pantalla.Height))
    End Sub

    Private Sub FrmReporteAlimentoReproduccion_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Inicializar()
            ListarAreas()
            Consultar()
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Sub Inicializar()
        CmbModalidad.SelectedIndex = 0
        DtpFechaDesde.Value = Now.Date
        DtpFechaHasta.Value = Now.Date
        CbxOmitirArea.Checked = True
        MostrarFiltroArea()
        clsBasicas.Formato_Tablas_Grid(DtgListado)
        clsBasicas.Formato_Tablas_Grid(DtgListadoConsumoALimento)
        clsBasicas.Filtrar_Tabla(DtgListado, True)
    End Sub

    Sub ListarAreas()
        Dim cnAreas As New cnArea
        Dim tb As DataTable = cnAreas.Cn_Listar().Copy()
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Seleccione una Área"
        With cmbArea
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If tb.Rows.Count > 0 Then .Value = tb.Rows(0)(0)
        End With
    End Sub

    Private Sub MostrarFiltroArea() Handles CbxOmitirArea.CheckedChanged
        GrupoArea.Visible = Not CbxOmitirArea.Checked
    End Sub

#Region "Consulta"
    Private Sub Bloquear(ocupado As Boolean)
        Ptbx_Cargando.Visible = ocupado
        PanelEncabezado.Enabled = Not ocupado
        ToolStrip1.Enabled = Not ocupado
    End Sub

    Sub Consultar()
        If DtpFechaDesde.Value.Date > DtpFechaHasta.Value.Date Then
            msj_advert("La fecha 'Desde' debe ser anterior o igual a la fecha 'Hasta'.")
            Return
        End If
        If BackgroundWorker1.IsBusy Then Return

        modalidad = CmbModalidad.Text
        filtraArea = Not CbxOmitirArea.Checked
        Bloquear(True)
        BackgroundWorker1.RunWorkerAsync(New coControlAlimento With {
            .IdUbicacion = idUbicacion,
            .FechaDesde = DtpFechaDesde.Value.Date,
            .FechaHasta = DtpFechaHasta.Value.Date,
            .Tipo = modalidad,
            .IdArea = If(filtraArea, cmbArea.Value, 0)
        })
    End Sub

    Private Sub btnBuscar_Click(sender As Object, e As EventArgs) Handles btnBuscar.Click
        Consultar()
    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        e.Result = PrepararDatos(cn.Cn_ReporteAlimentoPorPlantelReproductor(CType(e.Argument, coControlAlimento)))
    End Sub

    Private Function PrepararDatos(origen As DataSet) As DataSet
        Dim datos As DataSet = origen.Copy()
        datos.DataSetName = "tmp"
        Dim cabecera As DataTable = datos.Tables(0)
        Dim detalle As DataTable = datos.Tables(1)

        datos.Relations.Add(New DataRelation("tb_relacion1", cabecera.Columns(0), detalle.Columns(0), False))
        For Each nombre As String In {CONSUMO_TN, CONSUMO_KG}
            cabecera.Columns.Add(nombre, GetType(Decimal))
            For Each fila As DataRow In cabecera.Rows
                fila(nombre) = fila.GetChildRows("tb_relacion1").Sum(Function(hija) Numero(hija(nombre)))
            Next
        Next
        cabecera.Columns(0).ColumnMapping = MappingType.Hidden
        detalle.Columns(0).ColumnMapping = MappingType.Hidden

        MolinoComoNumero(datos.Tables(2))
        Return datos
    End Function

    'El procedimiento envía Total Molino como texto ('-' cuando no corresponde); como número se puede sumar
    Private Shared Sub MolinoComoNumero(raciones As DataTable)
        Dim posicion As Integer = raciones.Columns(MOLINO).Ordinal
        Dim nueva As DataColumn = raciones.Columns.Add("MolinoNumero", GetType(Decimal))
        Dim resta As DataColumn = raciones.Columns.Add(DIFERENCIA, GetType(Decimal))
        For Each fila As DataRow In raciones.Rows
            Dim valor As Decimal
            If Decimal.TryParse(fila(MOLINO).ToString(), Globalization.NumberStyles.Number, Globalization.CultureInfo.InvariantCulture, valor) Then
                fila(nueva) = valor
                fila(resta) = valor - Numero(fila(PERIODO))
            End If
        Next
        raciones.Columns.Remove(MOLINO)
        nueva.ColumnName = MOLINO
        nueva.SetOrdinal(posicion)
        resta.SetOrdinal(posicion + 1)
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
            DtgListado.DataSource = ds.Tables(0)
            DtgListadoConsumoALimento.DataSource = ds.Tables(2)
            FormatearRaciones()
            FormatearDetalle()
            MostrarTotales()
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub
#End Region

#Region "Totales y explicaciones"
    Private Shared Function Numero(valor As Object) As Decimal
        If valor Is Nothing OrElse IsDBNull(valor) OrElse Not IsNumeric(valor) Then Return 0
        Return CDec(valor)
    End Function

    Private Sub MostrarTotales()
        For Each indicador As IndicadorLote In CrearIndicadores()
            Dim valor As Label = Nothing
            Dim titulo As Label = Nothing
            Select Case indicador.Nombre
                Case "Total Período" : valor = LblPeriodo : titulo = TitPeriodo
                Case "Total Período en toneladas" : valor = LblPeriodoTn : titulo = TitPeriodoTn
                Case "No sale en el detalle" : valor = LblSinDetalle : titulo = TitSinDetalle
                Case "Total Molino" : valor = LblMolino : titulo = TitMolino
                Case "Total Molino en toneladas" : valor = LblMolinoTn : titulo = TitMolinoTn
                Case "Distribuido que no es del molino" : valor = LblOtroAlimento : titulo = TitOtroAlimento
                Case "Diferencia" : valor = LblDiferencia : titulo = TitDiferencia
                Case "% distribuido de lo recibido" : valor = LblPorcentaje : titulo = TitPorcentaje
                Case "Raciones con más distribuido que recibido" : valor = LblExceso : titulo = TitExceso
            End Select
            If valor Is Nothing Then Continue For
            valor.Text = indicador.Resultado
            Ayuda.SetToolTip(valor, indicador.TextoAyuda())
            Ayuda.SetToolTip(titulo, indicador.TextoAyuda())
        Next
    End Sub

    'Única lista de datos y explicaciones: la usan las tarjetas, los mensajes y la ventana de ayuda
    Private Function CrearIndicadores() As List(Of IndicadorLote)
        Dim filas As List(Of DataRow) = ds.Tables(2).Rows.Cast(Of DataRow)().ToList()
        Dim delMolino As List(Of DataRow) = filas.Where(Function(fila) Not IsDBNull(fila(MOLINO))).ToList()
        Dim hayMolino As Boolean = delMolino.Count > 0

        Dim repartido As Decimal = filas.Sum(Function(fila) Numero(fila(PERIODO)))
        Dim repartidoMolino As Decimal = delMolino.Sum(Function(fila) Numero(fila(PERIODO)))
        Dim recibido As Decimal = delMolino.Sum(Function(fila) Numero(fila(MOLINO)))
        Dim enDetalle As Decimal = ds.Tables(1).Rows.Cast(Of DataRow)().Sum(Function(fila) Numero(fila(CONSUMO_KG)))
        Dim exceso As Integer = delMolino.Where(Function(fila) Numero(fila(DIFERENCIA)) < 0).Count()
        Dim otraModalidad As String = If(modalidad = "LOTE", "GALPÓN", "LOTE")

        Dim lista As New List(Of IndicadorLote)
        Dim grupo As String = "TOTAL PERÍODO"
        Dim colorGrupo As Color = colorPeriodo
        Dim agregar = Sub(nombre As String, resultado As String, explicacion As String, cuenta As String, nota As String)
                          lista.Add(New IndicadorLote With {.Grupo = grupo, .ColorGrupo = colorGrupo, .Nombre = nombre, .Resultado = resultado,
                                                            .Explicacion = explicacion, .Cuenta = cuenta, .Nota = nota})
                      End Sub

        agregar("Total Período", repartido.ToString("N2") & " kg",
                "Es la suma del alimento que se les dio a los cerdos entre las dos fechas. Sale de las distribuciones registradas en Control de Alimento de Cerdos. Las anuladas no se cuentan.",
                "Suma de todas las distribuciones del período", "Usa la fecha en que se dio el alimento, la que elige el usuario al registrar.")
        agregar("Total Período en toneladas", (repartido / 1000).ToString("N3") & " tn", "El mismo total en toneladas.", "Total Período ÷ 1000  =  " & repartido.ToString("N2") & " ÷ 1000", "")
        agregar("No sale en el detalle", (repartido - enDetalle).ToString("N2") & " kg",
                "Alimento que está en el total, pero no aparece en el detalle por " & modalidad & ", porque se registró sin " & modalidad.ToLower() & ".",
                "Total Período - Detalle por " & modalidad & "  =  " & repartido.ToString("N2") & " - " & enDetalle.ToString("N2"), "Para verlo, elige la modalidad " & otraModalidad & ".")

        grupo = "TOTAL MOLINO" : colorGrupo = colorMolino
        agregar("Total Molino", If(hayMolino, recibido.ToString("N2") & " kg", "-"),
                "Es lo que el plantel recepcionó del molino, de los pedidos hechos entre las dos fechas: sin la merma y con los sacos extra.", "Cantidad - Merma + Sacos extra, solo de viajes ENTREGADO",
                "Solo suma raciones que se distribuyeron en el período. Si filtras por área sale '-', porque los pedidos al molino no tienen área.")
        agregar("Total Molino en toneladas", If(hayMolino, (recibido / 1000).ToString("N3") & " tn", "-"), "El mismo total en toneladas.", If(hayMolino, "Total Molino ÷ 1000  =  " & recibido.ToString("N2") & " ÷ 1000", ""), "")
        agregar("Distribuido que no es del molino", If(filtraArea, "-", (repartido - repartidoMolino).ToString("N2") & " kg"), "Alimento que se dio a los cerdos y no se compara con el molino. En la tabla sale con '-' en Total Molino.", "", "Si filtras por área no se calcula.")

        grupo = "DIFERENCIA" : colorGrupo = colorDiferencia
        agregar("Diferencia", If(hayMolino, (recibido - repartidoMolino).ToString("N2") & " kg", "-"), "Lo recibido del molino menos lo que se dio a los cerdos en el período.",
                If(hayMolino, "Total Molino - Total Período (solo raciones del molino)  =  " & recibido.ToString("N2") & " - " & repartidoMolino.ToString("N2"), ""),
                "No es el stock del plantel: no cuenta lo que había antes de la fecha Desde. En períodos cortos es normal que salga negativa.")
        agregar("% distribuido de lo recibido", If(recibido <= 0, "-", (repartidoMolino * 100 / recibido).ToString("N1") & " %"), "Por cada 100 kg recibidos en el período, cuántos se dieron a los cerdos.",
                If(recibido <= 0, "", "Total Período (solo raciones del molino) ÷ Total Molino × 100  =  " & repartidoMolino.ToString("N2") & " ÷ " & recibido.ToString("N2") & " × 100"), "Puede pasar de 100 si se usó alimento que llegó antes.")
        agregar("Raciones con más distribuido que recibido", exceso.ToString("N0"), "Raciones con diferencia negativa. En la tabla salen en rojo.", "", "")
        Return lista
    End Function

    Private Sub BtnConsulta_Click(sender As Object, e As EventArgs) Handles BtnConsulta.Click
        If ds.Tables.Count < 3 Then Return
        Try
            Using frm As New FrmConsultarCalculoRpteLote With {
                .Indicadores = CrearIndicadores(),
                .Subtitulo = "Las cuentas usan los números de la última consulta."
            }
                frm.ShowDialog(Me)
            End Using
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub
#End Region

#Region "Tablas"
    Private Sub FormatearRaciones()
        Dim banda As UltraGridBand = DtgListadoConsumoALimento.DisplayLayout.Bands(0)
        banda.Columns("Ración").CellAppearance.FontData.Bold = DefaultableBoolean.True
        FormatearColumna(banda.Columns(PERIODO), "N2", "Suma del alimento que se les dio a los cerdos en el período")
        FormatearColumna(banda.Columns(MOLINO), "N2", "Lo que el plantel recepcionó del molino: sin merma y con sacos extra")
        FormatearColumna(banda.Columns(DIFERENCIA), "N2", "Total Molino - Total Período")
        banda.Columns(MOLINO).NullText = "-"
        banda.Columns(DIFERENCIA).NullText = "-"

        For Each fila As UltraGridRow In DtgListadoConsumoALimento.Rows
            If Numero(fila.Cells(DIFERENCIA).Value) < 0 Then
                fila.Cells(DIFERENCIA).Appearance.ForeColor = colorExceso
                fila.Cells(DIFERENCIA).Appearance.FontData.Bold = DefaultableBoolean.True
            End If
        Next
    End Sub

    Private Sub FormatearDetalle()
        LblTituloDetalle.Text = "DETALLE POR " & modalidad & "  -  abre el [+] para ver sus raciones"
        For Each banda As UltraGridBand In DtgListado.DisplayLayout.Bands
            FormatearColumna(banda.Columns(CONSUMO_TN), "N3", "Alimento que se les dio a los cerdos, en toneladas")
            FormatearColumna(banda.Columns(CONSUMO_KG), "N2", "Alimento que se les dio a los cerdos, en kilos")
        Next
    End Sub

    Private Shared Sub FormatearColumna(columna As UltraGridColumn, formato As String, ayuda As String)
        columna.Format = formato
        columna.Header.ToolTipText = ayuda
        columna.CellAppearance.TextHAlign = HAlign.Right
    End Sub

    Private Sub DtgListadoConsumoALimento_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles DtgListadoConsumoALimento.InitializeLayout
        PonerTotales(DtgListadoConsumoALimento, e, 0, PERIODO, MOLINO, DIFERENCIA)
    End Sub

    Private Sub DtgListado_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles DtgListado.InitializeLayout
        PonerTotales(DtgListado, e, 1, CONSUMO_TN, CONSUMO_KG)
    End Sub

    'Cuenta las filas en la columna indicada (en el detalle la 0 es el código oculto) y suma las demás
    Private Sub PonerTotales(tabla As UltraGrid, e As InitializeLayoutEventArgs, columnaConteo As Integer, ParamArray columnas As String())
        Try
            Dim banda As UltraGridBand = e.Layout.Bands(0)
            banda.Summaries.Clear()
            If tabla.Rows.Count = 0 Then Return
            clsBasicas.Totales_Formato(tabla, e, columnaConteo)
            For Each nombre As String In columnas
                clsBasicas.SumarTotales_Formato(tabla, e, banda.Columns(nombre).Index)
                banda.Summaries(banda.Summaries.Count - 1).DisplayFormat = If(nombre = CONSUMO_TN, "{0:N3}", "{0:N2}")
            Next
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub Exportar(nombre As String, tabla As UltraGrid)
        Try
            If tabla.Rows.Count = 0 Then
                msj_advert(MensajesSistema.mensajesGenerales("SIN_RESULTADOS"))
                Return
            End If
            clsBasicas.ExportarExcel(nombre, tabla)
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub BtnExportar_Click(sender As Object, e As EventArgs) Handles BtnExportar.Click
        Exportar("REPORTE DE ALIMENTO POR " & modalidad, DtgListado)
    End Sub

    Private Sub BtnExportarRaciones_Click(sender As Object, e As EventArgs) Handles BtnExportarRaciones.Click
        Exportar("REPORTE DE ALIMENTO POR RACION", DtgListadoConsumoALimento)
    End Sub
#End Region

    Private Sub btncerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        Dispose()
    End Sub
End Class
