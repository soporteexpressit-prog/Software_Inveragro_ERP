Imports CapaNegocio
Imports CapaObjetos

Public Class FrmRacionesAsignadasFormula
    Public idFormulaBase As Integer
    Dim cn As New cnControlFormulacion

    Private Sub FrmRacionesAsignadasFormula_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ListarRaciones()
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub ListarRaciones()
        Dim obj As New coControlFormulacion With {
            .Codigo = idFormulaBase
        }
        Dim dt As DataTable = cn.Cn_ObtenerRacionesxIdFormulacionBase(obj).Tables(0)
        dtgListadoRaciones.DataSource = dt
        clsBasicas.Formato_Tablas_Grid(dtgListadoRaciones)
        dtgListadoRaciones.DisplayLayout.Bands(0).Columns(0).Hidden = True
        dtgListadoRaciones.DisplayLayout.Bands(0).Columns("idRacion").Hidden = True
    End Sub

    Private Sub dtgListadoRaciones_InitializeRow(sender As Object, e As Infragistics.Win.UltraWinGrid.InitializeRowEventArgs) Handles dtgListadoRaciones.InitializeRow
        Dim columnVisualizar As Infragistics.Win.UltraWinGrid.UltraGridColumn = dtgListadoRaciones.DisplayLayout.Bands(0).Columns("Imprimir")
        columnVisualizar.Style = Infragistics.Win.UltraWinGrid.ColumnStyle.Button
        columnVisualizar.ButtonDisplayStyle = Infragistics.Win.UltraWinGrid.ButtonDisplayStyle.Always

        If Not e.ReInitialize Then
            e.Row.Cells("Imprimir").Value = "Imprimir"
            e.Row.Cells("Imprimir").Appearance.TextHAlign = Infragistics.Win.HAlign.Center
        End If
    End Sub

    Private Sub dtgListadoRaciones_ClickCellButton(sender As Object, e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles dtgListadoRaciones.ClickCellButton
        Try
            With dtgListadoRaciones
                If (e.Cell.Column.Key = "Imprimir") Then
                    Dim frm As New FrmImpresionFormula
                    frm.idFormulaRacion = CInt(.ActiveRow.Cells(0).Value)
                    frm.racion = .ActiveRow.Cells("Ración").Value
                    frm.idRacion = CInt(.ActiveRow.Cells("idRacion").Value)
                    frm.ShowDialog()
                End If
            End With
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub btnCerrar_Click(sender As Object, e As EventArgs) Handles btnCerrar.Click
        Dispose()
    End Sub
End Class