Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class FrmReporteConsumoDiario
    'Nombres de las columnas del procedimiento; fecha y diferencia las calcula la pantalla
    Private Const EDAD As String = "Edad"
    Private Const FECHA As String = "Fecha"
    Private Const NORMATIVO As String = "Consumo Normativo (KG)"
    Private Const REAL As String = "Consumo Real (KG)"
    Private Const DIFERENCIA As String = "Diferencia (%)"
    Private Const CUMPLE As String = "Cumple"
    Private Const ENTREGA_KG As String = "Total Alimento KG"
    Private Const ENTREGA_DIAS As String = "Días Período"
    Private Const ENTREGA_CERDOS As String = "Número Animales"
    Private Const ENTREGA_CONSUMO As String = "Consumo Diario/Animal"

    ReadOnly colorEntregado As Color = Color.FromArgb(54, 89, 60)
    ReadOnly colorAcumulado As Color = Color.FromArgb(42, 120, 214)
    ReadOnly colorCumplimiento As Color = Color.FromArgb(214, 110, 0)
    ReadOnly colorNoCumple As Color = Color.FromArgb(200, 60, 50)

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

    Private Sub FrmReporteConsumoDiario_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            LblPlantel.Text = valorPlantel
            Inicializar()
            ListarCampañas()
            ListarGalpones(idUbicacion)
            Consultar()
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Sub Inicializar()
        clsBasicas.Formato_Tablas_Grid(dtgListado)
        clsBasicas.Formato_Tablas_Grid(DtgEntregas)
        clsBasicas.Filtrar_Tabla(dtgListado, True)
    End Sub

    Sub ListarCampañas()
        Dim obj As New coControlAlimento With {.IdUbicacion = idUbicacion}
        LlenarCombo(CmbCampanias, cn.Cn_ListarCampañasPorPlantel(obj).Copy(), "Seleccione una Campaña")
    End Sub

    Sub ListarGalpones(idplantel As Integer)
        Dim cnGalpones As New cnGalpon
        Dim obj As New coGalpon With {.IdUbicacion = idplantel}
        LlenarCombo(cmbGalpon, cnGalpones.Cn_Listar_Galpones_Por_Plantel(obj).Copy(), "Seleccione un Galpón")
    End Sub

    Private Shared Sub LlenarCombo(combo As UltraCombo, tb As DataTable, titulo As String)
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = titulo
        combo.DataSource = tb
        combo.DisplayMember = tb.Columns(1).ColumnName
        combo.ValueMember = tb.Columns(0).ColumnName
        If tb.Rows.Count > 0 Then combo.Value = tb.Rows(0)(0)
    End Sub

