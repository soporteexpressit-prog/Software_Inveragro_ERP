Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class FrmReporteDespachosRecepciones
    ReadOnly colorPedido As Color = Color.FromArgb(110, 110, 105)
    ReadOnly colorDespacho As Color = Color.FromArgb(42, 120, 214)
    ReadOnly colorRecepcion As Color = Color.FromArgb(54, 89, 60)
    ReadOnly colorDiferencia As Color = Color.FromArgb(214, 110, 0)
    ReadOnly fondoSinRecepcion As Color = Color.FromArgb(255, 236, 205)
    ReadOnly fondoDespacho As Color = Color.FromArgb(234, 239, 239)
    ReadOnly fondoRecepcion As Color = Color.FromArgb(220, 240, 220)

    Dim cn As New cnNucleo
    Dim tbtmp As New DataTable
    Dim semana As (Date, Date)

    Public Sub New()
        InitializeComponent()
        Dim pantalla As Rectangle = Screen.PrimaryScreen.WorkingArea
        StartPosition = FormStartPosition.CenterScreen
        Size = New Size(Math.Min(1400, pantalla.Width), Math.Min(800, pantalla.Height))
    End Sub

    Private Sub FrmReporteDespachosRecepciones_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Inicializar()
            Consultar()
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub Inicializar()
        KeyPreview = True
        clsBasicas.LlenarComboAnios(CmbAnios)
        NumSemana.Value = Math.Min(NumSemana.Maximum, ObtenerNumeroSemana(Date.Today))
        ActualizarPeriodo()
        clsBasicas.Formato_Tablas_Grid(dtgListado)
    End Sub

