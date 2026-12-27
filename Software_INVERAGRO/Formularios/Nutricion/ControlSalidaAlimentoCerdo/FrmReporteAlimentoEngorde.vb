Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class FrmReporteAlimentoEngorde
    'Nombres con los que el procedimiento envía las columnas
    Private Const DISTRIBUIDO As String = "Total Campaña (KG)"
    Private Const RECIBIDO As String = "Total Molino (KG)"
    Private Const DIFERENCIA As String = "Diferencia (KG)"
    Private Const TONELADAS As String = "Distribuido (tn)"

    ReadOnly colorDistribuido As Color = Color.FromArgb(54, 89, 60)
    ReadOnly colorRecibido As Color = Color.FromArgb(42, 120, 214)
    ReadOnly colorDiferencia As Color = Color.FromArgb(214, 110, 0)
    ReadOnly colorExceso As Color = Color.FromArgb(200, 60, 50)

    Dim cn As New cnControlAlimento
    Dim ds As New DataSet
    Public idUbicacion As Integer = 0
    Public valorPlantel As String = ""

    Public Sub New()
        InitializeComponent()
        Dim pantalla As Rectangle = Screen.PrimaryScreen.WorkingArea
        StartPosition = FormStartPosition.CenterScreen
        Size = New Size(Math.Min(1300, pantalla.Width), Math.Min(740, pantalla.Height))
    End Sub

    Private Sub FrmReporteAlimento_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Inicializar()
            ListarCampañas()
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub Inicializar()
        LblPlantel.Text = valorPlantel
        clsBasicas.Formato_Tablas_Grid(DtgListado)
        clsBasicas.Formato_Tablas_Grid(DtgListadoConsumoALimento)
    End Sub

    'Al asignar la primera campaña se consulta sola
    Sub ListarCampañas()
        Dim tb As DataTable = cn.Cn_ListarCampañasPorPlantel(New coControlAlimento With {.IdUbicacion = idUbicacion}).Copy()
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Seleccione una Campaña"
        With CmbCampanias
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If tb.Rows.Count > 0 Then .Value = tb.Rows(0)(0)
        End With
    End Sub

