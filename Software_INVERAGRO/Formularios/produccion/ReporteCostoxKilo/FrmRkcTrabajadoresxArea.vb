Imports CapaNegocio
Imports CapaObjetos
Imports Infragistics.Win
Imports Infragistics.Win.UltraWinGrid

''' <summary>
''' Personal que entra al costo de una etapa: el fijo del área (entra solo) y los añadidos a mano en la campaña.
''' Los añadidos se guardan en la tabla CampañaPersonalExtra y los PA de costo los toman de ahí.
''' </summary>
Public Class FrmRkcTrabajadoresxArea
    Dim cn As New cnControlAnimal
    Dim tbtmp As New DataTable
    Public IdCampaña As Integer
    Public IdsArea As String
    'REPRODUCCION, MATERNIDAD, RECRIA o ENGORDE
    Public Etapa As String
    'Indica al reporte que lo abrió si se agregó o quitó a alguien (para actualizar el costo)
    Public HuboCambios As Boolean = False

    Private Const TIPO_AÑADIDO As String = "AÑADIDO"

    'Etapas cuyo PA de costo ya toma los añadidos de la tabla.
    'Al adaptar el PA de otra etapa, basta con agregarla aquí.
    Private Shared ReadOnly EtapasConAñadidos As String() = {"REPRODUCCION", "MATERNIDAD", "RECRIA", "ENGORDE"}

    Private Sub FrmRkcTrabajadoresxArea_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            If (IdsArea = "1") Then
                LblNombreArea.Text = "MATERNIDAD"
            ElseIf (IdsArea = "11,2") Then
                LblNombreArea.Text = "CHANCHILLA / GESTACIÓN"
            ElseIf (IdsArea = "3") Then
                LblNombreArea.Text = "RECRÍA"
            ElseIf (IdsArea = "4") Then
                LblNombreArea.Text = "ENGORDE"
            End If

            If EtapasConAñadidos.Contains(Etapa) Then
                LblNota.Text = "El personal FIJO DEL ÁREA entra solo al costo. Puede AÑADIR a otros trabajadores, de planilla o eventuales: " &
                               "quedan guardados solo para esta campaña."
            Else
                BarraOpciones.Visible = False
                LblNota.Text = "Personal fijo del área: entra solo al costo."
            End If
            BtnQuitar.Enabled = False

            clsBasicas.Formato_Tablas_Grid(dtgListado)
            Consultar()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub BloquearControladores()
        Ptbx_Cargando.Visible = True
        Ptbx_Cargando.BringToFront()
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
                .IdCampaña = IdCampaña,
                .ListaItems = IdsArea,
                .EtapaReproductiva = Etapa
            }

            BackgroundWorker1.RunWorkerAsync(obj)
        End If
    End Sub

    Private Sub BackgroundWorker1_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
        'Sin Try/Catch: cualquier error llega a RunWorkerCompleted en e.Error con su mensaje real
        Dim obj As coControlAnimal = CType(e.Argument, coControlAnimal)
        Dim dt As DataTable = cn.Cn_ConsultarPersonaxArea(obj).Copy
        dt.TableName = "tmp"
        e.Result = dt
    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(sender As Object, e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        DesbloquearControladores()
        If e.Error IsNot Nothing Then
            msj_advert("Error al Cargar los Datos" & vbCrLf & e.Error.Message)
        ElseIf Not e.Cancelled Then
            tbtmp = CType(e.Result, DataTable)
            BtnQuitar.Enabled = False
            dtgListado.DataSource = tbtmp
            dtgListado.ActiveRow = Nothing
        End If
    End Sub

    Private Sub dtgListado_InitializeLayout(sender As Object, e As InitializeLayoutEventArgs) Handles dtgListado.InitializeLayout
        Try
            Dim band As UltraGridBand = e.Layout.Bands(0)
            If band.Columns.Exists("idPersona") Then band.Columns("idPersona").Hidden = True

            If (dtgListado.Rows.Count > 0) Then
                band.Summaries.Clear()
                clsBasicas.Totales_Formato(dtgListado, e, 0)
            End If
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    'Los añadidos se distinguen de un vistazo, con el mismo azul que en el detalle del costo
    Private Sub dtgListado_InitializeRow(sender As Object, e As InitializeRowEventArgs) Handles dtgListado.InitializeRow
        If EsAñadido(e.Row) Then
            e.Row.Cells("Tipo").Appearance.BackColor = Color.FromArgb(189, 215, 238)
            e.Row.Cells("Tipo").Appearance.ForeColor = Color.FromArgb(31, 78, 121)
            e.Row.Cells("Tipo").Appearance.FontData.Bold = DefaultableBoolean.True
        End If
    End Sub

    Private Shared Function EsAñadido(fila As UltraGridRow) As Boolean
        Return fila IsNot Nothing AndAlso fila.IsDataRow AndAlso fila.Cells.Exists("Tipo") AndAlso
               fila.Cells("Tipo").Value.ToString() = TIPO_AÑADIDO
    End Function

    Private Sub dtgListado_AfterRowActivate(sender As Object, e As EventArgs) Handles dtgListado.AfterRowActivate
        BtnQuitar.Enabled = EsAñadido(dtgListado.ActiveRow)
    End Sub

    Private Sub BtnAgregar_Click(sender As Object, e As EventArgs) Handles BtnAgregar.Click
        Try
            Dim añadidos As New HashSet(Of Integer)
            Dim fijos As New HashSet(Of Integer)
            For Each fila As DataRow In tbtmp.Rows
                If fila("Tipo").ToString() = TIPO_AÑADIDO Then
                    añadidos.Add(CInt(fila("idPersona")))
                Else
                    fijos.Add(CInt(fila("idPersona")))
                End If
            Next

            Using frm As New FrmAgregarTrabajadorCosto With {.IdsAñadidos = añadidos, .IdsFijos = fijos}
                If frm.ShowDialog() = DialogResult.OK Then
                    Guardar("AGREGAR", String.Join(",", frm.IdsSeleccionados))
                End If
            End Using
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub BtnQuitar_Click(sender As Object, e As EventArgs) Handles BtnQuitar.Click
        Try
            Dim fila As UltraGridRow = dtgListado.ActiveRow
            If Not EsAñadido(fila) Then
                msj_advert("Seleccione un trabajador AÑADIDO. El personal fijo del área no se puede quitar.")
                Return
            End If

            If (MessageBox.Show("¿QUITAR A " & fila.Cells("Datos").Value.ToString() & " DEL COSTO DE ESTA CAMPAÑA?",
                                "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No) Then
                Return
            End If

            Guardar("QUITAR", fila.Cells("idPersona").Value.ToString())
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub Guardar(accion As String, idsPersona As String)
        Dim obj As New coControlAnimal With {
            .IdCampaña = IdCampaña,
            .EtapaReproductiva = Etapa,
            .ListaItems = idsPersona,
            .TipoControl = accion,
            .IdUsuario = VP_IdUser
        }

        Dim mensaje As String = cn.Cn_MantPersonalExtraCampana(obj)
        If (obj.Coderror = 0) Then
            HuboCambios = True
            msj_ok(mensaje)
        Else
            msj_advert(mensaje)
        End If
        Consultar()
    End Sub
End Class
