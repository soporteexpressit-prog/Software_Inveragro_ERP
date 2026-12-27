<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmReporteConsumoDiario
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
        Me.BtnExportar = New System.Windows.Forms.ToolStripButton()
        Me.BtnExportarEntregas = New System.Windows.Forms.ToolStripButton()
        Me.btnSalir = New System.Windows.Forms.ToolStripButton()
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.LblPlantel = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.CmbCampanias = New Infragistics.Win.UltraWinGrid.UltraCombo()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.cmbGalpon = New Infragistics.Win.UltraWinGrid.UltraCombo()
        Me.BtnBuscar = New System.Windows.Forms.Button()
        Me.GrupoFiltros = New System.Windows.Forms.FlowLayoutPanel()
        Me.BtnConsulta = New System.Windows.Forms.Button()
        Me.PanelAyuda = New System.Windows.Forms.FlowLayoutPanel()
        Me.PanelEncabezado = New System.Windows.Forms.Panel()
        Me.TitEntregado = New System.Windows.Forms.Label()
        Me.LblEntregado = New System.Windows.Forms.Label()
        Me.TitRepartido = New System.Windows.Forms.Label()
        Me.LblRepartido = New System.Windows.Forms.Label()
        Me.TitPendiente = New System.Windows.Forms.Label()
        Me.LblPendiente = New System.Windows.Forms.Label()
        Me.TablaEntregado = New System.Windows.Forms.TableLayoutPanel()
        Me.TituloEntregado = New System.Windows.Forms.Label()
        Me.FranjaEntregado = New System.Windows.Forms.Panel()
        Me.TarjetaEntregado = New System.Windows.Forms.Panel()
        Me.TitReal = New System.Windows.Forms.Label()
        Me.LblReal = New System.Windows.Forms.Label()
        Me.TitNormativo = New System.Windows.Forms.Label()
        Me.LblNormativo = New System.Windows.Forms.Label()
        Me.TitDiferencia = New System.Windows.Forms.Label()
        Me.LblDiferencia = New System.Windows.Forms.Label()
        Me.TablaAcumulado = New System.Windows.Forms.TableLayoutPanel()
        Me.TituloAcumulado = New System.Windows.Forms.Label()
        Me.FranjaAcumulado = New System.Windows.Forms.Panel()
        Me.TarjetaAcumulado = New System.Windows.Forms.Panel()
        Me.TitCumplen = New System.Windows.Forms.Label()
        Me.LblCumplen = New System.Windows.Forms.Label()
        Me.TitDebajo = New System.Windows.Forms.Label()
        Me.LblDebajo = New System.Windows.Forms.Label()
        Me.TitEncima = New System.Windows.Forms.Label()
        Me.LblEncima = New System.Windows.Forms.Label()
        Me.TablaCumplimiento = New System.Windows.Forms.TableLayoutPanel()
        Me.TituloCumplimiento = New System.Windows.Forms.Label()
        Me.FranjaCumplimiento = New System.Windows.Forms.Panel()
        Me.TarjetaCumplimiento = New System.Windows.Forms.Panel()
        Me.TablaTarjetas = New System.Windows.Forms.TableLayoutPanel()
        Me.LblNota = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.dtgListado = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.LblTituloDias = New System.Windows.Forms.Label()
        Me.DtgEntregas = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.LblTituloEntregas = New System.Windows.Forms.Label()
        Me.Division = New System.Windows.Forms.SplitContainer()
        Me.Ptbx_Cargando = New System.Windows.Forms.PictureBox()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.Ayuda = New System.Windows.Forms.ToolTip(Me.components)
        Me.ToolStrip1.SuspendLayout()
        Me.GrupoFiltros.SuspendLayout()
        Me.PanelAyuda.SuspendLayout()
        Me.PanelEncabezado.SuspendLayout()
        Me.TablaEntregado.SuspendLayout()
        Me.TarjetaEntregado.SuspendLayout()
        Me.TablaAcumulado.SuspendLayout()
        Me.TarjetaAcumulado.SuspendLayout()
        Me.TablaCumplimiento.SuspendLayout()
        Me.TarjetaCumplimiento.SuspendLayout()
        Me.TablaTarjetas.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.CmbCampanias, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cmbGalpon, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtgListado, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DtgEntregas, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Division, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Ptbx_Cargando, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Division.Panel1.SuspendLayout()
        Me.Division.Panel2.SuspendLayout()
        Me.Division.SuspendLayout()
        Me.SuspendLayout()
        '
        'BtnExportar
        '
        Me.BtnExportar.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnExportar.ForeColor = System.Drawing.Color.White
        Me.BtnExportar.Image = Global.Formularios.My.Resources.Resources.exportar2
        Me.BtnExportar.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.BtnExportar.Margin = New System.Windows.Forms.Padding(5)
        Me.BtnExportar.Padding = New System.Windows.Forms.Padding(2)
        Me.BtnExportar.Text = "Exportar Consumo"
        Me.BtnExportar.Name = "BtnExportar"
        '
        'BtnExportarEntregas
        '
        Me.BtnExportarEntregas.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnExportarEntregas.ForeColor = System.Drawing.Color.White
        Me.BtnExportarEntregas.Image = Global.Formularios.My.Resources.Resources.exportar2
        Me.BtnExportarEntregas.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.BtnExportarEntregas.Margin = New System.Windows.Forms.Padding(5)
        Me.BtnExportarEntregas.Padding = New System.Windows.Forms.Padding(2)
        Me.BtnExportarEntregas.Text = "Exportar Entregas"
        Me.BtnExportarEntregas.Name = "BtnExportarEntregas"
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
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BtnExportar, Me.BtnExportarEntregas, Me.btnSalir})
        Me.ToolStrip1.Size = New System.Drawing.Size(1284, 38)
        Me.ToolStrip1.TabIndex = 9
        Me.ToolStrip1.Name = "ToolStrip1"
        '
        'LblPlantel
        '
        Me.LblPlantel.AutoSize = True
        Me.LblPlantel.Font = New System.Drawing.Font("Verdana", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblPlantel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LblPlantel.Margin = New System.Windows.Forms.Padding(14, 15, 8, 0)
        Me.LblPlantel.Text = "-"
        Me.LblPlantel.Name = "LblPlantel"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label2.Margin = New System.Windows.Forms.Padding(12, 19, 3, 0)
        Me.Label2.Text = "Campaña :"
        Me.Label2.Name = "Label2"
        '
        'CmbCampanias
        '
        Me.CmbCampanias.DropDownStyle = Infragistics.Win.UltraWinGrid.UltraComboStyle.DropDownList
        Me.CmbCampanias.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmbCampanias.Margin = New System.Windows.Forms.Padding(0, 15, 0, 0)
        Me.CmbCampanias.Size = New System.Drawing.Size(170, 24)
        Me.CmbCampanias.TabIndex = 0
        Me.CmbCampanias.Name = "CmbCampanias"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label1.Margin = New System.Windows.Forms.Padding(12, 19, 3, 0)
        Me.Label1.Text = "Galpón :"
        Me.Label1.Name = "Label1"
        '
        'cmbGalpon
        '
        Me.cmbGalpon.DropDownStyle = Infragistics.Win.UltraWinGrid.UltraComboStyle.DropDownList
        Me.cmbGalpon.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbGalpon.Margin = New System.Windows.Forms.Padding(0, 15, 0, 0)
        Me.cmbGalpon.Size = New System.Drawing.Size(140, 24)
        Me.cmbGalpon.TabIndex = 2
        Me.cmbGalpon.Name = "cmbGalpon"
        '
        'BtnBuscar
        '
        Me.BtnBuscar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnBuscar.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnBuscar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.BtnBuscar.Image = Global.Formularios.My.Resources.Resources.buscar16px
        Me.BtnBuscar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.BtnBuscar.Margin = New System.Windows.Forms.Padding(14, 8, 0, 0)
        Me.BtnBuscar.Padding = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.BtnBuscar.Size = New System.Drawing.Size(96, 36)
        Me.BtnBuscar.TabIndex = 5
        Me.BtnBuscar.Text = "Buscar"
        Me.BtnBuscar.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.BtnBuscar.UseVisualStyleBackColor = True
        Me.BtnBuscar.Name = "BtnBuscar"
        '
        'GrupoFiltros
        '
        Me.GrupoFiltros.Controls.Add(Me.LblPlantel)
        Me.GrupoFiltros.Controls.Add(Me.Label2)
        Me.GrupoFiltros.Controls.Add(Me.CmbCampanias)
        Me.GrupoFiltros.Controls.Add(Me.Label1)
        Me.GrupoFiltros.Controls.Add(Me.cmbGalpon)
        Me.GrupoFiltros.Controls.Add(Me.BtnBuscar)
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
        'TitEntregado
        '
        Me.TitEntregado.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitEntregado.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitEntregado.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitEntregado.Margin = New System.Windows.Forms.Padding(0)
        Me.TitEntregado.Text = "Total entregado:"
        Me.TitEntregado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitEntregado.Name = "TitEntregado"
        '
        'LblEntregado
        '
        Me.LblEntregado.AutoSize = True
        Me.LblEntregado.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblEntregado.Font = New System.Drawing.Font("Verdana", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblEntregado.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.LblEntregado.Margin = New System.Windows.Forms.Padding(0)
        Me.LblEntregado.Text = "0"
        Me.LblEntregado.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblEntregado.Name = "LblEntregado"
        '
        'TitRepartido
        '
        Me.TitRepartido.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitRepartido.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitRepartido.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitRepartido.Margin = New System.Windows.Forms.Padding(0)
        Me.TitRepartido.Text = "Ya repartido por días:"
        Me.TitRepartido.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitRepartido.Name = "TitRepartido"
        '
        'LblRepartido
        '
        Me.LblRepartido.AutoSize = True
        Me.LblRepartido.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblRepartido.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblRepartido.ForeColor = System.Drawing.Color.Black
        Me.LblRepartido.Margin = New System.Windows.Forms.Padding(0)
        Me.LblRepartido.Text = "0"
        Me.LblRepartido.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblRepartido.Name = "LblRepartido"
        '
        'TitPendiente
        '
        Me.TitPendiente.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitPendiente.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitPendiente.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitPendiente.Margin = New System.Windows.Forms.Padding(0)
        Me.TitPendiente.Text = "Última entrega, sin repartir:"
        Me.TitPendiente.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitPendiente.Name = "TitPendiente"
        '
        'LblPendiente
        '
        Me.LblPendiente.AutoSize = True
        Me.LblPendiente.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblPendiente.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblPendiente.ForeColor = System.Drawing.Color.Black
        Me.LblPendiente.Margin = New System.Windows.Forms.Padding(0)
        Me.LblPendiente.Text = "0"
        Me.LblPendiente.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblPendiente.Name = "LblPendiente"
        '
        'TablaEntregado
        '
        Me.TablaEntregado.ColumnCount = 2
        Me.TablaEntregado.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaEntregado.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TablaEntregado.Controls.Add(Me.TitEntregado, 0, 0)
        Me.TablaEntregado.Controls.Add(Me.LblEntregado, 1, 0)
        Me.TablaEntregado.Controls.Add(Me.TitRepartido, 0, 1)
        Me.TablaEntregado.Controls.Add(Me.LblRepartido, 1, 1)
        Me.TablaEntregado.Controls.Add(Me.TitPendiente, 0, 2)
        Me.TablaEntregado.Controls.Add(Me.LblPendiente, 1, 2)
        Me.TablaEntregado.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TablaEntregado.Padding = New System.Windows.Forms.Padding(8, 0, 8, 2)
        Me.TablaEntregado.RowCount = 4
        Me.TablaEntregado.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30.0!))
        Me.TablaEntregado.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaEntregado.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaEntregado.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaEntregado.Name = "TablaEntregado"
        '
        'TituloEntregado
        '
        Me.TituloEntregado.Dock = System.Windows.Forms.DockStyle.Top
        Me.TituloEntregado.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TituloEntregado.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TituloEntregado.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        Me.TituloEntregado.Size = New System.Drawing.Size(280, 24)
        Me.TituloEntregado.Text = "ALIMENTO ENTREGADO AL GALPÓN"
        Me.TituloEntregado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TituloEntregado.Name = "TituloEntregado"
        '
        'FranjaEntregado
        '
        Me.FranjaEntregado.BackColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.FranjaEntregado.Dock = System.Windows.Forms.DockStyle.Top
        Me.FranjaEntregado.Size = New System.Drawing.Size(280, 4)
        Me.FranjaEntregado.Name = "FranjaEntregado"
        '
        'TarjetaEntregado
        '
        Me.TarjetaEntregado.Controls.Add(Me.TablaEntregado)
        Me.TarjetaEntregado.Controls.Add(Me.TituloEntregado)
        Me.TarjetaEntregado.Controls.Add(Me.FranjaEntregado)
        Me.TarjetaEntregado.BackColor = System.Drawing.Color.White
        Me.TarjetaEntregado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TarjetaEntregado.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TarjetaEntregado.Margin = New System.Windows.Forms.Padding(4)
        Me.TarjetaEntregado.Name = "TarjetaEntregado"
        '
        'TitReal
        '
        Me.TitReal.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitReal.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitReal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitReal.Margin = New System.Windows.Forms.Padding(0)
        Me.TitReal.Text = "Real:"
        Me.TitReal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitReal.Name = "TitReal"
        '
        'LblReal
        '
        Me.LblReal.AutoSize = True
        Me.LblReal.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblReal.Font = New System.Drawing.Font("Verdana", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblReal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.LblReal.Margin = New System.Windows.Forms.Padding(0)
        Me.LblReal.Text = "0"
        Me.LblReal.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblReal.Name = "LblReal"
        '
        'TitNormativo
        '
        Me.TitNormativo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitNormativo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitNormativo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitNormativo.Margin = New System.Windows.Forms.Padding(0)
        Me.TitNormativo.Text = "Normativo:"
        Me.TitNormativo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitNormativo.Name = "TitNormativo"
        '
        'LblNormativo
        '
        Me.LblNormativo.AutoSize = True
        Me.LblNormativo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblNormativo.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblNormativo.ForeColor = System.Drawing.Color.Black
        Me.LblNormativo.Margin = New System.Windows.Forms.Padding(0)
        Me.LblNormativo.Text = "0"
        Me.LblNormativo.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblNormativo.Name = "LblNormativo"
        '
        'TitDiferencia
        '
        Me.TitDiferencia.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitDiferencia.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitDiferencia.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitDiferencia.Margin = New System.Windows.Forms.Padding(0)
        Me.TitDiferencia.Text = "Real contra normativo:"
        Me.TitDiferencia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitDiferencia.Name = "TitDiferencia"
        '
        'LblDiferencia
        '
        Me.LblDiferencia.AutoSize = True
        Me.LblDiferencia.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblDiferencia.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblDiferencia.ForeColor = System.Drawing.Color.Black
        Me.LblDiferencia.Margin = New System.Windows.Forms.Padding(0)
        Me.LblDiferencia.Text = "0"
        Me.LblDiferencia.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblDiferencia.Name = "LblDiferencia"
        '
        'TablaAcumulado
        '
        Me.TablaAcumulado.ColumnCount = 2
        Me.TablaAcumulado.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaAcumulado.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TablaAcumulado.Controls.Add(Me.TitReal, 0, 0)
        Me.TablaAcumulado.Controls.Add(Me.LblReal, 1, 0)
        Me.TablaAcumulado.Controls.Add(Me.TitNormativo, 0, 1)
        Me.TablaAcumulado.Controls.Add(Me.LblNormativo, 1, 1)
        Me.TablaAcumulado.Controls.Add(Me.TitDiferencia, 0, 2)
        Me.TablaAcumulado.Controls.Add(Me.LblDiferencia, 1, 2)
        Me.TablaAcumulado.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TablaAcumulado.Padding = New System.Windows.Forms.Padding(8, 0, 8, 2)
        Me.TablaAcumulado.RowCount = 4
        Me.TablaAcumulado.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30.0!))
        Me.TablaAcumulado.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaAcumulado.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaAcumulado.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaAcumulado.Name = "TablaAcumulado"
        '
        'TituloAcumulado
        '
        Me.TituloAcumulado.Dock = System.Windows.Forms.DockStyle.Top
        Me.TituloAcumulado.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TituloAcumulado.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.TituloAcumulado.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        Me.TituloAcumulado.Size = New System.Drawing.Size(280, 24)
        Me.TituloAcumulado.Text = "ACUMULADO POR CERDO"
        Me.TituloAcumulado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TituloAcumulado.Name = "TituloAcumulado"
        '
        'FranjaAcumulado
        '
        Me.FranjaAcumulado.BackColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.FranjaAcumulado.Dock = System.Windows.Forms.DockStyle.Top
        Me.FranjaAcumulado.Size = New System.Drawing.Size(280, 4)
        Me.FranjaAcumulado.Name = "FranjaAcumulado"
        '
        'TarjetaAcumulado
        '
        Me.TarjetaAcumulado.Controls.Add(Me.TablaAcumulado)
        Me.TarjetaAcumulado.Controls.Add(Me.TituloAcumulado)
        Me.TarjetaAcumulado.Controls.Add(Me.FranjaAcumulado)
        Me.TarjetaAcumulado.BackColor = System.Drawing.Color.White
        Me.TarjetaAcumulado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TarjetaAcumulado.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TarjetaAcumulado.Margin = New System.Windows.Forms.Padding(4)
        Me.TarjetaAcumulado.Name = "TarjetaAcumulado"
        '
        'TitCumplen
        '
        Me.TitCumplen.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitCumplen.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitCumplen.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitCumplen.Margin = New System.Windows.Forms.Padding(0)
        Me.TitCumplen.Text = "Días que cumplen:"
        Me.TitCumplen.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitCumplen.Name = "TitCumplen"
        '
        'LblCumplen
        '
        Me.LblCumplen.AutoSize = True
        Me.LblCumplen.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblCumplen.Font = New System.Drawing.Font("Verdana", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblCumplen.ForeColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LblCumplen.Margin = New System.Windows.Forms.Padding(0)
        Me.LblCumplen.Text = "0"
        Me.LblCumplen.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblCumplen.Name = "LblCumplen"
        '
        'TitDebajo
        '
        Me.TitDebajo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitDebajo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitDebajo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitDebajo.Margin = New System.Windows.Forms.Padding(0)
        Me.TitDebajo.Text = "Días por debajo:"
        Me.TitDebajo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitDebajo.Name = "TitDebajo"
        '
        'LblDebajo
        '
        Me.LblDebajo.AutoSize = True
        Me.LblDebajo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblDebajo.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblDebajo.ForeColor = System.Drawing.Color.Black
        Me.LblDebajo.Margin = New System.Windows.Forms.Padding(0)
        Me.LblDebajo.Text = "0"
        Me.LblDebajo.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblDebajo.Name = "LblDebajo"
        '
        'TitEncima
        '
        Me.TitEncima.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitEncima.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitEncima.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitEncima.Margin = New System.Windows.Forms.Padding(0)
        Me.TitEncima.Text = "Días por encima:"
        Me.TitEncima.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitEncima.Name = "TitEncima"
        '
        'LblEncima
        '
        Me.LblEncima.AutoSize = True
        Me.LblEncima.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblEncima.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblEncima.ForeColor = System.Drawing.Color.Black
        Me.LblEncima.Margin = New System.Windows.Forms.Padding(0)
        Me.LblEncima.Text = "0"
        Me.LblEncima.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblEncima.Name = "LblEncima"
        '
        'TablaCumplimiento
        '
        Me.TablaCumplimiento.ColumnCount = 2
        Me.TablaCumplimiento.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaCumplimiento.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TablaCumplimiento.Controls.Add(Me.TitCumplen, 0, 0)
        Me.TablaCumplimiento.Controls.Add(Me.LblCumplen, 1, 0)
        Me.TablaCumplimiento.Controls.Add(Me.TitDebajo, 0, 1)
        Me.TablaCumplimiento.Controls.Add(Me.LblDebajo, 1, 1)
        Me.TablaCumplimiento.Controls.Add(Me.TitEncima, 0, 2)
        Me.TablaCumplimiento.Controls.Add(Me.LblEncima, 1, 2)
        Me.TablaCumplimiento.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TablaCumplimiento.Padding = New System.Windows.Forms.Padding(8, 0, 8, 2)
        Me.TablaCumplimiento.RowCount = 4
        Me.TablaCumplimiento.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30.0!))
        Me.TablaCumplimiento.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaCumplimiento.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaCumplimiento.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaCumplimiento.Name = "TablaCumplimiento"
        '
        'TituloCumplimiento
        '
        Me.TituloCumplimiento.Dock = System.Windows.Forms.DockStyle.Top
        Me.TituloCumplimiento.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TituloCumplimiento.ForeColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.TituloCumplimiento.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        Me.TituloCumplimiento.Size = New System.Drawing.Size(280, 24)
        Me.TituloCumplimiento.Text = "CUMPLIMIENTO POR DÍA  (holgura ± 10 %)"
        Me.TituloCumplimiento.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TituloCumplimiento.Name = "TituloCumplimiento"
        '
        'FranjaCumplimiento
        '
        Me.FranjaCumplimiento.BackColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.FranjaCumplimiento.Dock = System.Windows.Forms.DockStyle.Top
        Me.FranjaCumplimiento.Size = New System.Drawing.Size(280, 4)
        Me.FranjaCumplimiento.Name = "FranjaCumplimiento"
        '
        'TarjetaCumplimiento
        '
        Me.TarjetaCumplimiento.Controls.Add(Me.TablaCumplimiento)
        Me.TarjetaCumplimiento.Controls.Add(Me.TituloCumplimiento)
        Me.TarjetaCumplimiento.Controls.Add(Me.FranjaCumplimiento)
        Me.TarjetaCumplimiento.BackColor = System.Drawing.Color.White
        Me.TarjetaCumplimiento.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TarjetaCumplimiento.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TarjetaCumplimiento.Margin = New System.Windows.Forms.Padding(4)
        Me.TarjetaCumplimiento.Name = "TarjetaCumplimiento"
        '
        'TablaTarjetas
        '
        Me.TablaTarjetas.ColumnCount = 3
        Me.TablaTarjetas.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33!))
        Me.TablaTarjetas.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33!))
        Me.TablaTarjetas.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33!))
        Me.TablaTarjetas.Controls.Add(Me.TarjetaEntregado, 0, 0)
        Me.TablaTarjetas.Controls.Add(Me.TarjetaAcumulado, 1, 0)
        Me.TablaTarjetas.Controls.Add(Me.TarjetaCumplimiento, 2, 0)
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
        Me.LblNota.Text = "-"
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
        'dtgListado
        '
        Me.dtgListado.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dtgListado.TabIndex = 0
        Me.dtgListado.Name = "dtgListado"
        '
        'LblTituloDias
        '
        Me.LblTituloDias.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.LblTituloDias.Dock = System.Windows.Forms.DockStyle.Top
        Me.LblTituloDias.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTituloDias.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.LblTituloDias.Padding = New System.Windows.Forms.Padding(8, 0, 0, 0)
        Me.LblTituloDias.Size = New System.Drawing.Size(600, 28)
        Me.LblTituloDias.Text = "CONSUMO DE UN CERDO POR DÍA"
        Me.LblTituloDias.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.LblTituloDias.Name = "LblTituloDias"
        '
        'DtgEntregas
        '
        Me.DtgEntregas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DtgEntregas.TabIndex = 0
        Me.DtgEntregas.Name = "DtgEntregas"
        '
        'LblTituloEntregas
        '
        Me.LblTituloEntregas.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.LblTituloEntregas.Dock = System.Windows.Forms.DockStyle.Top
        Me.LblTituloEntregas.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTituloEntregas.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.LblTituloEntregas.Padding = New System.Windows.Forms.Padding(8, 0, 0, 0)
        Me.LblTituloEntregas.Size = New System.Drawing.Size(600, 28)
        Me.LblTituloEntregas.Text = "ENTREGAS DE ALIMENTO AL GALPÓN"
        Me.LblTituloEntregas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.LblTituloEntregas.Name = "LblTituloEntregas"
        '
        'Division
        '
        Me.Division.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Division.Size = New System.Drawing.Size(1284, 461)
        Me.Division.Panel1.Controls.Add(Me.dtgListado)
        Me.Division.Panel1.Controls.Add(Me.LblTituloDias)
        Me.Division.Panel2.Controls.Add(Me.DtgEntregas)
        Me.Division.Panel2.Controls.Add(Me.LblTituloEntregas)
        Me.Division.SplitterDistance = 640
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
        'FrmReporteConsumoDiario
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1284, 701)
        Me.Controls.Add(Me.Ptbx_Cargando)
        Me.Controls.Add(Me.Division)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.ToolStrip1)
        Me.MinimizeBox = False
        Me.Name = "FrmReporteConsumoDiario"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "REPORTE DE CONSUMO DIARIO"
        Me.Division.Panel1.ResumeLayout(False)
        Me.Division.Panel2.ResumeLayout(False)
        CType(Me.CmbCampanias, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cmbGalpon, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtgListado, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DtgEntregas, System.ComponentModel.ISupportInitialize).EndInit()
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
        Me.TablaEntregado.ResumeLayout(False)
        Me.TablaEntregado.PerformLayout()
        Me.TarjetaEntregado.ResumeLayout(False)
        Me.TarjetaEntregado.PerformLayout()
        Me.TablaAcumulado.ResumeLayout(False)
        Me.TablaAcumulado.PerformLayout()
        Me.TarjetaAcumulado.ResumeLayout(False)
        Me.TarjetaAcumulado.PerformLayout()
        Me.TablaCumplimiento.ResumeLayout(False)
        Me.TablaCumplimiento.PerformLayout()
        Me.TarjetaCumplimiento.ResumeLayout(False)
        Me.TarjetaCumplimiento.PerformLayout()
        Me.TablaTarjetas.ResumeLayout(False)
        Me.TablaTarjetas.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Division.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents BtnExportar As System.Windows.Forms.ToolStripButton
    Friend WithEvents BtnExportarEntregas As System.Windows.Forms.ToolStripButton
    Friend WithEvents btnSalir As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStrip1 As System.Windows.Forms.ToolStrip
    Friend WithEvents LblPlantel As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents CmbCampanias As Infragistics.Win.UltraWinGrid.UltraCombo
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents cmbGalpon As Infragistics.Win.UltraWinGrid.UltraCombo
    Friend WithEvents BtnBuscar As System.Windows.Forms.Button
    Friend WithEvents GrupoFiltros As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents BtnConsulta As System.Windows.Forms.Button
    Friend WithEvents PanelAyuda As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents PanelEncabezado As System.Windows.Forms.Panel
    Friend WithEvents TitEntregado As System.Windows.Forms.Label
    Friend WithEvents LblEntregado As System.Windows.Forms.Label
    Friend WithEvents TitRepartido As System.Windows.Forms.Label
    Friend WithEvents LblRepartido As System.Windows.Forms.Label
    Friend WithEvents TitPendiente As System.Windows.Forms.Label
    Friend WithEvents LblPendiente As System.Windows.Forms.Label
    Friend WithEvents TablaEntregado As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents TituloEntregado As System.Windows.Forms.Label
    Friend WithEvents FranjaEntregado As System.Windows.Forms.Panel
    Friend WithEvents TarjetaEntregado As System.Windows.Forms.Panel
    Friend WithEvents TitReal As System.Windows.Forms.Label
    Friend WithEvents LblReal As System.Windows.Forms.Label
    Friend WithEvents TitNormativo As System.Windows.Forms.Label
    Friend WithEvents LblNormativo As System.Windows.Forms.Label
    Friend WithEvents TitDiferencia As System.Windows.Forms.Label
    Friend WithEvents LblDiferencia As System.Windows.Forms.Label
    Friend WithEvents TablaAcumulado As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents TituloAcumulado As System.Windows.Forms.Label
    Friend WithEvents FranjaAcumulado As System.Windows.Forms.Panel
    Friend WithEvents TarjetaAcumulado As System.Windows.Forms.Panel
    Friend WithEvents TitCumplen As System.Windows.Forms.Label
    Friend WithEvents LblCumplen As System.Windows.Forms.Label
    Friend WithEvents TitDebajo As System.Windows.Forms.Label
    Friend WithEvents LblDebajo As System.Windows.Forms.Label
    Friend WithEvents TitEncima As System.Windows.Forms.Label
    Friend WithEvents LblEncima As System.Windows.Forms.Label
    Friend WithEvents TablaCumplimiento As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents TituloCumplimiento As System.Windows.Forms.Label
    Friend WithEvents FranjaCumplimiento As System.Windows.Forms.Panel
    Friend WithEvents TarjetaCumplimiento As System.Windows.Forms.Panel
    Friend WithEvents TablaTarjetas As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents LblNota As System.Windows.Forms.Label
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents dtgListado As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents LblTituloDias As System.Windows.Forms.Label
    Friend WithEvents DtgEntregas As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents LblTituloEntregas As System.Windows.Forms.Label
    Friend WithEvents Division As System.Windows.Forms.SplitContainer
    Friend WithEvents Ptbx_Cargando As System.Windows.Forms.PictureBox
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents Ayuda As System.Windows.Forms.ToolTip
End Class