#Region "Consulta"
    Private Sub CmbCampanias_ValueChanged(sender As Object, e As EventArgs) Handles CmbCampanias.ValueChanged
        If CmbCampanias.Value IsNot Nothing Then Consultar()
    End Sub

    Private Sub Bloquear(ocupado As Boolean)
        Ptbx_Cargando.Visible = ocupado
        PanelEncabezado.Enabled = Not ocupado
        ToolStrip1.Enabled = Not ocupado
    End Sub

    Sub Consultar()
        If BackgroundWorker1.IsBusy Then Return
        Bloquear(True)
        BackgroundWorker1.RunWorkerAsync(New coControlAlimento With {.IdUbicacion = idUbicacion, .Codigo = CmbCampanias.Value})
    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        e.Result = PrepararDatos(cn.Cn_ReporteAlimentoPorPlantel(CType(e.Argument, coControlAlimento)))
    End Sub

    Private Function PrepararDatos(origen As DataSet) As DataSet
        Dim datos As DataSet = origen.Copy()
        datos.DataSetName = "tmp"
        Dim galpones As DataTable = datos.Tables(0)
        Dim raciones As DataTable = datos.Tables(1)

        raciones.Columns.Add(TONELADAS, GetType(Decimal))
        For Each fila As DataRow In raciones.Rows
            fila(TONELADAS) = TextoN4(fila("Consolidado (TN)").ToString())
        Next
        raciones.Columns.Remove("Consolidado (TN)")

        datos.Relations.Add(New DataRelation("tb_relacion1", galpones.Columns(0), raciones.Columns(0), False))
        galpones.Columns.Add(TONELADAS, GetType(Decimal))
        For Each fila As DataRow In galpones.Rows
            fila(TONELADAS) = fila.GetChildRows("tb_relacion1").Sum(Function(hija) Numero(hija(TONELADAS)))
        Next

        galpones.Columns(0).ColumnMapping = MappingType.Hidden
        raciones.Columns(0).ColumnMapping = MappingType.Hidden
        Return datos
    End Function

    'El procedimiento envía las toneladas como texto, siempre con 4 decimales.
    'Se leen solo los dígitos para no depender de si el servidor usa punto o coma.
    Private Shared Function TextoN4(texto As String) As Decimal
        Dim digitos As String = New String(texto.Where(Function(c) Char.IsDigit(c)).ToArray())
        If digitos = "" Then Return 0
        Return CDec(digitos) / 10000D * If(texto.Contains("-"), -1, 1)
    End Function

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
            FormatearGalpones()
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

    'El procedimiento envía molino y diferencia en 0 solo cuando la ración es externa
    Private Shared Function EsExterna(repartido As Object, llegado As Object, resta As Object) As Boolean
        Return Numero(repartido) <> 0 AndAlso Numero(llegado) = 0 AndAlso Numero(resta) = 0
    End Function

    Private Sub MostrarTotales()
        For Each indicador As IndicadorLote In CrearIndicadores()
            Dim valor As Label = Nothing
            Dim titulo As Label = Nothing
            Select Case indicador.Nombre
                Case "Total Campaña" : valor = LblDistribuido : titulo = TitDistribuido
                Case "Total Campaña en toneladas" : valor = LblToneladas : titulo = TitToneladas
                Case "Galpones que recibieron" : valor = LblGalpones : titulo = TitGalpones
                Case "Total Molino" : valor = LblRecibido : titulo = TitRecibido
                Case "Total Molino en toneladas" : valor = LblRecibidoTn : titulo = TitRecibidoTn
                Case "Ración externa distribuida" : valor = LblExterna : titulo = TitExterna
                Case "Diferencia" : valor = LblDiferencia : titulo = TitDiferencia
                Case "% ya distribuido" : valor = LblPorcentaje : titulo = TitPorcentaje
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
        Dim suma = Function(columna As String) filas.Sum(Function(fila) Numero(fila(columna)))

        Dim repartido As Decimal = suma(DISTRIBUIDO)
        Dim externa As Decimal = filas.Where(Function(fila) EsExterna(fila(DISTRIBUIDO), fila(RECIBIDO), fila(DIFERENCIA))).Sum(Function(fila) Numero(fila(DISTRIBUIDO)))
        Dim delMolino As Decimal = repartido - externa
        Dim llegado As Decimal = suma(RECIBIDO)
        Dim exceso As Integer = filas.Where(Function(fila) Numero(fila(DIFERENCIA)) < 0).Count()

        Dim lista As New List(Of IndicadorLote)
        Dim grupo As String = "TOTAL CAMPAÑA"
        Dim colorGrupo As Color = colorDistribuido
        Dim agregar = Sub(nombre As String, resultado As String, explicacion As String, cuenta As String, nota As String)
                          lista.Add(New IndicadorLote With {.Grupo = grupo, .ColorGrupo = colorGrupo, .Nombre = nombre, .Resultado = resultado,
                                                            .Explicacion = explicacion, .Cuenta = cuenta, .Nota = nota})
                      End Sub

        agregar("Total Campaña", repartido.ToString("N2") & " kg",
                "Es la suma del alimento que se les dio a los cerdos de la campaña. Sale de las distribuciones registradas en Control de Alimento de Cerdos. Las anuladas no se cuentan.",
                "Suma de todas las distribuciones de la campaña, de todos los galpones", "")
        agregar("Total Campaña en toneladas", (repartido / 1000).ToString("N3") & " tn", "El mismo total en toneladas, para compararlo con la tabla por galpón.",
                "Total Campaña ÷ 1000  =  " & repartido.ToString("N2") & " ÷ 1000", "")
        agregar("Galpones que recibieron", ds.Tables(0).Rows.Count.ToString("N0"), "Galpones que tienen alimento distribuido en esta campaña.", "", "")

        grupo = "TOTAL MOLINO" : colorGrupo = colorRecibido
        agregar("Total Molino", llegado.ToString("N2") & " kg",
                "Es lo que el plantel recepcionó del molino para esta campaña: sin la merma y con los sacos extra.", "Cantidad - Merma + Sacos extra, solo de viajes ENTREGADO",
                "Solo suma las raciones que ya se distribuyeron: si llegó una ración y aún no se da a los cerdos, no aparece aquí.")
        agregar("Total Molino en toneladas", (llegado / 1000).ToString("N3") & " tn", "El mismo total en toneladas.", "Total Molino ÷ 1000  =  " & llegado.ToString("N2") & " ÷ 1000", "")
        agregar("Ración externa distribuida", externa.ToString("N2") & " kg", "Alimento que no prepara el molino. Está dentro de lo distribuido, pero no entra en la diferencia.", "",
                "En la tabla, estas raciones salen en gris, con Total Molino y Diferencia en 0.")

        grupo = "DIFERENCIA" : colorGrupo = colorDiferencia
        agregar("Diferencia", suma(DIFERENCIA).ToString("N2") & " kg", "Lo que llegó del molino y todavía no figura como dado a los cerdos.",
                "Total Molino - Total Campaña (sin ración externa)  =  " & llegado.ToString("N2") & " - " & delMolino.ToString("N2"),
                "Si sale negativo, se registró más alimento distribuido que recibido.")
        agregar("% ya distribuido", If(llegado <= 0, "-", (delMolino * 100 / llegado).ToString("N1") & " %"), "De cada 100 kg que llegaron del molino, cuántos ya se dieron a los cerdos.",
                "Total Campaña (sin ración externa) ÷ Total Molino × 100  =  " & delMolino.ToString("N2") & " ÷ " & llegado.ToString("N2") & " × 100", "")
        agregar("Raciones con más distribuido que recibido", exceso.ToString("N0"), "Raciones con diferencia negativa. En la tabla salen en rojo.", "",
                "Conviene revisarlas: puede faltar registrar una recepción o haberse registrado otra ración al distribuir.")
        Return lista
    End Function

    Private Sub BtnConsulta_Click(sender As Object, e As EventArgs) Handles BtnConsulta.Click
        If ds.Tables.Count < 3 Then Return
        Try
            Using frm As New FrmConsultarCalculoRpteLote With {
                .Indicadores = CrearIndicadores(),
                .Subtitulo = "Las cuentas usan los números de la campaña consultada: " & CmbCampanias.Text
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
        FormatearColumna(banda.Columns(DISTRIBUIDO), "N2", DISTRIBUIDO, "Suma del alimento que se les dio a los cerdos en la campaña")
        FormatearColumna(banda.Columns(RECIBIDO), "N2", RECIBIDO, "Lo que el plantel recepcionó del molino: sin merma y con sacos extra")
        FormatearColumna(banda.Columns(DIFERENCIA), "N2", DIFERENCIA, "Total Molino - Total Campaña")

        For Each fila As UltraGridRow In DtgListadoConsumoALimento.Rows
            If EsExterna(fila.Cells(DISTRIBUIDO).Value, fila.Cells(RECIBIDO).Value, fila.Cells(DIFERENCIA).Value) Then
                fila.Cells(RECIBIDO).Appearance.ForeColor = Color.Gray
                fila.Cells(DIFERENCIA).Appearance.ForeColor = Color.Gray
                fila.ToolTipText = "Ración externa: no la prepara el molino, por eso Total Molino y Diferencia van en 0"
            ElseIf Numero(fila.Cells(DIFERENCIA).Value) < 0 Then
                fila.Cells(DIFERENCIA).Appearance.ForeColor = colorExceso
                fila.Cells(DIFERENCIA).Appearance.FontData.Bold = DefaultableBoolean.True
            End If
        Next
    End Sub

    Private Sub FormatearGalpones()
        For Each banda As UltraGridBand In DtgListado.DisplayLayout.Bands
            FormatearColumna(banda.Columns(TONELADAS), "N3", TONELADAS, "Alimento que se les dio a los cerdos del galpón, en toneladas")
        Next
        DtgListado.DisplayLayout.Bands(0).Columns("Galpón").CellAppearance.FontData.Bold = DefaultableBoolean.True
    End Sub

    Private Shared Sub FormatearColumna(columna As UltraGridColumn, formato As String, titulo As String, ayuda As String)
        columna.Format = formato
        columna.Header.Caption = titulo
        columna.Header.ToolTipText = ayuda
        columna.CellAppearance.TextHAlign = HAlign.Right
    End Sub

    Private Sub DtgListadoConsumoALimento_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles DtgListadoConsumoALimento.InitializeLayout
        PonerTotales(DtgListadoConsumoALimento, e, "Ración", "{0:N2}", DISTRIBUIDO, RECIBIDO, DIFERENCIA)
    End Sub

    Private Sub DtgListado_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles DtgListado.InitializeLayout
        PonerTotales(DtgListado, e, "Galpón", "{0:N3}", TONELADAS)
    End Sub

    Private Sub PonerTotales(tabla As UltraGrid, e As InitializeLayoutEventArgs, columnaConteo As String, formato As String, ParamArray columnas As String())
        Try
            Dim banda As UltraGridBand = e.Layout.Bands(0)
            banda.Summaries.Clear()
            If tabla.Rows.Count = 0 Then Return
            clsBasicas.Totales_Formato(tabla, e, banda.Columns(columnaConteo).Index)
            For Each nombre As String In columnas
                clsBasicas.SumarTotales_Formato(tabla, e, banda.Columns(nombre).Index)
                banda.Summaries(banda.Summaries.Count - 1).DisplayFormat = formato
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
        Exportar("REPORTE DE ALIMENTO POR CAMPAÑA", DtgListado)
    End Sub

    Private Sub BtnExportarRaciones_Click(sender As Object, e As EventArgs) Handles BtnExportarRaciones.Click
        Exportar("REPORTE DE ALIMENTO POR RACION", DtgListadoConsumoALimento)
    End Sub
#End Region

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        Dispose()
    End Sub
End Class
