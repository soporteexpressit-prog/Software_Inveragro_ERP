Imports CapaNegocio
Imports CapaObjetos

Public Class FrmRptCostoxKiloDetalleF6
    Dim cn As New cnControlAnimal
    Dim ds As New DataSet
    Public idDetalle As String
    Public idCampaña As Integer

    Private Sub FrmRptCostoxKiloDetalleF6_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            Consultar()
            clsBasicas.Formato_Tablas_Grid(dtgListado)
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub BloquearControladores()
        Ptbx_Cargando.Visible = True
        BarraOpciones.Enabled = False
    End Sub

    Private Sub DesbloquearControladores()
        Ptbx_Cargando.Visible = False
        BarraOpciones.Enabled = True
    End Sub

    Sub Consultar()
        If Not BackgroundWorker1.IsBusy Then
            BloquearControladores()

            Dim obj As New coControlAnimal With {
                .idCampaña = idCampaña
            }

            BackgroundWorker1.RunWorkerAsync(obj)
        End If
    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        Try
            Dim obj As coControlAnimal = CType(e.Argument, coControlAnimal)
            ds = cn.Cn_CostoxKiloLechonRP12Detallado(obj).Copy
            e.Result = ds
        Catch ex As Exception
            e.Cancel = True
        End Try
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        DesbloquearControladores()
        If e.Error IsNot Nothing OrElse e.Cancelled Then
            msj_advert("Error al Cargar los Datos")
        Else
            Dim dsResult As DataSet = CType(e.Result, DataSet)
            If dsResult Is Nothing OrElse dsResult.Tables.Count = 0 Then Return

            Dim dtResult As DataTable = dsResult.Tables(0)
            Dim dtResult2 As DataTable = dsResult.Tables(2)

            LblInicioCampana.Text = If(IsDBNull(dtResult.Rows(0)("Campaña_Inicio")), "- / - / -", Convert.ToDateTime(dtResult.Rows(0)("Campaña_Inicio")).ToString("dd/MM/yyyy"))
            LblFinCampana.Text = If(IsDBNull(dtResult.Rows(0)("Campaña_Fin")), "- / - / -", Convert.ToDateTime(dtResult.Rows(0)("Campaña_Fin")).ToString("dd/MM/yyyy"))
            LblInicioMaternidad.Text = If(IsDBNull(dtResult.Rows(0)("Maternidad_Inicio")), "- / - / -", Convert.ToDateTime(dtResult.Rows(0)("Maternidad_Inicio")).ToString("dd/MM/yyyy"))
            LblFinMaternidad.Text = If(IsDBNull(dtResult.Rows(0)("Maternidad_Fin")), "- / - / -", Convert.ToDateTime(dtResult.Rows(0)("Maternidad_Fin")).ToString("dd/MM/yyyy"))
            LblInicioDestete.Text = If(IsDBNull(dtResult.Rows(0)("Destete_Inicio")), "- / - / -", Convert.ToDateTime(dtResult.Rows(0)("Destete_Inicio")).ToString("dd/MM/yyyy"))
            LblFinDestete.Text = If(IsDBNull(dtResult.Rows(0)("Destete_Fin")), "- / - / -", Convert.ToDateTime(dtResult.Rows(0)("Destete_Fin")).ToString("dd/MM/yyyy"))
            LblLotesInvolucrados.Text = If(IsDBNull(dtResult.Rows(0)("LotesInvolucrados")), "-", dtResult.Rows(0)("LotesInvolucrados").ToString())

            dtgListado.DataSource = dsResult.Tables(1)

            With dtgListado.DisplayLayout.Bands(0).Columns
                If .Exists("idLote") Then .Item("idLote").Hidden = True
                If .Exists("idProducto") Then .Item("idProducto").Hidden = True
            End With

            If IsDBNull(dtResult2.Rows(0)("Costo x Lechón Global")) Then
                LblTotal.Text = "0"
                LblTotalGlobal.Text = "0"
                LblTotalDestetados.Text = "0"
                LblPrecioKiloPromedio.Text = "0"
                LblTotalLacta.Text = "0"
            Else
                Dim total As Decimal = Convert.ToDecimal(dtResult2.Rows(0)("Costo x Lechón Global"))
                LblTotal.Text = Math.Round(total, 2).ToString("0.00")

                Dim totalGlobal As Decimal = Convert.ToDecimal(dtResult2.Rows(0)("Costo Total Global (S/)"))
                LblTotalGlobal.Text = Math.Round(totalGlobal, 2).ToString("0.00")

                Dim totalDestetados As Decimal = Convert.ToDecimal(dtResult2.Rows(0)("Total Destetados"))
                LblTotalDestetados.Text = Math.Round(totalDestetados, 2).ToString("0.00")

                Dim precioKiloPromedio As Decimal = Convert.ToDecimal(dtResult2.Rows(0)("Precio x Kilo Promedio"))
                LblPrecioKiloPromedio.Text = Math.Round(precioKiloPromedio, 2).ToString("0.00")

                Dim totalLacta As Decimal = Convert.ToDecimal(dtResult2.Rows(0)("Total Lacta (kg)"))
                LblTotalLacta.Text = Math.Round(totalLacta, 2).ToString("0.00")
            End If
        End If
    End Sub

    Private Sub dtgListado_InitializeLayout(sender As Object, e As Infragistics.Win.UltraWinGrid.InitializeLayoutEventArgs) Handles dtgListado.InitializeLayout
        Try
            If (dtgListado.Rows.Count = 0) Then
            Else
                clsBasicas.Totales_Formato(dtgListado, e, 0)
                clsBasicas.SumarTotales_Formato(dtgListado, e, 1)
                clsBasicas.SumarTotales_Formato(dtgListado, e, 3)
                clsBasicas.SumarTotales_Formato(dtgListado, e, 4)
            End If
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub dtgListado_InitializeRow(sender As Object, e As Infragistics.Win.UltraWinGrid.InitializeRowEventArgs) Handles dtgListado.InitializeRow
        If e.Row.Band.Index = 0 AndAlso dtgListado.DisplayLayout.Bands(0).Columns.Exists("Corregir Costo") Then
            Dim colCorregir As Infragistics.Win.UltraWinGrid.UltraGridColumn = dtgListado.DisplayLayout.Bands(0).Columns("Corregir Costo")
            colCorregir.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
            colCorregir.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always

            If Not e.ReInitialize Then
                e.Row.Cells("Corregir Costo").Value = "Corregir"
                e.Row.Cells("Corregir Costo").Appearance.TextHAlign = Infragistics.Win.HAlign.Center
            End If
        End If
    End Sub

    Private Sub dtgListado_ClickCellButton(sender As Object, e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles dtgListado.ClickCellButton
        Try
            If (e.Cell.Column.Key = "Corregir Costo") Then
                Dim valLote As Object = e.Cell.Row.Cells("idLote").Value
                Dim valProducto As Object = e.Cell.Row.Cells("idProducto").Value

                If valLote Is Nothing OrElse IsDBNull(valLote) OrElse valProducto Is Nothing OrElse IsDBNull(valProducto) Then
                    msj_advert("La fila seleccionada no tiene lote o producto asociado.")
                    Return
                End If

                Dim frm As New FrmCorregirCostorRacion With {
                    .idCampaña = idCampaña,
                    .idLote = Convert.ToInt32(valLote),
                    .idProducto = Convert.ToInt32(valProducto)
                }
                frm.ShowDialog()

                If frm.CostosActualizados Then
                    Consultar()
                End If
            End If
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub BtnExportarprocontrolcerdos_Click(sender As Object, e As EventArgs) Handles BtnExportarprocontrolcerdos.Click
        Try
            If (dtgListado.Rows.Count = 0) Then
                msj_advert(MensajesSistema.mensajesGenerales("SIN_RESULTADOS"))
                Return
            Else
                clsBasicas.ExportarExcel("CONTROL DE DETALLE DE COSTO", dtgListado)
            End If
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub BtnCerrar_Click(sender As Object, e As EventArgs) Handles BtnCerrar.Click
        Dispose()
    End Sub
End Class