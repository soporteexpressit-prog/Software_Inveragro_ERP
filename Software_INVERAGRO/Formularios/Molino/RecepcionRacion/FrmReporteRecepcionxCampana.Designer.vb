<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmReporteRecepcionxCampana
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
        Me.btnExportar = New System.Windows.Forms.ToolStripButton()
        Me.btncerrar = New System.Windows.Forms.ToolStripButton()
        Me.BarraOpciones = New System.Windows.Forms.ToolStrip()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.CmbAnios = New System.Windows.Forms.ComboBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.CmbUbicacion = New Infragistics.Win.UltraWinGrid.UltraCombo()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.CmbCampaña = New Infragistics.Win.UltraWinGrid.UltraCombo()
        Me.btnBuscar = New System.Windows.Forms.Button()
        Me.GrupoFiltros = New System.Windows.Forms.FlowLayoutPanel()
        Me.BtnConsulta = New System.Windows.Forms.Button()
        Me.PanelAyuda = New System.Windows.Forms.FlowLayoutPanel()
        Me.PanelEncabezado = New System.Windows.Forms.Panel()
        Me.TitViajes = New System.Windows.Forms.Label()
        Me.LblViajes = New System.Windows.Forms.Label()
        Me.TitEntregados = New System.Windows.Forms.Label()
        Me.LblEntregados = New System.Windows.Forms.Label()
        Me.TitAnulados = New System.Windows.Forms.Label()
        Me.LblAnulados = New System.Windows.Forms.Label()
        Me.TablaViajes = New System.Windows.Forms.TableLayoutPanel()
        Me.TituloViajes = New System.Windows.Forms.Label()
        Me.FranjaViajes = New System.Windows.Forms.Panel()
        Me.TarjetaViajes = New System.Windows.Forms.Panel()
        Me.TitEnviado = New System.Windows.Forms.Label()
        Me.LblEnviado = New System.Windows.Forms.Label()
        Me.TitRaciones = New System.Windows.Forms.Label()
        Me.LblRaciones = New System.Windows.Forms.Label()
        Me.TablaEnviado = New System.Windows.Forms.TableLayoutPanel()
        Me.TituloEnviado = New System.Windows.Forms.Label()
        Me.FranjaEnviado = New System.Windows.Forms.Panel()
        Me.TarjetaEnviado = New System.Windows.Forms.Panel()
        Me.TitRecibido = New System.Windows.Forms.Label()
        Me.LblRecibido = New System.Windows.Forms.Label()
        Me.TitPorcRecibido = New System.Windows.Forms.Label()
        Me.LblPorcRecibido = New System.Windows.Forms.Label()
        Me.TitMerma = New System.Windows.Forms.Label()
        Me.LblMerma = New System.Windows.Forms.Label()
        Me.TablaRecibido = New System.Windows.Forms.TableLayoutPanel()
        Me.TituloRecibido = New System.Windows.Forms.Label()
        Me.FranjaRecibido = New System.Windows.Forms.Panel()
        Me.TarjetaRecibido = New System.Windows.Forms.Panel()
        Me.TitEnCamino = New System.Windows.Forms.Label()
        Me.LblEnCamino = New System.Windows.Forms.Label()
        Me.TitPendientes = New System.Windows.Forms.Label()
        Me.LblPendientes = New System.Windows.Forms.Label()
        Me.TablaCamino = New System.Windows.Forms.TableLayoutPanel()
        Me.TituloCamino = New System.Windows.Forms.Label()
        Me.FranjaCamino = New System.Windows.Forms.Panel()
        Me.TarjetaCamino = New System.Windows.Forms.Panel()
        Me.TablaTarjetas = New System.Windows.Forms.TableLayoutPanel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.dtgListadoPreparacionRacion = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.LblTituloViajes = New System.Windows.Forms.Label()
        Me.DtgListadoConsolidadoRacion = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.LblTituloConsolidado = New System.Windows.Forms.Label()
        Me.Division = New System.Windows.Forms.SplitContainer()
        Me.Ptbx_Cargando = New System.Windows.Forms.PictureBox()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.Ayuda = New System.Windows.Forms.ToolTip(Me.components)
        Me.BarraOpciones.SuspendLayout()
        Me.GrupoFiltros.SuspendLayout()
        Me.PanelAyuda.SuspendLayout()
        Me.PanelEncabezado.SuspendLayout()
        Me.TablaViajes.SuspendLayout()
        Me.TarjetaViajes.SuspendLayout()
        Me.TablaEnviado.SuspendLayout()
        Me.TarjetaEnviado.SuspendLayout()
        Me.TablaRecibido.SuspendLayout()
        Me.TarjetaRecibido.SuspendLayout()
        Me.TablaCamino.SuspendLayout()
        Me.TarjetaCamino.SuspendLayout()
        Me.TablaTarjetas.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.CmbUbicacion, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.CmbCampaña, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtgListadoPreparacionRacion, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DtgListadoConsolidadoRacion, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Division, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Ptbx_Cargando, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Division.Panel1.SuspendLayout()
        Me.Division.Panel2.SuspendLayout()
        Me.Division.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnExportar
        '
        Me.btnExportar.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExportar.ForeColor = System.Drawing.Color.White
        Me.btnExportar.Image = Global.Formularios.My.Resources.Resources.exportar2
        Me.btnExportar.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnExportar.Margin = New System.Windows.Forms.Padding(5)
        Me.btnExportar.Padding = New System.Windows.Forms.Padding(2)
        Me.btnExportar.Text = "Exportar"
        Me.btnExportar.Name = "btnExportar"
        '
        'btncerrar
        '
        Me.btncerrar.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btncerrar.ForeColor = System.Drawing.Color.White
        Me.btncerrar.Image = Global.Formularios.My.Resources.Resources.salir
        Me.btncerrar.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btncerrar.Margin = New System.Windows.Forms.Padding(5)
        Me.btncerrar.Padding = New System.Windows.Forms.Padding(2)
        Me.btncerrar.Text = "Salir"
        Me.btncerrar.Name = "btncerrar"
        '
        'BarraOpciones
        '
        Me.BarraOpciones.BackColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.BarraOpciones.Dock = System.Windows.Forms.DockStyle.Top
        Me.BarraOpciones.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.BarraOpciones.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.BarraOpciones.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnExportar, Me.btncerrar})
        Me.BarraOpciones.Size = New System.Drawing.Size(1384, 38)
        Me.BarraOpciones.TabIndex = 9
        Me.BarraOpciones.Name = "BarraOpciones"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label8.Margin = New System.Windows.Forms.Padding(14, 17, 4, 0)
        Me.Label8.Text = "Año :"
        Me.Label8.Name = "Label8"
        '
        'CmbAnios
        '
        Me.CmbAnios.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbAnios.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmbAnios.Margin = New System.Windows.Forms.Padding(0, 14, 12, 0)
        Me.CmbAnios.Size = New System.Drawing.Size(80, 24)
        Me.CmbAnios.TabIndex = 0
        Me.CmbAnios.Name = "CmbAnios"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label9.Margin = New System.Windows.Forms.Padding(14, 17, 4, 0)
        Me.Label9.Text = "Plantel :"
        Me.Label9.Name = "Label9"
        '
        'CmbUbicacion
        '
        Me.CmbUbicacion.DropDownStyle = Infragistics.Win.UltraWinGrid.UltraComboStyle.DropDownList
        Me.CmbUbicacion.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmbUbicacion.Margin = New System.Windows.Forms.Padding(0, 14, 12, 0)
        Me.CmbUbicacion.Size = New System.Drawing.Size(150, 25)
        Me.CmbUbicacion.TabIndex = 1
        Me.CmbUbicacion.Name = "CmbUbicacion"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label5.Margin = New System.Windows.Forms.Padding(14, 17, 4, 0)
        Me.Label5.Text = "Campaña :"
        Me.Label5.Name = "Label5"
        '
        'CmbCampaña
        '
        Me.CmbCampaña.DropDownStyle = Infragistics.Win.UltraWinGrid.UltraComboStyle.DropDownList
        Me.CmbCampaña.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmbCampaña.Margin = New System.Windows.Forms.Padding(0, 14, 12, 0)
        Me.CmbCampaña.Size = New System.Drawing.Size(170, 25)
        Me.CmbCampaña.TabIndex = 2
        Me.CmbCampaña.Name = "CmbCampaña"
        '
        'btnBuscar
        '
        Me.btnBuscar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBuscar.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBuscar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnBuscar.Image = Global.Formularios.My.Resources.Resources.buscar16px
        Me.btnBuscar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnBuscar.Margin = New System.Windows.Forms.Padding(18, 8, 0, 0)
        Me.btnBuscar.Padding = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.btnBuscar.Size = New System.Drawing.Size(100, 36)
        Me.btnBuscar.TabIndex = 5
        Me.btnBuscar.Text = "Buscar"
        Me.btnBuscar.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnBuscar.UseVisualStyleBackColor = True
        Me.btnBuscar.Name = "btnBuscar"
        '
        'GrupoFiltros
        '
        Me.GrupoFiltros.Controls.Add(Me.Label8)
        Me.GrupoFiltros.Controls.Add(Me.CmbAnios)
        Me.GrupoFiltros.Controls.Add(Me.Label9)
        Me.GrupoFiltros.Controls.Add(Me.CmbUbicacion)
        Me.GrupoFiltros.Controls.Add(Me.Label5)
        Me.GrupoFiltros.Controls.Add(Me.CmbCampaña)
        Me.GrupoFiltros.Controls.Add(Me.btnBuscar)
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
        Me.PanelEncabezado.Size = New System.Drawing.Size(1384, 54)
        Me.PanelEncabezado.TabIndex = 0
        Me.PanelEncabezado.Name = "PanelEncabezado"
        '
        'TitViajes
        '
        Me.TitViajes.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitViajes.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitViajes.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitViajes.Margin = New System.Windows.Forms.Padding(0)
        Me.TitViajes.Text = "Total de viajes:"
        Me.TitViajes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitViajes.Name = "TitViajes"
        '
        'LblViajes
        '
        Me.LblViajes.AutoSize = True
        Me.LblViajes.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblViajes.Font = New System.Drawing.Font("Verdana", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblViajes.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(105, Byte), Integer))
        Me.LblViajes.Margin = New System.Windows.Forms.Padding(0)
        Me.LblViajes.Text = "0"
        Me.LblViajes.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblViajes.Name = "LblViajes"
        '
        'TitEntregados
        '
        Me.TitEntregados.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitEntregados.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitEntregados.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitEntregados.Margin = New System.Windows.Forms.Padding(0)
        Me.TitEntregados.Text = "Entregados:"
        Me.TitEntregados.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitEntregados.Name = "TitEntregados"
        '
        'LblEntregados
        '
        Me.LblEntregados.AutoSize = True
        Me.LblEntregados.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblEntregados.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblEntregados.ForeColor = System.Drawing.Color.Black
        Me.LblEntregados.Margin = New System.Windows.Forms.Padding(0)
        Me.LblEntregados.Text = "0"
        Me.LblEntregados.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblEntregados.Name = "LblEntregados"
        '
        'TitAnulados
        '
        Me.TitAnulados.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitAnulados.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitAnulados.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitAnulados.Margin = New System.Windows.Forms.Padding(0)
        Me.TitAnulados.Text = "Anulados (no suman):"
        Me.TitAnulados.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitAnulados.Name = "TitAnulados"
        '
        'LblAnulados
        '
        Me.LblAnulados.AutoSize = True
        Me.LblAnulados.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblAnulados.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblAnulados.ForeColor = System.Drawing.Color.Black
        Me.LblAnulados.Margin = New System.Windows.Forms.Padding(0)
        Me.LblAnulados.Text = "0"
        Me.LblAnulados.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblAnulados.Name = "LblAnulados"
        '
        'TablaViajes
        '
        Me.TablaViajes.ColumnCount = 2
        Me.TablaViajes.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaViajes.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TablaViajes.Controls.Add(Me.TitViajes, 0, 0)
        Me.TablaViajes.Controls.Add(Me.LblViajes, 1, 0)
        Me.TablaViajes.Controls.Add(Me.TitEntregados, 0, 1)
        Me.TablaViajes.Controls.Add(Me.LblEntregados, 1, 1)
        Me.TablaViajes.Controls.Add(Me.TitAnulados, 0, 2)
        Me.TablaViajes.Controls.Add(Me.LblAnulados, 1, 2)
        Me.TablaViajes.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TablaViajes.Padding = New System.Windows.Forms.Padding(8, 0, 8, 2)
        Me.TablaViajes.RowCount = 4
        Me.TablaViajes.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30.0!))
        Me.TablaViajes.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaViajes.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaViajes.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaViajes.Name = "TablaViajes"
        '
        'TituloViajes
        '
        Me.TituloViajes.Dock = System.Windows.Forms.DockStyle.Top
        Me.TituloViajes.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TituloViajes.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(105, Byte), Integer))
        Me.TituloViajes.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        Me.TituloViajes.Size = New System.Drawing.Size(280, 24)
        Me.TituloViajes.Text = "VIAJES"
        Me.TituloViajes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TituloViajes.Name = "TituloViajes"
        '
        'FranjaViajes
        '
        Me.FranjaViajes.BackColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(105, Byte), Integer))
        Me.FranjaViajes.Dock = System.Windows.Forms.DockStyle.Top
        Me.FranjaViajes.Size = New System.Drawing.Size(280, 4)
        Me.FranjaViajes.Name = "FranjaViajes"
        '
        'TarjetaViajes
        '
        Me.TarjetaViajes.Controls.Add(Me.TablaViajes)
        Me.TarjetaViajes.Controls.Add(Me.TituloViajes)
        Me.TarjetaViajes.Controls.Add(Me.FranjaViajes)
        Me.TarjetaViajes.BackColor = System.Drawing.Color.White
        Me.TarjetaViajes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TarjetaViajes.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TarjetaViajes.Margin = New System.Windows.Forms.Padding(4)
        Me.TarjetaViajes.Name = "TarjetaViajes"
        '
        'TitEnviado
        '
        Me.TitEnviado.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitEnviado.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitEnviado.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitEnviado.Margin = New System.Windows.Forms.Padding(0)
        Me.TitEnviado.Text = "Total enviado:"
        Me.TitEnviado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitEnviado.Name = "TitEnviado"
        '
        'LblEnviado
        '
        Me.LblEnviado.AutoSize = True
        Me.LblEnviado.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblEnviado.Font = New System.Drawing.Font("Verdana", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblEnviado.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.LblEnviado.Margin = New System.Windows.Forms.Padding(0)
        Me.LblEnviado.Text = "0"
        Me.LblEnviado.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblEnviado.Name = "LblEnviado"
        '
        'TitRaciones
        '
        Me.TitRaciones.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitRaciones.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitRaciones.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitRaciones.Margin = New System.Windows.Forms.Padding(0)
        Me.TitRaciones.Text = "Raciones distintas:"
        Me.TitRaciones.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitRaciones.Name = "TitRaciones"
        '
        'LblRaciones
        '
        Me.LblRaciones.AutoSize = True
        Me.LblRaciones.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblRaciones.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblRaciones.ForeColor = System.Drawing.Color.Black
        Me.LblRaciones.Margin = New System.Windows.Forms.Padding(0)
        Me.LblRaciones.Text = "0"
        Me.LblRaciones.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblRaciones.Name = "LblRaciones"
        '
        'TablaEnviado
        '
        Me.TablaEnviado.ColumnCount = 2
        Me.TablaEnviado.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaEnviado.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TablaEnviado.Controls.Add(Me.TitEnviado, 0, 0)
        Me.TablaEnviado.Controls.Add(Me.LblEnviado, 1, 0)
        Me.TablaEnviado.Controls.Add(Me.TitRaciones, 0, 1)
        Me.TablaEnviado.Controls.Add(Me.LblRaciones, 1, 1)
        Me.TablaEnviado.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TablaEnviado.Padding = New System.Windows.Forms.Padding(8, 0, 8, 2)
        Me.TablaEnviado.RowCount = 4
        Me.TablaEnviado.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30.0!))
        Me.TablaEnviado.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaEnviado.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaEnviado.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaEnviado.Name = "TablaEnviado"
        '
        'TituloEnviado
        '
        Me.TituloEnviado.Dock = System.Windows.Forms.DockStyle.Top
        Me.TituloEnviado.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TituloEnviado.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.TituloEnviado.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        Me.TituloEnviado.Size = New System.Drawing.Size(280, 24)
        Me.TituloEnviado.Text = "ENVIADO POR MOLINO"
        Me.TituloEnviado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TituloEnviado.Name = "TituloEnviado"
        '
        'FranjaEnviado
        '
        Me.FranjaEnviado.BackColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.FranjaEnviado.Dock = System.Windows.Forms.DockStyle.Top
        Me.FranjaEnviado.Size = New System.Drawing.Size(280, 4)
        Me.FranjaEnviado.Name = "FranjaEnviado"
        '
        'TarjetaEnviado
        '
        Me.TarjetaEnviado.Controls.Add(Me.TablaEnviado)
        Me.TarjetaEnviado.Controls.Add(Me.TituloEnviado)
        Me.TarjetaEnviado.Controls.Add(Me.FranjaEnviado)
        Me.TarjetaEnviado.BackColor = System.Drawing.Color.White
        Me.TarjetaEnviado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TarjetaEnviado.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TarjetaEnviado.Margin = New System.Windows.Forms.Padding(4)
        Me.TarjetaEnviado.Name = "TarjetaEnviado"
        '
        'TitRecibido
        '
        Me.TitRecibido.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitRecibido.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitRecibido.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitRecibido.Margin = New System.Windows.Forms.Padding(0)
        Me.TitRecibido.Text = "Total recibido:"
        Me.TitRecibido.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitRecibido.Name = "TitRecibido"
        '
        'LblRecibido
        '
        Me.LblRecibido.AutoSize = True
        Me.LblRecibido.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblRecibido.Font = New System.Drawing.Font("Verdana", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblRecibido.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.LblRecibido.Margin = New System.Windows.Forms.Padding(0)
        Me.LblRecibido.Text = "0"
        Me.LblRecibido.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblRecibido.Name = "LblRecibido"
        '
        'TitPorcRecibido
        '
        Me.TitPorcRecibido.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitPorcRecibido.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitPorcRecibido.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitPorcRecibido.Margin = New System.Windows.Forms.Padding(0)
        Me.TitPorcRecibido.Text = "% de lo enviado:"
        Me.TitPorcRecibido.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitPorcRecibido.Name = "TitPorcRecibido"
        '
        'LblPorcRecibido
        '
        Me.LblPorcRecibido.AutoSize = True
        Me.LblPorcRecibido.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblPorcRecibido.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblPorcRecibido.ForeColor = System.Drawing.Color.Black
        Me.LblPorcRecibido.Margin = New System.Windows.Forms.Padding(0)
        Me.LblPorcRecibido.Text = "0"
        Me.LblPorcRecibido.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblPorcRecibido.Name = "LblPorcRecibido"
        '
        'TitMerma
        '
        Me.TitMerma.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitMerma.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitMerma.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitMerma.Margin = New System.Windows.Forms.Padding(0)
        Me.TitMerma.Text = "Merma:"
        Me.TitMerma.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitMerma.Name = "TitMerma"
        '
        'LblMerma
        '
        Me.LblMerma.AutoSize = True
        Me.LblMerma.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblMerma.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblMerma.ForeColor = System.Drawing.Color.Black
        Me.LblMerma.Margin = New System.Windows.Forms.Padding(0)
        Me.LblMerma.Text = "0"
        Me.LblMerma.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblMerma.Name = "LblMerma"
        '
        'TablaRecibido
        '
        Me.TablaRecibido.ColumnCount = 2
        Me.TablaRecibido.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaRecibido.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TablaRecibido.Controls.Add(Me.TitRecibido, 0, 0)
        Me.TablaRecibido.Controls.Add(Me.LblRecibido, 1, 0)
        Me.TablaRecibido.Controls.Add(Me.TitPorcRecibido, 0, 1)
        Me.TablaRecibido.Controls.Add(Me.LblPorcRecibido, 1, 1)
        Me.TablaRecibido.Controls.Add(Me.TitMerma, 0, 2)
        Me.TablaRecibido.Controls.Add(Me.LblMerma, 1, 2)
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
        Me.TituloRecibido.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TituloRecibido.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        Me.TituloRecibido.Size = New System.Drawing.Size(280, 24)
        Me.TituloRecibido.Text = "RECIBIDO EN PLANTEL"
        Me.TituloRecibido.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TituloRecibido.Name = "TituloRecibido"
        '
        'FranjaRecibido
        '
        Me.FranjaRecibido.BackColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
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
        'TitEnCamino
        '
        Me.TitEnCamino.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitEnCamino.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitEnCamino.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitEnCamino.Margin = New System.Windows.Forms.Padding(0)
        Me.TitEnCamino.Text = "Todavía no llega:"
        Me.TitEnCamino.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitEnCamino.Name = "TitEnCamino"
        '
        'LblEnCamino
        '
        Me.LblEnCamino.AutoSize = True
        Me.LblEnCamino.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblEnCamino.Font = New System.Drawing.Font("Verdana", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblEnCamino.ForeColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LblEnCamino.Margin = New System.Windows.Forms.Padding(0)
        Me.LblEnCamino.Text = "0"
        Me.LblEnCamino.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblEnCamino.Name = "LblEnCamino"
        '
        'TitPendientes
        '
        Me.TitPendientes.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitPendientes.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitPendientes.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitPendientes.Margin = New System.Windows.Forms.Padding(0)
        Me.TitPendientes.Text = "Viajes en camino:"
        Me.TitPendientes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitPendientes.Name = "TitPendientes"
        '
        'LblPendientes
        '
        Me.LblPendientes.AutoSize = True
        Me.LblPendientes.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblPendientes.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblPendientes.ForeColor = System.Drawing.Color.Black
        Me.LblPendientes.Margin = New System.Windows.Forms.Padding(0)
        Me.LblPendientes.Text = "0"
        Me.LblPendientes.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblPendientes.Name = "LblPendientes"
        '
        'TablaCamino
        '
        Me.TablaCamino.ColumnCount = 2
        Me.TablaCamino.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaCamino.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TablaCamino.Controls.Add(Me.TitEnCamino, 0, 0)
        Me.TablaCamino.Controls.Add(Me.LblEnCamino, 1, 0)
        Me.TablaCamino.Controls.Add(Me.TitPendientes, 0, 1)
        Me.TablaCamino.Controls.Add(Me.LblPendientes, 1, 1)
        Me.TablaCamino.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TablaCamino.Padding = New System.Windows.Forms.Padding(8, 0, 8, 2)
        Me.TablaCamino.RowCount = 4
        Me.TablaCamino.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30.0!))
        Me.TablaCamino.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaCamino.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaCamino.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaCamino.Name = "TablaCamino"
        '
        'TituloCamino
        '
        Me.TituloCamino.Dock = System.Windows.Forms.DockStyle.Top
        Me.TituloCamino.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TituloCamino.ForeColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.TituloCamino.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        Me.TituloCamino.Size = New System.Drawing.Size(280, 24)
        Me.TituloCamino.Text = "EN CAMINO"
        Me.TituloCamino.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TituloCamino.Name = "TituloCamino"
        '
        'FranjaCamino
        '
        Me.FranjaCamino.BackColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.FranjaCamino.Dock = System.Windows.Forms.DockStyle.Top
        Me.FranjaCamino.Size = New System.Drawing.Size(280, 4)
        Me.FranjaCamino.Name = "FranjaCamino"
        '
        'TarjetaCamino
        '
        Me.TarjetaCamino.Controls.Add(Me.TablaCamino)
        Me.TarjetaCamino.Controls.Add(Me.TituloCamino)
        Me.TarjetaCamino.Controls.Add(Me.FranjaCamino)
        Me.TarjetaCamino.BackColor = System.Drawing.Color.White
        Me.TarjetaCamino.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TarjetaCamino.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TarjetaCamino.Margin = New System.Windows.Forms.Padding(4)
        Me.TarjetaCamino.Name = "TarjetaCamino"
        '
        'TablaTarjetas
        '
        Me.TablaTarjetas.ColumnCount = 4
        Me.TablaTarjetas.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TablaTarjetas.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TablaTarjetas.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TablaTarjetas.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TablaTarjetas.Controls.Add(Me.TarjetaViajes, 0, 0)
        Me.TablaTarjetas.Controls.Add(Me.TarjetaEnviado, 1, 0)
        Me.TablaTarjetas.Controls.Add(Me.TarjetaRecibido, 2, 0)
        Me.TablaTarjetas.Controls.Add(Me.TarjetaCamino, 3, 0)
        Me.TablaTarjetas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TablaTarjetas.Padding = New System.Windows.Forms.Padding(6, 0, 6, 4)
        Me.TablaTarjetas.RowCount = 1
        Me.TablaTarjetas.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaTarjetas.TabIndex = 1
        Me.TablaTarjetas.Name = "TablaTarjetas"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.TablaTarjetas)
        Me.Panel2.Controls.Add(Me.PanelEncabezado)
        Me.Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Size = New System.Drawing.Size(1384, 176)
        Me.Panel2.TabIndex = 0
        Me.Panel2.Name = "Panel2"
        '
        'dtgListadoPreparacionRacion
        '
        Me.dtgListadoPreparacionRacion.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dtgListadoPreparacionRacion.TabIndex = 0
        Me.dtgListadoPreparacionRacion.Name = "dtgListadoPreparacionRacion"
        '
        'LblTituloViajes
        '
        Me.LblTituloViajes.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.LblTituloViajes.Dock = System.Windows.Forms.DockStyle.Top
        Me.LblTituloViajes.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTituloViajes.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.LblTituloViajes.Padding = New System.Windows.Forms.Padding(8, 0, 0, 0)
        Me.LblTituloViajes.Size = New System.Drawing.Size(600, 28)
        Me.LblTituloViajes.Text = "VIAJES DE LA CAMPAÑA  -  abre el [+] para ver las raciones de cada viaje"
        Me.LblTituloViajes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.LblTituloViajes.Name = "LblTituloViajes"
        '
        'DtgListadoConsolidadoRacion
        '
        Me.DtgListadoConsolidadoRacion.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DtgListadoConsolidadoRacion.TabIndex = 0
        Me.DtgListadoConsolidadoRacion.Name = "DtgListadoConsolidadoRacion"
        '
        'LblTituloConsolidado
        '
        Me.LblTituloConsolidado.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.LblTituloConsolidado.Dock = System.Windows.Forms.DockStyle.Top
        Me.LblTituloConsolidado.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTituloConsolidado.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.LblTituloConsolidado.Padding = New System.Windows.Forms.Padding(8, 0, 0, 0)
        Me.LblTituloConsolidado.Size = New System.Drawing.Size(600, 28)
        Me.LblTituloConsolidado.Text = "CONSOLIDADO POR RACIÓN (KG)"
        Me.LblTituloConsolidado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.LblTituloConsolidado.Name = "LblTituloConsolidado"
        '
        'Division
        '
        Me.Division.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Division.Size = New System.Drawing.Size(1384, 547)
        Me.Division.FixedPanel = System.Windows.Forms.FixedPanel.Panel2
        Me.Division.Panel1.Controls.Add(Me.dtgListadoPreparacionRacion)
        Me.Division.Panel1.Controls.Add(Me.LblTituloViajes)
        Me.Division.Panel2.Controls.Add(Me.DtgListadoConsolidadoRacion)
        Me.Division.Panel2.Controls.Add(Me.LblTituloConsolidado)
        Me.Division.SplitterDistance = 950
        Me.Division.SplitterWidth = 6
        Me.Division.TabIndex = 1
        Me.Division.Name = "Division"
        '
        'Ptbx_Cargando
        '
        Me.Ptbx_Cargando.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Ptbx_Cargando.Image = Global.Formularios.My.Resources.Resources.loader
        Me.Ptbx_Cargando.Location = New System.Drawing.Point(671, 420)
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
        'FrmReporteRecepcionxCampana
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1384, 761)
        Me.Controls.Add(Me.Ptbx_Cargando)
        Me.Controls.Add(Me.Division)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.BarraOpciones)
        Me.MinimizeBox = False
        Me.Name = "FrmReporteRecepcionxCampana"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "RECEPCIÓN DE ALIMENTO POR CAMPAÑA"
        Me.Division.Panel1.ResumeLayout(False)
        Me.Division.Panel2.ResumeLayout(False)
        CType(Me.CmbUbicacion, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.CmbCampaña, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtgListadoPreparacionRacion, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DtgListadoConsolidadoRacion, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Division, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Ptbx_Cargando, System.ComponentModel.ISupportInitialize).EndInit()
        Me.BarraOpciones.ResumeLayout(False)
        Me.BarraOpciones.PerformLayout()
        Me.GrupoFiltros.ResumeLayout(False)
        Me.GrupoFiltros.PerformLayout()
        Me.PanelAyuda.ResumeLayout(False)
        Me.PanelAyuda.PerformLayout()
        Me.PanelEncabezado.ResumeLayout(False)
        Me.PanelEncabezado.PerformLayout()
        Me.TablaViajes.ResumeLayout(False)
        Me.TablaViajes.PerformLayout()
        Me.TarjetaViajes.ResumeLayout(False)
        Me.TarjetaViajes.PerformLayout()
        Me.TablaEnviado.ResumeLayout(False)
        Me.TablaEnviado.PerformLayout()
        Me.TarjetaEnviado.ResumeLayout(False)
        Me.TarjetaEnviado.PerformLayout()
        Me.TablaRecibido.ResumeLayout(False)
        Me.TablaRecibido.PerformLayout()
        Me.TarjetaRecibido.ResumeLayout(False)
        Me.TarjetaRecibido.PerformLayout()
        Me.TablaCamino.ResumeLayout(False)
        Me.TablaCamino.PerformLayout()
        Me.TarjetaCamino.ResumeLayout(False)
        Me.TarjetaCamino.PerformLayout()
        Me.TablaTarjetas.ResumeLayout(False)
        Me.TablaTarjetas.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Division.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnExportar As System.Windows.Forms.ToolStripButton
    Friend WithEvents btncerrar As System.Windows.Forms.ToolStripButton
    Friend WithEvents BarraOpciones As System.Windows.Forms.ToolStrip
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents CmbAnios As System.Windows.Forms.ComboBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents CmbUbicacion As Infragistics.Win.UltraWinGrid.UltraCombo
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents CmbCampaña As Infragistics.Win.UltraWinGrid.UltraCombo
    Friend WithEvents btnBuscar As System.Windows.Forms.Button
    Friend WithEvents GrupoFiltros As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents BtnConsulta As System.Windows.Forms.Button
    Friend WithEvents PanelAyuda As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents PanelEncabezado As System.Windows.Forms.Panel
    Friend WithEvents TitViajes As System.Windows.Forms.Label
    Friend WithEvents LblViajes As System.Windows.Forms.Label
    Friend WithEvents TitEntregados As System.Windows.Forms.Label
    Friend WithEvents LblEntregados As System.Windows.Forms.Label
    Friend WithEvents TitAnulados As System.Windows.Forms.Label
    Friend WithEvents LblAnulados As System.Windows.Forms.Label
    Friend WithEvents TablaViajes As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents TituloViajes As System.Windows.Forms.Label
    Friend WithEvents FranjaViajes As System.Windows.Forms.Panel
    Friend WithEvents TarjetaViajes As System.Windows.Forms.Panel
    Friend WithEvents TitEnviado As System.Windows.Forms.Label
    Friend WithEvents LblEnviado As System.Windows.Forms.Label
    Friend WithEvents TitRaciones As System.Windows.Forms.Label
    Friend WithEvents LblRaciones As System.Windows.Forms.Label
    Friend WithEvents TablaEnviado As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents TituloEnviado As System.Windows.Forms.Label
    Friend WithEvents FranjaEnviado As System.Windows.Forms.Panel
    Friend WithEvents TarjetaEnviado As System.Windows.Forms.Panel
    Friend WithEvents TitRecibido As System.Windows.Forms.Label
    Friend WithEvents LblRecibido As System.Windows.Forms.Label
    Friend WithEvents TitPorcRecibido As System.Windows.Forms.Label
    Friend WithEvents LblPorcRecibido As System.Windows.Forms.Label
    Friend WithEvents TitMerma As System.Windows.Forms.Label
    Friend WithEvents LblMerma As System.Windows.Forms.Label
    Friend WithEvents TablaRecibido As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents TituloRecibido As System.Windows.Forms.Label
    Friend WithEvents FranjaRecibido As System.Windows.Forms.Panel
    Friend WithEvents TarjetaRecibido As System.Windows.Forms.Panel
    Friend WithEvents TitEnCamino As System.Windows.Forms.Label
    Friend WithEvents LblEnCamino As System.Windows.Forms.Label
    Friend WithEvents TitPendientes As System.Windows.Forms.Label
    Friend WithEvents LblPendientes As System.Windows.Forms.Label
    Friend WithEvents TablaCamino As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents TituloCamino As System.Windows.Forms.Label
    Friend WithEvents FranjaCamino As System.Windows.Forms.Panel
    Friend WithEvents TarjetaCamino As System.Windows.Forms.Panel
    Friend WithEvents TablaTarjetas As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents dtgListadoPreparacionRacion As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents LblTituloViajes As System.Windows.Forms.Label
    Friend WithEvents DtgListadoConsolidadoRacion As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents LblTituloConsolidado As System.Windows.Forms.Label
    Friend WithEvents Division As System.Windows.Forms.SplitContainer
    Friend WithEvents Ptbx_Cargando As System.Windows.Forms.PictureBox
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents Ayuda As System.Windows.Forms.ToolTip
End Class
