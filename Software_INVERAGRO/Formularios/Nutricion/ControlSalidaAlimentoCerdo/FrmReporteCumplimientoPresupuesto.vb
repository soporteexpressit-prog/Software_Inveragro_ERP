Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class FrmReporteCumplimientoPresupuesto
    'Nombres de las columnas del procedimiento; la diferencia la calcula la pantalla
    Private Const RACION As String = "Ración"
    Private Const CONSUMO As String = "Consumo Alimento (KG)"
    Private Const DESEADO As String = "Kg x Cabeza (Deseado)"
    Private Const REAL As String = "Kg x Cabeza (Real)"
    Private Const DIFERENCIA As String = "Diferencia (Real - Deseado)"
    Private Const CUMPLIO As String = "Cumplio"
    Private Const ANIMALES As String = "Animales"

    ReadOnly colorConsumo As Color = Color.FromArgb(54, 89, 60)
    ReadOnly colorCabeza As Color = Color.FromArgb(42, 120, 214)
    ReadOnly colorCumplimiento As Color = Color.FromArgb(214, 110, 0)
    ReadOnly colorNoCumple As Color = Color.FromArgb(200, 60, 50)

    Dim cn As New cnControlAlimento
    Dim tbtmp As New DataTable
    Dim porGalpon As Boolean = True
    Public idUbicacion As Integer = 0
    Public valorPlantel As String = ""

    Public Sub New()
        InitializeComponent()
        Dim pantalla As Rectangle = Screen.PrimaryScreen.WorkingArea
        StartPosition = FormStartPosition.CenterScreen
        Size = New Size(Math.Min(1200, pantalla.Width), Math.Min(680, pantalla.Height))
    End Sub

    Private Sub FrmReporteCumplimientoPresupuesto_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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

    Private Sub CbxOmitirGalpones_CheckedChanged(sender As Object, e As EventArgs) Handles CbxOmitirGalpones.CheckedChanged
        GrupoGalpon.Visible = Not CbxOmitirGalpones.Checked
    End Sub

#Region "Consulta"
    Private Sub Bloquear(ocupado As Boolean)
        Ptbx_Cargando.Visible = ocupado
        PanelEncabezado.Enabled = Not ocupado
        ToolStrip1.Enabled = Not ocupado
    End Sub

    Sub Consultar()
        If BackgroundWorker1.IsBusy Then Return
        If CmbCampanias.Value Is Nothing Then
            msj_advert("Seleccione una campaña")
            Return
        End If
        If Not CbxOmitirGalpones.Checked AndAlso cmbGalpon.Value Is Nothing Then
            msj_advert("Seleccione un galpón o marque Omitir Galpones")
            Return
        End If

        porGalpon = Not CbxOmitirGalpones.Checked
        Bloquear(True)
        BackgroundWorker1.RunWorkerAsync(New coControlAlimento With {
            .IdCampana = CmbCampanias.Value,
            .IdGalpon = If(porGalpon, cmbGalpon.Value, 0)
        })
    End Sub

    Private Sub BtnBuscar_Click(sender As Object, e As EventArgs) Handles BtnBuscar.Click
        Consultar()
    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        e.Result = PrepararDatos(cn.Cn_ConsultarCumplimientoPresupuestoAli(CType(e.Argument, coControlAlimento)))
    End Sub

    Private Function PrepararDatos(origen As DataTable) As DataTable
        Dim datos As DataTable = origen.Copy()
        datos.TableName = "tmp"

        'Campaña en curso: el procedimiento devuelve una sola fila con el mensaje y sin números
        If datos.Rows.Count = 1 AndAlso IsDBNull(datos.Rows(0)(CONSUMO)) Then
            datos.ExtendedProperties("Aviso") = datos.Rows(0)(RACION).ToString() & ". Para ver una campaña en curso, desmarca Omitir Galpones y elige un galpón."
            datos.Rows.Clear()
        ElseIf datos.Rows.Count = 0 Then
            datos.ExtendedProperties("Aviso") = "No hay raciones para comparar: la campaña no tiene plan de alimentación activo, o aún no se distribuyó alimento de ese plan."
        End If

        Dim resta As DataColumn = datos.Columns.Add(DIFERENCIA, GetType(Decimal))
        Dim texto As DataColumn = datos.Columns.Add("CumplioTexto", GetType(String))
        For Each fila As DataRow In datos.Rows
            fila(resta) = Numero(fila(REAL)) - Numero(fila(DESEADO))
            fila(texto) = If(Numero(fila(CUMPLIO)) = 1, "SÍ", "NO")
        Next
        resta.SetOrdinal(datos.Columns(REAL).Ordinal + 1)
        datos.Columns.Remove(CUMPLIO)
        texto.ColumnName = CUMPLIO
        If datos.Columns.Contains(ANIMALES) Then datos.Columns(ANIMALES).ColumnMapping = MappingType.Hidden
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
            tbtmp = CType(e.Result, DataTable)
            dtgListado.DataSource = tbtmp
            FormatearTabla()
            MostrarTotales()
            MostrarNota()
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub
#End Region