#Region "Semana (domingo a sábado)"
    'La semana 1 es la que contiene el 1 de enero
    Private Shared Function InicioSemana1(anio As Integer) As Date
        Dim primerDia As New Date(anio, 1, 1)
        Return primerDia.AddDays(-CInt(primerDia.DayOfWeek))
    End Function

    Public Function ObtenerNumeroSemana(fecha As Date) As Integer
        Return (fecha.Date - InicioSemana1(fecha.Year)).Days \ 7 + 1
    End Function

    Private Function ObtenerIntervaloSemana(anio As Integer, numeroSemana As Integer) As (Date, Date)
        Dim inicio As Date = InicioSemana1(anio).AddDays((numeroSemana - 1) * 7)
        Return (inicio, inicio.AddDays(6))
    End Function

    Private Sub ActualizarPeriodo() Handles NumSemana.ValueChanged, CmbAnios.SelectedIndexChanged
        If String.IsNullOrEmpty(CmbAnios.Text) Then Return
        semana = ObtenerIntervaloSemana(CInt(CmbAnios.Text), CInt(NumSemana.Value))
        lblPeriodo.Text = "Del " & semana.Item1.ToString("dd/MM/yyyy") & " al " & semana.Item2.ToString("dd/MM/yyyy")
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
        BackgroundWorker1.RunWorkerAsync(New coNucleo With {.FechaDesde = semana.Item1, .FechaHasta = semana.Item2})
    End Sub

    Private Sub btnBuscar_Click(sender As Object, e As EventArgs) Handles btnBuscar.Click
        Consultar()
    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        e.Result = PrepararTabla(cn.Cn_ReporteDespachoRecepcion(CType(e.Argument, coNucleo)))
    End Sub

    Private Function PrepararTabla(origen As DataTable) As DataTable
        Dim tabla As DataTable = origen.Copy()
        tabla.TableName = "tmp"
        tabla.Columns.Add("Diferencia", GetType(Decimal))
        For Each fila As DataRow In tabla.Rows
            fila("Diferencia") = Numero(fila("Cant. Despachada")) - Numero(fila("Cant. Recepcionada"))
        Next
        Return tabla
    End Function

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        If IsDisposed Then Return
        Bloquear(False)
        If e.Error IsNot Nothing Then
            msj_advert("Error al Cargar los Datos: " & e.Error.Message)
            Return
        End If
        Try
            tbtmp = CType(e.Result, DataTable)
            dtgListado.DataSource = tbtmp
            FormatearTabla()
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

    Private Shared Function Porcentaje(parte As Decimal, total As Decimal) As String
        If total <= 0 Then Return "-"
        Return (parte * 100 / total).ToString("N1") & " %"
    End Function

    Private Shared Function SinRecepcionar(despachada As Object, recepcionada As Object) As Boolean
        Return Numero(despachada) > 0 AndAlso Numero(recepcionada) = 0
    End Function

    Private Sub MostrarTotales()
        For Each indicador As IndicadorLote In CrearIndicadores()
            Dim valor As Label = Nothing
            Dim titulo As Label = Nothing
            Select Case indicador.Nombre
                Case "Cantidad pedida" : valor = LblPedida : titulo = TitPedida
                Case "N° de pedidos" : valor = LblPedidos : titulo = TitPedidos
                Case "Cantidad despachada" : valor = LblDespachada : titulo = TitDespachada
                Case "Sacos extra despachados" : valor = LblSacosDespacho : titulo = TitSacosDespacho
                Case "% de lo pedido" : valor = LblPorcDespacho : titulo = TitPorcDespacho
                Case "Cantidad recepcionada" : valor = LblRecepcionada : titulo = TitRecepcionada
                Case "Sacos extra recepcionados" : valor = LblSacosRecepcion : titulo = TitSacosRecepcion
                Case "% de lo despachado" : valor = LblPorcRecepcion : titulo = TitPorcRecepcion
                Case "Diferencia" : valor = LblDiferencia : titulo = TitDiferencia
                Case "Pedidos sin recepcionar" : valor = LblSinRecepcion : titulo = TitSinRecepcion
                Case "Pedidos sin despachar" : valor = LblSinDespacho : titulo = TitSinDespacho
            End Select
            If valor Is Nothing Then Continue For
            valor.Text = indicador.Resultado
            Ayuda.SetToolTip(valor, indicador.TextoAyuda())
            Ayuda.SetToolTip(titulo, indicador.TextoAyuda())
        Next
    End Sub

    'Única lista de datos y explicaciones: la usan las tarjetas, los mensajes y la ventana de ayuda
    Private Function CrearIndicadores() As List(Of IndicadorLote)
        Dim filas As List(Of DataRow) = tbtmp.Rows.Cast(Of DataRow)().ToList()
        Dim suma = Function(columna As String) filas.Sum(Function(fila) Numero(fila(columna)))

        Dim pedida As Decimal = suma("Cant. Pedida")
        Dim despachada As Decimal = suma("Cant. Despachada")
        Dim recepcionada As Decimal = suma("Cant. Recepcionada")
        Dim sinRecepcion As Integer = filas.Where(Function(fila) SinRecepcionar(fila("Cant. Despachada"), fila("Cant. Recepcionada"))).Count()
        Dim sinDespacho As Integer = filas.Where(Function(fila) Numero(fila("Cant. Despachada")) = 0).Count()

        Dim lista As New List(Of IndicadorLote)
        Dim grupo As String = "PEDIDO"
        Dim colorGrupo As Color = colorPedido
        Dim agregar = Sub(nombre As String, resultado As String, explicacion As String, cuenta As String, nota As String)
                          lista.Add(New IndicadorLote With {.Grupo = grupo, .ColorGrupo = colorGrupo, .Nombre = nombre, .Resultado = resultado,
                                                            .Explicacion = explicacion, .Cuenta = cuenta, .Nota = nota})
                      End Sub

        agregar("Cantidad pedida", pedida.ToString("N3") & " tn", "Toneladas de los pedidos aprobados de la semana.", "", "La semana se cuenta por la fecha del pedido, no por la fecha en que llegó el alimento.")
        agregar("N° de pedidos", filas.Count.ToString("N0"), "Pedidos aprobados de la semana. Cada fila de la tabla es un pedido.", "", "")

        grupo = "DESPACHADO POR MOLINO" : colorGrupo = colorDespacho
        agregar("Cantidad despachada", despachada.ToString("N3") & " tn", "Lo que salió del molino: viajes en camino y viajes entregados. Ya incluye los sacos extra.", "", "Si el saco extra no tiene tamaño registrado, se toma como de 50 kg.")
        agregar("Sacos extra despachados", suma("Sacos Extras Despachada").ToString("#,##0.##"), "Sacos que el molino envió además de lo pedido.", "", "")
        agregar("% de lo pedido", Porcentaje(despachada, pedida), "De cada 100 kg pedidos, cuántos salieron del molino. Puede pasar de 100 por los sacos extra.",
                "Despachado ÷ Pedido × 100  =  " & despachada.ToString("N3") & " ÷ " & pedida.ToString("N3") & " × 100", "")

        grupo = "RECEPCIONADO EN PLANTEL" : colorGrupo = colorRecepcion
        agregar("Cantidad recepcionada", recepcionada.ToString("N3") & " tn", "Lo que el plantel ya registró como recibido, sin la merma y con los sacos extra que contó.", "", "Los viajes que siguen en camino no se cuentan aquí.")
        agregar("Sacos extra recepcionados", suma("Sacos Extras Recepcionada").ToString("#,##0.##"), "Sacos extra que contó el plantel al recibir.", "", "")
        agregar("% de lo despachado", Porcentaje(recepcionada, despachada), "De cada 100 kg que salieron del molino, cuántos ya recibió el plantel.",
                "Recepcionado ÷ Despachado × 100  =  " & recepcionada.ToString("N3") & " ÷ " & despachada.ToString("N3") & " × 100", "")

        grupo = "DIFERENCIA" : colorGrupo = colorDiferencia
        agregar("Diferencia", (despachada - recepcionada).ToString("N3") & " tn", "Lo que salió del molino y no figura como recibido.",
                "Despachado - Recepcionado  =  " & despachada.ToString("N3") & " - " & recepcionada.ToString("N3"),
                "Puede ser alimento en camino, merma o sacos extra que no coinciden.")
        agregar("Pedidos sin recepcionar", sinRecepcion.ToString("N0"), "Pedidos que ya salieron del molino, pero el plantel todavía no recepciona nada. En la tabla salen en naranja.", "", "")
        agregar("Pedidos sin despachar", sinDespacho.ToString("N0"), "Pedidos aprobados que todavía no salen del molino.", "", "")
        Return lista
    End Function

    Private Sub BtnConsulta_Click(sender As Object, e As EventArgs) Handles BtnConsulta.Click
        If Not tbtmp.Columns.Contains("Cant. Pedida") Then Return
        Try
            Using frm As New FrmConsultarCalculoRpteLote With {
                .Indicadores = CrearIndicadores(),
                .Subtitulo = "Las cuentas usan los números de la semana consultada."
            }
                frm.ShowDialog(Me)
            End Using
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub
#End Region

