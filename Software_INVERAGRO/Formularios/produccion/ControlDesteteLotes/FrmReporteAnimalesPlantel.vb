Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class FrmReporteAnimalesPlantel
    'Datos que el procedimiento repite en cada fila: se muestran arriba, no en la tabla
    ReadOnly columnasOcultas As String() = {"peso", "pesoConsumoDonacion", "edadPromedioLote", "pesoPromedioVentaLote",
                                            "Campaña", "totalLotes", "consumo", "Mortalidad Transporte"}
    'El procedimiento las envía como texto; como número se ordenan, filtran y exportan bien
    ReadOnly columnasTextoNumero As String() = {"Ingreso", "Vendidos", "Peso Total Venta (kg)", "Peso Bajada"}
    ReadOnly columnasTotal As String() = {"Ingreso", "Retorno", "Depuradas", "Consumo / Donación", "Mortalidad", "Para Venta", "Emergencia",
                                          "Vendidos", "Peso Total Venta (kg)", "Disponibles para Venta", "Peso Bajada", "Regularizacion"}

    ReadOnly colorAnimales As Color = Color.FromArgb(54, 89, 60)
    ReadOnly colorBajas As Color = Color.FromArgb(200, 60, 50)
    ReadOnly colorVenta As Color = Color.FromArgb(230, 140, 20)
    ReadOnly colorRendimiento As Color = Color.FromArgb(42, 120, 214)
    ReadOnly colorConsumo As Color = Color.FromArgb(110, 110, 105)

    Dim cn As New cnControlLoteDestete
    Dim tbtmp As New DataTable
    Dim ingreso, retorno, mortalidad, regularizacion, muertesTransporte, disponibles, emergencia, vendidos, totalConsumoDonacion As Integer
    Dim totalLotes, pesoBajada, pesoVenta, pesoConsumoDonacion, edadPromedio, pesoPromedio, consumo As Decimal
    Public idPlantel As Integer = 0
    Public idCampana As Integer = 0

    Public Sub New()
        InitializeComponent()
        Dim pantalla As Rectangle = Screen.PrimaryScreen.WorkingArea
        StartPosition = FormStartPosition.CenterScreen
        Size = New Size(Math.Min(1500, pantalla.Width), Math.Min(700, pantalla.Height))
    End Sub

    Private Sub FrmReporteAnimalesPlantel_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            RtnGeneral.Checked = True
            clsBasicas.Formato_Tablas_Grid_Sin_Ajustar(dtgListado)
            clsBasicas.Filtrar_Tabla(dtgListado, True)
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

