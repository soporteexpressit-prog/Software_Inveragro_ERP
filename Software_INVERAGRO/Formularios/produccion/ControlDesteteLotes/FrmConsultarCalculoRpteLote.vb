Public Class FrmConsultarCalculoRpteLote
    'La lista llega armada desde el reporte, con los números de la campaña consultada
    Public Indicadores As List(Of IndicadorLote)
    Public Subtitulo As String = ""

    Private Const ANCHO As Integer = 830
    Private Const ANCHO_TEXTO As Integer = 590
    Private ReadOnly verde As Color = Color.FromArgb(54, 89, 60)

    Private Sub FrmConsultarCalculoRpteLote_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        Try
            If Subtitulo <> "" Then LblSubtitulo.Text = Subtitulo
            If Indicadores IsNot Nothing Then MostrarIndicadores()
        Catch ex As Exception
            clsBasicas.controlException(Name, ex)
        End Try
    End Sub

    Private Sub MostrarIndicadores()
        PanelIndicadores.SuspendLayout()
        Dim grupoActual As String = ""
        For Each indicador As IndicadorLote In Indicadores
            If indicador.Grupo <> grupoActual Then
                grupoActual = indicador.Grupo
                PanelIndicadores.Controls.Add(CrearTituloGrupo(indicador))
            End If
            PanelIndicadores.Controls.Add(CrearFicha(indicador))
        Next
        PanelIndicadores.ResumeLayout()
    End Sub

    Private Function CrearTituloGrupo(indicador As IndicadorLote) As Label
        Return New Label With {
            .Text = indicador.Grupo,
            .BackColor = indicador.ColorGrupo,
            .ForeColor = Color.White,
            .Font = New Font("Verdana", 9.0!, FontStyle.Bold),
            .TextAlign = ContentAlignment.MiddleLeft,
            .Padding = New Padding(8, 0, 0, 0),
            .Size = New Size(ANCHO, 26),
            .Margin = New Padding(3, 12, 3, 0)
        }
    End Function

    'Nombre, explicación y cuenta a la izquierda; el resultado grande a la derecha
    Private Function CrearFicha(indicador As IndicadorLote) As TableLayoutPanel
        Dim ficha As New TableLayoutPanel With {
            .BackColor = Color.White,
            .ColumnCount = 2,
            .AutoSize = True,
            .MinimumSize = New Size(ANCHO, 0),
            .MaximumSize = New Size(ANCHO, 0),
            .Padding = New Padding(8, 6, 8, 8),
            .Margin = New Padding(3, 0, 3, 1)
        }
        ficha.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        ficha.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 200))

        AgregarTexto(ficha, indicador.Nombre, New Font("Verdana", 9.0!, FontStyle.Bold), verde)
        AgregarTexto(ficha, indicador.Explicacion, New Font("Verdana", 8.25!), Color.Black)
        AgregarTexto(ficha, indicador.Cuenta, New Font("Segoe UI", 9.5!, FontStyle.Bold), Color.FromArgb(60, 60, 60))
        AgregarTexto(ficha, indicador.Nota, New Font("Verdana", 8.0!, FontStyle.Italic), Color.FromArgb(176, 84, 0))

        If indicador.Resultado <> "" Then
            Dim resultado As New Label With {
                .Text = indicador.Resultado,
                .Font = New Font("Segoe UI", 14.0!, FontStyle.Bold),
                .ForeColor = Color.Black,
                .TextAlign = ContentAlignment.MiddleRight,
                .Dock = DockStyle.Fill
            }
            ficha.Controls.Add(resultado, 1, 0)
            ficha.SetRowSpan(resultado, ficha.RowCount)
        End If
        Return ficha
    End Function

    Private Sub AgregarTexto(ficha As TableLayoutPanel, texto As String, fuente As Font, color As Color)
        If texto = "" Then Return
        ficha.RowStyles.Add(New RowStyle(SizeType.AutoSize))
        ficha.Controls.Add(New Label With {
            .Text = texto,
            .Font = fuente,
            .ForeColor = color,
            .AutoSize = True,
            .MaximumSize = New Size(ANCHO_TEXTO, 0),
            .Margin = New Padding(0, 2, 0, 1)
        }, 0, ficha.RowCount)
        ficha.RowCount += 1
    End Sub

    Private Sub FrmConsultarCalculoRpteLote_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class

'Un dato del reporte explicado: sirve para la ventana de ayuda y para los mensajes al pasar el mouse
Public Class IndicadorLote
    Public Property Grupo As String
    Public Property ColorGrupo As Color
    Public Property Nombre As String
    Public Property Resultado As String = ""
    Public Property Explicacion As String
    Public Property Cuenta As String = ""
    Public Property Nota As String = ""

    Public Function TextoAyuda() As String
        Dim lineas As New List(Of String) From {Explicacion}
        If Cuenta <> "" Then lineas.Add(Cuenta)
        If Nota <> "" Then lineas.Add(Nota)
        Return String.Join(vbCrLf, lineas)
    End Function
End Class
