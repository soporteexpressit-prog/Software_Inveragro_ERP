Imports CapaDatos
Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

Public Class FrmReporteCostoxKiloCerdo
    Dim cn As New cnControlAnimal
    Dim ds As New DataSet
    Dim tbtmp As New DataTable
    Dim sizeButtonConcepto As Integer = 275
    Dim sizeButtonVerPDF As Integer = 50
    Dim acumReproduccion As Decimal = 0D
    Dim acumMaternidad As Decimal = 0D
    Dim acumRecria As Decimal = 0D
    Dim acumEngorde As Decimal = 0D
    'Campaña con la que se cargó cada grilla (0 = sin cargar o con error). Evita guardar datos de otra campaña.
    Dim campañaCargada1 As Integer = 0
    Dim campañaCargada2 As Integer = 0
    Dim campañaCargada3 As Integer = 0
    Dim campañaCargada4 As Integer = 0

    Private Sub FrmReporteCostoxKiloCerdo_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Inicializar()
            ListarPlanteles()
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub Inicializar()
        Me.KeyPreview = True
        clsBasicas.LlenarComboAnios(CmbAnios)
        clsBasicas.Formato_Tablas_Grid_AnteAntePenultimaColumnaEditable(dtgListado1)
        clsBasicas.Formato_Tablas_Grid_AnteAntePenultimaColumnaEditable(dtgListado2)
        clsBasicas.Formato_Tablas_Grid_AnteAntePenultimaColumnaEditable(dtgListado3)
        clsBasicas.Formato_Tablas_Grid_AnteAntePenultimaColumnaEditable(dtgListado4)
        clsBasicas.Formato_Tablas_Grid(dtgListado5)
    End Sub

    Sub ListarPlanteles()
        Dim cn As New cnUbicacion
        Dim tb As New DataTable
        tb = cn.Cn_ListarPlantelesEngorde().Copy
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Seleccione un Plantel"
        With CmbUbicacion
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
        End With
    End Sub

    Sub ListarCampañas()
        Dim cn As New cnUbicacion
        Dim tb As New DataTable
        Dim obj As New coUbicacion With {
            .Codigo = CmbUbicacion.Value,
            .Anio = CmbAnios.Text
        }
        tb = cn.Cn_ListarCampañasCerradas(obj).Copy
        tb.TableName = "tmp"
        tb.Columns(1).ColumnName = "Seleccione un Plantel"
        With CmbCampaña
            .DataSource = tb
            .DisplayMember = tb.Columns(1).ColumnName
            .ValueMember = tb.Columns(0).ColumnName
            If (tb.Rows.Count > 0) Then
                .Value = tb.Rows(0)(0)
            End If
        End With
    End Sub

    Private Sub BloquearFiltros()
        GrupoFiltros.Enabled = False
    End Sub

    Private Sub CmbAnios_TextChanged(sender As Object, e As EventArgs) Handles CmbAnios.TextChanged
        If CmbAnios Is Nothing OrElse String.IsNullOrEmpty(CmbAnios.Text) Then
            Return
        End If
        ListarCampañas()
    End Sub

    Private Sub CmbUbicacion_ValueChanged(sender As Object, e As EventArgs) Handles CmbUbicacion.ValueChanged
        If CmbAnios Is Nothing OrElse String.IsNullOrEmpty(CmbAnios.Text) Then
            Return
        End If
        ListarCampañas()
    End Sub

    Private Sub BtnGenerar1_Click(sender As Object, e As EventArgs) Handles BtnGenerar1.Click
        If CmbCampaña Is Nothing OrElse String.IsNullOrEmpty(CmbCampaña.Text) Then
            Return
        End If
        ConsultarReproduccion()
    End Sub

    Private Sub BloquearControladores1()
        Ptbx_Cargando1.Visible = True
        BarraOpciones1.Enabled = False
    End Sub

    Private Sub DesbloquearControladores1()
        Ptbx_Cargando1.Visible = False
        BarraOpciones1.Enabled = True
    End Sub

    Sub ConsultarReproduccion()
        If Not BackgroundWorker1.IsBusy Then
            BloquearControladores1()
            campañaCargada1 = CmbCampaña.Value

            Dim obj As New coControlAnimal With {
                .IdCampaña = CmbCampaña.Value
            }

            BackgroundWorker1.RunWorkerAsync(obj)
        End If
    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        Try
            Dim obj As coControlAnimal = CType(e.Argument, coControlAnimal)
            ds = cn.Cn_CostoxKiloLechonReproduccion(obj).Copy
            ds.Tables(1).Columns("Id").ColumnMapping = MappingType.Hidden
            ds.Tables(1).Columns("Calculado").ColumnMapping = MappingType.Hidden
            e.Result = ds
        Catch ex As Exception
            e.Cancel = True
        End Try
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        DesbloquearControladores1()
        If e.Error IsNot Nothing OrElse e.Cancelled Then
            campañaCargada1 = 0
            msj_advert("Error al Cargar los Datos")
        Else
            Dim dsResult As DataSet = CType(e.Result, DataSet)
            Dim dtResult As DataTable = dsResult.Tables(0)

            LblInicioCampana1.Text = If(IsDBNull(dtResult.Rows(0)("Campaña_Inicio")), "- / - / -", Convert.ToDateTime(dtResult.Rows(0)("Campaña_Inicio")).ToString("dd/MM/yyyy"))
            LblFinCampana1.Text = If(IsDBNull(dtResult.Rows(0)("Campaña_Fin")), "- / - / -", Convert.ToDateTime(dtResult.Rows(0)("Campaña_Fin")).ToString("dd/MM/yyyy"))
            LblInicioInseminacion1.Text = If(IsDBNull(dtResult.Rows(0)("Monta_Inicio")), "- / - / -", Convert.ToDateTime(dtResult.Rows(0)("Monta_Inicio")).ToString("dd/MM/yyyy"))
            LblFinInseminacion1.Text = If(IsDBNull(dtResult.Rows(0)("Monta_Fin")), "- / - / -", Convert.ToDateTime(dtResult.Rows(0)("Monta_Fin")).ToString("dd/MM/yyyy"))
            LblInicioChanchilla1.Text = If(IsDBNull(dtResult.Rows(0)("Chanchilla_Inicio")), "- / - / -", Convert.ToDateTime(dtResult.Rows(0)("Chanchilla_Inicio")).ToString("dd/MM/yyyy"))
            LblFinChanchilla1.Text = If(IsDBNull(dtResult.Rows(0)("Chanchilla_Fin")), "- / - / -", Convert.ToDateTime(dtResult.Rows(0)("Chanchilla_Fin")).ToString("dd/MM/yyyy"))
            LblLotesInvolucrados1.Text = If(IsDBNull(dtResult.Rows(0)("LotesInvolucrados")), "- / - / -", dtResult.Rows(0)("LotesInvolucrados").ToString().Replace(",", Environment.NewLine))

            acumReproduccion = ObtenerMontoDT(dsResult.Tables(1), "RP11")
            LblAcumuladoReproduccion.Text = acumReproduccion.ToString("F2")

            dtgListado1.DataSource = dsResult.Tables(1)
        End If
    End Sub

    Private Sub dtgListado1_InitializeRow(sender As Object, e As Infragistics.Win.UltraWinGrid.InitializeRowEventArgs) Handles dtgListado1.InitializeRow
        If e.Row.Band.Index = 0 Then
            Dim colVerPDF As Infragistics.Win.UltraWinGrid.UltraGridColumn
            If dtgListado1.DisplayLayout.Bands(0).Columns.Exists("[+]") Then
                colVerPDF = dtgListado1.DisplayLayout.Bands(0).Columns("[+]")
                colVerPDF.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
                colVerPDF.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
                colVerPDF.Width = sizeButtonVerPDF
                colVerPDF.MinWidth = sizeButtonVerPDF
                colVerPDF.MaxWidth = sizeButtonVerPDF

                If Not e.ReInitialize Then
                    e.Row.Cells("[+]").Value = "[+]"
                    e.Row.Cells("[+]").Appearance.TextHAlign = Infragistics.Win.HAlign.Center
                End If
            End If

            ' === Ancho fijo para la columna Concepto ===
            If dtgListado1.DisplayLayout.Bands(0).Columns.Exists("Concepto") Then
                Dim colConcepto As Infragistics.Win.UltraWinGrid.UltraGridColumn
                colConcepto = dtgListado1.DisplayLayout.Bands(0).Columns("Concepto")
                colConcepto.Width = sizeButtonConcepto
                colConcepto.MinWidth = sizeButtonConcepto
                colConcepto.MaxWidth = sizeButtonConcepto
            End If

            ' === Bloquear celdas calculadas por Id ===
            If e.Row.Cells.Exists("Id") AndAlso e.Row.Cells.Exists("Monto") Then
                Dim idFila As String = e.Row.Cells("Id").Value.ToString()
                Dim idsCalculados As New List(Of String) From {"RP2", "RP4", "RP6", "RP7", "RP8", "RP9", "RP10", "RP11"}

                Dim monto As Decimal = 0
                Decimal.TryParse(e.Row.Cells("Monto").Value.ToString(), monto)

                Dim esCalculado As Boolean = idsCalculados.Contains(idFila)
                Dim bloquear As Boolean

                If esCalculado Then
                    ' Calculado: bloquea solo si tiene valor (>0). Si es 0, se deja editar.
                    bloquear = (monto <> 0)
                Else
                    ' No calculado: bloquea si el monto es 0 (no tiene valor guardado aún)
                    bloquear = False
                End If

                If bloquear Then
                    ' Bloqueado - fondo gris
                    e.Row.Cells("Monto").Activation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
                    e.Row.Cells("Monto").Appearance.BackColor = Color.FromArgb(220, 220, 220)
                Else
                    ' Editable - fondo blanco
                    e.Row.Cells("Monto").Activation = Infragistics.Win.UltraWinGrid.Activation.AllowEdit
                    e.Row.Cells("Monto").Appearance.BackColor = Color.White
                End If
            End If

            ' === Colores especiales por Id ===
            If e.Row.Cells.Exists("Id") Then
                Dim idFila As String = e.Row.Cells("Id").Value.ToString()
                Dim idsSubtotal As New List(Of String) From {"RP4", "RP9"}
                Dim idCostoLechon As String = "RP11"

                If idsSubtotal.Contains(idFila) Then
                    ' Fila completa naranja
                    e.Row.Appearance.BackColor = Color.FromArgb(255, 140, 0)
                    e.Row.Appearance.BackColor2 = Color.FromArgb(255, 140, 0)
                    e.Row.Appearance.ForeColor = Color.White
                    e.Row.Appearance.FontData.Bold = DefaultableBoolean.True

                    ' Monto con su propio color - texto oscuro legible
                    e.Row.Cells("Monto").Appearance.BackColor = Color.FromArgb(255, 140, 0)
                    e.Row.Cells("Monto").Appearance.BackColor2 = Color.FromArgb(255, 140, 0)
                    e.Row.Cells("Monto").Appearance.FontData.Bold = DefaultableBoolean.True

                ElseIf idFila = idCostoLechon Then
                    ' Fila completa verde
                    e.Row.Appearance.BackColor = Color.FromArgb(34, 139, 34)
                    e.Row.Appearance.BackColor2 = Color.FromArgb(34, 139, 34)
                    e.Row.Appearance.ForeColor = Color.White
                    e.Row.Appearance.FontData.Bold = DefaultableBoolean.True

                    ' Monto con su propio color - texto oscuro legible
                    e.Row.Cells("Monto").Appearance.BackColor = Color.FromArgb(34, 139, 34)
                    e.Row.Cells("Monto").Appearance.BackColor2 = Color.FromArgb(34, 139, 34)
                    e.Row.Cells("Monto").Appearance.FontData.Bold = DefaultableBoolean.True
                End If
            End If
        End If
    End Sub

    Private Sub dtgListado1_ClickCellButton(sender As Object, e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles dtgListado1.ClickCellButton
        Try
            With dtgListado1
                If (e.Cell.Column.Key = "[+]") Then
                    Dim idDetalleVal As String = .ActiveRow.Cells("Id").Value.ToString()

                    If idDetalleVal = "RP2" Then
                        Dim frm As New FrmRptCostoxKiloDetalleF1 With {
                            .idDetalle = idDetalleVal,
                            .idCampaña = CmbCampaña.Value
                        }
                        frm.ShowDialog()
                    ElseIf idDetalleVal = "RP6" Then
                        Dim frm As New FrmRptCostoxKiloDetalleF2 With {
                            .idDetalle = idDetalleVal,
                            .idCampaña = CmbCampaña.Value
                        }
                        frm.ShowDialog()
                    ElseIf idDetalleVal = "RP7" Then
                        Dim frm As New FrmRptCostoxKiloDetalleF3 With {
                            .idDetalle = idDetalleVal,
                            .idCampaña = CmbCampaña.Value
                        }
                        frm.ShowDialog()
                    ElseIf idDetalleVal = "RP8" Then
                        Dim frm As New FrmRptCostoxKiloDetalleF4 With {
                            .idDetalle = idDetalleVal,
                            .idCampaña = CmbCampaña.Value
                        }
                        frm.ShowDialog()
                    ElseIf idDetalleVal = "RP10" Then
                        Dim frm As New FrmRptCostoxKiloDetalleF5 With {
                            .idDetalle = idDetalleVal,
                            .idCampaña = CmbCampaña.Value
                        }
                        frm.ShowDialog()
                    End If
                End If
            End With
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub dtgListado1_AfterCellUpdate(sender As Object, e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles dtgListado1.AfterCellUpdate
        If e.Cell.Column.Key = "Monto" Then
            RecalcularReproduccion()
        End If
    End Sub

    Private Sub RecalcularReproduccion()
        Try
            ' Obtener valores editables del grid por ID
            Dim rp1 As Decimal = ObtenerMonto(dtgListado1, "RP1")
            Dim rp2 As Decimal = ObtenerMonto(dtgListado1, "RP2")
            Dim rp3 As Decimal = ObtenerMonto(dtgListado1, "RP3")
            Dim rp5 As Decimal = ObtenerMonto(dtgListado1, "RP5")
            Dim rp6 As Decimal = ObtenerMonto(dtgListado1, "RP6")
            Dim rp7 As Decimal = ObtenerMonto(dtgListado1, "RP7")
            Dim rp8 As Decimal = ObtenerMonto(dtgListado1, "RP8")
            Dim rp10 As Decimal = ObtenerMonto(dtgListado1, "RP10")

            ' Calcular subtotales
            Dim rp4 As Decimal = (rp1 + rp2 + rp3) / 6
            Dim rp9 As Decimal = rp5 + rp6 + rp7 + rp8
            Dim rp11 As Decimal = (rp4 + rp9) / 14.5D + rp10

            ' Escribir resultados en el grid
            EscribirMonto(dtgListado1, "RP4", rp4)
            EscribirMonto(dtgListado1, "RP9", rp9)
            EscribirMonto(dtgListado1, "RP11", rp11)

        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    ' Función auxiliar: obtiene el Monto de una fila según su Id
    Private Function ObtenerMonto(grid As UltraGrid, idBuscado As String) As Decimal
        For Each fila As Infragistics.Win.UltraWinGrid.UltraGridRow In grid.Rows
            If fila.Cells("Id").Value.ToString() = idBuscado Then
                Dim val As Object = fila.Cells("Monto").Value
                If val Is Nothing OrElse IsDBNull(val) OrElse val.ToString() = "" Then
                    Return 0D
                End If
                Return Convert.ToDecimal(val)
            End If
        Next
        Return 0D
    End Function

    ' Función auxiliar: escribe el Monto en una fila según su Id
    Private Sub EscribirMonto(grid As UltraGrid, idBuscado As String, valor As Decimal)
        For Each fila As Infragistics.Win.UltraWinGrid.UltraGridRow In grid.Rows
            If fila.Cells("Id").Value.ToString() = idBuscado Then
                fila.Cells("Monto").Value = Math.Round(valor, 4)
                Exit For
            End If
        Next
    End Sub

    Private Sub BtnGuardar1_Click(sender As Object, e As EventArgs) Handles BtnGuardar1.Click
        Try
            dtgListado1.PerformAction(Infragistics.Win.UltraWinGrid.UltraGridAction.ExitEditMode)

            If (MessageBox.Show("¿ESTÁ SEGURO DE REGISTRAR ESTOS COSTOS?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No) Then
                Return
            End If

            Dim obj As New coControlAnimal With {
                .IdCampaña = CmbCampaña.Value,
                .ListaItems = CreacionArrayCosto1()
            }

            Dim MensajeBgWk As String = cn.Cn_RegistrarCostoKiloCerdo(obj)
            If (obj.Coderror = 0) Then
                msj_ok(MensajeBgWk)
                ConsultarReproduccion()
            Else
                msj_advert(MensajeBgWk)
            End If
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Function CreacionArrayCosto1() As String
        Return ArmarXmlCostos(FilasXmlEtapa(dtgListado1, "REPRODUCCION"))
    End Function

    Private Sub BtnGenerar2_Click(sender As Object, e As EventArgs) Handles BtnGenerar2.Click
        If CmbCampaña Is Nothing OrElse String.IsNullOrEmpty(CmbCampaña.Text) Then
            Return
        End If
        ConsultarMaternidad()
    End Sub

    Private Sub BloquearControladores2()
        Ptbx_Cargando2.Visible = True
        BarraOpciones2.Enabled = False
    End Sub

    Private Sub DesbloquearControladores2()
        Ptbx_Cargando2.Visible = False
        BarraOpciones2.Enabled = True
    End Sub

    Sub ConsultarMaternidad()
        If Not BackgroundWorker2.IsBusy Then
            BloquearControladores2()
            campañaCargada2 = CmbCampaña.Value

            Dim obj As New coControlAnimal With {
                .IdCampaña = CmbCampaña.Value
            }

            BackgroundWorker2.RunWorkerAsync(obj)
        End If
    End Sub

    Private Sub BackgroundWorker2_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker2.DoWork
        Try
            Dim obj As coControlAnimal = CType(e.Argument, coControlAnimal)
            ds = cn.Cn_CostoxKiloLechonMaternidad(obj).Copy
            ds.Tables(1).Columns("Id").ColumnMapping = MappingType.Hidden
            ds.Tables(1).Columns("Calculado").ColumnMapping = MappingType.Hidden
            e.Result = ds
        Catch ex As Exception
            e.Cancel = True
        End Try
    End Sub

    Private Sub BackgroundWorker2_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker2.RunWorkerCompleted
        DesbloquearControladores2()
        If e.Error IsNot Nothing OrElse e.Cancelled Then
            campañaCargada2 = 0
            msj_advert("Error al Cargar los Datos")
        Else
            Dim dsResult As DataSet = CType(e.Result, DataSet)
            Dim dtResult As DataTable = dsResult.Tables(0)
            Dim dtResult2 As DataTable = dsResult.Tables(1)

            LblInicioCampana2.Text = If(IsDBNull(dtResult.Rows(0)("Campaña_Inicio")), "- / - / -", Convert.ToDateTime(dtResult.Rows(0)("Campaña_Inicio")).ToString("dd/MM/yyyy"))
            LblFinCampana2.Text = If(IsDBNull(dtResult.Rows(0)("Campaña_Fin")), "- / - / -", Convert.ToDateTime(dtResult.Rows(0)("Campaña_Fin")).ToString("dd/MM/yyyy"))
            LblInicioMaternidad.Text = If(IsDBNull(dtResult.Rows(0)("Maternidad_Inicio")), "- / - / -", Convert.ToDateTime(dtResult.Rows(0)("Maternidad_Inicio")).ToString("dd/MM/yyyy"))
            LblFinMaternidad.Text = If(IsDBNull(dtResult.Rows(0)("Maternidad_Fin")), "- / - / -", Convert.ToDateTime(dtResult.Rows(0)("Maternidad_Fin")).ToString("dd/MM/yyyy"))
            LblInicioDestete.Text = If(IsDBNull(dtResult.Rows(0)("Destete_Inicio")), "- / - / -", Convert.ToDateTime(dtResult.Rows(0)("Destete_Inicio")).ToString("dd/MM/yyyy"))
            LblFinDestete.Text = If(IsDBNull(dtResult.Rows(0)("Destete_Fin")), "- / - / -", Convert.ToDateTime(dtResult.Rows(0)("Destete_Fin")).ToString("dd/MM/yyyy"))
            LblLotesInvolucrados2.Text = If(IsDBNull(dtResult.Rows(0)("LotesInvolucrados")), "- / - / -", dtResult.Rows(0)("LotesInvolucrados").ToString().Replace(",", Environment.NewLine))

            ' Sumar todos los Montos excepto la fila RP17 misma
            Dim suma As Decimal = 0D
            For Each fila As DataRow In dtResult2.Rows
                Dim id As String = fila("Id").ToString()
                If id <> "RP17" Then
                    If Not IsDBNull(fila("Monto")) Then
                        suma += Convert.ToDecimal(fila("Monto"))
                    End If
                End If
            Next

            ' Asignar el total a la fila RP17
            For Each fila As DataRow In dtResult2.Rows
                If fila("Id").ToString() = "RP17" Then
                    fila("Monto") = suma
                    Exit For
                End If
            Next

            acumMaternidad = acumReproduccion + suma
            LblAcumuladoMaternidad.Text = acumMaternidad.ToString("F2")

            dtgListado2.DataSource = dsResult.Tables(1)
        End If
    End Sub

    Private Sub dtgListado2_InitializeRow(sender As Object, e As Infragistics.Win.UltraWinGrid.InitializeRowEventArgs) Handles dtgListado2.InitializeRow
        If e.Row.Band.Index = 0 Then
            Dim colVerPDF As Infragistics.Win.UltraWinGrid.UltraGridColumn
            If dtgListado2.DisplayLayout.Bands(0).Columns.Exists("[+]") Then
                colVerPDF = dtgListado2.DisplayLayout.Bands(0).Columns("[+]")
                colVerPDF.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
                colVerPDF.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always +
                colVerPDF.Width = sizeButtonVerPDF
                colVerPDF.MinWidth = sizeButtonVerPDF
                colVerPDF.MaxWidth = sizeButtonVerPDF

                If Not e.ReInitialize Then
                    e.Row.Cells("[+]").Value = "[+]"
                    e.Row.Cells("[+]").Appearance.TextHAlign = Infragistics.Win.HAlign.Center
                End If
            End If

            ' === Ancho fijo para la columna Concepto ===
            If dtgListado2.DisplayLayout.Bands(0).Columns.Exists("Concepto") Then
                Dim colConcepto As Infragistics.Win.UltraWinGrid.UltraGridColumn
                colConcepto = dtgListado2.DisplayLayout.Bands(0).Columns("Concepto")
                colConcepto.Width = sizeButtonConcepto
                colConcepto.MinWidth = sizeButtonConcepto
                colConcepto.MaxWidth = sizeButtonConcepto
            End If

            ' === Bloquear celdas calculadas por Id ===
            If e.Row.Cells.Exists("Id") AndAlso e.Row.Cells.Exists("Monto") Then
                Dim idFila As String = e.Row.Cells("Id").Value.ToString()
                Dim idsCalculados As New List(Of String) From {"RP12", "RP13", "RP14", "RP15", "RP16"}

                If idsCalculados.Contains(idFila) Then
                    ' Bloqueado - fondo gris
                    e.Row.Cells("Monto").Activation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
                    e.Row.Cells("Monto").Appearance.BackColor = Color.FromArgb(220, 220, 220)
                Else
                    ' Editable - fondo blanco
                    e.Row.Cells("Monto").Activation = Infragistics.Win.UltraWinGrid.Activation.AllowEdit
                    e.Row.Cells("Monto").Appearance.BackColor = Color.White
                End If
            End If

            ' === Colores especiales por Id ===
            If e.Row.Cells.Exists("Id") Then
                Dim idFila As String = e.Row.Cells("Id").Value.ToString()
                Dim idCostoLechonDestetado As String = "RP17"

                If idFila = idCostoLechonDestetado Then
                    ' Fila completa verde
                    e.Row.Appearance.BackColor = Color.FromArgb(34, 139, 34)
                    e.Row.Appearance.BackColor2 = Color.FromArgb(34, 139, 34)
                    e.Row.Appearance.ForeColor = Color.White
                    e.Row.Appearance.FontData.Bold = DefaultableBoolean.True

                    ' Monto con su propio color - texto oscuro legible
                    e.Row.Cells("Monto").Appearance.BackColor = Color.FromArgb(34, 139, 34)
                    e.Row.Cells("Monto").Appearance.BackColor2 = Color.FromArgb(34, 139, 34)
                    e.Row.Cells("Monto").Appearance.FontData.Bold = DefaultableBoolean.True
                End If
            End If
        End If
    End Sub

    Private Sub dtgListado2_ClickCellButton(sender As Object, e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles dtgListado2.ClickCellButton
        Try
            With dtgListado2
                If (e.Cell.Column.Key = "[+]") Then
                    Dim idDetalleVal As String = .ActiveRow.Cells("Id").Value.ToString()

                    If idDetalleVal = "RP12" Then
                        Dim frm As New FrmRptCostoxKiloDetalleF6 With {
                            .idDetalle = idDetalleVal,
                            .idCampaña = CmbCampaña.Value
                        }
                        frm.ShowDialog()
                    ElseIf idDetalleVal = "RP13" Then
                        Dim frm As New FrmRptCostoxKiloDetalleF7 With {
                            .idDetalle = idDetalleVal,
                            .idCampaña = CmbCampaña.Value
                        }
                        frm.ShowDialog()
                    ElseIf idDetalleVal = "RP14" Then
                        Dim frm As New FrmRptCostoxKiloDetalleF8 With {
                            .idDetalle = idDetalleVal,
                            .idCampaña = CmbCampaña.Value
                        }
                        frm.ShowDialog()
                    ElseIf idDetalleVal = "RP15" Then
                        Dim frm As New FrmRptCostoxKiloDetalleF9 With {
                            .idDetalle = idDetalleVal,
                            .idCampaña = CmbCampaña.Value
                        }
                        frm.ShowDialog()
                    ElseIf idDetalleVal = "RP16" Then
                        Dim frm As New FrmRptCostoxKiloDetalleF10 With {
                            .idDetalle = idDetalleVal,
                            .idCampaña = CmbCampaña.Value
                        }
                        frm.ShowDialog()
                    End If
                End If
            End With
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub BtnGuardar2_Click(sender As Object, e As EventArgs) Handles BtnGuardar2.Click
        Try
            dtgListado2.PerformAction(Infragistics.Win.UltraWinGrid.UltraGridAction.ExitEditMode)

            If (MessageBox.Show("¿ESTÁ SEGURO DE REGISTRAR ESTOS COSTOS?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No) Then
                Return
            End If

            Dim obj As New coControlAnimal With {
                .IdCampaña = CmbCampaña.Value,
                .ListaItems = CreacionArrayCosto2()
            }

            Dim MensajeBgWk As String = cn.Cn_RegistrarCostoKiloCerdo(obj)
            If (obj.Coderror = 0) Then
                msj_ok(MensajeBgWk)
                ConsultarMaternidad()
            Else
                msj_advert(MensajeBgWk)
            End If
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Function CreacionArrayCosto2() As String
        Return ArmarXmlCostos(FilasXmlEtapa(dtgListado2, "MATERNIDAD"))
    End Function

    Private Sub BtnGenerar3_Click(sender As Object, e As EventArgs) Handles BtnGenerar3.Click
        If CmbCampaña Is Nothing OrElse String.IsNullOrEmpty(CmbCampaña.Text) Then
            Return
        End If
        ConsultarRecria()
    End Sub

    Private Sub BloquearControladores3()
        Ptbx_Cargando3.Visible = True
        BarraOpciones3.Enabled = False
    End Sub

    Private Sub DesbloquearControladores3()
        Ptbx_Cargando3.Visible = False
        BarraOpciones3.Enabled = True
    End Sub

    Sub ConsultarRecria()
        If Not BackgroundWorker3.IsBusy Then
            BloquearControladores3()
            campañaCargada3 = CmbCampaña.Value

            Dim obj As New coControlAnimal With {
                .IdCampaña = CmbCampaña.Value
            }

            BackgroundWorker3.RunWorkerAsync(obj)
        End If
    End Sub

    Private Sub BackgroundWorker3_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker3.DoWork
        Try
            Dim obj As coControlAnimal = CType(e.Argument, coControlAnimal)
            ds = cn.Cn_CostoxKiloLechonRecria(obj).Copy
            ds.Tables(1).Columns("Id").ColumnMapping = MappingType.Hidden
            ds.Tables(1).Columns("Calculado").ColumnMapping = MappingType.Hidden
            e.Result = ds
        Catch ex As Exception
            e.Cancel = True
        End Try
    End Sub

    Private Sub BackgroundWorker3_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker3.RunWorkerCompleted
        DesbloquearControladores3()
        If e.Error IsNot Nothing OrElse e.Cancelled Then
            campañaCargada3 = 0
            msj_advert("Error al Cargar los Datos")
        Else
            Dim dsResult As DataSet = CType(e.Result, DataSet)
            Dim dtResult As DataTable = dsResult.Tables(0)
            Dim dtResult2 As DataTable = dsResult.Tables(1)

            LblInicioCampana3.Text = If(IsDBNull(dtResult.Rows(0)("Campaña_Inicio")), "- / - / -", Convert.ToDateTime(dtResult.Rows(0)("Campaña_Inicio")).ToString("dd/MM/yyyy"))
            LblFinCampana3.Text = If(IsDBNull(dtResult.Rows(0)("Campaña_Fin")), "- / - / -", Convert.ToDateTime(dtResult.Rows(0)("Campaña_Fin")).ToString("dd/MM/yyyy"))
            LblInicioDestete3.Text = If(IsDBNull(dtResult.Rows(0)("Destete_Inicio")), "- / - / -", Convert.ToDateTime(dtResult.Rows(0)("Destete_Inicio")).ToString("dd/MM/yyyy"))
            LblFinDestete3.Text = If(IsDBNull(dtResult.Rows(0)("Destete_Fin")), "- / - / -", Convert.ToDateTime(dtResult.Rows(0)("Destete_Fin")).ToString("dd/MM/yyyy"))
            LblLotesInvolucrados3.Text = If(IsDBNull(dtResult.Rows(0)("LotesInvolucrados")), "- / - / -", dtResult.Rows(0)("LotesInvolucrados").ToString().Replace(",", Environment.NewLine))

            ' Sumar todos los Montos excepto la fila RP21 misma
            Dim suma As Decimal = 0D
            For Each fila As DataRow In dtResult2.Rows
                Dim id As String = fila("Id").ToString()
                If id <> "RP21" Then
                    If Not IsDBNull(fila("Monto")) Then
                        suma += Convert.ToDecimal(fila("Monto"))
                    End If
                End If
            Next

            ' Asignar el total a la fila RP21
            For Each fila As DataRow In dtResult2.Rows
                If fila("Id").ToString() = "RP21" Then
                    fila("Monto") = suma
                    Exit For
                End If
            Next

            Dim rp21 As Decimal = ObtenerMontoDT(dsResult.Tables(1), "RP21")
            acumRecria = acumMaternidad + rp21
            LblAcumuladoRecria.Text = acumRecria.ToString("F2")

            dtgListado3.DataSource = dsResult.Tables(1)
        End If
    End Sub

    Private Sub dtgListado3_InitializeRow(sender As Object, e As Infragistics.Win.UltraWinGrid.InitializeRowEventArgs) Handles dtgListado3.InitializeRow
        If e.Row.Band.Index = 0 Then
            Dim colVerPDF As Infragistics.Win.UltraWinGrid.UltraGridColumn
            If dtgListado3.DisplayLayout.Bands(0).Columns.Exists("[+]") Then
                colVerPDF = dtgListado3.DisplayLayout.Bands(0).Columns("[+]")
                colVerPDF.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
                colVerPDF.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
                colVerPDF.Width = sizeButtonVerPDF
                colVerPDF.MinWidth = sizeButtonVerPDF
                colVerPDF.MaxWidth = sizeButtonVerPDF

                If Not e.ReInitialize Then
                    e.Row.Cells("[+]").Value = "[+]"
                    e.Row.Cells("[+]").Appearance.TextHAlign = Infragistics.Win.HAlign.Center
                End If
            End If

            ' === Ancho fijo para la columna Concepto ===
            If dtgListado3.DisplayLayout.Bands(0).Columns.Exists("Concepto") Then
                Dim colConcepto As Infragistics.Win.UltraWinGrid.UltraGridColumn
                colConcepto = dtgListado3.DisplayLayout.Bands(0).Columns("Concepto")
                colConcepto.Width = sizeButtonConcepto
                colConcepto.MinWidth = sizeButtonConcepto
                colConcepto.MaxWidth = sizeButtonConcepto
            End If

            ' === Bloquear celdas calculadas por Id ===
            If e.Row.Cells.Exists("Id") AndAlso e.Row.Cells.Exists("Monto") Then
                Dim idFila As String = e.Row.Cells("Id").Value.ToString()
                Dim idsCalculados As New List(Of String) From {"RP18", "RP19", "RP20", "RP21"}

                If idsCalculados.Contains(idFila) Then
                    ' Bloqueado - fondo gris
                    e.Row.Cells("Monto").Activation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
                    e.Row.Cells("Monto").Appearance.BackColor = Color.FromArgb(220, 220, 220)
                Else
                    ' Editable - fondo blanco
                    e.Row.Cells("Monto").Activation = Infragistics.Win.UltraWinGrid.Activation.AllowEdit
                    e.Row.Cells("Monto").Appearance.BackColor = Color.White
                End If
            End If

            ' === Colores especiales por Id ===
            If e.Row.Cells.Exists("Id") Then
                Dim idFila As String = e.Row.Cells("Id").Value.ToString()
                Dim idCostoLechonDestetado As String = "RP21"

                If idFila = idCostoLechonDestetado Then
                    ' Fila completa verde
                    e.Row.Appearance.BackColor = Color.FromArgb(34, 139, 34)
                    e.Row.Appearance.BackColor2 = Color.FromArgb(34, 139, 34)
                    e.Row.Appearance.ForeColor = Color.White
                    e.Row.Appearance.FontData.Bold = DefaultableBoolean.True

                    ' Monto con su propio color - texto oscuro legible
                    e.Row.Cells("Monto").Appearance.BackColor = Color.FromArgb(34, 139, 34)
                    e.Row.Cells("Monto").Appearance.BackColor2 = Color.FromArgb(34, 139, 34)
                    e.Row.Cells("Monto").Appearance.FontData.Bold = DefaultableBoolean.True
                End If
            End If
        End If
    End Sub

    Private Sub dtgListado3_ClickCellButton(sender As Object, e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles dtgListado3.ClickCellButton
        Try
            With dtgListado3
                If (e.Cell.Column.Key = "[+]") Then
                    Dim idDetalleVal As String = .ActiveRow.Cells("Id").Value.ToString()

                    If idDetalleVal = "RP18" Then
                        Dim frm As New FrmRptCostoxKiloDetalleF11 With {
                            .idDetalle = idDetalleVal,
                            .idCampaña = CmbCampaña.Value
                        }
                        frm.ShowDialog()
                    ElseIf idDetalleVal = "RP19" Then
                        Dim frm As New FrmRptCostoxKiloDetalleF12 With {
                            .idDetalle = idDetalleVal,
                            .idCampaña = CmbCampaña.Value
                        }
                        frm.ShowDialog()
                    ElseIf idDetalleVal = "RP20" Then
                        Dim frm As New FrmRptCostoxKiloDetalleF13 With {
                            .idDetalle = idDetalleVal,
                            .idCampaña = CmbCampaña.Value
                        }
                        frm.ShowDialog()
                    End If
                End If
            End With
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub BtnGuardar3_Click(sender As Object, e As EventArgs) Handles BtnGuardar3.Click
        Try
            dtgListado3.PerformAction(Infragistics.Win.UltraWinGrid.UltraGridAction.ExitEditMode)

            If (MessageBox.Show("¿ESTÁ SEGURO DE REGISTRAR ESTOS COSTOS?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No) Then
                Return
            End If

            Dim obj As New coControlAnimal With {
                .IdCampaña = CmbCampaña.Value,
                .ListaItems = CreacionArrayCosto3()
            }

            Dim MensajeBgWk As String = cn.Cn_RegistrarCostoKiloCerdo(obj)
            If (obj.Coderror = 0) Then
                msj_ok(MensajeBgWk)
                ConsultarRecria()
            Else
                msj_advert(MensajeBgWk)
            End If
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Function CreacionArrayCosto3() As String
        Return ArmarXmlCostos(FilasXmlEtapa(dtgListado3, "RECRIA"))
    End Function

    Private Sub BtnGenerar4_Click(sender As Object, e As EventArgs) Handles BtnGenerar4.Click
        If CmbCampaña Is Nothing OrElse String.IsNullOrEmpty(CmbCampaña.Text) Then
            Return
        End If
        ConsultarEngorde()
    End Sub

    Private Sub BloquearControladores4()
        Ptbx_Cargando4.Visible = True
        BarraOpciones4.Enabled = False
    End Sub

    Private Sub DesbloquearControladores4()
        Ptbx_Cargando4.Visible = False
        BarraOpciones4.Enabled = True
    End Sub

    Sub ConsultarEngorde()
        If Not BackgroundWorker4.IsBusy Then
            BloquearControladores4()
            campañaCargada4 = CmbCampaña.Value

            Dim obj As New coControlAnimal With {
                .IdCampaña = CmbCampaña.Value
            }

            BackgroundWorker4.RunWorkerAsync(obj)
        End If
    End Sub

    Private Sub BackgroundWorker4_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker4.DoWork
        Try
            Dim obj As coControlAnimal = CType(e.Argument, coControlAnimal)
            ds = cn.Cn_CostoxKiloLechonEngorde(obj).Copy
            ds.Tables(1).Columns("Id").ColumnMapping = MappingType.Hidden
            ds.Tables(1).Columns("Calculado").ColumnMapping = MappingType.Hidden
            e.Result = ds
        Catch ex As Exception
            e.Cancel = True
        End Try
    End Sub

    Private Sub BackgroundWorker4_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker4.RunWorkerCompleted
        DesbloquearControladores4()
        If e.Error IsNot Nothing OrElse e.Cancelled Then
            campañaCargada4 = 0
            msj_advert("Error al Cargar los Datos")
        Else
            Dim dsResult As DataSet = CType(e.Result, DataSet)
            Dim dtResult As DataTable = dsResult.Tables(0)
            Dim dtResult2 As DataTable = dsResult.Tables(1)

            LblInicioCampana4.Text = If(IsDBNull(dtResult.Rows(0)("Campaña_Inicio")), "- / - / -", Convert.ToDateTime(dtResult.Rows(0)("Campaña_Inicio")).ToString("dd/MM/yyyy"))
            LblFinCampana4.Text = If(IsDBNull(dtResult.Rows(0)("Campaña_Fin")), "- / - / -", Convert.ToDateTime(dtResult.Rows(0)("Campaña_Fin")).ToString("dd/MM/yyyy"))
            LblLotesInvolucrados4.Text = If(IsDBNull(dtResult.Rows(0)("LotesInvolucrados")), "- / - / -", dtResult.Rows(0)("LotesInvolucrados").ToString().Replace(",", Environment.NewLine))

            ' Sumar todos los Montos excepto la fila RP31 misma
            Dim suma As Decimal = 0D
            For Each fila As DataRow In dtResult2.Rows
                Dim id As String = fila("Id").ToString()
                If id <> "RP31" Then
                    If Not IsDBNull(fila("Monto")) Then
                        suma += Convert.ToDecimal(fila("Monto"))
                    End If
                End If
            Next

            ' Asignar el total a la fila RP31
            For Each fila As DataRow In dtResult2.Rows
                If fila("Id").ToString() = "RP31" Then
                    fila("Monto") = suma
                    Exit For
                End If
            Next

            Dim rp31 As Decimal = ObtenerMontoDT(dsResult.Tables(1), "RP31")
            acumEngorde = acumRecria + rp31
            LblAcumuladoEngorde.Text = acumEngorde.ToString("F2")

            dtgListado4.DataSource = dsResult.Tables(1)
        End If
    End Sub

    Private Sub dtgListado4_InitializeRow(sender As Object, e As Infragistics.Win.UltraWinGrid.InitializeRowEventArgs) Handles dtgListado4.InitializeRow
        If e.Row.Band.Index = 0 Then
            Dim colVerPDF As Infragistics.Win.UltraWinGrid.UltraGridColumn
            If dtgListado4.DisplayLayout.Bands(0).Columns.Exists("[+]") Then
                colVerPDF = dtgListado4.DisplayLayout.Bands(0).Columns("[+]")
                colVerPDF.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
                colVerPDF.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always
                colVerPDF.Width = sizeButtonVerPDF
                colVerPDF.MinWidth = sizeButtonVerPDF
                colVerPDF.MaxWidth = sizeButtonVerPDF

                If Not e.ReInitialize Then
                    e.Row.Cells("[+]").Value = "[+]"
                    e.Row.Cells("[+]").Appearance.TextHAlign = Infragistics.Win.HAlign.Center
                End If
            End If


            ' === Ancho fijo para la columna Concepto ===
            If dtgListado4.DisplayLayout.Bands(0).Columns.Exists("Concepto") Then
                Dim colConcepto As Infragistics.Win.UltraWinGrid.UltraGridColumn
                colConcepto = dtgListado4.DisplayLayout.Bands(0).Columns("Concepto")
                colConcepto.Width = sizeButtonConcepto
                colConcepto.MinWidth = sizeButtonConcepto
                colConcepto.MaxWidth = sizeButtonConcepto
            End If

            ' === Bloquear celdas calculadas por Id ===
            If e.Row.Cells.Exists("Id") AndAlso e.Row.Cells.Exists("Monto") Then
                Dim idFila As String = e.Row.Cells("Id").Value.ToString()
                Dim idsCalculados As New List(Of String) From {"RP22", "RP23", "RP24", "RP25", "RP26", "RP27", "RP28", "RP29", "RP30"}

                If idsCalculados.Contains(idFila) Then
                    ' Bloqueado - fondo gris
                    e.Row.Cells("Monto").Activation = Infragistics.Win.UltraWinGrid.Activation.NoEdit
                    e.Row.Cells("Monto").Appearance.BackColor = Color.FromArgb(220, 220, 220)
                Else
                    ' Editable - fondo blanco
                    e.Row.Cells("Monto").Activation = Infragistics.Win.UltraWinGrid.Activation.AllowEdit
                    e.Row.Cells("Monto").Appearance.BackColor = Color.White
                End If
            End If

            ' === Colores especiales por Id ===
            If e.Row.Cells.Exists("Id") Then
                Dim idFila As String = e.Row.Cells("Id").Value.ToString()
                Dim idCostoLechonDestetado As String = "RP31"

                If idFila = idCostoLechonDestetado Then
                    ' Fila completa verde
                    e.Row.Appearance.BackColor = Color.FromArgb(34, 139, 34)
                    e.Row.Appearance.BackColor2 = Color.FromArgb(34, 139, 34)
                    e.Row.Appearance.ForeColor = Color.White
                    e.Row.Appearance.FontData.Bold = DefaultableBoolean.True

                    ' Monto con su propio color - texto oscuro legible
                    e.Row.Cells("Monto").Appearance.BackColor = Color.FromArgb(34, 139, 34)
                    e.Row.Cells("Monto").Appearance.BackColor2 = Color.FromArgb(34, 139, 34)
                    e.Row.Cells("Monto").Appearance.FontData.Bold = DefaultableBoolean.True
                End If
            End If
        End If
    End Sub

    Private Sub dtgListado4_ClickCellButton(sender As Object, e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles dtgListado4.ClickCellButton
        Try
            With dtgListado4
                If (e.Cell.Column.Key = "[+]") Then
                    Dim idDetalleVal As String = .ActiveRow.Cells("Id").Value.ToString()

                    If idDetalleVal = "RP22" Then
                        Dim frm As New FrmRptCostoxKiloDetalleF14 With {
                            .idDetalle = idDetalleVal,
                            .idCampaña = CmbCampaña.Value,
                            .idRacion = 39
                        }
                        frm.ShowDialog()
                    ElseIf idDetalleVal = "RP23" Then
                        Dim frm As New FrmRptCostoxKiloDetalleF14 With {
                            .idDetalle = idDetalleVal,
                            .idCampaña = CmbCampaña.Value,
                            .idRacion = 235
                        }
                        frm.ShowDialog()
                    ElseIf idDetalleVal = "RP24" Then
                        Dim frm As New FrmRptCostoxKiloDetalleF14 With {
                            .idDetalle = idDetalleVal,
                            .idCampaña = CmbCampaña.Value,
                            .idRacion = 236
                        }
                        frm.ShowDialog()
                    ElseIf idDetalleVal = "RP25" Then
                        Dim frm As New FrmRptCostoxKiloDetalleF14 With {
                            .idDetalle = idDetalleVal,
                            .idCampaña = CmbCampaña.Value,
                            .idRacion = 237
                        }
                        frm.ShowDialog()
                    ElseIf idDetalleVal = "RP26" Then
                        Dim frm As New FrmRptCostoxKiloDetalleF14 With {
                            .idDetalle = idDetalleVal,
                            .idCampaña = CmbCampaña.Value,
                            .idRacion = 238
                        }
                        frm.ShowDialog()
                    ElseIf idDetalleVal = "RP27" Then
                        Dim frm As New FrmRptCostoxKiloDetalleF14 With {
                            .idDetalle = idDetalleVal,
                            .idCampaña = CmbCampaña.Value,
                            .idRacion = 239
                        }
                        frm.ShowDialog()
                    ElseIf idDetalleVal = "RP28" Then
                        Dim frm As New FrmRptCostoxKiloDetalleF14 With {
                            .idDetalle = idDetalleVal,
                            .idCampaña = CmbCampaña.Value,
                            .idRacion = 240
                        }
                        frm.ShowDialog()
                    ElseIf idDetalleVal = "RP29" Then
                        Dim frm As New FrmRptCostoxKiloDetalleF15 With {
                            .idDetalle = idDetalleVal,
                            .idCampaña = CmbCampaña.Value
                        }
                        frm.ShowDialog()
                    ElseIf idDetalleVal = "RP30" Then
                        Dim frm As New FrmRptCostoxKiloDetalleF16 With {
                            .idDetalle = idDetalleVal,
                            .idCampaña = CmbCampaña.Value
                        }
                        frm.ShowDialog()
                    End If
                End If
            End With
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Function ObtenerMontoDT(dt As DataTable, idBuscado As String) As Decimal
        For Each fila As DataRow In dt.Rows
            If fila("Id").ToString() = idBuscado Then
                If IsDBNull(fila("Monto")) Then Return 0D
                Return Convert.ToDecimal(fila("Monto"))
            End If
        Next
        Return 0D
    End Function

    Private Sub BtnGuardar4_Click(sender As Object, e As EventArgs) Handles BtnGuardar4.Click
        Try
            dtgListado4.PerformAction(Infragistics.Win.UltraWinGrid.UltraGridAction.ExitEditMode)

            If (MessageBox.Show("¿ESTÁ SEGURO DE REGISTRAR ESTOS COSTOS?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No) Then
                Return
            End If

            Dim obj As New coControlAnimal With {
                .IdCampaña = CmbCampaña.Value,
                .ListaItems = CreacionArrayCosto4()
            }

            Dim MensajeBgWk As String = cn.Cn_RegistrarCostoKiloCerdo(obj)
            If (obj.Coderror = 0) Then
                msj_ok(MensajeBgWk)
                ConsultarEngorde()
            Else
                msj_advert(MensajeBgWk)
            End If
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Function CreacionArrayCosto4() As String
        Return ArmarXmlCostos(FilasXmlEtapa(dtgListado4, "ENGORDE"))
    End Function

    '=== ARMADO DEL XML PARA w_pa_crear_actualizar_costo_x_kilo_cerdo ===
    'Formato: <items><i etapa="MATERNIDAD" id="RP12" concepto="..." monto="12.5000" calculado="0"/>...</items>

    'Convierte las filas de una grilla de etapa en nodos <i>
    Private Function FilasXmlEtapa(grid As UltraGrid, etapa As String) As List(Of XElement)
        Dim filas As New List(Of XElement)

        For Each fila As UltraGridRow In grid.Rows
            Dim id As Object = fila.Cells("Id").Value
            If id Is Nothing OrElse IsDBNull(id) OrElse id.ToString().Trim().Length = 0 Then
                Continue For
            End If

            Dim valCalculado As Object = fila.Cells("Calculado").Value
            Dim calculado As String = If(valCalculado IsNot Nothing AndAlso valCalculado.ToString().Trim().ToUpper() = "TRUE", "1", "0")

            Dim valMonto As Object = fila.Cells("Monto").Value
            Dim montoDec As Decimal = If(valMonto IsNot Nothing AndAlso Not IsDBNull(valMonto) AndAlso IsNumeric(valMonto), CDec(valMonto), 0D)
            'InvariantCulture: el decimal siempre viaja con punto, sin importar la configuración regional de la PC
            Dim monto As String = montoDec.ToString("F4", Globalization.CultureInfo.InvariantCulture)

            Dim valConcepto As Object = fila.Cells("Concepto").Value
            Dim concepto As String = If(valConcepto Is Nothing OrElse IsDBNull(valConcepto), "", valConcepto.ToString().Trim())

            filas.Add(New XElement("i",
                                   New XAttribute("etapa", etapa),
                                   New XAttribute("id", id.ToString().Trim()),
                                   New XAttribute("concepto", concepto),
                                   New XAttribute("monto", monto),
                                   New XAttribute("calculado", calculado)))
        Next

        Return filas
    End Function

    'Une las filas de una o varias etapas en el XML final
    Private Function ArmarXmlCostos(ParamArray grupos As List(Of XElement)()) As String
        Dim raiz As New XElement("items")
        For Each grupo As List(Of XElement) In grupos
            raiz.Add(grupo)
        Next
        Return raiz.ToString(SaveOptions.DisableFormatting)
    End Function

    'Guarda (crea o actualiza) las 4 etapas de la campaña seleccionada en una sola operación
    Private Sub BtnGuardarCostos_Click(sender As Object, e As EventArgs) Handles BtnGuardarCostos.Click
        Try
            If CmbCampaña Is Nothing OrElse String.IsNullOrEmpty(CmbCampaña.Text) OrElse CmbCampaña.Value Is Nothing Then
                msj_advert("Debe seleccionar una campaña para guardar los costos")
                Return
            End If

            Dim idCampañaActual As Integer = CInt(CmbCampaña.Value)

            dtgListado1.PerformAction(UltraGridAction.ExitEditMode)
            dtgListado2.PerformAction(UltraGridAction.ExitEditMode)
            dtgListado3.PerformAction(UltraGridAction.ExitEditMode)
            dtgListado4.PerformAction(UltraGridAction.ExitEditMode)

            'Las 4 etapas deben estar generadas y corresponder a la campaña seleccionada
            Dim etapas = {
                New With {.Nombre = "REPRODUCCIÓN", .Grid = dtgListado1, .Campaña = campañaCargada1},
                New With {.Nombre = "MATERNIDAD", .Grid = dtgListado2, .Campaña = campañaCargada2},
                New With {.Nombre = "RECRÍA", .Grid = dtgListado3, .Campaña = campañaCargada3},
                New With {.Nombre = "ENGORDE", .Grid = dtgListado4, .Campaña = campañaCargada4}
            }

            For Each etapa In etapas
                If etapa.Grid.Rows.Count = 0 OrElse etapa.Campaña <> idCampañaActual Then
                    msj_advert("Debe generar la etapa " & etapa.Nombre & " de la campaña seleccionada antes de guardar")
                    Return
                End If
            Next

            If (MessageBox.Show("¿ESTÁ SEGURO DE GUARDAR LOS COSTOS DE LAS 4 ETAPAS DE ESTA CAMPAÑA?" & vbCrLf &
                                "Si ya existen, se actualizarán.",
                                "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No) Then
                Return
            End If

            Dim obj As New coControlAnimal With {
                .IdCampaña = idCampañaActual,
                .ListaItems = ArmarXmlCostos(FilasXmlEtapa(dtgListado1, "REPRODUCCION"),
                                             FilasXmlEtapa(dtgListado2, "MATERNIDAD"),
                                             FilasXmlEtapa(dtgListado3, "RECRIA"),
                                             FilasXmlEtapa(dtgListado4, "ENGORDE"))
            }

            Dim MensajeBgWk As String = cn.Cn_RegistrarCostoKiloCerdo(obj)
            If (obj.Coderror = 0) Then
                msj_ok(MensajeBgWk)
            Else
                msj_advert(MensajeBgWk)
            End If
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub BtnGenerarResumen_Click(sender As Object, e As EventArgs) Handles BtnGenerarResumen.Click
        'validamos que haya seleccionado campaña y LblAcumuladoEngorde no sea vacio
        If CmbCampaña Is Nothing OrElse String.IsNullOrEmpty(CmbCampaña.Text) Then
            msj_advert("Debe seleccionar una campaña para generar el resumen")
            Return
        End If

        If String.IsNullOrEmpty(LblAcumuladoEngorde.Text) Then
            msj_advert("Debe generar el acumulado de engorde para generar el resumen")
            Return
        End If

        Dim acumuladoEngorde As Decimal
        If Not Decimal.TryParse(LblAcumuladoEngorde.Text, acumuladoEngorde) Then
            msj_advert("El acumulado de engorde no es un valor numérico válido")
            Return
        End If

        Consultar()
    End Sub

    Sub Consultar()
        If Not BackgroundWorker5.IsBusy Then

            Dim obj As New coControlAnimal With {
                .IdCampaña = CmbCampaña.Value,
                .TotalCampaña = CInt(LblAcumuladoEngorde.Text)
            }

            BackgroundWorker5.RunWorkerAsync(obj)
        End If
    End Sub

    Private Sub BackgroundWorker5_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker5.DoWork, BackgroundWorker5.DoWork
        Try
            Dim obj As coControlAnimal = CType(e.Argument, coControlAnimal)
            tbtmp = cn.Cn_ResumenCostoKiloCerdoTeoricoReal(obj).Copy
            tbtmp.TableName = "tmp"
            e.Result = tbtmp
        Catch ex As Exception
            e.Cancel = True
        End Try
    End Sub

    Private Sub BackgroundWorker5_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker5.RunWorkerCompleted
        If e.Error IsNot Nothing OrElse e.Cancelled Then
            msj_advert("Error al Cargar los Datos")
        Else
            dtgListado5.DataSource = CType(e.Result, DataTable)
        End If
    End Sub

    Private Sub BtnTrabajadores1_Click(sender As Object, e As EventArgs) Handles BtnTrabajadores1.Click
        Try
            Dim frm As New FrmRkcTrabajadoresxArea With {
                .IdCampaña = CmbCampaña.Value,
                .IdsArea = "11,2", 'Area de Gestación y chanchilla
                .Etapa = "REPRODUCCION"
            }
            frm.ShowDialog()
            If frm.HuboCambios Then ActualizarPersonalReproduccion(frm.IdCampaña)
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    'Trae el nuevo costo de personal (RP10) después de agregar o quitar trabajadores.
    'Solo cambia esa fila y sus totales: así no se pierde lo que el usuario escribió y aún no guarda.
    Private Sub ActualizarPersonalReproduccion(idCampaña As Integer)
        If dtgListado1.Rows.Count = 0 OrElse campañaCargada1 <> idCampaña Then Return

        Dim costo As Object
        Cursor = Cursors.WaitCursor
        Try
            Dim dsPersonal As DataSet = cn.Cn_CostoxKiloLechonRP10Detallado(New coControlAnimal With {.IdCampaña = idCampaña})
            costo = dsPersonal.Tables(3).Rows(0)("CostoPersonal_XLechon")
        Finally
            Cursor = Cursors.Default
        End Try

        If IsDBNull(costo) Then
            msj_advert("No se pudo calcular el costo de personal: la campaña no tiene lechones destetados o planillas en el rango.")
            Return
        End If

        EscribirMonto(dtgListado1, "RP10", CDec(costo))
        RecalcularReproduccion()
        msj_ok("PERSONAL EN AREA ahora es S/ " & CDec(costo).ToString("N4") & "." & vbCrLf &
               "Presione Guardar para conservar el nuevo costo.")
    End Sub

    Private Sub BtnTrabajadores2_Click(sender As Object, e As EventArgs) Handles BtnTrabajadores2.Click
        Try
            Dim frm As New FrmRkcTrabajadoresxArea With {
                .IdCampaña = CmbCampaña.Value,
                .IdsArea = "1", 'Area de Maternidad
                .Etapa = "MATERNIDAD"
            }
            frm.ShowDialog()
            If frm.HuboCambios Then ActualizarPersonalMaternidad(frm.IdCampaña)
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    'Trae el nuevo costo de personal (RP16) después de agregar o quitar trabajadores.
    'Solo cambia esa fila y el total: así no se pierde lo que el usuario escribió y aún no guarda.
    Private Sub ActualizarPersonalMaternidad(idCampaña As Integer)
        If dtgListado2.Rows.Count = 0 OrElse campañaCargada2 <> idCampaña Then Return

        Dim costo As Object
        Cursor = Cursors.WaitCursor
        Try
            Dim dsPersonal As DataSet = cn.Cn_CostoxKiloLechonRP16Detallado(New coControlAnimal With {.IdCampaña = idCampaña})
            costo = dsPersonal.Tables(3).Rows(0)("CostoPersonal_XLechon")
        Finally
            Cursor = Cursors.Default
        End Try

        If IsDBNull(costo) Then
            msj_advert("No se pudo calcular el costo de personal: la campaña no tiene lechones destetados o planillas en el rango.")
            Return
        End If

        EscribirMonto(dtgListado2, "RP16", CDec(costo))
        RecalcularMaternidad()
        msj_ok("PERSONAL EN AREA ahora es S/ " & CDec(costo).ToString("N4") & "." & vbCrLf &
               "Presione Guardar para conservar el nuevo costo.")
    End Sub

    'RP17 (costo del lechón destetado) = suma de los demás conceptos, igual que al cargar la etapa
    Private Sub RecalcularMaternidad()
        Dim suma As Decimal = 0D
        For Each fila As UltraGridRow In dtgListado2.Rows
            If fila.Cells("Id").Value.ToString() <> "RP17" Then suma += ObtenerMonto(dtgListado2, fila.Cells("Id").Value.ToString())
        Next
        EscribirMonto(dtgListado2, "RP17", suma)
        acumMaternidad = acumReproduccion + suma
        LblAcumuladoMaternidad.Text = acumMaternidad.ToString("F2")
    End Sub

    Private Sub BtnTrabajadores3_Click(sender As Object, e As EventArgs) Handles BtnTrabajadores3.Click
        Try
            Dim frm As New FrmRkcTrabajadoresxArea With {
                .IdCampaña = CmbCampaña.Value,
                .IdsArea = "3", 'Area de Recría
                .Etapa = "RECRIA"
            }
            frm.ShowDialog()
            If frm.HuboCambios Then ActualizarPersonalRecria(frm.IdCampaña)
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    'Trae el nuevo costo de personal (RP20) después de agregar o quitar trabajadores.
    'Solo cambia esa fila y el total: así no se pierde lo que el usuario escribió y aún no guarda.
    Private Sub ActualizarPersonalRecria(idCampaña As Integer)
        If dtgListado3.Rows.Count = 0 OrElse campañaCargada3 <> idCampaña Then Return

        Dim costo As Object
        Cursor = Cursors.WaitCursor
        Try
            Dim dsPersonal As DataSet = cn.Cn_CostoxKiloLechonRP19Detallado(New coControlAnimal With {.IdCampaña = idCampaña})
            costo = dsPersonal.Tables(3).Rows(0)("CostoPersonal_XVendido_ConPlantel")
        Finally
            Cursor = Cursors.Default
        End Try

        If IsDBNull(costo) Then
            msj_advert("No se pudo calcular el costo de personal: la campaña no tiene cerdos vendidos en su plantel o planillas en el rango.")
            Return
        End If

        EscribirMonto(dtgListado3, "RP20", CDec(costo))
        RecalcularRecria()
        msj_ok("PERSONAL EN AREA ahora es S/ " & CDec(costo).ToString("N4") & "." & vbCrLf &
               "Presione Guardar para conservar el nuevo costo.")
    End Sub

    'RP21 = suma de los demás conceptos, igual que al cargar la etapa
    Private Sub RecalcularRecria()
        Dim suma As Decimal = 0D
        For Each fila As UltraGridRow In dtgListado3.Rows
            If fila.Cells("Id").Value.ToString() <> "RP21" Then suma += ObtenerMonto(dtgListado3, fila.Cells("Id").Value.ToString())
        Next
        EscribirMonto(dtgListado3, "RP21", suma)
        acumRecria = acumMaternidad + suma
        LblAcumuladoRecria.Text = acumRecria.ToString("F2")
    End Sub

    Private Sub BtnTrabajadores4_Click(sender As Object, e As EventArgs) Handles BtnTrabajadores4.Click
        Try
            Dim frm As New FrmRkcTrabajadoresxArea With {
                .IdCampaña = CmbCampaña.Value,
                .IdsArea = "4", 'Area de Engorde
                .Etapa = "ENGORDE"
            }
            frm.ShowDialog()
            If frm.HuboCambios Then ActualizarPersonalEngorde(frm.IdCampaña)
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    'Trae el nuevo costo de personal (RP30) después de agregar o quitar trabajadores.
    'Solo cambia esa fila y el total: así no se pierde lo que el usuario escribió y aún no guarda.
    Private Sub ActualizarPersonalEngorde(idCampaña As Integer)
        If dtgListado4.Rows.Count = 0 OrElse campañaCargada4 <> idCampaña Then Return

        Dim costo As Object
        Cursor = Cursors.WaitCursor
        Try
            Dim dsPersonal As DataSet = cn.Cn_CostoxKiloLechonRP22Detallado(New coControlAnimal With {.IdCampaña = idCampaña})
            costo = dsPersonal.Tables(3).Rows(0)("CostoPersonal_XVendido_Reporte")
        Finally
            Cursor = Cursors.Default
        End Try

        If IsDBNull(costo) Then
            msj_advert("No se pudo calcular el costo de personal: la campaña no tiene animales vendidos en su plantel o planillas en el rango.")
            Return
        End If

        EscribirMonto(dtgListado4, "RP30", CDec(costo))
        RecalcularEngorde()
        msj_ok("PERSONAL EN AREA ahora es S/ " & CDec(costo).ToString("N4") & "." & vbCrLf &
               "Presione Guardar para conservar el nuevo costo.")
    End Sub

    'RP31 = suma de los demás conceptos, igual que al cargar la etapa
    Private Sub RecalcularEngorde()
        Dim suma As Decimal = 0D
        For Each fila As UltraGridRow In dtgListado4.Rows
            If fila.Cells("Id").Value.ToString() <> "RP31" Then suma += ObtenerMonto(dtgListado4, fila.Cells("Id").Value.ToString())
        Next
        EscribirMonto(dtgListado4, "RP31", suma)
        acumEngorde = acumRecria + suma
        LblAcumuladoEngorde.Text = acumEngorde.ToString("F2")
    End Sub
End Class