#Region "Consulta"
    Private Sub RtnGeneral_CheckedChanged(sender As Object, e As EventArgs) Handles RtnGeneral.CheckedChanged
        PintarVista()
        If RtnGeneral.Checked Then
            clsBasicas.Formato_Tablas_Grid_Sin_Ajustar(dtgListado)
            dtgListado.DataSource = Nothing
            Consultar(BackgroundWorker1)
        End If
    End Sub

    Private Sub RtnMortalidad_CheckedChanged(sender As Object, e As EventArgs) Handles RtnMortalidad.CheckedChanged
        PintarVista()
        If RtnMortalidad.Checked Then
            clsBasicas.Formato_Tablas_Grid(dtgListado)
            dtgListado.DataSource = Nothing
            Consultar(BackgroundWorker2)
        End If
    End Sub

    'La vista elegida se ve en verde
    Private Sub PintarVista()
        For Each boton As RadioButton In {RtnGeneral, RtnMortalidad}
            boton.BackColor = If(boton.Checked, colorAnimales, Color.White)
            boton.ForeColor = If(boton.Checked, Color.White, colorAnimales)
            boton.FlatAppearance.CheckedBackColor = colorAnimales
            boton.FlatAppearance.BorderColor = colorAnimales
        Next
    End Sub

    Private Sub Consultar(trabajo As System.ComponentModel.BackgroundWorker)
        If trabajo.IsBusy Then Return
        Bloquear(True)
        trabajo.RunWorkerAsync(New coControlLoteDestete With {
            .IdPlantel = idPlantel,
            .IdCampana = idCampana
        })
    End Sub

    Private Sub Bloquear(ocupado As Boolean)
        Ptbx_Cargando.Visible = ocupado
        ToolStrip1.Enabled = Not ocupado
        PanelVista.Enabled = Not ocupado
    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        Dim obj As coControlLoteDestete = CType(e.Argument, coControlLoteDestete)
        e.Result = PrepararTabla(cn.Cn_ConsultarReportePlantelCampaña(obj))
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
        For Each nombre As String In columnasOcultas
            tabla.Columns(nombre).ColumnMapping = MappingType.Hidden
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
        If e.Error IsNot Nothing Then
            msj_advert("Error al Cargar los Datos: " & e.Error.Message)
            Return
        End If
        Try
            tbtmp = CType(e.Result, DataTable)
            dtgListado.DataSource = tbtmp
            CalcularTotales()
            MostrarTotales()
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub BackgroundWorker2_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker2.DoWork
        Dim tabla As DataTable = cn.Cn_ConsultarMortalidadDetalladoCampaña(CType(e.Argument, coControlLoteDestete)).Copy
        tabla.TableName = "tmp"
        e.Result = tabla
    End Sub

    Private Sub BackgroundWorker2_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker2.RunWorkerCompleted
        If IsDisposed Then Return
        Bloquear(False)
        If e.Error IsNot Nothing Then
            msj_advert("Error al Cargar los Datos: " & e.Error.Message)
            Return
        End If
        dtgListado.DataSource = CType(e.Result, DataTable)
    End Sub
#End Region

