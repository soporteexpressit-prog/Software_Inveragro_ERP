<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmConsultarCalculoRpteLote
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.LblSubtitulo = New System.Windows.Forms.Label()
        Me.PanelIndicadores = New System.Windows.Forms.FlowLayoutPanel()
        Me.Contenedor = New System.Windows.Forms.Panel()
        Me.Contenedor.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label6
        '
        Me.Label6.Dock = System.Windows.Forms.DockStyle.Top
        Me.Label6.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label6.Location = New System.Drawing.Point(0, 0)
        Me.Label6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label6.Name = "Label6"
        Me.Label6.Padding = New System.Windows.Forms.Padding(21, 0, 0, 0)
        Me.Label6.Size = New System.Drawing.Size(1326, 62)
        Me.Label6.TabIndex = 2
        Me.Label6.Text = "¿CÓMO SE CALCULA CADA DATO?"
        Me.Label6.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'LblSubtitulo
        '
        Me.LblSubtitulo.Dock = System.Windows.Forms.DockStyle.Top
        Me.LblSubtitulo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.LblSubtitulo.Location = New System.Drawing.Point(0, 62)
        Me.LblSubtitulo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.LblSubtitulo.Name = "LblSubtitulo"
        Me.LblSubtitulo.Padding = New System.Windows.Forms.Padding(22, 0, 0, 0)
        Me.LblSubtitulo.Size = New System.Drawing.Size(1326, 40)
        Me.LblSubtitulo.TabIndex = 1
        Me.LblSubtitulo.Text = "Las cuentas usan los números de la campaña que estás viendo."
        Me.LblSubtitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'PanelIndicadores
        '
        Me.PanelIndicadores.AutoScroll = True
        Me.PanelIndicadores.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelIndicadores.FlowDirection = System.Windows.Forms.FlowDirection.TopDown
        Me.PanelIndicadores.Location = New System.Drawing.Point(0, 102)
        Me.PanelIndicadores.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.PanelIndicadores.Name = "PanelIndicadores"
        Me.PanelIndicadores.Padding = New System.Windows.Forms.Padding(18, 6, 0, 18)
        Me.PanelIndicadores.Size = New System.Drawing.Size(1326, 884)
        Me.PanelIndicadores.TabIndex = 0
        Me.PanelIndicadores.WrapContents = False
        '
        'Contenedor
        '
        Me.Contenedor.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.Contenedor.Controls.Add(Me.PanelIndicadores)
        Me.Contenedor.Controls.Add(Me.LblSubtitulo)
        Me.Contenedor.Controls.Add(Me.Label6)
        Me.Contenedor.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Contenedor.Location = New System.Drawing.Point(0, 0)
        Me.Contenedor.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Contenedor.Name = "Contenedor"
        Me.Contenedor.Size = New System.Drawing.Size(1326, 986)
        Me.Contenedor.TabIndex = 0
        '
        'FrmConsultarCalculoRpteLote
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1326, 986)
        Me.Controls.Add(Me.Contenedor)
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FrmConsultarCalculoRpteLote"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "¿Cómo se calcula?"
        Me.Contenedor.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents LblSubtitulo As System.Windows.Forms.Label
    Friend WithEvents PanelIndicadores As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents Contenedor As System.Windows.Forms.Panel
End Class
