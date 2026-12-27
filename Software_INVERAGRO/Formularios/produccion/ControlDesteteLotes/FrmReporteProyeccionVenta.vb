Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class FrmReporteProyeccionVenta
    'El procedimiento las envía como texto; como número se ordenan y exportan bien
    ReadOnly columnasTextoNumero As String() = {"Disponibles para Venta", "Vendidos", "Ingreso", "Peso Total Venta (kg)"}
    ReadOnly columnasTexto As String() = {"Selección", "Plantel", "Campaña", "Lote"}

    ReadOnly colorAnimales As Color = Color.FromArgb(54, 89, 60)
    ReadOnly colorBajas As Color = Color.FromArgb(200, 60, 50)
    ReadOnly colorVenta As Color = Color.FromArgb(230, 140, 20)
    ReadOnly colorVendido As Color = Color.FromArgb(236, 250, 229)

    Dim cn As New cnControlLoteDestete
    Dim search As Boolean = False

    Public Sub New()
        InitializeComponent()
        Dim pantalla As Rectangle = Screen.PrimaryScreen.WorkingArea
        StartPosition = FormStartPosition.CenterScreen
        Size = New Size(Math.Min(1400, pantalla.Width), Math.Min(800, pantalla.Height))
    End Sub

    Private Sub FrmReporteProyeccionVenta_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            clsBasicas.LlenarComboAnios(CmbAnios)
            clsBasicas.Formato_Tablas_Grid_PrimeraColumnaEditable(dtgListado)
            Consultar()
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

#Region "Consulta"
    Private Sub Bloquear(ocupado As Boolean)
        Ptbx_Cargando.Visible = ocupado
        ToolStrip1.Enabled = Not ocupado
        PanelEncabezado.Enabled = Not ocupado
        PanelSeleccion.Enabled = Not ocupado
    End Sub

    Sub Consultar()
        If BackgroundWorker1.IsBusy Then Return
        Bloquear(True)
        BackgroundWorker1.RunWorkerAsync(New coControlLoteDestete With {.Anio = CInt(CmbAnios.Text)})
    End Sub

    Private Sub CmbAnios_TextChanged(sender As Object, e As EventArgs) Handles CmbAnios.TextChanged
        If search Then Consultar()
    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        e.Result = PrepararTabla(cn.Cn_ConsultarReporteProyeccionVenta(CType(e.Argument, coControlLoteDestete)))
    End Sub

    Private Function PrepararTabla(origen As DataTable) As DataTable
        If origen.Columns.Contains("Error") Then
            Throw New Exception(origen.Rows(0)("Error").ToString())
        End If

        Dim tabla As DataTable = origen.Clone()
        tabla.TableName = "tmp"
        For Each nombre As String In columnasTextoNumero
            tabla.Columns(nombre).DataType = GetType(Decimal)
        Next
        For Each fila As DataRow In origen.Rows
            Dim nueva As DataRow = tabla.NewRow()
            For Each columna As DataColumn In origen.Columns
                nueva(columna.ColumnName) = If(columnasTextoNumero.Contains(columna.ColumnName), Numero(fila(columna)), fila(columna))
            Next
            tabla.Rows.Add(nueva)
        Next
        Return tabla
    End Function

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        If IsDisposed Then Return
        Bloquear(False)
        search = True
        If e.Error IsNot Nothing Then
            msj_advert("Error al Cargar los Datos: " & e.Error.Message)
            Return
        End If
        Try
            dtgListado.DataSource = CType(e.Result, DataTable)
            FormatearTabla()
            PintarFilasVendido()
            MostrarTotales()
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub
#End Region