#Region "Tabla"
    Private Sub FormatearTabla()
        Dim banda As UltraGridBand = dtgListado.DisplayLayout.Bands(0)
        banda.Columns("idSalida").Hidden = True
        banda.Columns("Fecha Pedido").Format = "dd/MM/yyyy"
        banda.Columns("Fecha Pedido").CellAppearance.TextHAlign = HAlign.Center
        banda.Columns("Plantel").Header.VisiblePosition = banda.Columns("Fecha Pedido").Header.VisiblePosition + 1
        banda.Columns("Plantel").CellAppearance.FontData.Bold = DefaultableBoolean.True

        FormatearColumna(banda, "Cant. Pedida", "N3", "Cant. Pedida (tn)", Color.Empty)
        FormatearColumna(banda, "Sacos Extras Despachada", "#,##0.##", "Sacos Extra Despachados", fondoDespacho)
        FormatearColumna(banda, "Cant. Despachada", "N3", "Cant. Despachada (tn)", fondoDespacho)
        FormatearColumna(banda, "Sacos Extras Recepcionada", "#,##0.##", "Sacos Extra Recepcionados", fondoRecepcion)
        FormatearColumna(banda, "Cant. Recepcionada", "N3", "Cant. Recepcionada (tn)", fondoRecepcion)
        FormatearColumna(banda, "Diferencia", "N3", "Diferencia (tn)", Color.Empty)
        banda.Columns("Diferencia").Header.ToolTipText = "Cant. Despachada - Cant. Recepcionada"

        For Each fila As UltraGridRow In dtgListado.Rows
            If Numero(fila.Cells("Diferencia").Value) <> 0 Then fila.Cells("Diferencia").Appearance.ForeColor = colorDiferencia
            If SinRecepcionar(fila.Cells("Cant. Despachada").Value, fila.Cells("Cant. Recepcionada").Value) Then
                For Each celda As UltraGridCell In fila.Cells
                    celda.Appearance.BackColor = fondoSinRecepcion
                Next
            End If
        Next
    End Sub

    Private Sub FormatearColumna(banda As UltraGridBand, nombre As String, formato As String, titulo As String, fondo As Color)
        With banda.Columns(nombre)
            .Format = formato
            .Header.Caption = titulo
            .CellAppearance.TextHAlign = HAlign.Right
            .CellAppearance.FontData.Bold = DefaultableBoolean.True
            If fondo <> Color.Empty Then .CellAppearance.BackColor = fondo
        End With
    End Sub

    Private Sub dtgListado_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgListado.InitializeLayout
        Try
            Dim banda As UltraGridBand = e.Layout.Bands(0)
            banda.Summaries.Clear()
            If dtgListado.Rows.Count = 0 Then Return
            clsBasicas.Totales_Formato(dtgListado, e, banda.Columns("Fecha Pedido").Index)
            For Each nombre As String In {"Cant. Pedida", "Sacos Extras Despachada", "Cant. Despachada", "Sacos Extras Recepcionada", "Cant. Recepcionada", "Diferencia"}
                clsBasicas.SumarTotales_Formato(dtgListado, e, banda.Columns(nombre).Index)
                banda.Summaries(banda.Summaries.Count - 1).DisplayFormat = If(nombre.StartsWith("Sacos"), "{0:#,##0.##}", "{0:N3}")
            Next
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btnExportarNpea_Click(sender As Object, e As EventArgs) Handles btnExportarNpea.Click
        Try
            If dtgListado.Rows.Count = 0 Then
                msj_advert(MensajesSistema.mensajesGenerales("SIN_RESULTADOS"))
                Return
            End If
            clsBasicas.ExportarExcel("REPORTE DESPACHOS Y RECEPCIONES", dtgListado)
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub
#End Region

    Private Sub btncerrar_Click(sender As Object, e As EventArgs) Handles btncerrar.Click
        Dispose()
    End Sub
End Class
