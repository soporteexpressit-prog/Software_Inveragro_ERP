Imports System.Globalization
Imports CapaNegocio
Imports CapaObjetos

Public Class FrmCorregirCostorRacion
    Dim cn As New cnControlAnimal
    Dim tbtmp As New DataTable
    Public idCampaña As Integer
    Public idLote As Integer
    Public idProducto As Integer
    'Indica al formulario que lo abrió si se actualizó algún costo (para refrescar su listado)
    Public CostosActualizados As Boolean = False

    Private Sub FrmCorregirCostorRacion_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            clsBasicas.Formato_Tablas_Grid_UltimaColumnaEditable(dtgListado)
            Consultar()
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

            Dim obj As New coControlAnimal
            obj.IdCampaña = idCampaña
            obj.IdLote = idLote
            obj.IdProducto = idProducto

            BackgroundWorker1.RunWorkerAsync(obj)
        End If
    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        Try
            Dim obj As coControlAnimal = CType(e.Argument, coControlAnimal)
            tbtmp = cn.Cn_ConsultarCostoDespachoRaciones(obj).Copy
            tbtmp.TableName = "tmp"
            e.Result = tbtmp
        Catch ex As Exception
            e.Cancel = True
        End Try
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        DesbloquearControladores()
        If e.Error IsNot Nothing OrElse e.Cancelled Then
            msj_advert("Error al Cargar los Datos")
        Else
            dtgListado.DataSource = CType(e.Result, DataTable)
            dtgListado.DisplayLayout.Bands(0).Columns("idSalida").Hidden = True
        End If
    End Sub

    Private Sub BtnActualizarCosto_Click(sender As Object, e As EventArgs) Handles BtnActualizarCosto.Click
        Try
            dtgListado.PerformAction(Infragistics.Win.UltraWinGrid.UltraGridAction.ExitEditMode)

            If (dtgListado.Rows.Count = 0) Then
                msj_advert(MensajesSistema.mensajesGenerales("SIN_RESULTADOS"))
                Return
            End If

            If Not ValidarCostos() Then
                Return
            End If

            If (MessageBox.Show("¿ESTÁ SEGURO DE ACTUALIZAR ESTOS COSTOS?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No) Then
                Return
            End If

            Dim obj As New coControlAnimal With {
                .ListaItems = CreacionArrayCostos(),
                .IdUsuario = VP_IdUser
            }

            Dim MensajeBgWk As String = cn.Cn_ActualizarCostoSalida(obj)
            If (obj.Coderror = 0) Then
                CostosActualizados = True
                msj_ok(MensajeBgWk)
                Consultar()
            Else
                msj_advert(MensajeBgWk)
            End If
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    'Verifica que todos los costos sean numéricos y no negativos antes de enviarlos
    Private Function ValidarCostos() As Boolean
        For Each fila As Infragistics.Win.UltraWinGrid.UltraGridRow In dtgListado.Rows
            Dim val As Object = fila.Cells("costo").Value
            If val Is Nothing OrElse IsDBNull(val) OrElse Not IsNumeric(val) OrElse CDec(val) < 0 Then
                msj_advert("El costo de la fila " & (fila.Index + 1).ToString() & " no es válido.")
                fila.Activate()
                Return False
            End If
        Next
        Return True
    End Function

    'Arma la cadena: idSalida+costo,idSalida1+costo1,...
    Function CreacionArrayCostos() As String
        Dim items As New List(Of String)

        For Each fila As Infragistics.Win.UltraWinGrid.UltraGridRow In dtgListado.Rows
            Dim idSalida As Object = fila.Cells("idSalida").Value
            If idSalida Is Nothing OrElse IsDBNull(idSalida) OrElse idSalida.ToString().Trim().Length = 0 Then
                Continue For
            End If

            'InvariantCulture para que el separador decimal sea siempre "." y no choque con la coma separadora
            Dim costo As String = CDec(fila.Cells("costo").Value).ToString("F4", CultureInfo.InvariantCulture)
            items.Add(idSalida.ToString().Trim() & "+" & costo)
        Next

        Return String.Join(",", items)
    End Function

    'Aplica el mismo costo a todas las filas visibles (respeta los filtros de la grilla).
    'Solo modifica la grilla: se guarda recién al presionar "Actualizar Costo".
    Private Sub BtnAplicarTodos_Click(sender As Object, e As EventArgs) Handles BtnAplicarTodos.Click
        Try
            dtgListado.PerformAction(Infragistics.Win.UltraWinGrid.UltraGridAction.ExitEditMode)

            Dim texto As String = TxtCostoMasivo.Text.Trim().Replace(",", ".")
            Dim valor As Decimal
            If texto.Length = 0 OrElse Not Decimal.TryParse(texto, NumberStyles.Number, CultureInfo.InvariantCulture, valor) OrElse valor < 0 Then
                msj_advert("Ingrese un costo válido (número no negativo).")
                TxtCostoMasivo.Focus()
                Return
            End If

            Dim filas As Infragistics.Win.UltraWinGrid.UltraGridRow() = dtgListado.Rows.GetFilteredInNonGroupByRows()
            If filas.Length = 0 Then
                msj_advert(MensajesSistema.mensajesGenerales("SIN_RESULTADOS"))
                Return
            End If

            If (MessageBox.Show("¿Aplicar el costo " & valor.ToString("F4", CultureInfo.InvariantCulture) & " a " & filas.Length & " fila(s)?" & vbCrLf &
                                "Los cambios se guardarán al presionar 'Actualizar Costo'.",
                                "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No) Then
                Return
            End If

            For Each fila As Infragistics.Win.UltraWinGrid.UltraGridRow In filas
                fila.Cells("costo").Value = valor
            Next
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub TxtCostoMasivo_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtCostoMasivo.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            BtnAplicarTodos.PerformClick()
        End If
    End Sub

    'Resalta las celdas de costo modificadas (a mano o con "Aplicar a todos") que aún no se guardan
    Private Sub dtgListado_AfterCellUpdate(sender As Object, e As Infragistics.Win.UltraWinGrid.CellEventArgs) Handles dtgListado.AfterCellUpdate
        If e.Cell.Column.Key = "costo" Then
            e.Cell.Appearance.BackColor = Color.FromArgb(255, 235, 156)
            e.Cell.Appearance.FontData.Bold = Infragistics.Win.DefaultableBoolean.True
        End If
    End Sub

    Private Sub BtnCerrar_Click(sender As Object, e As EventArgs)
        Dispose()
    End Sub
End Class