#Region "Totales de los lotes marcados"
    Private Shared Function Numero(valor As Object) As Decimal
        If valor Is Nothing OrElse IsDBNull(valor) OrElse Not IsNumeric(valor) Then Return 0
        Return CDec(valor)
    End Function

    Private Function FilasMarcadas() As List(Of UltraGridRow)
        If dtgListado.DataSource Is Nothing Then Return New List(Of UltraGridRow)
        Return dtgListado.Rows.Where(Function(fila) Numero(fila.Cells("Selección").Value) <> 0).ToList()
    End Function

    'Devuelve "-" cuando todavía no se puede calcular
    Private Shared Function Dividir(numerador As Decimal, divisor As Decimal, formato As String) As String
        If divisor <= 0 Then Return "-"
        Return (numerador / divisor).ToString(formato)
    End Function

    Private Sub MostrarTotales()
        LblSeleccionados.Text = FilasMarcadas().Count.ToString("N0") & " de " & dtgListado.Rows.Count.ToString("N0") & " lotes marcados. Los totales de arriba suman solo los marcados."

        'Las columnas de la tabla también tienen explicación, pero no llevan resultado
        For Each indicador As IndicadorLote In CrearIndicadores().Where(Function(i) i.Resultado <> "")
            Dim valor As Label = Nothing
            Dim titulo As Label = Nothing
            Select Case indicador.Nombre
                Case "Disponibles para Venta" : valor = LblTotalAnimales : titulo = Label3
                Case "Cant. Aprox. Ventas x Semana" : valor = LblAproxVentaSemana : titulo = Label4
                Case "Total Ingreso" : valor = LblIngreso : titulo = Label10
                Case "Total Retorno" : valor = LblRetorno : titulo = Label5
                Case "Vendidos" : valor = LblVendidos : titulo = Label8
                Case "Mortalidad Total" : valor = LblTotalMortalidad : titulo = Label1
                Case "% Mortalidad" : valor = PorcentajeMortalidadCampana : titulo = Label2
                Case "Emergencia" : valor = LblEmergencia : titulo = Label15
                Case "% Emergencia" : valor = PorcentajeEmergenciaCampaña : titulo = Label6
                Case "Peso Total Venta" : valor = LblPesoVenta : titulo = Label9
                Case "Peso Promedio Venta" : valor = LblPromedioPesoVenta : titulo = Label11
                Case "Edad Promedio Lote Venta" : valor = LblEdadPromedioLote : titulo = Label13
            End Select
            If valor Is Nothing Then Continue For
            valor.Text = indicador.Resultado
            Ayuda.SetToolTip(valor, indicador.TextoAyuda())
            Ayuda.SetToolTip(titulo, indicador.TextoAyuda())
        Next
    End Sub

    'Única lista de datos y explicaciones: la usan las tarjetas, los mensajes y la ventana de ayuda
    Private Function CrearIndicadores() As List(Of IndicadorLote)
        Dim filas As List(Of UltraGridRow) = FilasMarcadas()
        Dim suma = Function(columna As String) filas.Sum(Function(fila) Numero(fila.Cells(columna).Value))

        Dim lotes As Integer = filas.Count
        Dim disponibles As Decimal = suma("Disponibles para Venta")
        Dim ingreso As Decimal = suma("Ingreso")
        Dim retorno As Decimal = suma("Retorno")
        Dim vendidos As Decimal = suma("Vendidos")
        Dim mortalidad As Decimal = suma("Mortalidad")
        Dim emergencia As Decimal = suma("Emergencia")
        Dim pesoVenta As Decimal = suma("Peso Total Venta (kg)")
        Dim edades As Decimal = suma("Edad Promedio Venta")
        Dim lotesConVenta As Integer = filas.Where(Function(fila) Numero(fila.Cells("Edad Promedio Venta").Value) > 0).Count()

        Dim lista As New List(Of IndicadorLote)
        Dim grupo As String = ""
        Dim colorGrupo As Color = colorAnimales
        Dim agregar = Sub(nombre As String, resultado As String, explicacion As String, cuenta As String, nota As String)
                          lista.Add(New IndicadorLote With {.Grupo = grupo, .ColorGrupo = colorGrupo, .Nombre = nombre, .Resultado = resultado,
                                                            .Explicacion = explicacion, .Cuenta = cuenta, .Nota = nota})
                      End Sub

        grupo = "ANIMALES"
        agregar("Disponibles para Venta", disponibles.ToString("N0"), "Animales vivos que hay hoy en los lotes marcados.", "", "")
        agregar("Cant. Aprox. Ventas x Semana", Dividir(disponibles, lotes, "N0"), "Promedio de animales disponibles por lote. Sirve para estimar cuántos se venderían por semana.",
                "Disponibles ÷ N° de lotes marcados  =  " & disponibles.ToString("N0") & " ÷ " & lotes.ToString("N0"), "")
        agregar("Total Ingreso", ingreso.ToString("N0"), "Animales que bajaron a los planteles.", "", "")
        agregar("Total Retorno", retorno.ToString("N0"), "Animales que salieron de los planteles como retorno (puras, cambor, madre meishan y celador).", "", "")
        agregar("Vendidos", vendidos.ToString("N0"), "Animales vendidos. Incluye las ventas de emergencia.", "", "")

        grupo = "MORTALIDAD Y EMERGENCIA" : colorGrupo = colorBajas
        agregar("Mortalidad Total", mortalidad.ToString("N0"), "Animales muertos de los lotes marcados.", "",
                "Incluye las muertes en transporte y no incluye regularizaciones. Por eso puede ser distinta a la del reporte de lotes por plantel.")
        agregar("% Mortalidad", Dividir(mortalidad * 100, ingreso, "F2") & " %", "De cada 100 animales que ingresaron, cuántos murieron.",
                "Mortalidad Total ÷ Total Ingreso × 100  =  " & mortalidad.ToString("N0") & " ÷ " & ingreso.ToString("N0") & " × 100", "")
        agregar("Emergencia", emergencia.ToString("N0"), "Animales vendidos por emergencia (enviados al camal). Ya están contados dentro de Vendidos.", "", "")
        agregar("% Emergencia", Dividir(emergencia * 100, ingreso, "F2") & " %", "De cada 100 animales que ingresaron, cuántos salieron por emergencia.",
                "Emergencia ÷ Total Ingreso × 100  =  " & emergencia.ToString("N0") & " ÷ " & ingreso.ToString("N0") & " × 100", "")

        grupo = "VENTA" : colorGrupo = colorVenta
        agregar("Peso Total Venta", pesoVenta.ToString("N2") & " kg", "Kilos de todos los animales vendidos.", "", "")
        agregar("Peso Promedio Venta", If(pesoVenta = 0 OrElse vendidos = 0, "-", Dividir(pesoVenta, vendidos, "N2") & " kg"), "Peso promedio de cada animal vendido.",
                "Peso Total Venta ÷ Vendidos  =  " & pesoVenta.ToString("N2") & " ÷ " & vendidos.ToString("N0"), "")
        agregar("Edad Promedio Lote Venta", If(lotesConVenta = 0, "-", Dividir(edades, lotesConVenta, "N0") & " días"), "Edad promedio con la que se vendieron los lotes.",
                "Suma de edades de venta ÷ N° de lotes con venta  =  " & edades.ToString("N2") & " ÷ " & lotesConVenta.ToString("N0"),
                "Los lotes marcados que aún no tienen ventas no se cuentan.")

        grupo = "COLUMNAS DE LA TABLA" : colorGrupo = colorAnimales
        For Each columna As KeyValuePair(Of String, String) In ayudaColumnas
            agregar(columna.Key, "", columna.Value, "", "")
        Next
        Return lista
    End Function

    'Solo las columnas que pueden dejar dudas
    ReadOnly ayudaColumnas As New Dictionary(Of String, String) From {
        {"Selección", "Marca los lotes que quieres sumar arriba. Al abrir, vienen marcados los que todavía tienen animales disponibles."},
        {"Plantel", "Plantel al que bajó el lote. Si se repartió, aparecen todos sus planteles."},
        {"Disponibles para Venta", "Todos los animales vivos del lote, estén o no marcados en venta."},
        {"Edad", "Edad actual del lote en días. Si ya no quedan animales, muestra la edad promedio con la que se vendió."},
        {"Depuradas", "Puras y chanchillas que ingresaron, menos las puras y cambor que retornaron."},
        {"Mortalidad (%)", "Mortalidad del lote ÷ Ingreso del lote × 100."},
        {"Para Venta", "Animales vivos que ya están marcados EN VENTA."},
        {"Edad Estimada Venta", "Edad que tendría el lote en su fecha estimada de venta."}
    }

    Private Sub BtnConsulta_Click(sender As Object, e As EventArgs) Handles BtnConsulta.Click
        Try
            Using frm As New FrmConsultarCalculoRpteLote With {
                .Indicadores = CrearIndicadores(),
                .Subtitulo = "Las cuentas usan los números de los lotes que tienes marcados en la tabla."
            }
                frm.ShowDialog(Me)
            End Using
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub
#End Region