#Region "Totales de la campaña"
    Private Shared Function Numero(valor As Object) As Decimal
        If valor Is Nothing OrElse IsDBNull(valor) OrElse Not IsNumeric(valor) Then Return 0
        Return CDec(valor)
    End Function

    Private Function Suma(columna As String) As Decimal
        Return tbtmp.AsEnumerable().Sum(Function(fila) Numero(fila(columna)))
    End Function

    'Datos de toda la campaña: vienen iguales en todas las filas
    Private Function DatoCampaña(columna As String) As Decimal
        If tbtmp.Rows.Count = 0 Then Return 0
        Return Numero(tbtmp.Rows(0)(columna))
    End Function

    Private Sub CalcularTotales()
        ingreso = CInt(Suma("Ingreso"))
        retorno = CInt(Suma("Retorno"))
        regularizacion = CInt(Suma("Regularizacion"))
        mortalidad = CInt(Suma("Mortalidad")) + regularizacion
        muertesTransporte = CInt(Suma("Mortalidad Transporte"))
        disponibles = CInt(Suma("Disponibles para Venta"))
        emergencia = CInt(Suma("Emergencia"))
        vendidos = CInt(Suma("Vendidos"))
        totalConsumoDonacion = CInt(Suma("Consumo / Donación"))
        totalLotes = Suma("totalLotes")
        pesoBajada = Suma("Peso Bajada")

        pesoVenta = DatoCampaña("peso")
        pesoConsumoDonacion = DatoCampaña("pesoConsumoDonacion")
        consumo = DatoCampaña("consumo")
        edadPromedio = Math.Round(DatoCampaña("edadPromedioLote"), 2, MidpointRounding.AwayFromZero)
        pesoPromedio = Math.Round(DatoCampaña("pesoPromedioVentaLote"), 2, MidpointRounding.AwayFromZero)
    End Sub

    'Devuelve "-" cuando todavía no se puede calcular
    Private Shared Function Dividir(numerador As Decimal, divisor As Decimal, formato As String) As String
        If divisor <= 0 Then Return "-"
        Return (numerador / divisor).ToString(formato)
    End Function

    Private Function Conversion() As String
        If edadPromedio = 0 Then Return "-"
        Return Dividir(consumo, pesoVenta - pesoBajada, "F2")
    End Function

    Private Function Porcentaje(cantidad As Integer) As String
        Return Dividir(cantidad * 100D, ingreso, "F2") & " %"
    End Function

    Private Sub MostrarTotales()
        LblCampaña.Text = If(tbtmp.Rows.Count = 0, "-", tbtmp.Rows(0)("Campaña").ToString())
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
                Case "% Mortalidad Total" : valor = PorcentajeMortalidadCampana : titulo = Label2
                Case "Emergencia" : valor = LblEmergencia : titulo = Label15
                Case "% Emergencia Total" : valor = PorcentajeEmergenciaCampaña : titulo = Label6
                Case "Peso Total Venta" : valor = LblPesoVenta : titulo = Label9
                Case "Peso Promedio Venta" : valor = LblPromedioPesoVenta : titulo = Label11
                Case "Edad Promedio Venta" : valor = LblEdadPromedioLote : titulo = Label13
                Case "Conversión Alimenticia" : valor = LblConversionAlimenticia : titulo = Label12
                Case "Ganancia Diaria Peso" : valor = GananciaDiariaPeso : titulo = Label7
                Case "Consumo Alimento Total (Desp. Molino)" : valor = LblConsumoAlimentoTotalCampaña : titulo = Label17
                Case "Peso Total Bajada" : valor = LblPesoTotalBajada : titulo = Label19
                Case "Total Consumo / Donación" : valor = LblTotalConsDona : titulo = Label18
                Case "Peso Total Consumo / Donación" : valor = LblPesoTotalConsDona : titulo = Label16
                Case "Peso Total Salida" : valor = LblPesoTotalVentaConsDona : titulo = Label14
            End Select
            If valor Is Nothing Then Continue For
            valor.Text = indicador.Resultado
            Ayuda.SetToolTip(valor, indicador.TextoAyuda())
            Ayuda.SetToolTip(titulo, indicador.TextoAyuda())
        Next
    End Sub

    'Única lista de datos y explicaciones: la usan las tarjetas, los mensajes y la ventana de ayuda
    Private Function CrearIndicadores() As List(Of IndicadorLote)
        Dim lista As New List(Of IndicadorLote)
        Dim grupo As String = ""
        Dim colorGrupo As Color = colorAnimales
        Dim agregar = Sub(nombre As String, resultado As String, explicacion As String, cuenta As String, nota As String)
                          lista.Add(New IndicadorLote With {.Grupo = grupo, .ColorGrupo = colorGrupo, .Nombre = nombre, .Resultado = resultado,
                                                            .Explicacion = explicacion, .Cuenta = cuenta, .Nota = nota})
                      End Sub
        Dim sinVentas As String = If(edadPromedio = 0, "Todavía no hay ventas registradas, por eso sale ""-"".", "")

        grupo = "ANIMALES"
        agregar("Disponibles para Venta", disponibles.ToString("N0"), "Animales vivos que hay hoy en el plantel, sumando todos los lotes.", "", "")
        agregar("Cant. Aprox. Ventas x Semana", Dividir(disponibles, totalLotes, "N0"), "Promedio de animales disponibles por lote. Sirve para estimar cuántos se venderían por semana.",
                "Disponibles ÷ N° de lotes  =  " & disponibles.ToString("N0") & " ÷ " & totalLotes.ToString("0.#"),
                "Un lote que se repartió entre dos planteles cuenta como medio lote (0.5).")
        agregar("Total Ingreso", ingreso.ToString("N0"), "Animales que bajaron a este plantel, sumando todos los lotes.", "", "")
        agregar("Total Retorno", retorno.ToString("N0"), "Animales que salieron de este plantel como retorno (puras, cambor, madre meishan y celador).", "", "")
        agregar("Vendidos", vendidos.ToString("N0"), "Animales vendidos de todos los lotes. Incluye las ventas de emergencia.", "", "")

        grupo = "MORTALIDAD Y EMERGENCIA" : colorGrupo = colorBajas
        agregar("Mortalidad Total", mortalidad.ToString("N0"), "Animales muertos más los regularizados.",
                "Mortalidad + Regularización  =  " & (mortalidad - regularizacion).ToString("N0") & " + " & regularizacion.ToString("N0"),
                If(muertesTransporte > 0, "No incluye " & muertesTransporte.ToString("N0") & " muerte(s) en transporte.", "No incluye las muertes en transporte (esta campaña no tiene)."))
        agregar("% Mortalidad Total", Porcentaje(mortalidad), "De cada 100 animales que ingresaron, cuántos murieron.",
                "Mortalidad Total ÷ Total Ingreso × 100  =  " & mortalidad.ToString("N0") & " ÷ " & ingreso.ToString("N0") & " × 100", "")
        agregar("Emergencia", emergencia.ToString("N0"), "Animales vendidos por emergencia (enviados al camal). Ya están contados dentro de Vendidos.", "", "")
        agregar("% Emergencia Total", Porcentaje(emergencia), "De cada 100 animales que ingresaron, cuántos salieron por emergencia.",
                "Emergencia ÷ Total Ingreso × 100  =  " & emergencia.ToString("N0") & " ÷ " & ingreso.ToString("N0") & " × 100", "")

        grupo = "VENTA" : colorGrupo = colorVenta
        agregar("Peso Total Venta", pesoVenta.ToString("N0") & " kg", "Kilos de todos los animales vendidos en la campaña.", "", "")
        agregar("Peso Promedio Venta", If(pesoPromedio = 0, "-", pesoPromedio.ToString("N2") & " kg"), "Peso promedio de cada animal vendido en la campaña.", "", sinVentas)
        agregar("Edad Promedio Venta", If(edadPromedio = 0, "-", edadPromedio.ToString("N2") & " días"), "Edad promedio que tenían los animales al venderse.", "", sinVentas)

        grupo = "ALIMENTO Y RENDIMIENTO" : colorGrupo = colorRendimiento
        agregar("Conversión Alimenticia", Conversion(), "Kilos de alimento usados por cada kilo que ganaron los animales. Mientras más bajo, mejor.",
                "Consumo ÷ (Peso Venta − Peso Bajada)  =  " & consumo.ToString("N0") & " ÷ (" & pesoVenta.ToString("N0") & " − " & pesoBajada.ToString("N2") & ")",
                If(sinVentas <> "", sinVentas,
                   If(disponibles > 0, "Es provisional: aún hay " & disponibles.ToString("N0") & " animales sin vender. Su alimento ya se cuenta, pero su peso todavía no.", "")))
        agregar("Ganancia Diaria Peso", If(edadPromedio = 0, "-", Dividir(pesoPromedio, edadPromedio, "F3") & " kg"), "Kilos que ganó en promedio cada animal por día de vida.",
                "Peso Promedio Venta ÷ Edad Promedio Venta  =  " & pesoPromedio.ToString("N2") & " ÷ " & edadPromedio.ToString("N2"), sinVentas)
        agregar("Consumo Alimento Total (Desp. Molino)", consumo.ToString("N0") & " kg", "Alimento que el molino envió para esta campaña, con sacos extra. Incluye lo que está en camino.", "",
                "No incluye las raciones compradas, porque no salen del molino.")
        agregar("Peso Total Bajada", pesoBajada.ToString("N2") & " kg", "Kilos que pesaban los animales cuando ingresaron al plantel.", "", "")

        grupo = "CONSUMO / DONACIÓN" : colorGrupo = colorConsumo
        agregar("Total Consumo / Donación", totalConsumoDonacion.ToString("N0"), "Animales que se destinaron a consumo o donación.", "", "")
        agregar("Peso Total Consumo / Donación", pesoConsumoDonacion.ToString("N0") & " kg", "Kilos de los animales destinados a consumo o donación.", "", "")
        agregar("Peso Total Salida", (pesoVenta + pesoConsumoDonacion).ToString("N0") & " kg", "Todos los kilos que salieron del plantel.",
                "Peso Venta + Peso Consumo / Donación  =  " & pesoVenta.ToString("N0") & " + " & pesoConsumoDonacion.ToString("N0"), "")

        grupo = "COLUMNAS DE LA TABLA" : colorGrupo = colorAnimales
        For Each columna As KeyValuePair(Of String, String) In ayudaColumnas
            agregar(columna.Key, "", columna.Value, "", "")
        Next
        Return lista
    End Function

    'Solo las columnas que pueden dejar dudas
    ReadOnly ayudaColumnas As New Dictionary(Of String, String) From {
        {"Edad", "Edad actual del lote en días. Si ya pasó los 160 días, muestra la edad promedio con la que se vendió."},
        {"Depuradas", "Puras y chanchillas que ingresaron, menos las puras y cambor que retornaron."},
        {"Mortalidad (%)", "Mortalidad del lote ÷ Ingreso del lote × 100. No incluye regularización."},
        {"Para Venta", "Animales vivos que ya están marcados EN VENTA."},
        {"Disponibles para Venta", "Todos los animales vivos del lote, estén o no marcados en venta."},
        {"Edad Estimada Venta", "Edad que tendría el lote en su fecha estimada de venta."},
        {"Regularizacion", "Animales ajustados en el inventario. Se suman a la mortalidad en el total de arriba."}
    }

    Private Sub BtnConsulta_Click(sender As Object, e As EventArgs) Handles BtnConsulta.Click
        Try
            Using frm As New FrmConsultarCalculoRpteLote With {.Indicadores = CrearIndicadores()}
                frm.ShowDialog(Me)
            End Using
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub
#End Region

