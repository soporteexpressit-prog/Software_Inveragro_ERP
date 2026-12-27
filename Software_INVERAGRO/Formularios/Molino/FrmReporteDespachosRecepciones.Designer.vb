<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmReporteDespachosRecepciones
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
        Me.btnExportarNpea = New System.Windows.Forms.ToolStripButton()
        Me.btncerrar = New System.Windows.Forms.ToolStripButton()
        Me.BarraOpciones = New System.Windows.Forms.ToolStrip()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.CmbAnios = New System.Windows.Forms.ComboBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.NumSemana = New System.Windows.Forms.NumericUpDown()
        Me.lblPeriodo = New System.Windows.Forms.Label()
        Me.btnBuscar = New System.Windows.Forms.Button()
        Me.GrupoFiltros = New System.Windows.Forms.FlowLayoutPanel()
        Me.BtnConsulta = New System.Windows.Forms.Button()
        Me.PanelAyuda = New System.Windows.Forms.FlowLayoutPanel()
        Me.PanelEncabezado = New System.Windows.Forms.Panel()
        Me.TitPedida = New System.Windows.Forms.Label()
        Me.LblPedida = New System.Windows.Forms.Label()
        Me.TitPedidos = New System.Windows.Forms.Label()
        Me.LblPedidos = New System.Windows.Forms.Label()
        Me.TablaPedido = New System.Windows.Forms.TableLayoutPanel()
        Me.TituloPedido = New System.Windows.Forms.Label()
        Me.FranjaPedido = New System.Windows.Forms.Panel()
        Me.TarjetaPedido = New System.Windows.Forms.Panel()
        Me.TitDespachada = New System.Windows.Forms.Label()
        Me.LblDespachada = New System.Windows.Forms.Label()
        Me.TitSacosDespacho = New System.Windows.Forms.Label()
        Me.LblSacosDespacho = New System.Windows.Forms.Label()
        Me.TitPorcDespacho = New System.Windows.Forms.Label()
        Me.LblPorcDespacho = New System.Windows.Forms.Label()
        Me.TablaDespacho = New System.Windows.Forms.TableLayoutPanel()
        Me.TituloDespacho = New System.Windows.Forms.Label()
        Me.FranjaDespacho = New System.Windows.Forms.Panel()
        Me.TarjetaDespacho = New System.Windows.Forms.Panel()
        Me.TitRecepcionada = New System.Windows.Forms.Label()
        Me.LblRecepcionada = New System.Windows.Forms.Label()
        Me.TitSacosRecepcion = New System.Windows.Forms.Label()
        Me.LblSacosRecepcion = New System.Windows.Forms.Label()
        Me.TitPorcRecepcion = New System.Windows.Forms.Label()
        Me.LblPorcRecepcion = New System.Windows.Forms.Label()
        Me.TablaRecepcion = New System.Windows.Forms.TableLayoutPanel()
        Me.TituloRecepcion = New System.Windows.Forms.Label()
        Me.FranjaRecepcion = New System.Windows.Forms.Panel()
        Me.TarjetaRecepcion = New System.Windows.Forms.Panel()
        Me.TitDiferencia = New System.Windows.Forms.Label()
        Me.LblDiferencia = New System.Windows.Forms.Label()
        Me.TitSinRecepcion = New System.Windows.Forms.Label()
        Me.LblSinRecepcion = New System.Windows.Forms.Label()
        Me.TitSinDespacho = New System.Windows.Forms.Label()
        Me.LblSinDespacho = New System.Windows.Forms.Label()
        Me.TablaDiferencia = New System.Windows.Forms.TableLayoutPanel()
        Me.TituloDiferencia = New System.Windows.Forms.Label()
        Me.FranjaDiferencia = New System.Windows.Forms.Panel()
        Me.TarjetaDiferencia = New System.Windows.Forms.Panel()
        Me.TablaTarjetas = New System.Windows.Forms.TableLayoutPanel()
        Me.ColorPanelLeyenda0 = New System.Windows.Forms.Label()
        Me.TextoPanelLeyenda0 = New System.Windows.Forms.Label()
        Me.ColorPanelLeyenda1 = New System.Windows.Forms.Label()
        Me.TextoPanelLeyenda1 = New System.Windows.Forms.Label()
        Me.ColorPanelLeyenda2 = New System.Windows.Forms.Label()
        Me.TextoPanelLeyenda2 = New System.Windows.Forms.Label()
        Me.PanelLeyenda = New System.Windows.Forms.FlowLayoutPanel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.dtgListado = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.Ptbx_Cargando = New System.Windows.Forms.PictureBox()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.Ayuda = New System.Windows.Forms.ToolTip(Me.components)
        Me.BarraOpciones.SuspendLayout()
        Me.GrupoFiltros.SuspendLayout()
        Me.PanelAyuda.SuspendLayout()
        Me.PanelEncabezado.SuspendLayout()
        Me.TablaPedido.SuspendLayout()
        Me.TarjetaPedido.SuspendLayout()
        Me.TablaDespacho.SuspendLayout()
        Me.TarjetaDespacho.SuspendLayout()
        Me.TablaRecepcion.SuspendLayout()
        Me.TarjetaRecepcion.SuspendLayout()
        Me.TablaDiferencia.SuspendLayout()
        Me.TarjetaDiferencia.SuspendLayout()
        Me.TablaTarjetas.SuspendLayout()
        Me.PanelLeyenda.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.NumSemana, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtgListado, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Ptbx_Cargando, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'btnExportarNpea
        '
        Me.btnExportarNpea.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExportarNpea.ForeColor = System.Drawing.Color.White
        Me.btnExportarNpea.Image = Global.Formularios.My.Resources.Resources.exportar2
        Me.btnExportarNpea.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnExportarNpea.Margin = New System.Windows.Forms.Padding(5)
        Me.btnExportarNpea.Padding = New System.Windows.Forms.Padding(2)
        Me.btnExportarNpea.Text = "Exportar"
        Me.btnExportarNpea.Name = "btnExportarNpea"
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
        Me.BarraOpciones.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.btnExportarNpea, Me.btncerrar})
        Me.BarraOpciones.Size = New System.Drawing.Size(1384, 38)
        Me.BarraOpciones.TabIndex = 9
        Me.BarraOpciones.Name = "BarraOpciones"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label1.Margin = New System.Windows.Forms.Padding(14, 17, 4, 0)
        Me.Label1.Text = "Año :"
        Me.Label1.Name = "Label1"
        '
        'CmbAnios
        '
        Me.CmbAnios.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbAnios.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmbAnios.Margin = New System.Windows.Forms.Padding(0, 13, 12, 0)
        Me.CmbAnios.Size = New System.Drawing.Size(90, 26)
        Me.CmbAnios.TabIndex = 0
        Me.CmbAnios.Name = "CmbAnios"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Verdana", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label4.Margin = New System.Windows.Forms.Padding(14, 17, 4, 0)
        Me.Label4.Text = "Semana :"
        Me.Label4.Name = "Label4"
        '
        'NumSemana
        '
        Me.NumSemana.Font = New System.Drawing.Font("Verdana", 10.5!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NumSemana.Margin = New System.Windows.Forms.Padding(0, 13, 12, 0)
        Me.NumSemana.Maximum = New Decimal(New Integer() {53, 0, 0, 0})
        Me.NumSemana.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.NumSemana.Size = New System.Drawing.Size(66, 25)
        Me.NumSemana.TabIndex = 1
        Me.NumSemana.Value = New Decimal(New Integer() {1, 0, 0, 0})
        Me.NumSemana.Name = "NumSemana"
        '
        'lblPeriodo
        '
        Me.lblPeriodo.AutoSize = True
        Me.lblPeriodo.Font = New System.Drawing.Font("Verdana", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPeriodo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lblPeriodo.Margin = New System.Windows.Forms.Padding(10, 16, 0, 0)
        Me.lblPeriodo.Text = "-"
        Me.lblPeriodo.Name = "lblPeriodo"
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
        Me.GrupoFiltros.Controls.Add(Me.Label1)
        Me.GrupoFiltros.Controls.Add(Me.CmbAnios)
        Me.GrupoFiltros.Controls.Add(Me.Label4)
        Me.GrupoFiltros.Controls.Add(Me.NumSemana)
        Me.GrupoFiltros.Controls.Add(Me.lblPeriodo)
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
        'TitPedida
        '
        Me.TitPedida.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitPedida.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitPedida.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitPedida.Margin = New System.Windows.Forms.Padding(0)
        Me.TitPedida.Text = "Cantidad pedida:"
        Me.TitPedida.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitPedida.Name = "TitPedida"
        '
        'LblPedida
        '
        Me.LblPedida.AutoSize = True
        Me.LblPedida.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblPedida.Font = New System.Drawing.Font("Verdana", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblPedida.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(105, Byte), Integer))
        Me.LblPedida.Margin = New System.Windows.Forms.Padding(0)
        Me.LblPedida.Text = "0"
        Me.LblPedida.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblPedida.Name = "LblPedida"
        '
        'TitPedidos
        '
        Me.TitPedidos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitPedidos.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitPedidos.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitPedidos.Margin = New System.Windows.Forms.Padding(0)
        Me.TitPedidos.Text = "N° de pedidos:"
        Me.TitPedidos.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitPedidos.Name = "TitPedidos"
        '
        'LblPedidos
        '
        Me.LblPedidos.AutoSize = True
        Me.LblPedidos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblPedidos.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblPedidos.ForeColor = System.Drawing.Color.Black
        Me.LblPedidos.Margin = New System.Windows.Forms.Padding(0)
        Me.LblPedidos.Text = "0"
        Me.LblPedidos.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblPedidos.Name = "LblPedidos"
        '
        'TablaPedido
        '
        Me.TablaPedido.ColumnCount = 2
        Me.TablaPedido.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaPedido.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TablaPedido.Controls.Add(Me.TitPedida, 0, 0)
        Me.TablaPedido.Controls.Add(Me.LblPedida, 1, 0)
        Me.TablaPedido.Controls.Add(Me.TitPedidos, 0, 1)
        Me.TablaPedido.Controls.Add(Me.LblPedidos, 1, 1)
        Me.TablaPedido.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TablaPedido.Padding = New System.Windows.Forms.Padding(8, 0, 8, 2)
        Me.TablaPedido.RowCount = 4
        Me.TablaPedido.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30.0!))
        Me.TablaPedido.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaPedido.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaPedido.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaPedido.Name = "TablaPedido"
        '
        'TituloPedido
        '
        Me.TituloPedido.Dock = System.Windows.Forms.DockStyle.Top
        Me.TituloPedido.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TituloPedido.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(105, Byte), Integer))
        Me.TituloPedido.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        Me.TituloPedido.Size = New System.Drawing.Size(280, 24)
        Me.TituloPedido.Text = "PEDIDO"
        Me.TituloPedido.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TituloPedido.Name = "TituloPedido"
        '
        'FranjaPedido
        '
        Me.FranjaPedido.BackColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(105, Byte), Integer))
        Me.FranjaPedido.Dock = System.Windows.Forms.DockStyle.Top
        Me.FranjaPedido.Size = New System.Drawing.Size(280, 4)
        Me.FranjaPedido.Name = "FranjaPedido"
        '
        'TarjetaPedido
        '
        Me.TarjetaPedido.Controls.Add(Me.TablaPedido)
        Me.TarjetaPedido.Controls.Add(Me.TituloPedido)
        Me.TarjetaPedido.Controls.Add(Me.FranjaPedido)
        Me.TarjetaPedido.BackColor = System.Drawing.Color.White
        Me.TarjetaPedido.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TarjetaPedido.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TarjetaPedido.Margin = New System.Windows.Forms.Padding(4)
        Me.TarjetaPedido.Name = "TarjetaPedido"
        '
        'TitDespachada
        '
        Me.TitDespachada.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitDespachada.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitDespachada.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitDespachada.Margin = New System.Windows.Forms.Padding(0)
        Me.TitDespachada.Text = "Cantidad despachada:"
        Me.TitDespachada.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitDespachada.Name = "TitDespachada"
        '
        'LblDespachada
        '
        Me.LblDespachada.AutoSize = True
        Me.LblDespachada.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblDespachada.Font = New System.Drawing.Font("Verdana", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblDespachada.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.LblDespachada.Margin = New System.Windows.Forms.Padding(0)
        Me.LblDespachada.Text = "0"
        Me.LblDespachada.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblDespachada.Name = "LblDespachada"
        '
        'TitSacosDespacho
        '
        Me.TitSacosDespacho.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitSacosDespacho.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitSacosDespacho.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitSacosDespacho.Margin = New System.Windows.Forms.Padding(0)
        Me.TitSacosDespacho.Text = "Sacos extra:"
        Me.TitSacosDespacho.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitSacosDespacho.Name = "TitSacosDespacho"
        '
        'LblSacosDespacho
        '
        Me.LblSacosDespacho.AutoSize = True
        Me.LblSacosDespacho.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblSacosDespacho.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblSacosDespacho.ForeColor = System.Drawing.Color.Black
        Me.LblSacosDespacho.Margin = New System.Windows.Forms.Padding(0)
        Me.LblSacosDespacho.Text = "0"
        Me.LblSacosDespacho.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblSacosDespacho.Name = "LblSacosDespacho"
        '
        'TitPorcDespacho
        '
        Me.TitPorcDespacho.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitPorcDespacho.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitPorcDespacho.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitPorcDespacho.Margin = New System.Windows.Forms.Padding(0)
        Me.TitPorcDespacho.Text = "% de lo pedido:"
        Me.TitPorcDespacho.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitPorcDespacho.Name = "TitPorcDespacho"
        '
        'LblPorcDespacho
        '
        Me.LblPorcDespacho.AutoSize = True
        Me.LblPorcDespacho.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblPorcDespacho.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblPorcDespacho.ForeColor = System.Drawing.Color.Black
        Me.LblPorcDespacho.Margin = New System.Windows.Forms.Padding(0)
        Me.LblPorcDespacho.Text = "0"
        Me.LblPorcDespacho.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblPorcDespacho.Name = "LblPorcDespacho"
        '
        'TablaDespacho
        '
        Me.TablaDespacho.ColumnCount = 2
        Me.TablaDespacho.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaDespacho.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TablaDespacho.Controls.Add(Me.TitDespachada, 0, 0)
        Me.TablaDespacho.Controls.Add(Me.LblDespachada, 1, 0)
        Me.TablaDespacho.Controls.Add(Me.TitSacosDespacho, 0, 1)
        Me.TablaDespacho.Controls.Add(Me.LblSacosDespacho, 1, 1)
        Me.TablaDespacho.Controls.Add(Me.TitPorcDespacho, 0, 2)
        Me.TablaDespacho.Controls.Add(Me.LblPorcDespacho, 1, 2)
        Me.TablaDespacho.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TablaDespacho.Padding = New System.Windows.Forms.Padding(8, 0, 8, 2)
        Me.TablaDespacho.RowCount = 4
        Me.TablaDespacho.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30.0!))
        Me.TablaDespacho.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaDespacho.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaDespacho.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaDespacho.Name = "TablaDespacho"
        '
        'TituloDespacho
        '
        Me.TituloDespacho.Dock = System.Windows.Forms.DockStyle.Top
        Me.TituloDespacho.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TituloDespacho.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.TituloDespacho.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        Me.TituloDespacho.Size = New System.Drawing.Size(280, 24)
        Me.TituloDespacho.Text = "DESPACHADO POR MOLINO"
        Me.TituloDespacho.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TituloDespacho.Name = "TituloDespacho"
        '
        'FranjaDespacho
        '
        Me.FranjaDespacho.BackColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.FranjaDespacho.Dock = System.Windows.Forms.DockStyle.Top
        Me.FranjaDespacho.Size = New System.Drawing.Size(280, 4)
        Me.FranjaDespacho.Name = "FranjaDespacho"
        '
        'TarjetaDespacho
        '
        Me.TarjetaDespacho.Controls.Add(Me.TablaDespacho)
        Me.TarjetaDespacho.Controls.Add(Me.TituloDespacho)
        Me.TarjetaDespacho.Controls.Add(Me.FranjaDespacho)
        Me.TarjetaDespacho.BackColor = System.Drawing.Color.White
        Me.TarjetaDespacho.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TarjetaDespacho.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TarjetaDespacho.Margin = New System.Windows.Forms.Padding(4)
        Me.TarjetaDespacho.Name = "TarjetaDespacho"
        '
        'TitRecepcionada
        '
        Me.TitRecepcionada.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitRecepcionada.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitRecepcionada.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitRecepcionada.Margin = New System.Windows.Forms.Padding(0)
        Me.TitRecepcionada.Text = "Cantidad recepcionada:"
        Me.TitRecepcionada.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitRecepcionada.Name = "TitRecepcionada"
        '
        'LblRecepcionada
        '
        Me.LblRecepcionada.AutoSize = True
        Me.LblRecepcionada.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblRecepcionada.Font = New System.Drawing.Font("Verdana", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblRecepcionada.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.LblRecepcionada.Margin = New System.Windows.Forms.Padding(0)
        Me.LblRecepcionada.Text = "0"
        Me.LblRecepcionada.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblRecepcionada.Name = "LblRecepcionada"
        '
        'TitSacosRecepcion
        '
        Me.TitSacosRecepcion.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitSacosRecepcion.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitSacosRecepcion.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitSacosRecepcion.Margin = New System.Windows.Forms.Padding(0)
        Me.TitSacosRecepcion.Text = "Sacos extra:"
        Me.TitSacosRecepcion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitSacosRecepcion.Name = "TitSacosRecepcion"
        '
        'LblSacosRecepcion
        '
        Me.LblSacosRecepcion.AutoSize = True
        Me.LblSacosRecepcion.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblSacosRecepcion.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblSacosRecepcion.ForeColor = System.Drawing.Color.Black
        Me.LblSacosRecepcion.Margin = New System.Windows.Forms.Padding(0)
        Me.LblSacosRecepcion.Text = "0"
        Me.LblSacosRecepcion.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblSacosRecepcion.Name = "LblSacosRecepcion"
        '
        'TitPorcRecepcion
        '
        Me.TitPorcRecepcion.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitPorcRecepcion.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitPorcRecepcion.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitPorcRecepcion.Margin = New System.Windows.Forms.Padding(0)
        Me.TitPorcRecepcion.Text = "% de lo despachado:"
        Me.TitPorcRecepcion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitPorcRecepcion.Name = "TitPorcRecepcion"
        '
        'LblPorcRecepcion
        '
        Me.LblPorcRecepcion.AutoSize = True
        Me.LblPorcRecepcion.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblPorcRecepcion.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblPorcRecepcion.ForeColor = System.Drawing.Color.Black
        Me.LblPorcRecepcion.Margin = New System.Windows.Forms.Padding(0)
        Me.LblPorcRecepcion.Text = "0"
        Me.LblPorcRecepcion.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblPorcRecepcion.Name = "LblPorcRecepcion"
        '
        'TablaRecepcion
        '
        Me.TablaRecepcion.ColumnCount = 2
        Me.TablaRecepcion.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaRecepcion.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TablaRecepcion.Controls.Add(Me.TitRecepcionada, 0, 0)
        Me.TablaRecepcion.Controls.Add(Me.LblRecepcionada, 1, 0)
        Me.TablaRecepcion.Controls.Add(Me.TitSacosRecepcion, 0, 1)
        Me.TablaRecepcion.Controls.Add(Me.LblSacosRecepcion, 1, 1)
        Me.TablaRecepcion.Controls.Add(Me.TitPorcRecepcion, 0, 2)
        Me.TablaRecepcion.Controls.Add(Me.LblPorcRecepcion, 1, 2)
        Me.TablaRecepcion.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TablaRecepcion.Padding = New System.Windows.Forms.Padding(8, 0, 8, 2)
        Me.TablaRecepcion.RowCount = 4
        Me.TablaRecepcion.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30.0!))
        Me.TablaRecepcion.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaRecepcion.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaRecepcion.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaRecepcion.Name = "TablaRecepcion"
        '
        'TituloRecepcion
        '
        Me.TituloRecepcion.Dock = System.Windows.Forms.DockStyle.Top
        Me.TituloRecepcion.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TituloRecepcion.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TituloRecepcion.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        Me.TituloRecepcion.Size = New System.Drawing.Size(280, 24)
        Me.TituloRecepcion.Text = "RECEPCIONADO EN PLANTEL"
        Me.TituloRecepcion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TituloRecepcion.Name = "TituloRecepcion"
        '
        'FranjaRecepcion
        '
        Me.FranjaRecepcion.BackColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.FranjaRecepcion.Dock = System.Windows.Forms.DockStyle.Top
        Me.FranjaRecepcion.Size = New System.Drawing.Size(280, 4)
        Me.FranjaRecepcion.Name = "FranjaRecepcion"
        '
        'TarjetaRecepcion
        '
        Me.TarjetaRecepcion.Controls.Add(Me.TablaRecepcion)
        Me.TarjetaRecepcion.Controls.Add(Me.TituloRecepcion)
        Me.TarjetaRecepcion.Controls.Add(Me.FranjaRecepcion)
        Me.TarjetaRecepcion.BackColor = System.Drawing.Color.White
        Me.TarjetaRecepcion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TarjetaRecepcion.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TarjetaRecepcion.Margin = New System.Windows.Forms.Padding(4)
        Me.TarjetaRecepcion.Name = "TarjetaRecepcion"
        '
        'TitDiferencia
        '
        Me.TitDiferencia.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitDiferencia.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitDiferencia.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitDiferencia.Margin = New System.Windows.Forms.Padding(0)
        Me.TitDiferencia.Text = "Despachado - recepcionado:"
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
        'TitSinRecepcion
        '
        Me.TitSinRecepcion.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitSinRecepcion.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitSinRecepcion.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitSinRecepcion.Margin = New System.Windows.Forms.Padding(0)
        Me.TitSinRecepcion.Text = "Pedidos sin recepcionar:"
        Me.TitSinRecepcion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitSinRecepcion.Name = "TitSinRecepcion"
        '
        'LblSinRecepcion
        '
        Me.LblSinRecepcion.AutoSize = True
        Me.LblSinRecepcion.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblSinRecepcion.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblSinRecepcion.ForeColor = System.Drawing.Color.Black
        Me.LblSinRecepcion.Margin = New System.Windows.Forms.Padding(0)
        Me.LblSinRecepcion.Text = "0"
        Me.LblSinRecepcion.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblSinRecepcion.Name = "LblSinRecepcion"
        '
        'TitSinDespacho
        '
        Me.TitSinDespacho.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitSinDespacho.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitSinDespacho.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitSinDespacho.Margin = New System.Windows.Forms.Padding(0)
        Me.TitSinDespacho.Text = "Pedidos sin despachar:"
        Me.TitSinDespacho.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitSinDespacho.Name = "TitSinDespacho"
        '
        'LblSinDespacho
        '
        Me.LblSinDespacho.AutoSize = True
        Me.LblSinDespacho.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblSinDespacho.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblSinDespacho.ForeColor = System.Drawing.Color.Black
        Me.LblSinDespacho.Margin = New System.Windows.Forms.Padding(0)
        Me.LblSinDespacho.Text = "0"
        Me.LblSinDespacho.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblSinDespacho.Name = "LblSinDespacho"
        '
        'TablaDiferencia
        '
        Me.TablaDiferencia.ColumnCount = 2
        Me.TablaDiferencia.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaDiferencia.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TablaDiferencia.Controls.Add(Me.TitDiferencia, 0, 0)
        Me.TablaDiferencia.Controls.Add(Me.LblDiferencia, 1, 0)
        Me.TablaDiferencia.Controls.Add(Me.TitSinRecepcion, 0, 1)
        Me.TablaDiferencia.Controls.Add(Me.LblSinRecepcion, 1, 1)
        Me.TablaDiferencia.Controls.Add(Me.TitSinDespacho, 0, 2)
        Me.TablaDiferencia.Controls.Add(Me.LblSinDespacho, 1, 2)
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
        Me.TablaTarjetas.ColumnCount = 4
        Me.TablaTarjetas.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TablaTarjetas.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TablaTarjetas.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TablaTarjetas.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.TablaTarjetas.Controls.Add(Me.TarjetaPedido, 0, 0)
        Me.TablaTarjetas.Controls.Add(Me.TarjetaDespacho, 1, 0)
        Me.TablaTarjetas.Controls.Add(Me.TarjetaRecepcion, 2, 0)
        Me.TablaTarjetas.Controls.Add(Me.TarjetaDiferencia, 3, 0)
        Me.TablaTarjetas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TablaTarjetas.Padding = New System.Windows.Forms.Padding(6, 0, 6, 4)
        Me.TablaTarjetas.RowCount = 1
        Me.TablaTarjetas.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaTarjetas.TabIndex = 1
        Me.TablaTarjetas.Name = "TablaTarjetas"
        '
        'ColorPanelLeyenda0
        '
        Me.ColorPanelLeyenda0.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(205, Byte), Integer))
        Me.ColorPanelLeyenda0.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ColorPanelLeyenda0.Margin = New System.Windows.Forms.Padding(12, 6, 4, 0)
        Me.ColorPanelLeyenda0.Size = New System.Drawing.Size(18, 16)
        Me.ColorPanelLeyenda0.Name = "ColorPanelLeyenda0"
        '
        'TextoPanelLeyenda0
        '
        Me.TextoPanelLeyenda0.AutoSize = True
        Me.TextoPanelLeyenda0.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextoPanelLeyenda0.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TextoPanelLeyenda0.Margin = New System.Windows.Forms.Padding(0, 7, 8, 0)
        Me.TextoPanelLeyenda0.Text = "Despachado, pero el plantel aún no recepciona nada"
        Me.TextoPanelLeyenda0.Name = "TextoPanelLeyenda0"
        '
        'ColorPanelLeyenda1
        '
        Me.ColorPanelLeyenda1.BackColor = System.Drawing.Color.FromArgb(CType(CType(234, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.ColorPanelLeyenda1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ColorPanelLeyenda1.Margin = New System.Windows.Forms.Padding(12, 6, 4, 0)
        Me.ColorPanelLeyenda1.Size = New System.Drawing.Size(18, 16)
        Me.ColorPanelLeyenda1.Name = "ColorPanelLeyenda1"
        '
        'TextoPanelLeyenda1
        '
        Me.TextoPanelLeyenda1.AutoSize = True
        Me.TextoPanelLeyenda1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextoPanelLeyenda1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TextoPanelLeyenda1.Margin = New System.Windows.Forms.Padding(0, 7, 8, 0)
        Me.TextoPanelLeyenda1.Text = "Despachado"
        Me.TextoPanelLeyenda1.Name = "TextoPanelLeyenda1"
        '
        'ColorPanelLeyenda2
        '
        Me.ColorPanelLeyenda2.BackColor = System.Drawing.Color.FromArgb(CType(CType(220, Byte), Integer), CType(CType(240, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.ColorPanelLeyenda2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.ColorPanelLeyenda2.Margin = New System.Windows.Forms.Padding(12, 6, 4, 0)
        Me.ColorPanelLeyenda2.Size = New System.Drawing.Size(18, 16)
        Me.ColorPanelLeyenda2.Name = "ColorPanelLeyenda2"
        '
        'TextoPanelLeyenda2
        '
        Me.TextoPanelLeyenda2.AutoSize = True
        Me.TextoPanelLeyenda2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextoPanelLeyenda2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TextoPanelLeyenda2.Margin = New System.Windows.Forms.Padding(0, 7, 8, 0)
        Me.TextoPanelLeyenda2.Text = "Recepcionado"
        Me.TextoPanelLeyenda2.Name = "TextoPanelLeyenda2"
        '
        'PanelLeyenda
        '
        Me.PanelLeyenda.Controls.Add(Me.ColorPanelLeyenda0)
        Me.PanelLeyenda.Controls.Add(Me.TextoPanelLeyenda0)
        Me.PanelLeyenda.Controls.Add(Me.ColorPanelLeyenda1)
        Me.PanelLeyenda.Controls.Add(Me.TextoPanelLeyenda1)
        Me.PanelLeyenda.Controls.Add(Me.ColorPanelLeyenda2)
        Me.PanelLeyenda.Controls.Add(Me.TextoPanelLeyenda2)
        Me.PanelLeyenda.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.PanelLeyenda.Size = New System.Drawing.Size(1384, 28)
        Me.PanelLeyenda.WrapContents = False
        Me.PanelLeyenda.Name = "PanelLeyenda"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.TablaTarjetas)
        Me.Panel2.Controls.Add(Me.PanelLeyenda)
        Me.Panel2.Controls.Add(Me.PanelEncabezado)
        Me.Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Size = New System.Drawing.Size(1384, 200)
        Me.Panel2.TabIndex = 0
        Me.Panel2.Name = "Panel2"
        '
        'dtgListado
        '
        Me.dtgListado.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dtgListado.Size = New System.Drawing.Size(1384, 523)
        Me.dtgListado.TabIndex = 1
        Me.dtgListado.Name = "dtgListado"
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
        'FrmReporteDespachosRecepciones
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1384, 761)
        Me.Controls.Add(Me.Ptbx_Cargando)
        Me.Controls.Add(Me.dtgListado)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.BarraOpciones)
        Me.MinimizeBox = False
        Me.Name = "FrmReporteDespachosRecepciones"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "REPORTE DE DESPACHOS Y RECEPCIONES"
        CType(Me.NumSemana, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtgListado, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Ptbx_Cargando, System.ComponentModel.ISupportInitialize).EndInit()
        Me.BarraOpciones.ResumeLayout(False)
        Me.BarraOpciones.PerformLayout()
        Me.GrupoFiltros.ResumeLayout(False)
        Me.GrupoFiltros.PerformLayout()
        Me.PanelAyuda.ResumeLayout(False)
        Me.PanelAyuda.PerformLayout()
        Me.PanelEncabezado.ResumeLayout(False)
        Me.PanelEncabezado.PerformLayout()
        Me.TablaPedido.ResumeLayout(False)
        Me.TablaPedido.PerformLayout()
        Me.TarjetaPedido.ResumeLayout(False)
        Me.TarjetaPedido.PerformLayout()
        Me.TablaDespacho.ResumeLayout(False)
        Me.TablaDespacho.PerformLayout()
        Me.TarjetaDespacho.ResumeLayout(False)
        Me.TarjetaDespacho.PerformLayout()
        Me.TablaRecepcion.ResumeLayout(False)
        Me.TablaRecepcion.PerformLayout()
        Me.TarjetaRecepcion.ResumeLayout(False)
        Me.TarjetaRecepcion.PerformLayout()
        Me.TablaDiferencia.ResumeLayout(False)
        Me.TablaDiferencia.PerformLayout()
        Me.TarjetaDiferencia.ResumeLayout(False)
        Me.TarjetaDiferencia.PerformLayout()
        Me.TablaTarjetas.ResumeLayout(False)
        Me.TablaTarjetas.PerformLayout()
        Me.PanelLeyenda.ResumeLayout(False)
        Me.PanelLeyenda.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnExportarNpea As System.Windows.Forms.ToolStripButton
    Friend WithEvents btncerrar As System.Windows.Forms.ToolStripButton
    Friend WithEvents BarraOpciones As System.Windows.Forms.ToolStrip
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents CmbAnios As System.Windows.Forms.ComboBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents NumSemana As System.Windows.Forms.NumericUpDown
    Friend WithEvents lblPeriodo As System.Windows.Forms.Label
    Friend WithEvents btnBuscar As System.Windows.Forms.Button
    Friend WithEvents GrupoFiltros As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents BtnConsulta As System.Windows.Forms.Button
    Friend WithEvents PanelAyuda As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents PanelEncabezado As System.Windows.Forms.Panel
    Friend WithEvents TitPedida As System.Windows.Forms.Label
    Friend WithEvents LblPedida As System.Windows.Forms.Label
    Friend WithEvents TitPedidos As System.Windows.Forms.Label
    Friend WithEvents LblPedidos As System.Windows.Forms.Label
    Friend WithEvents TablaPedido As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents TituloPedido As System.Windows.Forms.Label
    Friend WithEvents FranjaPedido As System.Windows.Forms.Panel
    Friend WithEvents TarjetaPedido As System.Windows.Forms.Panel
    Friend WithEvents TitDespachada As System.Windows.Forms.Label
    Friend WithEvents LblDespachada As System.Windows.Forms.Label
    Friend WithEvents TitSacosDespacho As System.Windows.Forms.Label
    Friend WithEvents LblSacosDespacho As System.Windows.Forms.Label
    Friend WithEvents TitPorcDespacho As System.Windows.Forms.Label
    Friend WithEvents LblPorcDespacho As System.Windows.Forms.Label
    Friend WithEvents TablaDespacho As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents TituloDespacho As System.Windows.Forms.Label
    Friend WithEvents FranjaDespacho As System.Windows.Forms.Panel
    Friend WithEvents TarjetaDespacho As System.Windows.Forms.Panel
    Friend WithEvents TitRecepcionada As System.Windows.Forms.Label
    Friend WithEvents LblRecepcionada As System.Windows.Forms.Label
    Friend WithEvents TitSacosRecepcion As System.Windows.Forms.Label
    Friend WithEvents LblSacosRecepcion As System.Windows.Forms.Label
    Friend WithEvents TitPorcRecepcion As System.Windows.Forms.Label
    Friend WithEvents LblPorcRecepcion As System.Windows.Forms.Label
    Friend WithEvents TablaRecepcion As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents TituloRecepcion As System.Windows.Forms.Label
    Friend WithEvents FranjaRecepcion As System.Windows.Forms.Panel
    Friend WithEvents TarjetaRecepcion As System.Windows.Forms.Panel
    Friend WithEvents TitDiferencia As System.Windows.Forms.Label
    Friend WithEvents LblDiferencia As System.Windows.Forms.Label
    Friend WithEvents TitSinRecepcion As System.Windows.Forms.Label
    Friend WithEvents LblSinRecepcion As System.Windows.Forms.Label
    Friend WithEvents TitSinDespacho As System.Windows.Forms.Label
    Friend WithEvents LblSinDespacho As System.Windows.Forms.Label
    Friend WithEvents TablaDiferencia As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents TituloDiferencia As System.Windows.Forms.Label
    Friend WithEvents FranjaDiferencia As System.Windows.Forms.Panel
    Friend WithEvents TarjetaDiferencia As System.Windows.Forms.Panel
    Friend WithEvents TablaTarjetas As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents ColorPanelLeyenda0 As System.Windows.Forms.Label
    Friend WithEvents TextoPanelLeyenda0 As System.Windows.Forms.Label
    Friend WithEvents ColorPanelLeyenda1 As System.Windows.Forms.Label
    Friend WithEvents TextoPanelLeyenda1 As System.Windows.Forms.Label
    Friend WithEvents ColorPanelLeyenda2 As System.Windows.Forms.Label
    Friend WithEvents TextoPanelLeyenda2 As System.Windows.Forms.Label
    Friend WithEvents PanelLeyenda As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents dtgListado As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents Ptbx_Cargando As System.Windows.Forms.PictureBox
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents Ayuda As System.Windows.Forms.ToolTip
End Class
