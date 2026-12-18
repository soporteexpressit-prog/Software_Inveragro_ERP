Imports CapaNegocio
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

''' <summary>
''' Lista a los trabajadores activos para elegir a quiénes añadir al costo de personal de una campaña.
''' Solo devuelve los IDs elegidos (IdsSeleccionados); los guarda FrmRkcTrabajadoresxArea.
''' </summary>
Public Class FrmAgregarTrabajadorCosto
    Dim cn As New cnTrabajador
    Dim tbtmp As DataTable
    'Ya añadidos en esta campaña: no se vuelven a mostrar
    Public IdsAñadidos As New HashSet(Of Integer)
    'Fijos del área: se muestran avisando que ya entran solos
    Public IdsFijos As New HashSet(Of Integer)
    Public ReadOnly IdsSeleccionados As New List(Of Integer)

    Private Const COL_ELEGIR As String = "Elegir"
    Private Const COL_AVISO As String = "Aviso"

    Private Sub FrmAgregarTrabajadorCosto_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            clsBasicas.Formato_Tablas_Grid(dtgListado)
            clsBasicas.Filtrar_Tabla(dtgListado, True)
            Consultar()
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Sub Consultar()
        If Not BackgroundWorker1.IsBusy Then
            Ptbx_Cargando.Visible = True
            Ptbx_Cargando.BringToFront()
            BarraOpciones.Enabled = False
            BackgroundWorker1.RunWorkerAsync()
        End If
    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        'Sin Try/Catch: cualquier error llega a RunWorkerCompleted en e.Error con su mensaje real
        e.Result = Preparar(cn.Cn_ListarTrabajadoresActivos().Copy)
    End Sub

    'La primera columna del PA es el ID de la persona, como en los demás listados de trabajadores
    Private Function Preparar(dt As DataTable) As DataTable
        For i As Integer = dt.Rows.Count - 1 To 0 Step -1
            If IsDBNull(dt.Rows(i)(0)) OrElse IdsAñadidos.Contains(CInt(dt.Rows(i)(0))) Then dt.Rows.RemoveAt(i)
        Next

        dt.Columns.Add(COL_ELEGIR, GetType(Boolean)).DefaultValue = False
        dt.Columns.Add(COL_AVISO, GetType(String))
        For Each fila As DataRow In dt.Rows
            fila(COL_ELEGIR) = False
            fila(COL_AVISO) = If(IdsFijos.Contains(CInt(fila(0))), "Ya entra por su área", "")
        Next
        dt.AcceptChanges()
        Return dt
    End Function

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        Ptbx_Cargando.Visible = False
        BarraOpciones.Enabled = True
        If e.Error IsNot Nothing Then
            msj_advert("Error al Cargar los Datos" & vbCrLf & e.Error.Message)
        ElseIf Not e.Cancelled Then
            tbtmp = CType(e.Result, DataTable)
            dtgListado.DataSource = tbtmp
            dtgListado.ActiveRow = Nothing
        End If
    End Sub

    Private Sub dtgListado_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgListado.InitializeLayout
        Try
            Dim band As UltraGridBand = e.Layout.Bands(0)
            If Not band.Columns.Exists(COL_ELEGIR) Then Return

            band.Columns(0).Hidden = True
            With band.Columns(COL_ELEGIR)
                .Header.VisiblePosition = 0
                .Style = UltraWinGrid.ColumnStyle.CheckBox
                .MinWidth = 60
                .MaxWidth = 60
                .AllowRowFiltering = DefaultableBoolean.False
            End With
            band.Columns(COL_AVISO).AllowRowFiltering = DefaultableBoolean.False
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    'Un clic en cualquier parte de la fila marca o desmarca al trabajador
    Private Sub dtgListado_ClickCell(sender As Object, e As ClickCellEventArgs) Handles dtgListado.ClickCell
        Try
            If e.Cell Is Nothing OrElse Not e.Cell.Row.IsDataRow Then Return
            Dim vista As DataRowView = TryCast(e.Cell.Row.ListObject, DataRowView)
            If vista Is Nothing Then Return

            vista.Row(COL_ELEGIR) = Not CBool(vista.Row(COL_ELEGIR))
            e.Cell.Row.Refresh()
            LblSeleccionados.Text = "Seleccionados: " & tbtmp.Select(COL_ELEGIR & " = True").Length
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub BtnAceptar_Click(sender As Object, e As EventArgs) Handles BtnAceptar.Click
        If tbtmp Is Nothing Then Return

        'Se toman también los marcados que el filtro esté ocultando
        Dim elegidos As DataRow() = tbtmp.Select(COL_ELEGIR & " = True")
        If elegidos.Length = 0 Then
            msj_advert("Marque al menos un trabajador.")
            Return
        End If

        Dim nombres As String = String.Join(vbCrLf, elegidos.Take(10).Select(Function(f) "- " & f(2).ToString()))
        If elegidos.Length > 10 Then nombres &= vbCrLf & "... y " & (elegidos.Length - 10) & " más"
        If (MessageBox.Show("¿AÑADIR AL COSTO DE ESTA CAMPAÑA?" & vbCrLf & vbCrLf & nombres,
                            "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No) Then
            Return
        End If

        IdsSeleccionados.Clear()
        IdsSeleccionados.AddRange(elegidos.Select(Function(f) CInt(f(0))))
        DialogResult = DialogResult.OK
    End Sub
End Class
