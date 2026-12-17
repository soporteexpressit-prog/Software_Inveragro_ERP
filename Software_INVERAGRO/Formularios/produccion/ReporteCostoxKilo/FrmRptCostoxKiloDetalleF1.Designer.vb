<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmRptCostoxKiloDetalleF1
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.PnlCabecera = New System.Windows.Forms.Panel()
        Me.LblSubtitulo = New System.Windows.Forms.Label()
        Me.LblTitle = New System.Windows.Forms.Label()
        Me.FlpLineaTiempo = New System.Windows.Forms.FlowLayoutPanel()
        Me.PnlResultado = New System.Windows.Forms.Panel()
        Me.PnlDesglose = New System.Windows.Forms.Panel()
        Me.LblNota = New System.Windows.Forms.Label()
        Me.PnlCostoChanchilla = New System.Windows.Forms.Panel()
        Me.LblCostoChanchillaNota = New System.Windows.Forms.Label()
        Me.LblCostoChanchilla = New System.Windows.Forms.Label()
        Me.LblCostoChanchillaTitulo = New System.Windows.Forms.Label()
        Me.TabResultados = New System.Windows.Forms.TabControl()
        Me.TabVacunas = New System.Windows.Forms.TabPage()
        Me.dtgVacunas = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.LblAyudaVacunas = New System.Windows.Forms.Label()
        Me.TabGuia = New System.Windows.Forms.TabPage()
        Me.RtbGuia = New System.Windows.Forms.RichTextBox()
        Me.BarraOpciones = New System.Windows.Forms.ToolStrip()
        Me.BtnCerrar = New System.Windows.Forms.ToolStripButton()
        Me.BtnExportar = New System.Windows.Forms.ToolStripButton()
        Me.BtnComoSeCalcula = New System.Windows.Forms.ToolStripButton()
        Me.Ptbx_Cargando = New System.Windows.Forms.PictureBox()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.ToolTip1 = New System.Windows.Forms.ToolTip(Me.components)
        Me.PnlCabecera.SuspendLayout()
        Me.PnlResultado.SuspendLayout()
        Me.PnlDesglose.SuspendLayout()
        Me.PnlCostoChanchilla.SuspendLayout()
        Me.TabResultados.SuspendLayout()
        Me.TabVacunas.SuspendLayout()
        CType(Me.dtgVacunas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabGuia.SuspendLayout()
        Me.BarraOpciones.SuspendLayout()
        CType(Me.Ptbx_Cargando, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'PnlCabecera
        '
        Me.PnlCabecera.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.PnlCabecera.Controls.Add(Me.LblSubtitulo)
        Me.PnlCabecera.Controls.Add(Me.LblTitle)
        Me.PnlCabecera.Dock = System.Windows.Forms.DockStyle.Top
        Me.PnlCabecera.Location = New System.Drawing.Point(0, 0)
        Me.PnlCabecera.Name = "PnlCabecera"
        Me.PnlCabecera.Size = New System.Drawing.Size(1200, 62)
        Me.PnlCabecera.TabIndex = 0
        '
        'LblSubtitulo
        '
        Me.LblSubtitulo.AutoSize = True
        Me.LblSubtitulo.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.LblSubtitulo.Location = New System.Drawing.Point(23, 38)
        Me.LblSubtitulo.Name = "LblSubtitulo"
        Me.LblSubtitulo.Size = New System.Drawing.Size(120, 14)
        Me.LblSubtitulo.TabIndex = 1
        Me.LblSubtitulo.Text = "Cargando campaña..."
        '
        'LblTitle
        '
        Me.LblTitle.AutoSize = True
        Me.LblTitle.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(49, Byte), Integer))
        Me.LblTitle.Location = New System.Drawing.Point(21, 12)
        Me.LblTitle.Name = "LblTitle"
        Me.LblTitle.Size = New System.Drawing.Size(480, 18)
        Me.LblTitle.TabIndex = 0
        Me.LblTitle.Text = "COSTO DE VACUNACIÓN POR CHANCHILLA - REPRODUCCIÓN"
        '
        'FlpLineaTiempo
        '
        Me.FlpLineaTiempo.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.FlpLineaTiempo.Dock = System.Windows.Forms.DockStyle.Top
        Me.FlpLineaTiempo.Location = New System.Drawing.Point(0, 62)
        Me.FlpLineaTiempo.Name = "FlpLineaTiempo"
        Me.FlpLineaTiempo.Padding = New System.Windows.Forms.Padding(16, 0, 16, 4)
        Me.FlpLineaTiempo.Size = New System.Drawing.Size(1200, 76)
        Me.FlpLineaTiempo.TabIndex = 1
        Me.FlpLineaTiempo.WrapContents = False
        '
        'PnlResultado
        '
        Me.PnlResultado.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.PnlResultado.Controls.Add(Me.PnlDesglose)
        Me.PnlResultado.Controls.Add(Me.PnlCostoChanchilla)
        Me.PnlResultado.Dock = System.Windows.Forms.DockStyle.Top
        Me.PnlResultado.Location = New System.Drawing.Point(0, 138)
        Me.PnlResultado.Name = "PnlResultado"
        Me.PnlResultado.Padding = New System.Windows.Forms.Padding(20, 4, 20, 8)
        Me.PnlResultado.Size = New System.Drawing.Size(1200, 150)
        Me.PnlResultado.TabIndex = 2
        '
        'PnlDesglose
        '
        Me.PnlDesglose.BackColor = System.Drawing.Color.White
        Me.PnlDesglose.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PnlDesglose.Controls.Add(Me.LblNota)
        Me.PnlDesglose.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PnlDesglose.Location = New System.Drawing.Point(370, 4)
        Me.PnlDesglose.Name = "PnlDesglose"
        Me.PnlDesglose.Padding = New System.Windows.Forms.Padding(14, 8, 14, 6)
        Me.PnlDesglose.Size = New System.Drawing.Size(810, 138)
        Me.PnlDesglose.TabIndex = 1
        '
        'LblNota
        '
        Me.LblNota.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.LblNota.Font = New System.Drawing.Font("Verdana", 7.5!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblNota.ForeColor = System.Drawing.Color.Gray
        Me.LblNota.Location = New System.Drawing.Point(14, 86)
        Me.LblNota.Name = "LblNota"
        Me.LblNota.Size = New System.Drawing.Size(780, 44)
        Me.LblNota.TabIndex = 0
        Me.LblNota.Text = "-"
        '
        'PnlCostoChanchilla
        '
        Me.PnlCostoChanchilla.BackColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.PnlCostoChanchilla.Controls.Add(Me.LblCostoChanchillaNota)
        Me.PnlCostoChanchilla.Controls.Add(Me.LblCostoChanchilla)
        Me.PnlCostoChanchilla.Controls.Add(Me.LblCostoChanchillaTitulo)
        Me.PnlCostoChanchilla.Dock = System.Windows.Forms.DockStyle.Left
        Me.PnlCostoChanchilla.Location = New System.Drawing.Point(20, 4)
        Me.PnlCostoChanchilla.Name = "PnlCostoChanchilla"
        Me.PnlCostoChanchilla.Padding = New System.Windows.Forms.Padding(12, 8, 12, 8)
        Me.PnlCostoChanchilla.Size = New System.Drawing.Size(350, 138)
        Me.PnlCostoChanchilla.TabIndex = 0
        '
        'LblCostoChanchillaNota
        '
        Me.LblCostoChanchillaNota.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblCostoChanchillaNota.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblCostoChanchillaNota.ForeColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(167, Byte), Integer))
        Me.LblCostoChanchillaNota.Location = New System.Drawing.Point(12, 92)
        Me.LblCostoChanchillaNota.Name = "LblCostoChanchillaNota"
        Me.LblCostoChanchillaNota.Size = New System.Drawing.Size(326, 38)
        Me.LblCostoChanchillaNota.TabIndex = 2
        Me.LblCostoChanchillaNota.Text = "-"
        Me.LblCostoChanchillaNota.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'LblCostoChanchilla
        '
        Me.LblCostoChanchilla.Dock = System.Windows.Forms.DockStyle.Top
        Me.LblCostoChanchilla.Font = New System.Drawing.Font("Verdana", 26.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblCostoChanchilla.ForeColor = System.Drawing.Color.White
        Me.LblCostoChanchilla.Location = New System.Drawing.Point(12, 32)
        Me.LblCostoChanchilla.Name = "LblCostoChanchilla"
        Me.LblCostoChanchilla.Size = New System.Drawing.Size(326, 60)
        Me.LblCostoChanchilla.TabIndex = 1
        Me.LblCostoChanchilla.Text = "-"
        Me.LblCostoChanchilla.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LblCostoChanchillaTitulo
        '
        Me.LblCostoChanchillaTitulo.Dock = System.Windows.Forms.DockStyle.Top
        Me.LblCostoChanchillaTitulo.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblCostoChanchillaTitulo.ForeColor = System.Drawing.Color.White
        Me.LblCostoChanchillaTitulo.Location = New System.Drawing.Point(12, 8)
        Me.LblCostoChanchillaTitulo.Name = "LblCostoChanchillaTitulo"
        Me.LblCostoChanchillaTitulo.Size = New System.Drawing.Size(326, 24)
        Me.LblCostoChanchillaTitulo.TabIndex = 0
        Me.LblCostoChanchillaTitulo.Text = "COSTO DE VACUNAS POR CHANCHILLA"
        Me.LblCostoChanchillaTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'TabResultados
        '
        Me.TabResultados.Controls.Add(Me.TabVacunas)
        Me.TabResultados.Controls.Add(Me.TabGuia)
        Me.TabResultados.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabResultados.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabResultados.Location = New System.Drawing.Point(0, 288)
        Me.TabResultados.Name = "TabResultados"
        Me.TabResultados.Padding = New System.Drawing.Point(12, 5)
        Me.TabResultados.SelectedIndex = 0
        Me.TabResultados.Size = New System.Drawing.Size(1200, 394)
        Me.TabResultados.TabIndex = 3
        '
        'TabVacunas
        '
        Me.TabVacunas.Controls.Add(Me.dtgVacunas)
        Me.TabVacunas.Controls.Add(Me.LblAyudaVacunas)
        Me.TabVacunas.Location = New System.Drawing.Point(4, 26)
        Me.TabVacunas.Name = "TabVacunas"
        Me.TabVacunas.Padding = New System.Windows.Forms.Padding(3)
        Me.TabVacunas.Size = New System.Drawing.Size(1192, 364)
        Me.TabVacunas.TabIndex = 0
        Me.TabVacunas.Text = "Vacunas del protocolo"
        Me.TabVacunas.UseVisualStyleBackColor = True
        '
        'dtgVacunas
        '
        Me.dtgVacunas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dtgVacunas.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtgVacunas.Location = New System.Drawing.Point(3, 41)
        Me.dtgVacunas.Name = "dtgVacunas"
        Me.dtgVacunas.Size = New System.Drawing.Size(1186, 320)
        Me.dtgVacunas.TabIndex = 1
        '
        'LblAyudaVacunas
        '
        Me.LblAyudaVacunas.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.LblAyudaVacunas.Dock = System.Windows.Forms.DockStyle.Top
        Me.LblAyudaVacunas.Font = New System.Drawing.Font("Verdana", 7.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblAyudaVacunas.Location = New System.Drawing.Point(3, 3)
        Me.LblAyudaVacunas.Name = "LblAyudaVacunas"
        Me.LblAyudaVacunas.Padding = New System.Windows.Forms.Padding(6, 3, 6, 3)
        Me.LblAyudaVacunas.Size = New System.Drawing.Size(1186, 38)
        Me.LblAyudaVacunas.TabIndex = 0
        Me.LblAyudaVacunas.Text = "Se cuenta una dosis de cada vacuna del protocolo sanitario activo de Chanchillas: precio del frasco ÷ dosis por frasco." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Amarillo = se usó la última compra anterior al rango.  Rojo = falta un dato y hay que revisarlo."
        '
        '
        '
        '
        '
        '
        '
        '
        '
        '
        '
        '
        '
        'TabGuia
        '
        Me.TabGuia.Controls.Add(Me.RtbGuia)
        Me.TabGuia.Location = New System.Drawing.Point(4, 26)
        Me.TabGuia.Name = "TabGuia"
        Me.TabGuia.Padding = New System.Windows.Forms.Padding(3)
        Me.TabGuia.Size = New System.Drawing.Size(1192, 364)
        Me.TabGuia.TabIndex = 3
        Me.TabGuia.Text = "¿Cómo se calcula?"
        Me.TabGuia.UseVisualStyleBackColor = True
        '
        'RtbGuia
        '
        Me.RtbGuia.BackColor = System.Drawing.Color.White
        Me.RtbGuia.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.RtbGuia.Dock = System.Windows.Forms.DockStyle.Fill
        Me.RtbGuia.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RtbGuia.Location = New System.Drawing.Point(3, 3)
        Me.RtbGuia.Name = "RtbGuia"
        Me.RtbGuia.ReadOnly = True
        Me.RtbGuia.Size = New System.Drawing.Size(1186, 358)
        Me.RtbGuia.TabIndex = 0
        Me.RtbGuia.Text = ""
        '
        'BarraOpciones
        '
        Me.BarraOpciones.BackColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.BarraOpciones.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.BarraOpciones.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.BarraOpciones.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.BarraOpciones.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BtnCerrar, Me.BtnExportar, Me.BtnComoSeCalcula})
        Me.BarraOpciones.Location = New System.Drawing.Point(0, 682)
        Me.BarraOpciones.Name = "BarraOpciones"
        Me.BarraOpciones.Padding = New System.Windows.Forms.Padding(0, 0, 2, 0)
        Me.BarraOpciones.Size = New System.Drawing.Size(1200, 38)
        Me.BarraOpciones.TabIndex = 4
        Me.BarraOpciones.Text = "ToolStrip1"
        '
        'BtnCerrar
        '
        Me.BtnCerrar.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnCerrar.ForeColor = System.Drawing.Color.White
        Me.BtnCerrar.Image = Global.Formularios.My.Resources.Resources.salir
        Me.BtnCerrar.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.BtnCerrar.Margin = New System.Windows.Forms.Padding(5)
        Me.BtnCerrar.Name = "BtnCerrar"
        Me.BtnCerrar.Padding = New System.Windows.Forms.Padding(2)
        Me.BtnCerrar.Size = New System.Drawing.Size(66, 28)
        Me.BtnCerrar.Text = "Salir"
        '
        'BtnExportar
        '
        Me.BtnExportar.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnExportar.ForeColor = System.Drawing.Color.White
        Me.BtnExportar.Image = Global.Formularios.My.Resources.Resources.exportar2
        Me.BtnExportar.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.BtnExportar.Margin = New System.Windows.Forms.Padding(5)
        Me.BtnExportar.Name = "BtnExportar"
        Me.BtnExportar.Padding = New System.Windows.Forms.Padding(2)
        Me.BtnExportar.Size = New System.Drawing.Size(150, 28)
        Me.BtnExportar.Text = "Exportar pestaña"
        Me.BtnExportar.ToolTipText = "Exporta a Excel la tabla de la pestaña que está viendo"
        '
        'BtnComoSeCalcula
        '
        Me.BtnComoSeCalcula.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnComoSeCalcula.ForeColor = System.Drawing.Color.White
        Me.BtnComoSeCalcula.Margin = New System.Windows.Forms.Padding(5)
        Me.BtnComoSeCalcula.Name = "BtnComoSeCalcula"
        Me.BtnComoSeCalcula.Padding = New System.Windows.Forms.Padding(2)
        Me.BtnComoSeCalcula.Size = New System.Drawing.Size(140, 28)
        Me.BtnComoSeCalcula.Text = "¿Cómo se calcula?"
        Me.BtnComoSeCalcula.ToolTipText = "Explicación del cálculo y de los casos que se pueden presentar"
        '
        'Ptbx_Cargando
        '
        Me.Ptbx_Cargando.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Ptbx_Cargando.Image = Global.Formularios.My.Resources.Resources.loader
        Me.Ptbx_Cargando.Location = New System.Drawing.Point(578, 470)
        Me.Ptbx_Cargando.Name = "Ptbx_Cargando"
        Me.Ptbx_Cargando.Size = New System.Drawing.Size(43, 37)
        Me.Ptbx_Cargando.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.Ptbx_Cargando.TabIndex = 35
        Me.Ptbx_Cargando.TabStop = False
        Me.Ptbx_Cargando.Visible = False
        '
        'BackgroundWorker1
        '
        '
        'ToolTip1
        '
        Me.ToolTip1.AutoPopDelay = 15000
        Me.ToolTip1.InitialDelay = 300
        Me.ToolTip1.ReshowDelay = 100
        '
        'FrmRptCostoxKiloDetalleF1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1200, 720)
        Me.Controls.Add(Me.Ptbx_Cargando)
        Me.Controls.Add(Me.TabResultados)
        Me.Controls.Add(Me.PnlResultado)
        Me.Controls.Add(Me.FlpLineaTiempo)
        Me.Controls.Add(Me.PnlCabecera)
        Me.Controls.Add(Me.BarraOpciones)
        Me.MaximizeBox = True
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(1000, 680)
        Me.Name = "FrmRptCostoxKiloDetalleF1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "REPORTE DETALLADO - VACUNACIÓN DE CHANCHILLAS (REPRODUCCIÓN)"
        Me.PnlCabecera.ResumeLayout(False)
        Me.PnlCabecera.PerformLayout()
        Me.PnlResultado.ResumeLayout(False)
        Me.PnlDesglose.ResumeLayout(False)
        Me.PnlCostoChanchilla.ResumeLayout(False)
        Me.TabResultados.ResumeLayout(False)
        Me.TabVacunas.ResumeLayout(False)
        CType(Me.dtgVacunas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabGuia.ResumeLayout(False)
        Me.BarraOpciones.ResumeLayout(False)
        Me.BarraOpciones.PerformLayout()
        CType(Me.Ptbx_Cargando, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents PnlCabecera As Panel
    Friend WithEvents LblTitle As Label
    Friend WithEvents LblSubtitulo As Label
    Friend WithEvents FlpLineaTiempo As FlowLayoutPanel
    Friend WithEvents PnlResultado As Panel
    Friend WithEvents PnlCostoChanchilla As Panel
    Friend WithEvents LblCostoChanchillaTitulo As Label
    Friend WithEvents LblCostoChanchilla As Label
    Friend WithEvents LblCostoChanchillaNota As Label
    Friend WithEvents PnlDesglose As Panel
    Friend WithEvents LblNota As Label
    Friend WithEvents TabResultados As TabControl
    Friend WithEvents TabVacunas As TabPage
    Friend WithEvents dtgVacunas As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents LblAyudaVacunas As Label
    Friend WithEvents TabGuia As TabPage
    Friend WithEvents RtbGuia As RichTextBox
    Friend WithEvents BarraOpciones As ToolStrip
    Friend WithEvents BtnCerrar As ToolStripButton
    Friend WithEvents BtnExportar As ToolStripButton
    Friend WithEvents BtnComoSeCalcula As ToolStripButton
    Friend WithEvents Ptbx_Cargando As PictureBox
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents ToolTip1 As ToolTip
End Class
