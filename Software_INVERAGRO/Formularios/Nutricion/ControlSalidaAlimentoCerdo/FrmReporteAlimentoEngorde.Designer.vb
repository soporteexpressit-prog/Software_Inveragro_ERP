<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmReporteAlimentoEngorde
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
        Me.components = New System.ComponentModel.Container()
        Me.BtnExportarRaciones = New System.Windows.Forms.ToolStripButton()
        Me.BtnExportar = New System.Windows.Forms.ToolStripButton()
        Me.btnSalir = New System.Windows.Forms.ToolStripButton()
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.LblPlantel = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.CmbCampanias = New Infragistics.Win.UltraWinGrid.UltraCombo()
        Me.GrupoFiltros = New System.Windows.Forms.FlowLayoutPanel()
        Me.BtnConsulta = New System.Windows.Forms.Button()
        Me.PanelAyuda = New System.Windows.Forms.FlowLayoutPanel()
        Me.PanelEncabezado = New System.Windows.Forms.Panel()
        Me.TitDistribuido = New System.Windows.Forms.Label()
        Me.LblDistribuido = New System.Windows.Forms.Label()
        Me.TitToneladas = New System.Windows.Forms.Label()
        Me.LblToneladas = New System.Windows.Forms.Label()
        Me.TitGalpones = New System.Windows.Forms.Label()
        Me.LblGalpones = New System.Windows.Forms.Label()
        Me.TablaDistribuido = New System.Windows.Forms.TableLayoutPanel()
        Me.TituloDistribuido = New System.Windows.Forms.Label()
        Me.FranjaDistribuido = New System.Windows.Forms.Panel()
        Me.TarjetaDistribuido = New System.Windows.Forms.Panel()
        Me.TitRecibido = New System.Windows.Forms.Label()
        Me.LblRecibido = New System.Windows.Forms.Label()
        Me.TitRecibidoTn = New System.Windows.Forms.Label()
        Me.LblRecibidoTn = New System.Windows.Forms.Label()
        Me.TitExterna = New System.Windows.Forms.Label()
        Me.LblExterna = New System.Windows.Forms.Label()
        Me.TablaRecibido = New System.Windows.Forms.TableLayoutPanel()
        Me.TituloRecibido = New System.Windows.Forms.Label()
        Me.FranjaRecibido = New System.Windows.Forms.Panel()
        Me.TarjetaRecibido = New System.Windows.Forms.Panel()
        Me.TitDiferencia = New System.Windows.Forms.Label()
        Me.LblDiferencia = New System.Windows.Forms.Label()
        Me.TitPorcentaje = New System.Windows.Forms.Label()
        Me.LblPorcentaje = New System.Windows.Forms.Label()
        Me.TitExceso = New System.Windows.Forms.Label()
        Me.LblExceso = New System.Windows.Forms.Label()
        Me.TablaDiferencia = New System.Windows.Forms.TableLayoutPanel()
        Me.TituloDiferencia = New System.Windows.Forms.Label()
        Me.FranjaDiferencia = New System.Windows.Forms.Panel()
        Me.TarjetaDiferencia = New System.Windows.Forms.Panel()
        Me.TablaTarjetas = New System.Windows.Forms.TableLayoutPanel()
        Me.LblNota = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.DtgListadoConsumoALimento = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.LblTituloRacion = New System.Windows.Forms.Label()
        Me.DtgListado = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.LblTituloGalpon = New System.Windows.Forms.Label()
        Me.Division = New System.Windows.Forms.SplitContainer()
        Me.Ptbx_Cargando = New System.Windows.Forms.PictureBox()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.Ayuda = New System.Windows.Forms.ToolTip(Me.components)
        Me.ToolStrip1.SuspendLayout()
        Me.GrupoFiltros.SuspendLayout()
        Me.PanelAyuda.SuspendLayout()
        Me.PanelEncabezado.SuspendLayout()
        Me.TablaDistribuido.SuspendLayout()
        Me.TarjetaDistribuido.SuspendLayout()
        Me.TablaRecibido.SuspendLayout()
        Me.TarjetaRecibido.SuspendLayout()
        Me.TablaDiferencia.SuspendLayout()
        Me.TarjetaDiferencia.SuspendLayout()
        Me.TablaTarjetas.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.CmbCampanias, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DtgListadoConsumoALimento, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DtgListado, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Division, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Ptbx_Cargando, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Division.Panel1.SuspendLayout()
        Me.Division.Panel2.SuspendLayout()
        Me.Division.SuspendLayout()
        Me.SuspendLayout()
        '
        'BtnExportarRaciones
        '
        Me.BtnExportarRaciones.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnExportarRaciones.ForeColor = System.Drawing.Color.White
        Me.BtnExportarRaciones.Image = Global.Formularios.My.Resources.Resources.exportar2
        Me.BtnExportarRaciones.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.BtnExportarRaciones.Margin = New System.Windows.Forms.Padding(5)
        Me.BtnExportarRaciones.Padding = New System.Windows.Forms.Padding(2)
        Me.BtnExportarRaciones.Text = "Exportar Raciones"
        Me.BtnExportarRaciones.Name = "BtnExportarRaciones"
        '
        'BtnExportar
        '
        Me.BtnExportar.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnExportar.ForeColor = System.Drawing.Color.White
        Me.BtnExportar.Image = Global.Formularios.My.Resources.Resources.exportar2
        Me.BtnExportar.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.BtnExportar.Margin = New System.Windows.Forms.Padding(5)
        Me.BtnExportar.Padding = New System.Windows.Forms.Padding(2)
        Me.BtnExportar.Text = "Exportar Galpones"
        Me.BtnExportar.Name = "BtnExportar"
        '
        'btnSalir
        '
        Me.btnSalir.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSalir.ForeColor = System.Drawing.Color.White
        Me.btnSalir.Image = Global.Formularios.My.Resources.Resources.salir
        Me.btnSalir.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnSalir.Margin = New System.Windows.Forms.Padding(5)
        Me.btnSalir.Padding = New System.Windows.Forms.Padding(2)
        Me.btnSalir.Text = "Salir"
        Me.btnSalir.Name = "btnSalir"
        '
        'ToolStrip1
        '
        Me.ToolStrip1.BackColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.ToolStrip1.Dock = System.Windows.Forms.DockStyle.Top
        Me.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BtnExportarRaciones, Me.BtnExportar, Me.btnSalir})
        Me.ToolStrip1.Size = New System.Drawing.Size(1284, 38)
        Me.ToolStrip1.TabIndex = 9
        Me.ToolStrip1.Name = "ToolStrip1"
        '
        'LblPlantel
        '
        Me.LblPlantel.AutoSize = True
        Me.LblPlantel.Font = New System.Drawing.Font("Verdana", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblPlantel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LblPlantel.Margin = New System.Windows.Forms.Padding(14, 13, 18, 0)
        Me.LblPlantel.Text = "-"
        Me.LblPlantel.Name = "LblPlantel"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label2.Margin = New System.Windows.Forms.Padding(0, 17, 4, 0)
        Me.Label2.Text = "Campaña :"
        Me.Label2.Name = "Label2"
        '
        'CmbCampanias
        '
        Me.CmbCampanias.DropDownStyle = Infragistics.Win.UltraWinGrid.UltraComboStyle.DropDownList
        Me.CmbCampanias.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmbCampanias.Margin = New System.Windows.Forms.Padding(0, 14, 12, 0)
        Me.CmbCampanias.Size = New System.Drawing.Size(190, 25)
        Me.CmbCampanias.TabIndex = 0
        Me.CmbCampanias.Name = "CmbCampanias"
        '
        'GrupoFiltros
        '
        Me.GrupoFiltros.Controls.Add(Me.LblPlantel)
        Me.GrupoFiltros.Controls.Add(Me.Label2)
        Me.GrupoFiltros.Controls.Add(Me.CmbCampanias)
        Me.GrupoFiltros.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GrupoFiltros.TabIndex = 0
        Me.GrupoFiltros.WrapContents = False
        Me.GrupoFiltros.Name = "GrupoFiltros"
        '
        'BtnConsulta
        '
        Me.BtnConsulta.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnConsulta.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnConsulta.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.BtnConsulta.Image = Global.Formularios.My.Resources.Resources.boton_de_informacion
        Me.BtnConsulta.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.BtnConsulta.Margin = New System.Windows.Forms.Padding(8, 8, 8, 0)
        Me.BtnConsulta.Padding = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.BtnConsulta.Size = New System.Drawing.Size(178, 36)
        Me.BtnConsulta.TabIndex = 0
        Me.BtnConsulta.Text = "¿Cómo se calcula?"
        Me.BtnConsulta.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.BtnConsulta.UseVisualStyleBackColor = True
        Me.BtnConsulta.Name = "BtnConsulta"
        '
        'PanelAyuda
        '
        Me.PanelAyuda.Controls.Add(Me.BtnConsulta)
        Me.PanelAyuda.AutoSize = True
        Me.PanelAyuda.Dock = System.Windows.Forms.DockStyle.Right
        Me.PanelAyuda.TabIndex = 1
        Me.PanelAyuda.WrapContents = False
        Me.PanelAyuda.Name = "PanelAyuda"
        '
        'PanelEncabezado
        '
        Me.PanelEncabezado.Controls.Add(Me.GrupoFiltros)
        Me.PanelEncabezado.Controls.Add(Me.PanelAyuda)
        Me.PanelEncabezado.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelEncabezado.Size = New System.Drawing.Size(1284, 54)
        Me.PanelEncabezado.TabIndex = 0
        Me.PanelEncabezado.Name = "PanelEncabezado"
        '
        'TitDistribuido
        '
        Me.TitDistribuido.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitDistribuido.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitDistribuido.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitDistribuido.Margin = New System.Windows.Forms.Padding(0)
        Me.TitDistribuido.Text = "Distribuido a los cerdos:"
        Me.TitDistribuido.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitDistribuido.Name = "TitDistribuido"
        '
        'LblDistribuido
        '
        Me.LblDistribuido.AutoSize = True
        Me.LblDistribuido.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblDistribuido.Font = New System.Drawing.Font("Verdana", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblDistribuido.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.LblDistribuido.Margin = New System.Windows.Forms.Padding(0)
        Me.LblDistribuido.Text = "0"
        Me.LblDistribuido.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblDistribuido.Name = "LblDistribuido"
        '
        'TitToneladas
        '
        Me.TitToneladas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitToneladas.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitToneladas.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitToneladas.Margin = New System.Windows.Forms.Padding(0)
        Me.TitToneladas.Text = "En toneladas:"
        Me.TitToneladas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitToneladas.Name = "TitToneladas"
        '
        'LblToneladas
        '
        Me.LblToneladas.AutoSize = True
        Me.LblToneladas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblToneladas.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblToneladas.ForeColor = System.Drawing.Color.Black
        Me.LblToneladas.Margin = New System.Windows.Forms.Padding(0)
        Me.LblToneladas.Text = "0"
        Me.LblToneladas.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblToneladas.Name = "LblToneladas"
        '
        'TitGalpones
        '
        Me.TitGalpones.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitGalpones.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitGalpones.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitGalpones.Margin = New System.Windows.Forms.Padding(0)
        Me.TitGalpones.Text = "Galpones que recibieron:"
        Me.TitGalpones.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitGalpones.Name = "TitGalpones"
        '
        'LblGalpones
        '
        Me.LblGalpones.AutoSize = True
        Me.LblGalpones.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblGalpones.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblGalpones.ForeColor = System.Drawing.Color.Black
        Me.LblGalpones.Margin = New System.Windows.Forms.Padding(0)
        Me.LblGalpones.Text = "0"
        Me.LblGalpones.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblGalpones.Name = "LblGalpones"
        '
        'TablaDistribuido
        '
        Me.TablaDistribuido.ColumnCount = 2
        Me.TablaDistribuido.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaDistribuido.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TablaDistribuido.Controls.Add(Me.TitDistribuido, 0, 0)
        Me.TablaDistribuido.Controls.Add(Me.LblDistribuido, 1, 0)
        Me.TablaDistribuido.Controls.Add(Me.TitToneladas, 0, 1)
        Me.TablaDistribuido.Controls.Add(Me.LblToneladas, 1, 1)
        Me.TablaDistribuido.Controls.Add(Me.TitGalpones, 0, 2)
        Me.TablaDistribuido.Controls.Add(Me.LblGalpones, 1, 2)
        Me.TablaDistribuido.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TablaDistribuido.Padding = New System.Windows.Forms.Padding(8, 0, 8, 2)
        Me.TablaDistribuido.RowCount = 4
        Me.TablaDistribuido.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30.0!))
        Me.TablaDistribuido.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaDistribuido.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaDistribuido.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaDistribuido.Name = "TablaDistribuido"
        '
        'TituloDistribuido
        '
        Me.TituloDistribuido.Dock = System.Windows.Forms.DockStyle.Top
        Me.TituloDistribuido.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TituloDistribuido.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TituloDistribuido.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        Me.TituloDistribuido.Size = New System.Drawing.Size(280, 24)
        Me.TituloDistribuido.Text = "TOTAL CAMPAÑA"
        Me.TituloDistribuido.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TituloDistribuido.Name = "TituloDistribuido"
        '
        'FranjaDistribuido
        '
        Me.FranjaDistribuido.BackColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.FranjaDistribuido.Dock = System.Windows.Forms.DockStyle.Top
        Me.FranjaDistribuido.Size = New System.Drawing.Size(280, 4)
        Me.FranjaDistribuido.Name = "FranjaDistribuido"
        '
        'TarjetaDistribuido
        '
        Me.TarjetaDistribuido.Controls.Add(Me.TablaDistribuido)
        Me.TarjetaDistribuido.Controls.Add(Me.TituloDistribuido)
        Me.TarjetaDistribuido.Controls.Add(Me.FranjaDistribuido)
        Me.TarjetaDistribuido.BackColor = System.Drawing.Color.White
        Me.TarjetaDistribuido.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TarjetaDistribuido.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TarjetaDistribuido.Margin = New System.Windows.Forms.Padding(4)
        Me.TarjetaDistribuido.Name = "TarjetaDistribuido"
        '
        'TitRecibido
        '
        Me.TitRecibido.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitRecibido.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitRecibido.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitRecibido.Margin = New System.Windows.Forms.Padding(0)
        Me.TitRecibido.Text = "Recibido del molino:"
        Me.TitRecibido.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitRecibido.Name = "TitRecibido"
        '
        'LblRecibido
        '
        Me.LblRecibido.AutoSize = True
        Me.LblRecibido.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblRecibido.Font = New System.Drawing.Font("Verdana", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblRecibido.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.LblRecibido.Margin = New System.Windows.Forms.Padding(0)
        Me.LblRecibido.Text = "0"
        Me.LblRecibido.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblRecibido.Name = "LblRecibido"
        '
        'TitRecibidoTn
        '
        Me.TitRecibidoTn.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitRecibidoTn.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitRecibidoTn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitRecibidoTn.Margin = New System.Windows.Forms.Padding(0)
        Me.TitRecibidoTn.Text = "En toneladas:"
        Me.TitRecibidoTn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitRecibidoTn.Name = "TitRecibidoTn"
        '
        'LblRecibidoTn
        '
        Me.LblRecibidoTn.AutoSize = True
        Me.LblRecibidoTn.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblRecibidoTn.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblRecibidoTn.ForeColor = System.Drawing.Color.Black
        Me.LblRecibidoTn.Margin = New System.Windows.Forms.Padding(0)
        Me.LblRecibidoTn.Text = "0"
        Me.LblRecibidoTn.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblRecibidoTn.Name = "LblRecibidoTn"
        '
        'TitExterna
        '
        Me.TitExterna.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitExterna.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitExterna.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitExterna.Margin = New System.Windows.Forms.Padding(0)
        Me.TitExterna.Text = "Ración externa distribuida:"
        Me.TitExterna.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitExterna.Name = "TitExterna"
        '
        'LblExterna
        '
        Me.LblExterna.AutoSize = True
        Me.LblExterna.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblExterna.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblExterna.ForeColor = System.Drawing.Color.Black
        Me.LblExterna.Margin = New System.Windows.Forms.Padding(0)
        Me.LblExterna.Text = "0"
        Me.LblExterna.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblExterna.Name = "LblExterna"
        '
        'TablaRecibido
        '
        Me.TablaRecibido.ColumnCount = 2
        Me.TablaRecibido.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaRecibido.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TablaRecibido.Controls.Add(Me.TitRecibido, 0, 0)
        Me.TablaRecibido.Controls.Add(Me.LblRecibido, 1, 0)
        Me.TablaRecibido.Controls.Add(Me.TitRecibidoTn, 0, 1)
        Me.TablaRecibido.Controls.Add(Me.LblRecibidoTn, 1, 1)
        Me.TablaRecibido.Controls.Add(Me.TitExterna, 0, 2)
        Me.TablaRecibido.Controls.Add(Me.LblExterna, 1, 2)
        Me.TablaRecibido.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TablaRecibido.Padding = New System.Windows.Forms.Padding(8, 0, 8, 2)
        Me.TablaRecibido.RowCount = 4
        Me.TablaRecibido.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30.0!))
        Me.TablaRecibido.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaRecibido.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaRecibido.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaRecibido.Name = "TablaRecibido"
        '
        'TituloRecibido
        '
        Me.TituloRecibido.Dock = System.Windows.Forms.DockStyle.Top
        Me.TituloRecibido.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TituloRecibido.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.TituloRecibido.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        Me.TituloRecibido.Size = New System.Drawing.Size(280, 24)
        Me.TituloRecibido.Text = "TOTAL MOLINO"
        Me.TituloRecibido.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TituloRecibido.Name = "TituloRecibido"
        '
        'FranjaRecibido
        '
        Me.FranjaRecibido.BackColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.FranjaRecibido.Dock = System.Windows.Forms.DockStyle.Top
        Me.FranjaRecibido.Size = New System.Drawing.Size(280, 4)
        Me.FranjaRecibido.Name = "FranjaRecibido"
        '
        'TarjetaRecibido
        '
        Me.TarjetaRecibido.Controls.Add(Me.TablaRecibido)
        Me.TarjetaRecibido.Controls.Add(Me.TituloRecibido)
        Me.TarjetaRecibido.Controls.Add(Me.FranjaRecibido)
        Me.TarjetaRecibido.BackColor = System.Drawing.Color.White
        Me.TarjetaRecibido.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TarjetaRecibido.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TarjetaRecibido.Margin = New System.Windows.Forms.Padding(4)
        Me.TarjetaRecibido.Name = "TarjetaRecibido"
        '
        'TitDiferencia
        '
        Me.TitDiferencia.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitDiferencia.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitDiferencia.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitDiferencia.Margin = New System.Windows.Forms.Padding(0)
        Me.TitDiferencia.Text = "Total Molino - Total Campaña:"
        Me.TitDiferencia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitDiferencia.Name = "TitDiferencia"
        '
        'LblDiferencia
        '
        Me.LblDiferencia.AutoSize = True
        Me.LblDiferencia.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblDiferencia.Font = New System.Drawing.Font("Verdana", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblDiferencia.ForeColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LblDiferencia.Margin = New System.Windows.Forms.Padding(0)
        Me.LblDiferencia.Text = "0"
        Me.LblDiferencia.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblDiferencia.Name = "LblDiferencia"
        '
        'TitPorcentaje
        '
        Me.TitPorcentaje.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitPorcentaje.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitPorcentaje.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitPorcentaje.Margin = New System.Windows.Forms.Padding(0)
        Me.TitPorcentaje.Text = "% ya distribuido:"
        Me.TitPorcentaje.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitPorcentaje.Name = "TitPorcentaje"
        '
        'LblPorcentaje
        '
        Me.LblPorcentaje.AutoSize = True
        Me.LblPorcentaje.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblPorcentaje.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblPorcentaje.ForeColor = System.Drawing.Color.Black
        Me.LblPorcentaje.Margin = New System.Windows.Forms.Padding(0)
        Me.LblPorcentaje.Text = "0"
        Me.LblPorcentaje.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblPorcentaje.Name = "LblPorcentaje"
        '
        'TitExceso
        '
        Me.TitExceso.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitExceso.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitExceso.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitExceso.Margin = New System.Windows.Forms.Padding(0)
        Me.TitExceso.Text = "Raciones con más distribuido:"
        Me.TitExceso.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitExceso.Name = "TitExceso"
        '
        'LblExceso
        '
        Me.LblExceso.AutoSize = True
        Me.LblExceso.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblExceso.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblExceso.ForeColor = System.Drawing.Color.Black
        Me.LblExceso.Margin = New System.Windows.Forms.Padding(0)
        Me.LblExceso.Text = "0"
        Me.LblExceso.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblExceso.Name = "LblExceso"
        '
        'TablaDiferencia
        '
        Me.TablaDiferencia.ColumnCount = 2
        Me.TablaDiferencia.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaDiferencia.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TablaDiferencia.Controls.Add(Me.TitDiferencia, 0, 0)
        Me.TablaDiferencia.Controls.Add(Me.LblDiferencia, 1, 0)
        Me.TablaDiferencia.Controls.Add(Me.TitPorcentaje, 0, 1)
        Me.TablaDiferencia.Controls.Add(Me.LblPorcentaje, 1, 1)
        Me.TablaDiferencia.Controls.Add(Me.TitExceso, 0, 2)
        Me.TablaDiferencia.Controls.Add(Me.LblExceso, 1, 2)
        Me.TablaDiferencia.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TablaDiferencia.Padding = New System.Windows.Forms.Padding(8, 0, 8, 2)
        Me.TablaDiferencia.RowCount = 4
        Me.TablaDiferencia.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30.0!))
        Me.TablaDiferencia.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaDiferencia.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaDiferencia.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaDiferencia.Name = "TablaDiferencia"
        '
        'TituloDiferencia
        '
        Me.TituloDiferencia.Dock = System.Windows.Forms.DockStyle.Top
        Me.TituloDiferencia.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TituloDiferencia.ForeColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.TituloDiferencia.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        Me.TituloDiferencia.Size = New System.Drawing.Size(280, 24)
        Me.TituloDiferencia.Text = "DIFERENCIA"
        Me.TituloDiferencia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TituloDiferencia.Name = "TituloDiferencia"
        '
        'FranjaDiferencia
        '
        Me.FranjaDiferencia.BackColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.FranjaDiferencia.Dock = System.Windows.Forms.DockStyle.Top
        Me.FranjaDiferencia.Size = New System.Drawing.Size(280, 4)
        Me.FranjaDiferencia.Name = "FranjaDiferencia"
        '
        'TarjetaDiferencia
        '
        Me.TarjetaDiferencia.Controls.Add(Me.TablaDiferencia)
        Me.TarjetaDiferencia.Controls.Add(Me.TituloDiferencia)
        Me.TarjetaDiferencia.Controls.Add(Me.FranjaDiferencia)
        Me.TarjetaDiferencia.BackColor = System.Drawing.Color.White
        Me.TarjetaDiferencia.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TarjetaDiferencia.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TarjetaDiferencia.Margin = New System.Windows.Forms.Padding(4)
        Me.TarjetaDiferencia.Name = "TarjetaDiferencia"
        '
        'TablaTarjetas
        '
        Me.TablaTarjetas.ColumnCount = 3
        Me.TablaTarjetas.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33!))
        Me.TablaTarjetas.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33!))
        Me.TablaTarjetas.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33!))
        Me.TablaTarjetas.Controls.Add(Me.TarjetaDistribuido, 0, 0)
        Me.TablaTarjetas.Controls.Add(Me.TarjetaRecibido, 1, 0)
        Me.TablaTarjetas.Controls.Add(Me.TarjetaDiferencia, 2, 0)
        Me.TablaTarjetas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TablaTarjetas.Padding = New System.Windows.Forms.Padding(6, 0, 6, 4)
        Me.TablaTarjetas.RowCount = 1
        Me.TablaTarjetas.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaTarjetas.TabIndex = 1
        Me.TablaTarjetas.Name = "TablaTarjetas"
        '
        'LblNota
        '
        Me.LblNota.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.LblNota.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblNota.ForeColor = System.Drawing.Color.Black
        Me.LblNota.Padding = New System.Windows.Forms.Padding(10, 0, 0, 0)
        Me.LblNota.Size = New System.Drawing.Size(1284, 26)
        Me.LblNota.Text = "Total Campaña = alimento distribuido a los cerdos.   Total Molino = alimento que el plantel recepcionó del molino.   Diferencia = Total Molino - Total Campaña."
        Me.LblNota.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.LblNota.Name = "LblNota"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.TablaTarjetas)
        Me.Panel2.Controls.Add(Me.LblNota)
        Me.Panel2.Controls.Add(Me.PanelEncabezado)
        Me.Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Size = New System.Drawing.Size(1284, 202)
        Me.Panel2.TabIndex = 0
        Me.Panel2.Name = "Panel2"
        '
        'DtgListadoConsumoALimento
        '
        Me.DtgListadoConsumoALimento.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DtgListadoConsumoALimento.TabIndex = 0
        Me.DtgListadoConsumoALimento.Name = "DtgListadoConsumoALimento"
        '
        'LblTituloRacion
        '
        Me.LblTituloRacion.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.LblTituloRacion.Dock = System.Windows.Forms.DockStyle.Top
        Me.LblTituloRacion.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTituloRacion.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.LblTituloRacion.Padding = New System.Windows.Forms.Padding(8, 0, 0, 0)
        Me.LblTituloRacion.Size = New System.Drawing.Size(600, 28)
        Me.LblTituloRacion.Text = "POR RACIÓN (KG)"
        Me.LblTituloRacion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.LblTituloRacion.Name = "LblTituloRacion"
        '
        'DtgListado
        '
        Me.DtgListado.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DtgListado.TabIndex = 0
        Me.DtgListado.Name = "DtgListado"
        '
        'LblTituloGalpon
        '
        Me.LblTituloGalpon.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.LblTituloGalpon.Dock = System.Windows.Forms.DockStyle.Top
        Me.LblTituloGalpon.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTituloGalpon.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.LblTituloGalpon.Padding = New System.Windows.Forms.Padding(8, 0, 0, 0)
        Me.LblTituloGalpon.Size = New System.Drawing.Size(600, 28)
        Me.LblTituloGalpon.Text = "POR GALPÓN (TN)  -  abre el [+] para ver sus raciones"
        Me.LblTituloGalpon.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.LblTituloGalpon.Name = "LblTituloGalpon"
        '
        'Division
        '
        Me.Division.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Division.Size = New System.Drawing.Size(1284, 461)
        Me.Division.Panel1.Controls.Add(Me.DtgListadoConsumoALimento)
        Me.Division.Panel1.Controls.Add(Me.LblTituloRacion)
        Me.Division.Panel2.Controls.Add(Me.DtgListado)
        Me.Division.Panel2.Controls.Add(Me.LblTituloGalpon)
        Me.Division.SplitterDistance = 740
        Me.Division.SplitterWidth = 6
        Me.Division.TabIndex = 1
        Me.Division.Name = "Division"
        '
        'Ptbx_Cargando
        '
        Me.Ptbx_Cargando.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Ptbx_Cargando.Image = Global.Formularios.My.Resources.Resources.loader
        Me.Ptbx_Cargando.Location = New System.Drawing.Point(621, 390)
        Me.Ptbx_Cargando.Size = New System.Drawing.Size(43, 37)
        Me.Ptbx_Cargando.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.Ptbx_Cargando.TabStop = False
        Me.Ptbx_Cargando.Visible = False
        Me.Ptbx_Cargando.Name = "Ptbx_Cargando"
        '
        'BackgroundWorker1
        '
        '
        'Ayuda
        '
        Me.Ayuda.AutoPopDelay = 20000
        Me.Ayuda.InitialDelay = 250
        Me.Ayuda.ReshowDelay = 100
        '
        'FrmReporteAlimentoEngorde
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1284, 701)
        Me.Controls.Add(Me.Ptbx_Cargando)
        Me.Controls.Add(Me.Division)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.ToolStrip1)
        Me.MinimizeBox = False
        Me.Name = "FrmReporteAlimentoEngorde"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "REPORTE DE ALIMENTO DISTRIBUIDO A LOS CERDOS"
        Me.Division.Panel1.ResumeLayout(False)
        Me.Division.Panel2.ResumeLayout(False)
        CType(Me.CmbCampanias, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DtgListadoConsumoALimento, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DtgListado, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Division, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Ptbx_Cargando, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.GrupoFiltros.ResumeLayout(False)
        Me.GrupoFiltros.PerformLayout()
        Me.PanelAyuda.ResumeLayout(False)
        Me.PanelAyuda.PerformLayout()
        Me.PanelEncabezado.ResumeLayout(False)
        Me.PanelEncabezado.PerformLayout()
        Me.TablaDistribuido.ResumeLayout(False)
        Me.TablaDistribuido.PerformLayout()
        Me.TarjetaDistribuido.ResumeLayout(False)
        Me.TarjetaDistribuido.PerformLayout()
        Me.TablaRecibido.ResumeLayout(False)
        Me.TablaRecibido.PerformLayout()
        Me.TarjetaRecibido.ResumeLayout(False)
        Me.TarjetaRecibido.PerformLayout()
        Me.TablaDiferencia.ResumeLayout(False)
        Me.TablaDiferencia.PerformLayout()
        Me.TarjetaDiferencia.ResumeLayout(False)
        Me.TarjetaDiferencia.PerformLayout()
        Me.TablaTarjetas.ResumeLayout(False)
        Me.TablaTarjetas.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Division.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents BtnExportarRaciones As System.Windows.Forms.ToolStripButton
    Friend WithEvents BtnExportar As System.Windows.Forms.ToolStripButton
    Friend WithEvents btnSalir As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStrip1 As System.Windows.Forms.ToolStrip
    Friend WithEvents LblPlantel As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents CmbCampanias As Infragistics.Win.UltraWinGrid.UltraCombo
    Friend WithEvents GrupoFiltros As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents BtnConsulta As System.Windows.Forms.Button
    Friend WithEvents PanelAyuda As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents PanelEncabezado As System.Windows.Forms.Panel
    Friend WithEvents TitDistribuido As System.Windows.Forms.Label
    Friend WithEvents LblDistribuido As System.Windows.Forms.Label
    Friend WithEvents TitToneladas As System.Windows.Forms.Label
    Friend WithEvents LblToneladas As System.Windows.Forms.Label
    Friend WithEvents TitGalpones As System.Windows.Forms.Label
    Friend WithEvents LblGalpones As System.Windows.Forms.Label
    Friend WithEvents TablaDistribuido As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents TituloDistribuido As System.Windows.Forms.Label
    Friend WithEvents FranjaDistribuido As System.Windows.Forms.Panel
    Friend WithEvents TarjetaDistribuido As System.Windows.Forms.Panel
    Friend WithEvents TitRecibido As System.Windows.Forms.Label
    Friend WithEvents LblRecibido As System.Windows.Forms.Label
    Friend WithEvents TitRecibidoTn As System.Windows.Forms.Label
    Friend WithEvents LblRecibidoTn As System.Windows.Forms.Label
    Friend WithEvents TitExterna As System.Windows.Forms.Label
    Friend WithEvents LblExterna As System.Windows.Forms.Label
    Friend WithEvents TablaRecibido As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents TituloRecibido As System.Windows.Forms.Label
    Friend WithEvents FranjaRecibido As System.Windows.Forms.Panel
    Friend WithEvents TarjetaRecibido As System.Windows.Forms.Panel
    Friend WithEvents TitDiferencia As System.Windows.Forms.Label
    Friend WithEvents LblDiferencia As System.Windows.Forms.Label
    Friend WithEvents TitPorcentaje As System.Windows.Forms.Label
    Friend WithEvents LblPorcentaje As System.Windows.Forms.Label
    Friend WithEvents TitExceso As System.Windows.Forms.Label
    Friend WithEvents LblExceso As System.Windows.Forms.Label
    Friend WithEvents TablaDiferencia As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents TituloDiferencia As System.Windows.Forms.Label
    Friend WithEvents FranjaDiferencia As System.Windows.Forms.Panel
    Friend WithEvents TarjetaDiferencia As System.Windows.Forms.Panel
    Friend WithEvents TablaTarjetas As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents LblNota As System.Windows.Forms.Label
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents DtgListadoConsumoALimento As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents LblTituloRacion As System.Windows.Forms.Label
    Friend WithEvents DtgListado As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents LblTituloGalpon As System.Windows.Forms.Label
    Friend WithEvents Division As System.Windows.Forms.SplitContainer
    Friend WithEvents Ptbx_Cargando As System.Windows.Forms.PictureBox
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents Ayuda As System.Windows.Forms.ToolTip
End Class
