<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmReporteCumplimientoPresupuesto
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
        Me.btnSalir = New System.Windows.Forms.ToolStripButton()
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.LblPlantel = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.CmbCampanias = New Infragistics.Win.UltraWinGrid.UltraCombo()
        Me.CbxOmitirGalpones = New System.Windows.Forms.CheckBox()
        Me.LblGalpon = New System.Windows.Forms.Label()
        Me.cmbGalpon = New Infragistics.Win.UltraWinGrid.UltraCombo()
        Me.GrupoGalpon = New System.Windows.Forms.FlowLayoutPanel()
        Me.BtnBuscar = New System.Windows.Forms.Button()
        Me.GrupoFiltros = New System.Windows.Forms.FlowLayoutPanel()
        Me.BtnConsulta = New System.Windows.Forms.Button()
        Me.PanelAyuda = New System.Windows.Forms.FlowLayoutPanel()
        Me.PanelEncabezado = New System.Windows.Forms.Panel()
        Me.TitConsumo = New System.Windows.Forms.Label()
        Me.LblConsumo = New System.Windows.Forms.Label()
        Me.TitConsumoTn = New System.Windows.Forms.Label()
        Me.LblConsumoTn = New System.Windows.Forms.Label()
        Me.TitCerdos = New System.Windows.Forms.Label()
        Me.LblCerdos = New System.Windows.Forms.Label()
        Me.TablaConsumo = New System.Windows.Forms.TableLayoutPanel()
        Me.TituloConsumo = New System.Windows.Forms.Label()
        Me.FranjaConsumo = New System.Windows.Forms.Panel()
        Me.TarjetaConsumo = New System.Windows.Forms.Panel()
        Me.TitReal = New System.Windows.Forms.Label()
        Me.LblReal = New System.Windows.Forms.Label()
        Me.TitDeseado = New System.Windows.Forms.Label()
        Me.LblDeseado = New System.Windows.Forms.Label()
        Me.TitDiferencia = New System.Windows.Forms.Label()
        Me.LblDiferencia = New System.Windows.Forms.Label()
        Me.TablaCabeza = New System.Windows.Forms.TableLayoutPanel()
        Me.TituloCabeza = New System.Windows.Forms.Label()
        Me.FranjaCabeza = New System.Windows.Forms.Panel()
        Me.TarjetaCabeza = New System.Windows.Forms.Panel()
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
        Me.Ptbx_Cargando = New System.Windows.Forms.PictureBox()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.Ayuda = New System.Windows.Forms.ToolTip(Me.components)
        Me.ToolStrip1.SuspendLayout()
        Me.GrupoGalpon.SuspendLayout()
        Me.GrupoFiltros.SuspendLayout()
        Me.PanelAyuda.SuspendLayout()
        Me.PanelEncabezado.SuspendLayout()
        Me.TablaConsumo.SuspendLayout()
        Me.TarjetaConsumo.SuspendLayout()
        Me.TablaCabeza.SuspendLayout()
        Me.TarjetaCabeza.SuspendLayout()
        Me.TablaCumplimiento.SuspendLayout()
        Me.TarjetaCumplimiento.SuspendLayout()
        Me.TablaTarjetas.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.CmbCampanias, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.cmbGalpon, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtgListado, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Ptbx_Cargando, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.BtnExportar.Text = "Exportar"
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
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BtnExportar, Me.btnSalir})
        Me.ToolStrip1.Size = New System.Drawing.Size(1184, 38)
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
        'CbxOmitirGalpones
        '
        Me.CbxOmitirGalpones.AutoSize = True
        Me.CbxOmitirGalpones.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CbxOmitirGalpones.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.CbxOmitirGalpones.Margin = New System.Windows.Forms.Padding(14, 18, 0, 0)
        Me.CbxOmitirGalpones.TabIndex = 1
        Me.CbxOmitirGalpones.Text = "Omitir Galpones"
        Me.CbxOmitirGalpones.UseVisualStyleBackColor = True
        Me.CbxOmitirGalpones.Name = "CbxOmitirGalpones"
        '
        'LblGalpon
        '
        Me.LblGalpon.AutoSize = True
        Me.LblGalpon.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblGalpon.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.LblGalpon.Margin = New System.Windows.Forms.Padding(12, 19, 3, 0)
        Me.LblGalpon.Text = "Galpón :"
        Me.LblGalpon.Name = "LblGalpon"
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
        'GrupoGalpon
        '
        Me.GrupoGalpon.Controls.Add(Me.LblGalpon)
        Me.GrupoGalpon.Controls.Add(Me.cmbGalpon)
        Me.GrupoGalpon.AutoSize = True
        Me.GrupoGalpon.Margin = New System.Windows.Forms.Padding(0, 0, 0, 0)
        Me.GrupoGalpon.TabIndex = 2
        Me.GrupoGalpon.WrapContents = False
        Me.GrupoGalpon.Name = "GrupoGalpon"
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
        Me.GrupoFiltros.Controls.Add(Me.CbxOmitirGalpones)
        Me.GrupoFiltros.Controls.Add(Me.GrupoGalpon)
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
        Me.PanelEncabezado.Size = New System.Drawing.Size(1184, 54)
        Me.PanelEncabezado.TabIndex = 0
        Me.PanelEncabezado.Name = "PanelEncabezado"
        '
        'TitConsumo
        '
        Me.TitConsumo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitConsumo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitConsumo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitConsumo.Margin = New System.Windows.Forms.Padding(0)
        Me.TitConsumo.Text = "Distribuido a los cerdos:"
        Me.TitConsumo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitConsumo.Name = "TitConsumo"
        '
        'LblConsumo
        '
        Me.LblConsumo.AutoSize = True
        Me.LblConsumo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblConsumo.Font = New System.Drawing.Font("Verdana", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblConsumo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.LblConsumo.Margin = New System.Windows.Forms.Padding(0)
        Me.LblConsumo.Text = "0"
        Me.LblConsumo.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblConsumo.Name = "LblConsumo"
        '
        'TitConsumoTn
        '
        Me.TitConsumoTn.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitConsumoTn.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitConsumoTn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitConsumoTn.Margin = New System.Windows.Forms.Padding(0)
        Me.TitConsumoTn.Text = "En toneladas:"
        Me.TitConsumoTn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitConsumoTn.Name = "TitConsumoTn"
        '
        'LblConsumoTn
        '
        Me.LblConsumoTn.AutoSize = True
        Me.LblConsumoTn.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblConsumoTn.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblConsumoTn.ForeColor = System.Drawing.Color.Black
        Me.LblConsumoTn.Margin = New System.Windows.Forms.Padding(0)
        Me.LblConsumoTn.Text = "0"
        Me.LblConsumoTn.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblConsumoTn.Name = "LblConsumoTn"
        '
        'TitCerdos
        '
        Me.TitCerdos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitCerdos.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitCerdos.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitCerdos.Margin = New System.Windows.Forms.Padding(0)
        Me.TitCerdos.Text = "Se divide entre:"
        Me.TitCerdos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitCerdos.Name = "TitCerdos"
        '
        'LblCerdos
        '
        Me.LblCerdos.AutoSize = True
        Me.LblCerdos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblCerdos.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblCerdos.ForeColor = System.Drawing.Color.Black
        Me.LblCerdos.Margin = New System.Windows.Forms.Padding(0)
        Me.LblCerdos.Text = "0"
        Me.LblCerdos.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblCerdos.Name = "LblCerdos"
        '
        'TablaConsumo
        '
        Me.TablaConsumo.ColumnCount = 2
        Me.TablaConsumo.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaConsumo.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TablaConsumo.Controls.Add(Me.TitConsumo, 0, 0)
        Me.TablaConsumo.Controls.Add(Me.LblConsumo, 1, 0)
        Me.TablaConsumo.Controls.Add(Me.TitConsumoTn, 0, 1)
        Me.TablaConsumo.Controls.Add(Me.LblConsumoTn, 1, 1)
        Me.TablaConsumo.Controls.Add(Me.TitCerdos, 0, 2)
        Me.TablaConsumo.Controls.Add(Me.LblCerdos, 1, 2)
        Me.TablaConsumo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TablaConsumo.Padding = New System.Windows.Forms.Padding(8, 0, 8, 2)
        Me.TablaConsumo.RowCount = 4
        Me.TablaConsumo.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30.0!))
        Me.TablaConsumo.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaConsumo.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaConsumo.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaConsumo.Name = "TablaConsumo"
        '
        'TituloConsumo
        '
        Me.TituloConsumo.Dock = System.Windows.Forms.DockStyle.Top
        Me.TituloConsumo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TituloConsumo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TituloConsumo.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        Me.TituloConsumo.Size = New System.Drawing.Size(280, 24)
        Me.TituloConsumo.Text = "ALIMENTO CONSUMIDO"
        Me.TituloConsumo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TituloConsumo.Name = "TituloConsumo"
        '
        'FranjaConsumo
        '
        Me.FranjaConsumo.BackColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.FranjaConsumo.Dock = System.Windows.Forms.DockStyle.Top
        Me.FranjaConsumo.Size = New System.Drawing.Size(280, 4)
        Me.FranjaConsumo.Name = "FranjaConsumo"
        '
        'TarjetaConsumo
        '
        Me.TarjetaConsumo.Controls.Add(Me.TablaConsumo)
        Me.TarjetaConsumo.Controls.Add(Me.TituloConsumo)
        Me.TarjetaConsumo.Controls.Add(Me.FranjaConsumo)
        Me.TarjetaConsumo.BackColor = System.Drawing.Color.White
        Me.TarjetaConsumo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TarjetaConsumo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TarjetaConsumo.Margin = New System.Windows.Forms.Padding(4)
        Me.TarjetaConsumo.Name = "TarjetaConsumo"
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
        'TitDeseado
        '
        Me.TitDeseado.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitDeseado.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitDeseado.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitDeseado.Margin = New System.Windows.Forms.Padding(0)
        Me.TitDeseado.Text = "Deseado (plan):"
        Me.TitDeseado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitDeseado.Name = "TitDeseado"
        '
        'LblDeseado
        '
        Me.LblDeseado.AutoSize = True
        Me.LblDeseado.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblDeseado.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblDeseado.ForeColor = System.Drawing.Color.Black
        Me.LblDeseado.Margin = New System.Windows.Forms.Padding(0)
        Me.LblDeseado.Text = "0"
        Me.LblDeseado.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblDeseado.Name = "LblDeseado"
        '
        'TitDiferencia
        '
        Me.TitDiferencia.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitDiferencia.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitDiferencia.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitDiferencia.Margin = New System.Windows.Forms.Padding(0)
        Me.TitDiferencia.Text = "Real - Deseado:"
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
        'TablaCabeza
        '
        Me.TablaCabeza.ColumnCount = 2
        Me.TablaCabeza.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaCabeza.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TablaCabeza.Controls.Add(Me.TitReal, 0, 0)
        Me.TablaCabeza.Controls.Add(Me.LblReal, 1, 0)
        Me.TablaCabeza.Controls.Add(Me.TitDeseado, 0, 1)
        Me.TablaCabeza.Controls.Add(Me.LblDeseado, 1, 1)
        Me.TablaCabeza.Controls.Add(Me.TitDiferencia, 0, 2)
        Me.TablaCabeza.Controls.Add(Me.LblDiferencia, 1, 2)
        Me.TablaCabeza.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TablaCabeza.Padding = New System.Windows.Forms.Padding(8, 0, 8, 2)
        Me.TablaCabeza.RowCount = 4
        Me.TablaCabeza.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30.0!))
        Me.TablaCabeza.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaCabeza.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaCabeza.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaCabeza.Name = "TablaCabeza"
        '
        'TituloCabeza
        '
        Me.TituloCabeza.Dock = System.Windows.Forms.DockStyle.Top
        Me.TituloCabeza.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TituloCabeza.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.TituloCabeza.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        Me.TituloCabeza.Size = New System.Drawing.Size(280, 24)
        Me.TituloCabeza.Text = "KG POR CABEZA"
        Me.TituloCabeza.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TituloCabeza.Name = "TituloCabeza"
        '
        'FranjaCabeza
        '
        Me.FranjaCabeza.BackColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.FranjaCabeza.Dock = System.Windows.Forms.DockStyle.Top
        Me.FranjaCabeza.Size = New System.Drawing.Size(280, 4)
        Me.FranjaCabeza.Name = "FranjaCabeza"
        '
        'TarjetaCabeza
        '
        Me.TarjetaCabeza.Controls.Add(Me.TablaCabeza)
        Me.TarjetaCabeza.Controls.Add(Me.TituloCabeza)
        Me.TarjetaCabeza.Controls.Add(Me.FranjaCabeza)
        Me.TarjetaCabeza.BackColor = System.Drawing.Color.White
        Me.TarjetaCabeza.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TarjetaCabeza.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TarjetaCabeza.Margin = New System.Windows.Forms.Padding(4)
        Me.TarjetaCabeza.Name = "TarjetaCabeza"
        '
        'TitCumplen
        '
        Me.TitCumplen.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitCumplen.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitCumplen.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitCumplen.Margin = New System.Windows.Forms.Padding(0)
        Me.TitCumplen.Text = "Raciones que cumplen:"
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
        Me.TitDebajo.Text = "Por debajo del plan:"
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
        Me.TitEncima.Text = "Por encima del plan:"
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
        Me.TituloCumplimiento.Text = "CUMPLIMIENTO  (holgura ± 0.5 kg)"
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
        Me.TablaTarjetas.Controls.Add(Me.TarjetaConsumo, 0, 0)
        Me.TablaTarjetas.Controls.Add(Me.TarjetaCabeza, 1, 0)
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
        Me.LblNota.Size = New System.Drawing.Size(1184, 26)
        Me.LblNota.Text = "Kg x Cabeza (Real) = Consumo ÷ cerdos."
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
        Me.Panel2.Size = New System.Drawing.Size(1184, 202)
        Me.Panel2.TabIndex = 0
        Me.Panel2.Name = "Panel2"
        '
        'dtgListado
        '
        Me.dtgListado.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dtgListado.Size = New System.Drawing.Size(1184, 400)
        Me.dtgListado.TabIndex = 1
        Me.dtgListado.Name = "dtgListado"
        '
        'Ptbx_Cargando
        '
        Me.Ptbx_Cargando.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Ptbx_Cargando.Image = Global.Formularios.My.Resources.Resources.loader
        Me.Ptbx_Cargando.Location = New System.Drawing.Point(571, 360)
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
        'FrmReporteCumplimientoPresupuesto
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1184, 641)
        Me.Controls.Add(Me.Ptbx_Cargando)
        Me.Controls.Add(Me.dtgListado)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.ToolStrip1)
        Me.MinimizeBox = False
        Me.Name = "FrmReporteCumplimientoPresupuesto"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "REPORTE DE CUMPLIMIENTO DE PRESUPUESTO"
        CType(Me.CmbCampanias, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.cmbGalpon, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtgListado, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Ptbx_Cargando, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.GrupoGalpon.ResumeLayout(False)
        Me.GrupoGalpon.PerformLayout()
        Me.GrupoFiltros.ResumeLayout(False)
        Me.GrupoFiltros.PerformLayout()
        Me.PanelAyuda.ResumeLayout(False)
        Me.PanelAyuda.PerformLayout()
        Me.PanelEncabezado.ResumeLayout(False)
        Me.PanelEncabezado.PerformLayout()
        Me.TablaConsumo.ResumeLayout(False)
        Me.TablaConsumo.PerformLayout()
        Me.TarjetaConsumo.ResumeLayout(False)
        Me.TarjetaConsumo.PerformLayout()
        Me.TablaCabeza.ResumeLayout(False)
        Me.TablaCabeza.PerformLayout()
        Me.TarjetaCabeza.ResumeLayout(False)
        Me.TarjetaCabeza.PerformLayout()
        Me.TablaCumplimiento.ResumeLayout(False)
        Me.TablaCumplimiento.PerformLayout()
        Me.TarjetaCumplimiento.ResumeLayout(False)
        Me.TarjetaCumplimiento.PerformLayout()
        Me.TablaTarjetas.ResumeLayout(False)
        Me.TablaTarjetas.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents BtnExportar As System.Windows.Forms.ToolStripButton
    Friend WithEvents btnSalir As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStrip1 As System.Windows.Forms.ToolStrip
    Friend WithEvents LblPlantel As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents CmbCampanias As Infragistics.Win.UltraWinGrid.UltraCombo
    Friend WithEvents CbxOmitirGalpones As System.Windows.Forms.CheckBox
    Friend WithEvents LblGalpon As System.Windows.Forms.Label
    Friend WithEvents cmbGalpon As Infragistics.Win.UltraWinGrid.UltraCombo
    Friend WithEvents GrupoGalpon As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents BtnBuscar As System.Windows.Forms.Button
    Friend WithEvents GrupoFiltros As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents BtnConsulta As System.Windows.Forms.Button
    Friend WithEvents PanelAyuda As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents PanelEncabezado As System.Windows.Forms.Panel
    Friend WithEvents TitConsumo As System.Windows.Forms.Label
    Friend WithEvents LblConsumo As System.Windows.Forms.Label
    Friend WithEvents TitConsumoTn As System.Windows.Forms.Label
    Friend WithEvents LblConsumoTn As System.Windows.Forms.Label
    Friend WithEvents TitCerdos As System.Windows.Forms.Label
    Friend WithEvents LblCerdos As System.Windows.Forms.Label
    Friend WithEvents TablaConsumo As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents TituloConsumo As System.Windows.Forms.Label
    Friend WithEvents FranjaConsumo As System.Windows.Forms.Panel
    Friend WithEvents TarjetaConsumo As System.Windows.Forms.Panel
    Friend WithEvents TitReal As System.Windows.Forms.Label
    Friend WithEvents LblReal As System.Windows.Forms.Label
    Friend WithEvents TitDeseado As System.Windows.Forms.Label
    Friend WithEvents LblDeseado As System.Windows.Forms.Label
    Friend WithEvents TitDiferencia As System.Windows.Forms.Label
    Friend WithEvents LblDiferencia As System.Windows.Forms.Label
    Friend WithEvents TablaCabeza As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents TituloCabeza As System.Windows.Forms.Label
    Friend WithEvents FranjaCabeza As System.Windows.Forms.Panel
    Friend WithEvents TarjetaCabeza As System.Windows.Forms.Panel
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
    Friend WithEvents Ptbx_Cargando As System.Windows.Forms.PictureBox
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents Ayuda As System.Windows.Forms.ToolTip
End Class