#Region "Consulta"
    Private Sub Bloquear(ocupado As Boolean)
        Ptbx_Cargando.Visible = ocupado
        PanelEncabezado.Enabled = Not ocupado
        ToolStrip1.Enabled = Not ocupado
    End Sub

    Sub Consultar()
        If BackgroundWorker1.IsBusy Then Return
        If CmbCampanias.Value Is Nothing OrElse cmbGalpon.Value Is Nothing Then
            msj_advert("Seleccione una campaña y un galpón")
            Return
        End If
        Bloquear(True)
        BackgroundWorker1.RunWorkerAsync(New coControlAlimento With {
            .IdCampana = CmbCampanias.Value,
            .IdGalpon = cmbGalpon.Value
        })
    End Sub

    Private Sub BtnBuscar_Click(sender As Object, e As EventArgs) Handles BtnBuscar.Click
        Consultar()
    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        e.Result = PrepararDatos(cn.Cn_ConsultarConsumoDiarioAlimento(CType(e.Argument, coControlAlimento)))
    End Sub

    'Tabla 0: consumo por edad.  Tabla 1: datos de control.  Tabla 2: entregas.
    'Sin animales en el galpón el procedimiento no devuelve ninguna tabla
    Private Function PrepararDatos(origen As DataSet) As DataSet
        Dim datos As DataSet = origen.Copy()
        If datos.Tables.Count < 3 Then Return datos

        Dim dias As DataTable = datos.Tables(0)
        Dim control As DataRow = datos.Tables(1).Rows(0)
        Dim colFecha As DataColumn = dias.Columns.Add(FECHA, GetType(Date))
        Dim colReal As DataColumn = dias.Columns.Add("RealNumero", GetType(Decimal))
        Dim colDiferencia As DataColumn = dias.Columns.Add(DIFERENCIA, GetType(Decimal))
        Dim colCumple As DataColumn = dias.Columns.Add("CumpleTexto", GetType(String))

        For Each fila As DataRow In dias.Rows
            If Not IsDBNull(control("FechaInicioAlimento")) Then
                fila(colFecha) = CDate(control("FechaInicioAlimento")).AddDays(CInt(fila(EDAD)) - CInt(control("DiferenciaDias")) - 1)
            End If
            fila(colCumple) = "-"
            Dim valor As Decimal
            If Decimal.TryParse(fila(REAL).ToString(), Globalization.NumberStyles.Number, Globalization.CultureInfo.InvariantCulture, valor) Then
                fila(colReal) = valor
                If Numero(fila(NORMATIVO)) > 0 Then fila(colDiferencia) = (valor / Numero(fila(NORMATIVO)) - 1) * 100
                fila(colCumple) = If(Numero(fila(CUMPLE)) = 1, "SÍ", "NO")
            End If
        Next

        colFecha.SetOrdinal(1)
        dias.Columns.Remove(REAL)
        colReal.ColumnName = REAL
        dias.Columns.Remove(CUMPLE)
        colCumple.ColumnName = CUMPLE
        Return datos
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
            If HayDatos() Then
                dtgListado.DataSource = ds.Tables(0)
                DtgEntregas.DataSource = ds.Tables(2)
                FormatearDias()
                FormatearEntregas()
            Else
                dtgListado.DataSource = Nothing
                DtgEntregas.DataSource = Nothing
            End If
            MostrarTotales()
            MostrarNota()
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Function HayDatos() As Boolean
        Return ds.Tables.Count >= 3
    End Function
#End Region