#Region "Totales y guía de cálculo"
    Private Shared Function Numero(valor As Object) As Decimal
        If valor Is Nothing OrElse IsDBNull(valor) OrElse Not IsNumeric(valor) Then Return 0
        Return CDec(valor)
    End Function

    Private Sub MostrarNota()
        Dim aviso As String = CStr(tbtmp.ExtendedProperties("Aviso"))
        If aviso <> "" Then
            LblNota.Text = aviso
            LblNota.ForeColor = colorNoCumple
        Else
            LblNota.Text = "Kg x Cabeza (Real) = Consumo ÷ cerdos.   " &
                If(porGalpon, "En un galpón se divide entre todos los cerdos de la campaña en ese galpón, incluidos los muertos.",
                              "Al omitir galpones se divide solo entre los cerdos vendidos de la campaña.")
            LblNota.ForeColor = Color.Black
        End If
    End Sub

    Private Sub MostrarTotales()
        For Each indicador As IndicadorLote In CrearIndicadores()
            Dim valor As Label = Nothing
            Dim titulo As Label = Nothing
            Select Case indicador.Nombre
                Case "Consumo Alimento" : valor = LblConsumo : titulo = TitConsumo
                Case "Consumo en toneladas" : valor = LblConsumoTn : titulo = TitConsumoTn
                Case "Cerdos entre los que se divide" : valor = LblCerdos : titulo = TitCerdos
                Case "Kg x Cabeza (Real)" : valor = LblReal : titulo = TitReal
                Case "Kg x Cabeza (Deseado)" : valor = LblDeseado : titulo = TitDeseado
                Case "Diferencia" : valor = LblDiferencia : titulo = TitDiferencia
                Case "Raciones que cumplen" : valor = LblCumplen : titulo = TitCumplen
                Case "Raciones por debajo del plan" : valor = LblDebajo : titulo = TitDebajo
                Case "Raciones por encima del plan" : valor = LblEncima : titulo = TitEncima
            End Select
            If valor Is Nothing Then Continue For
            valor.Text = indicador.Resultado
            Ayuda.SetToolTip(valor, indicador.TextoAyuda())
            Ayuda.SetToolTip(titulo, indicador.TextoAyuda())
        Next
    End Sub

    'Única lista de datos y explicaciones: la usan las tarjetas, los mensajes y la guía
    Private Function CrearIndicadores() As List(Of IndicadorLote)
        Dim filas As List(Of DataRow) = tbtmp.Rows.Cast(Of DataRow)().ToList()
        Dim consumido As Decimal = filas.Sum(Function(fila) Numero(fila(CONSUMO)))
        Dim kgReal As Decimal = filas.Sum(Function(fila) Numero(fila(REAL)))
        Dim kgDeseado As Decimal = filas.Sum(Function(fila) Numero(fila(DESEADO)))
        Dim noCumplen As List(Of DataRow) = filas.Where(Function(fila) fila(CUMPLIO).ToString() = "NO").ToList()
        Dim debajo As Integer = noCumplen.Where(Function(fila) Numero(fila(DIFERENCIA)) < 0).Count()

        'Con el procedimiento anterior no llega la cantidad de cerdos
        Dim cerdos As Decimal = 0
        If filas.Count > 0 AndAlso tbtmp.Columns.Contains(ANIMALES) Then cerdos = Numero(filas(0)(ANIMALES))
        Dim ejemplo As String = ""
        If cerdos > 0 Then
            ejemplo = "Ejemplo " & filas(0)(RACION).ToString() & ":  " & Numero(filas(0)(CONSUMO)).ToString("N2") & " ÷ " & cerdos.ToString("N0") & " = " & Numero(filas(0)(REAL)).ToString("N2") & " kg"
        End If

        Dim lista As New List(Of IndicadorLote)
        Dim grupo As String = "ALIMENTO CONSUMIDO"
        Dim colorGrupo As Color = colorConsumo
        Dim agregar = Sub(nombre As String, resultado As String, explicacion As String, cuenta As String, nota As String)
                          lista.Add(New IndicadorLote With {.Grupo = grupo, .ColorGrupo = colorGrupo, .Nombre = nombre, .Resultado = resultado,
                                                            .Explicacion = explicacion, .Cuenta = cuenta, .Nota = nota})
                      End Sub

        agregar("Consumo Alimento", consumido.ToString("N2") & " kg",
                "Es el alimento que se les dio a los cerdos de la campaña" & If(porGalpon, " en el galpón elegido", ", en todos sus galpones") & ". Sale de las distribuciones registradas en Control de Alimento de Cerdos. Las anuladas no se cuentan.",
                "Suma de las distribuciones de cada ración", "Solo cuenta raciones del plan de alimentación o relacionadas con ellas. Las raciones relacionadas salen juntas, unidas con +.")
        agregar("Consumo en toneladas", (consumido / 1000).ToString("N3") & " tn", "El mismo consumo en toneladas.", "Consumo ÷ 1000  =  " & consumido.ToString("N2") & " ÷ 1000", "")
        agregar("Cerdos entre los que se divide", If(cerdos > 0, cerdos.ToString("N0"), "-"),
                If(porGalpon, "Elegiste un galpón: son todos los cerdos de la campaña registrados en ese galpón, vivos, vendidos y MUERTOS.",
                              "Omitiste galpones: son solo los cerdos VENDIDOS de la campaña. Los que murieron en la granja no se cuentan."),
                If(porGalpon, "Vivos + Vendidos + Muertos", "Solo vendidos"),
                If(porGalpon, "Al omitir galpones se divide solo entre los vendidos, por eso el resultado de la campaña puede ser un poco mayor.",
                              "Al elegir un galpón también se cuentan los muertos, por eso el resultado de un galpón puede ser un poco menor."))

        grupo = "KG POR CABEZA" : colorGrupo = colorCabeza
        agregar("Kg x Cabeza (Real)", kgReal.ToString("N2") & " kg", "Cuánto alimento le tocó a cada cerdo. Se calcula ración por ración y aquí se suman todas.", "Consumo Alimento (KG) ÷ Cerdos", ejemplo)
        agregar("Kg x Cabeza (Deseado)", kgDeseado.ToString("N2") & " kg", "Cuánto debía comer cada cerdo según el plan de alimentación activo de la campaña para engorde.", "Suma de los kg por cabeza del plan, de las raciones que se consumieron",
                "Una ración del plan que todavía no se consumió no aparece ni se suma.")
        agregar("Diferencia", (kgReal - kgDeseado).ToString("N2") & " kg", "Positivo: comieron más de lo planificado. Negativo: comieron menos.", "Real - Deseado  =  " & kgReal.ToString("N2") & " - " & kgDeseado.ToString("N2"), "")

        grupo = "CUMPLIMIENTO" : colorGrupo = colorCumplimiento
        agregar("Raciones que cumplen", (filas.Count - noCumplen.Count).ToString("N0") & " de " & filas.Count.ToString("N0"),
                "Una ración cumple (SÍ) cuando el real no se aleja más de 0.5 kg del deseado, hacia arriba o hacia abajo.", "Deseado - 0.5  ≤  Real  ≤  Deseado + 0.5", "")
        agregar("Raciones por debajo del plan", debajo.ToString("N0"), "No cumplen porque los cerdos comieron menos de lo planificado.", "Real menor que Deseado - 0.5", "")
        agregar("Raciones por encima del plan", (noCumplen.Count - debajo).ToString("N0"), "No cumplen porque los cerdos comieron más de lo planificado.", "Real mayor que Deseado + 0.5", "")
        Return lista
    End Function

    Private Sub BtnConsulta_Click(sender As Object, e As EventArgs) Handles BtnConsulta.Click
        If tbtmp.Columns.Count = 0 Then Return
        Try
            Using frm As New FrmConsultarCalculoRpteLote With {
                .Indicadores = CrearIndicadores(),
                .Subtitulo = "Las cuentas usan los números de la última consulta: " & If(porGalpon, "un galpón.", "toda la campaña.")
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
        banda.Columns(RACION).CellAppearance.FontData.Bold = DefaultableBoolean.True
        FormatearColumna(banda.Columns(CONSUMO), "Alimento que se les dio a los cerdos")
        FormatearColumna(banda.Columns(DESEADO), "Lo que debía comer cada cerdo según el plan")
        FormatearColumna(banda.Columns(REAL), "Consumo ÷ cerdos")
        FormatearColumna(banda.Columns(DIFERENCIA), "Real - Deseado")
        banda.Columns(CUMPLIO).Header.ToolTipText = "SÍ cuando la diferencia no pasa de 0.5 kg"
        banda.Columns(CUMPLIO).CellAppearance.TextHAlign = HAlign.Center

        For Each fila As UltraGridRow In dtgListado.Rows
            Dim cumple As Boolean = fila.Cells(CUMPLIO).Text = "SÍ"
            For Each apariencia As AppearanceBase In {fila.Cells(CUMPLIO).Appearance, fila.Cells(CUMPLIO).ActiveAppearance, fila.Cells(CUMPLIO).SelectedAppearance}
                apariencia.BackColor = If(cumple, Color.FromArgb(200, 230, 201), Color.FromArgb(248, 205, 200))
                apariencia.ForeColor = If(cumple, colorConsumo, colorNoCumple)
                apariencia.FontData.Bold = DefaultableBoolean.True
            Next
            If Not cumple Then fila.Cells(DIFERENCIA).Appearance.ForeColor = colorNoCumple
        Next
    End Sub

    Private Shared Sub FormatearColumna(columna As UltraGridColumn, ayuda As String)
        columna.Format = "N2"
        columna.Header.ToolTipText = ayuda
        columna.CellAppearance.TextHAlign = HAlign.Right
    End Sub

    Private Sub dtgListado_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgListado.InitializeLayout
        Try
            Dim banda As UltraGridBand = e.Layout.Bands(0)
            banda.Summaries.Clear()
            If dtgListado.Rows.Count = 0 Then Return
            clsBasicas.Totales_Formato(dtgListado, e, 0)
            For Each nombre As String In {CONSUMO, DESEADO, REAL, DIFERENCIA}
                clsBasicas.SumarTotales_Formato(dtgListado, e, banda.Columns(nombre).Index)
                banda.Summaries(banda.Summaries.Count - 1).DisplayFormat = "{0:N2}"
            Next
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub BtnExportar_Click(sender As Object, e As EventArgs) Handles BtnExportar.Click
        Try
            If dtgListado.Rows.Count = 0 Then
                msj_advert(MensajesSistema.mensajesGenerales("SIN_RESULTADOS"))
                Return
            End If
            clsBasicas.ExportarExcel("REPORTE DE CUMPLIMIENTO DE PRESUPUESTO ALIMENTICIO", dtgListado)
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub
#End Region

    Private Sub btnSalir_Click(sender As Object, e As EventArgs) Handles btnSalir.Click
        Dispose()
    End Sub
End Class