#Region "Tabla"
    Private Sub dtgListado_CellChange(sender As Object, e As CellEventArgs) Handles dtgListado.CellChange
        Try
            If e.Cell.Column.Key = "Selección" Then
                dtgListado.PerformAction(UltraGridAction.ExitEditMode)
                MostrarTotales()
            End If
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub ChkSeleccionarTodo_CheckedChanged(sender As Object, e As EventArgs) Handles ChkSeleccionarTodo.CheckedChanged
        Try
            For Each fila As UltraGridRow In dtgListado.Rows
                fila.Cells("Selección").Value = ChkSeleccionarTodo.Checked
            Next
            MostrarTotales()
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub PintarFilasVendido()
        For Each fila As UltraGridRow In dtgListado.Rows
            If Numero(fila.Cells("Disponibles para Venta").Value) = 0 Then fila.Appearance.BackColor = colorVendido
        Next
    End Sub

    Private Sub FormatearTabla()
        Dim banda As UltraGridBand = dtgListado.DisplayLayout.Bands(0)
        For Each columna As UltraGridColumn In banda.Columns
            If Not columnasTexto.Contains(columna.Key) Then
                columna.CellAppearance.TextHAlign = HAlign.Right
                columna.Format = If(columna.Key.Contains("Peso") OrElse columna.Key.Contains("%"), "N2", "N0")
            End If
            If ayudaColumnas.ContainsKey(columna.Key) Then columna.Header.ToolTipText = ayudaColumnas(columna.Key)
            columna.PerformAutoResize(PerformAutoSizeType.AllRowsInBand, True)
        Next

        'La selección y el nombre del lote quedan fijos al desplazarse
        dtgListado.DisplayLayout.UseFixedHeaders = True
        dtgListado.DisplayLayout.Override.FixedHeaderIndicator = FixedHeaderIndicator.None
        For Each nombre As String In columnasTexto
            banda.Columns(nombre).Header.Fixed = True
        Next
        banda.Columns("Lote").CellAppearance.FontData.Bold = DefaultableBoolean.True

        Resaltar(banda, colorBajas, "Mortalidad", "Mortalidad (%)")
        Resaltar(banda, Color.Green, "Disponibles para Venta", "Vendidos")
    End Sub

    Private Sub Resaltar(banda As UltraGridBand, color As Color, ParamArray nombres As String())
        For Each nombre As String In nombres
            banda.Columns(nombre).CellAppearance.ForeColor = color
            banda.Columns(nombre).CellAppearance.FontData.Bold = DefaultableBoolean.True
        Next
    End Sub

    Private Sub BtnExportar_Click(sender As Object, e As EventArgs) Handles BtnExportar.Click
        Try
            If dtgListado.Rows.Count = 0 Then
                msj_advert(MensajesSistema.mensajesGenerales("SIN_RESULTADOS"))
                Return
            End If
            clsBasicas.ExportarExcel("PROYECCIÓN DE VENTA", dtgListado)
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub
#End Region

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        Dispose()
    End Sub
End Class