#Region "Totales y guía de cálculo"
    Private Shared Function Numero(valor As Object) As Decimal
        If valor Is Nothing OrElse IsDBNull(valor) OrElse Not IsNumeric(valor) Then Return 0
        Return CDec(valor)
    End Function

    Private Sub MostrarNota()
        LblNota.ForeColor = colorNoCumple
        If Not HayDatos() Then
            LblNota.Text = "No hay cerdos de esta campaña registrados en el galpón elegido."
        ElseIf ds.Tables(2).Rows.Count = 0 Then
            LblNota.Text = "Todavía no se registró alimento de esta campaña en el galpón elegido."
        Else
            LblNota.Text = "Consumo Real = kilos de la entrega ÷ cerdos ÷ días hasta la siguiente entrega.   Cumple = no se aleja más de 10 % del normativo.   ""-"" = día sin dato."
            LblNota.ForeColor = Color.Black
        End If
    End Sub

    Private Sub MostrarTotales()
        For Each indicador As IndicadorLote In CrearIndicadores()
            Dim valor As Label = Nothing
            Dim titulo As Label = Nothing
            Select Case indicador.Nombre
                Case "Total entregado" : valor = LblEntregado : titulo = TitEntregado
                Case "Ya repartido por días" : valor = LblRepartido : titulo = TitRepartido
                Case "Última entrega, sin repartir" : valor = LblPendiente : titulo = TitPendiente
                Case "Acumulado real por cerdo" : valor = LblReal : titulo = TitReal
                Case "Acumulado normativo por cerdo" : valor = LblNormativo : titulo = TitNormativo
                Case "Real contra normativo" : valor = LblDiferencia : titulo = TitDiferencia
                Case "Días que cumplen" : valor = LblCumplen : titulo = TitCumplen
                Case "Días por debajo" : valor = LblDebajo : titulo = TitDebajo
                Case "Días por encima" : valor = LblEncima : titulo = TitEncima
            End Select
            If valor Is Nothing Then Continue For
            valor.Text = indicador.Resultado
            Ayuda.SetToolTip(valor, indicador.TextoAyuda())
            Ayuda.SetToolTip(titulo, indicador.TextoAyuda())
        Next
    End Sub

    'Única lista de datos y explicaciones: la usan las tarjetas, los mensajes y la guía
    Private Function CrearIndicadores() As List(Of IndicadorLote)
        Dim dias As New List(Of DataRow)
        Dim entregas As New List(Of DataRow)
        If HayDatos() Then
            dias = ds.Tables(0).Rows.Cast(Of DataRow)().Where(Function(fila) Not IsDBNull(fila(REAL))).ToList()
            entregas = ds.Tables(2).Rows.Cast(Of DataRow)().ToList()
        End If

        Dim entregado As Decimal = entregas.Sum(Function(fila) Numero(fila(ENTREGA_KG)))
        Dim repartido As Decimal = entregas.Where(Function(fila) Not IsDBNull(fila(ENTREGA_CONSUMO))).Sum(Function(fila) Numero(fila(ENTREGA_KG)))
        Dim acumulado As Decimal = dias.Sum(Function(fila) Numero(fila(REAL)))
        Dim esperado As Decimal = dias.Sum(Function(fila) Numero(fila(NORMATIVO)))
        Dim cumplen As Integer = dias.Where(Function(fila) fila(CUMPLE).ToString() = "SÍ").Count()
        Dim debajo As Integer = dias.Where(Function(fila) fila(CUMPLE).ToString() = "NO" AndAlso Numero(fila(REAL)) < Numero(fila(NORMATIVO))).Count()

        Dim ejemplo As String = ""
        Dim conConsumo As DataRow = entregas.FirstOrDefault(Function(fila) Not IsDBNull(fila(ENTREGA_CONSUMO)))
        If conConsumo IsNot Nothing Then
            ejemplo = "Ejemplo, entrega del " & CDate(conConsumo("Fecha Emisión")).ToString("dd/MM/yyyy") & ":  " & Numero(conConsumo(ENTREGA_KG)).ToString("N2") & " kg ÷ " &
                Numero(conConsumo(ENTREGA_CERDOS)).ToString("N0") & " cerdos ÷ " & Numero(conConsumo(ENTREGA_DIAS)).ToString("N0") & " días = " & Numero(conConsumo(ENTREGA_CONSUMO)).ToString("N3") & " kg"
        End If

        Dim lista As New List(Of IndicadorLote)
        Dim grupo As String = "ALIMENTO ENTREGADO AL GALPÓN"
        Dim colorGrupo As Color = colorEntregado
        Dim agregar = Sub(nombre As String, resultado As String, explicacion As String, cuenta As String, nota As String)
                          lista.Add(New IndicadorLote With {.Grupo = grupo, .ColorGrupo = colorGrupo, .Nombre = nombre, .Resultado = resultado,
                                                            .Explicacion = explicacion, .Cuenta = cuenta, .Nota = nota})
                      End Sub

        agregar("Total entregado", entregado.ToString("N2") & " kg", "Alimento que se les dio a los cerdos de la campaña en este galpón. Sale de las distribuciones registradas en Control de Alimento de Cerdos. Las anuladas no se cuentan.",
                "Suma de todas las entregas", "Si hubo varias entregas el mismo día, se suman como una sola.")
        agregar("Ya repartido por días", repartido.ToString("N2") & " kg", "Entregas que ya tienen otra después, así que se sabe cuántos días duraron.", "Total entregado - Última entrega", "")
        agregar("Última entrega, sin repartir", (entregado - repartido).ToString("N2") & " kg", "Todavía no hay otra entrega después, por eso no se sabe cuántos días dura. Se reparte cuando se registre la siguiente.", "",
                "Desde ese día el consumo real sale con ""-"".")

        grupo = "CONSUMO DE CADA CERDO" : colorGrupo = colorAcumulado
        agregar("Consumo Real de un día", "", "Cada entrega se reparte en partes iguales entre los cerdos y los días que pasaron hasta la siguiente entrega.", "Kilos de la entrega ÷ Número de animales ÷ Días hasta la siguiente", ejemplo)
        agregar("Número de animales", "", "Es la cantidad de cerdos que se guardó al registrar la entrega.", "", "Si la entrega se guardó sin esa cantidad, se usa la de la entrega anterior.")
        agregar("Acumulado real por cerdo", acumulado.ToString("N2") & " kg", "Todo lo que comió cada cerdo en los días que tienen dato. Es más confiable que mirar un solo día, porque el alimento se entrega por tandas.", "Suma de la columna Consumo Real (KG)", "")
        agregar("Acumulado normativo por cerdo", esperado.ToString("N2") & " kg", "Lo que debía comer cada cerdo en esos mismos días, según la tabla de consumo por edad activa.", "Suma de Consumo Normativo (KG), solo de los días con dato", "")
        agregar("Real contra normativo", If(esperado > 0, ((acumulado / esperado - 1) * 100).ToString("+0.0;-0.0;0.0") & " %", "-"), "Positivo: comieron más que lo normativo. Negativo: comieron menos.",
                If(esperado > 0, "(Real ÷ Normativo - 1) × 100  =  (" & acumulado.ToString("N2") & " ÷ " & esperado.ToString("N2") & " - 1) × 100", ""), "")

        grupo = "CUMPLIMIENTO POR DÍA" : colorGrupo = colorCumplimiento
        agregar("Días que cumplen", cumplen.ToString("N0") & " de " & dias.Count.ToString("N0"), "Un día cumple (SÍ) cuando el consumo real no se aleja más de 10 % del normativo.", "Normativo × 0.90  ≤  Real  ≤  Normativo × 1.10",
                "Si toca comer 2 kg, cumple entre 1.8 y 2.2 kg.")
        agregar("Días por debajo", debajo.ToString("N0"), "Días que no cumplen porque comieron menos.", "Real menor que Normativo × 0.90", "")
        agregar("Días por encima", (dias.Count - cumplen - debajo).ToString("N0"), "Días que no cumplen porque comieron más.", "Real mayor que Normativo × 1.10", "")

        If HayDatos() Then
            Dim control As DataRow = ds.Tables(1).Rows(0)
            grupo = "EDAD DE LOS CERDOS" : colorGrupo = colorEntregado
            agregar("Edad", If(IsDBNull(control("DiferenciaDias")) OrElse entregas.Count = 0, "-", (Numero(control("DiferenciaDias")) + 1).ToString("N0") & " días"),
                    "Edad que tenían los cerdos el día de la primera entrega de alimento. Desde ahí se cuenta un día más por cada fecha.",
                    If(IsDBNull(control("FechaInicioCalculada")) OrElse entregas.Count = 0, "", "Del " & CDate(control("FechaInicioCalculada")).ToString("dd/MM/yyyy") & " (inicio calculado) al " & CDate(control("FechaInicioAlimento")).ToString("dd/MM/yyyy") & " (primera entrega)"),
                    "El inicio se calcula con la edad promedio de los lotes del galpón; pesa más el lote que tiene más cerdos.")
        End If
        Return lista
    End Function

    Private Sub BtnConsulta_Click(sender As Object, e As EventArgs) Handles BtnConsulta.Click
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
    Private Sub FormatearDias()
        Dim banda As UltraGridBand = dtgListado.DisplayLayout.Bands(0)
        banda.Columns(EDAD).CellAppearance.TextHAlign = HAlign.Center
        banda.Columns(EDAD).CellAppearance.FontData.Bold = DefaultableBoolean.True
        banda.Columns(EDAD).Header.ToolTipText = "Edad de los cerdos en días"
        banda.Columns(FECHA).Format = "dd/MM/yyyy"
        banda.Columns(FECHA).CellAppearance.TextHAlign = HAlign.Center
        FormatearColumna(banda.Columns(NORMATIVO), "N3", "Lo que debe comer un cerdo de esa edad en un día")
        FormatearColumna(banda.Columns(REAL), "N3", "Kilos de la entrega ÷ cerdos ÷ días hasta la siguiente entrega")
        FormatearColumna(banda.Columns(DIFERENCIA), "+0.0;-0.0;0.0", "Cuánto se aleja el real del normativo")
        banda.Columns(CUMPLE).Header.ToolTipText = "SÍ cuando la diferencia no pasa de 10 %"
        banda.Columns(CUMPLE).CellAppearance.TextHAlign = HAlign.Center

        Dim primera As UltraGridRow = Nothing
        For Each fila As UltraGridRow In dtgListado.Rows
            If fila.Cells(CUMPLE).Text = "-" Then Continue For
            If primera Is Nothing Then primera = fila
            Dim cumplio As Boolean = fila.Cells(CUMPLE).Text = "SÍ"
            For Each apariencia As AppearanceBase In {fila.Cells(CUMPLE).Appearance, fila.Cells(CUMPLE).ActiveAppearance, fila.Cells(CUMPLE).SelectedAppearance}
                apariencia.BackColor = If(cumplio, Color.FromArgb(200, 230, 201), Color.FromArgb(248, 205, 200))
                apariencia.ForeColor = If(cumplio, colorEntregado, colorNoCumple)
                apariencia.FontData.Bold = DefaultableBoolean.True
            Next
        Next

        'La tabla normativa empieza en el día 1: se abre en el primer día con consumo
        If primera IsNot Nothing Then
            dtgListado.ActiveRow = primera
            dtgListado.ActiveRowScrollRegion.FirstRow = primera
        End If
    End Sub

    Private Sub FormatearEntregas()
        Dim banda As UltraGridBand = DtgEntregas.DisplayLayout.Bands(0)
        banda.Columns("Fecha Emisión").Format = "dd/MM/yyyy"
        banda.Columns("Fecha Emisión").CellAppearance.TextHAlign = HAlign.Center
        FormatearColumna(banda.Columns("Entregas"), "N0", "Entregas registradas ese día")
        FormatearColumna(banda.Columns(ENTREGA_CERDOS), "N0", "Cerdos guardados al registrar la entrega")
        FormatearColumna(banda.Columns(ENTREGA_KG), "N2", "Alimento entregado ese día")
        FormatearColumna(banda.Columns(ENTREGA_DIAS), "N0", "Días hasta la siguiente entrega")
        FormatearColumna(banda.Columns("Edad Inicio"), "N0", "Edad de los cerdos el día de la entrega")
        FormatearColumna(banda.Columns(ENTREGA_CONSUMO), "N3", "Kilos ÷ cerdos ÷ días")
    End Sub

    Private Shared Sub FormatearColumna(columna As UltraGridColumn, formato As String, ayuda As String)
        columna.Format = formato
        columna.NullText = "-"
        columna.Header.ToolTipText = ayuda
        columna.CellAppearance.TextHAlign = HAlign.Right
    End Sub

    Private Sub DtgEntregas_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles DtgEntregas.InitializeLayout
        Try
            Dim banda As UltraGridBand = e.Layout.Bands(0)
            banda.Summaries.Clear()
            If DtgEntregas.Rows.Count = 0 Then Return
            clsBasicas.Totales_Formato(DtgEntregas, e, 0)
            clsBasicas.SumarTotales_Formato(DtgEntregas, e, banda.Columns(ENTREGA_KG).Index)
            banda.Summaries(banda.Summaries.Count - 1).DisplayFormat = "{0:N2}"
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
        Exportar("CONTROL CONSUMO DIARIO", dtgListado)
    End Sub

    Private Sub BtnExportarEntregas_Click(sender As Object, e As EventArgs) Handles BtnExportarEntregas.Click
        Exportar("ENTREGAS DE ALIMENTO DEL GALPON", DtgEntregas)
    End Sub
#End Region

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        Dispose()
    End Sub
End Class