#Region "Tabla"
    Private Sub dtgListado_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgListado.InitializeLayout
        Try
            If dtgListado.Rows.Count = 0 Then Return
            e.Layout.Bands(0).Summaries.Clear()
            clsBasicas.Totales_Formato(dtgListado, e, 0)
            If RtnGeneral.Checked Then
                FormatearGeneral(e)
            Else
                clsBasicas.SumarTotales_Formato(dtgListado, e, 2)
                clsBasicas.PromedioTotales_Formato(dtgListado, e, 4)
            End If
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub FormatearGeneral(e As InitializeLayoutEventArgs)
        Dim banda As UltraGridBand = e.Layout.Bands(0)
        For Each nombre As String In columnasTotal
            clsBasicas.SumarTotales_Formato(dtgListado, e, banda.Columns(nombre).Index)
        Next

        For Each columna As UltraGridColumn In banda.Columns
            If columna.Key <> "Lote" Then columna.CellAppearance.TextHAlign = HAlign.Right
            If columna.Key.Contains("Peso") OrElse columna.Key.Contains("%") Then
                columna.Format = "N2"
            ElseIf columna.Key <> "Lote" Then
                columna.Format = "N0"
            End If
            If ayudaColumnas.ContainsKey(columna.Key) Then columna.Header.ToolTipText = ayudaColumnas(columna.Key)
        Next
        banda.Columns("Regularizacion").Header.Caption = "Regularización"

        'El lote queda fijo al desplazarse
        e.Layout.UseFixedHeaders = True
        e.Layout.Override.FixedHeaderIndicator = FixedHeaderIndicator.None
        banda.Columns("Lote").Header.Fixed = True
        banda.Columns("Lote").CellAppearance.FontData.Bold = DefaultableBoolean.True

        'Mismos colores que las tarjetas de arriba
        Resaltar(banda, colorBajas, "Mortalidad", "Mortalidad (%)")
        Resaltar(banda, Color.Green, "Vendidos", "Disponibles para Venta")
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
            clsBasicas.ExportarExcel("REPORTE DE LOTES POR PLANTEL", dtgListado)
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub
#End Region

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        Dispose()
    End Sub
End Class
