<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmReporteAnimalesPlantel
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
        Me.LblCampaña = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.LblTotalAnimales = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.LblAproxVentaSemana = New System.Windows.Forms.Label()
        Me.PanelTitulo = New System.Windows.Forms.FlowLayoutPanel()
        Me.LblVer = New System.Windows.Forms.Label()
        Me.RtnGeneral = New System.Windows.Forms.RadioButton()
        Me.RtnMortalidad = New System.Windows.Forms.RadioButton()
        Me.BtnConsulta = New System.Windows.Forms.Button()
        Me.PanelVista = New System.Windows.Forms.FlowLayoutPanel()
        Me.PanelEncabezado = New System.Windows.Forms.Panel()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.LblIngreso = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.LblRetorno = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.LblVendidos = New System.Windows.Forms.Label()
        Me.TablaAnimales = New System.Windows.Forms.TableLayoutPanel()
        Me.TituloAnimales = New System.Windows.Forms.Label()
        Me.FranjaAnimales = New System.Windows.Forms.Panel()
        Me.TarjetaAnimales = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.LblTotalMortalidad = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.PorcentajeMortalidadCampana = New System.Windows.Forms.Label()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.LblEmergencia = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.PorcentajeEmergenciaCampaña = New System.Windows.Forms.Label()
        Me.TablaBajas = New System.Windows.Forms.TableLayoutPanel()
        Me.TituloBajas = New System.Windows.Forms.Label()
        Me.FranjaBajas = New System.Windows.Forms.Panel()
        Me.TarjetaBajas = New System.Windows.Forms.Panel()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.LblPesoVenta = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.LblPromedioPesoVenta = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.LblEdadPromedioLote = New System.Windows.Forms.Label()
        Me.TablaVenta = New System.Windows.Forms.TableLayoutPanel()
        Me.TituloVenta = New System.Windows.Forms.Label()
        Me.FranjaVenta = New System.Windows.Forms.Panel()
        Me.TarjetaVenta = New System.Windows.Forms.Panel()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.LblConversionAlimenticia = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.GananciaDiariaPeso = New System.Windows.Forms.Label()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.LblConsumoAlimentoTotalCampaña = New System.Windows.Forms.Label()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.LblPesoTotalBajada = New System.Windows.Forms.Label()
        Me.TablaRendimiento = New System.Windows.Forms.TableLayoutPanel()
        Me.TituloRendimiento = New System.Windows.Forms.Label()
        Me.FranjaRendimiento = New System.Windows.Forms.Panel()
        Me.TarjetaRendimiento = New System.Windows.Forms.Panel()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.LblTotalConsDona = New System.Windows.Forms.Label()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.LblPesoTotalConsDona = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.LblPesoTotalVentaConsDona = New System.Windows.Forms.Label()
        Me.TablaConsumo = New System.Windows.Forms.TableLayoutPanel()
        Me.TituloConsumo = New System.Windows.Forms.Label()
        Me.FranjaConsumo = New System.Windows.Forms.Panel()
        Me.TarjetaConsumo = New System.Windows.Forms.Panel()
        Me.TablaTarjetas = New System.Windows.Forms.TableLayoutPanel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.dtgListado = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.Ptbx_Cargando = New System.Windows.Forms.PictureBox()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.BackgroundWorker2 = New System.ComponentModel.BackgroundWorker()
        Me.Ayuda = New System.Windows.Forms.ToolTip(Me.components)
        Me.ToolStrip1.SuspendLayout()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelVista.SuspendLayout()
        Me.PanelEncabezado.SuspendLayout()
        Me.TablaAnimales.SuspendLayout()
        Me.TarjetaAnimales.SuspendLayout()
        Me.TablaBajas.SuspendLayout()
        Me.TarjetaBajas.SuspendLayout()
        Me.TablaVenta.SuspendLayout()
        Me.TarjetaVenta.SuspendLayout()
        Me.TablaRendimiento.SuspendLayout()
        Me.TarjetaRendimiento.SuspendLayout()
        Me.TablaConsumo.SuspendLayout()
        Me.TarjetaConsumo.SuspendLayout()
        Me.TablaTarjetas.SuspendLayout()
        Me.Panel2.SuspendLayout()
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
        Me.BtnExportar.Name = "BtnExportar"
        Me.BtnExportar.Padding = New System.Windows.Forms.Padding(2)
        Me.BtnExportar.Size = New System.Drawing.Size(125, 30)
        Me.BtnExportar.Text = "Exportar"
        '
        'btnSalir
        '
        Me.btnSalir.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSalir.ForeColor = System.Drawing.Color.White
        Me.btnSalir.Image = Global.Formularios.My.Resources.Resources.salir
        Me.btnSalir.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.btnSalir.Margin = New System.Windows.Forms.Padding(5)
        Me.btnSalir.Name = "btnSalir"
        Me.btnSalir.Padding = New System.Windows.Forms.Padding(2)
        Me.btnSalir.Size = New System.Drawing.Size(84, 30)
        Me.btnSalir.Text = "Salir"
        '
        'ToolStrip1
        '
        Me.ToolStrip1.BackColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BtnExportar, Me.btnSalir})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip1.Name = "ToolStrip1"
        Me.ToolStrip1.Padding = New System.Windows.Forms.Padding(0, 0, 3, 0)
        Me.ToolStrip1.Size = New System.Drawing.Size(2226, 40)
        Me.ToolStrip1.TabIndex = 3
        '
        'LblCampaña
        '
        Me.LblCampaña.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LblCampaña.AutoSize = True
        Me.LblCampaña.Font = New System.Drawing.Font("Verdana", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblCampaña.ForeColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.LblCampaña.Location = New System.Drawing.Point(21, 18)
        Me.LblCampaña.Margin = New System.Windows.Forms.Padding(21, 18, 36, 0)
        Me.LblCampaña.Name = "LblCampaña"
        Me.LblCampaña.Size = New System.Drawing.Size(28, 34)
        Me.LblCampaña.TabIndex = 0
        Me.LblCampaña.Text = "-"
        '
        'Label3
        '
        Me.Label3.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(85, 26)
        Me.Label3.Margin = New System.Windows.Forms.Padding(0, 25, 6, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(312, 25)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "DISPONIBLES PARA VENTA :"
        '
        'LblTotalAnimales
        '
        Me.LblTotalAnimales.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LblTotalAnimales.AutoSize = True
        Me.LblTotalAnimales.Font = New System.Drawing.Font("Verdana", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTotalAnimales.ForeColor = System.Drawing.Color.Black
        Me.LblTotalAnimales.Location = New System.Drawing.Point(403, 18)
        Me.LblTotalAnimales.Margin = New System.Windows.Forms.Padding(0, 18, 36, 0)
        Me.LblTotalAnimales.Name = "LblTotalAnimales"
        Me.LblTotalAnimales.Size = New System.Drawing.Size(35, 34)
        Me.LblTotalAnimales.TabIndex = 2
        Me.LblTotalAnimales.Text = "0"
        '
        'Label4
        '
        Me.Label4.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Verdana", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(474, 26)
        Me.Label4.Margin = New System.Windows.Forms.Padding(0, 25, 6, 0)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(387, 25)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "CANT. APROX. VENTAS X SEMANA :"
        '
        'LblAproxVentaSemana
        '
        Me.LblAproxVentaSemana.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LblAproxVentaSemana.AutoSize = True
        Me.LblAproxVentaSemana.Font = New System.Drawing.Font("Verdana", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblAproxVentaSemana.ForeColor = System.Drawing.Color.Black
        Me.LblAproxVentaSemana.Location = New System.Drawing.Point(867, 18)
        Me.LblAproxVentaSemana.Margin = New System.Windows.Forms.Padding(0, 18, 0, 0)
        Me.LblAproxVentaSemana.Name = "LblAproxVentaSemana"
        Me.LblAproxVentaSemana.Size = New System.Drawing.Size(35, 34)
        Me.LblAproxVentaSemana.TabIndex = 4
        Me.LblAproxVentaSemana.Text = "0"
        '
        'PanelTitulo
        '
        Me.PanelTitulo.Controls.Add(Me.LblCampaña)
        Me.PanelTitulo.Controls.Add(Me.Label3)
        Me.PanelTitulo.Controls.Add(Me.LblTotalAnimales)
        Me.PanelTitulo.Controls.Add(Me.Label4)
        Me.PanelTitulo.Controls.Add(Me.LblAproxVentaSemana)
        Me.PanelTitulo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelTitulo.Location = New System.Drawing.Point(0, 0)
        Me.PanelTitulo.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.PanelTitulo.Name = "PanelTitulo"
        Me.PanelTitulo.Size = New System.Drawing.Size(1583, 80)
        Me.PanelTitulo.TabIndex = 0
        Me.PanelTitulo.WrapContents = False
        '
        'LblVer
        '
        Me.LblVer.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LblVer.AutoSize = True
        Me.LblVer.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblVer.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.LblVer.Location = New System.Drawing.Point(0, 36)
        Me.LblVer.Margin = New System.Windows.Forms.Padding(0, 28, 6, 0)
        Me.LblVer.Name = "LblVer"
        Me.LblVer.Size = New System.Drawing.Size(58, 22)
        Me.LblVer.TabIndex = 0
        Me.LblVer.Text = "Ver :"
        '
        'RtnGeneral
        '
        Me.RtnGeneral.Appearance = System.Windows.Forms.Appearance.Button
        Me.RtnGeneral.Cursor = System.Windows.Forms.Cursors.Hand
        Me.RtnGeneral.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.RtnGeneral.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RtnGeneral.Location = New System.Drawing.Point(64, 15)
        Me.RtnGeneral.Margin = New System.Windows.Forms.Padding(0, 15, 0, 0)
        Me.RtnGeneral.Name = "RtnGeneral"
        Me.RtnGeneral.Size = New System.Drawing.Size(135, 46)
        Me.RtnGeneral.TabIndex = 0
        Me.RtnGeneral.Text = "General"
        Me.RtnGeneral.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.RtnGeneral.UseVisualStyleBackColor = False
        '
        'RtnMortalidad
        '
        Me.RtnMortalidad.Appearance = System.Windows.Forms.Appearance.Button
        Me.RtnMortalidad.Cursor = System.Windows.Forms.Cursors.Hand
        Me.RtnMortalidad.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.RtnMortalidad.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.RtnMortalidad.Location = New System.Drawing.Point(199, 15)
        Me.RtnMortalidad.Margin = New System.Windows.Forms.Padding(0, 15, 0, 0)
        Me.RtnMortalidad.Name = "RtnMortalidad"
        Me.RtnMortalidad.Size = New System.Drawing.Size(135, 46)
        Me.RtnMortalidad.TabIndex = 1
        Me.RtnMortalidad.Text = "Mortalidad"
        Me.RtnMortalidad.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.RtnMortalidad.UseVisualStyleBackColor = False
        '
        'BtnConsulta
        '
        Me.BtnConsulta.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnConsulta.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnConsulta.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.BtnConsulta.Image = Global.Formularios.My.Resources.Resources.boton_de_informacion
        Me.BtnConsulta.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.BtnConsulta.Location = New System.Drawing.Point(364, 11)
        Me.BtnConsulta.Margin = New System.Windows.Forms.Padding(30, 11, 12, 0)
        Me.BtnConsulta.Name = "BtnConsulta"
        Me.BtnConsulta.Padding = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.BtnConsulta.Size = New System.Drawing.Size(267, 55)
        Me.BtnConsulta.TabIndex = 2
        Me.BtnConsulta.Text = "¿Cómo se calcula?"
        Me.BtnConsulta.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.BtnConsulta.UseVisualStyleBackColor = True
        '
        'PanelVista
        '
        Me.PanelVista.AutoSize = True
        Me.PanelVista.Controls.Add(Me.LblVer)
        Me.PanelVista.Controls.Add(Me.RtnGeneral)
        Me.PanelVista.Controls.Add(Me.RtnMortalidad)
        Me.PanelVista.Controls.Add(Me.BtnConsulta)
        Me.PanelVista.Dock = System.Windows.Forms.DockStyle.Right
        Me.PanelVista.Location = New System.Drawing.Point(1583, 0)
        Me.PanelVista.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.PanelVista.Name = "PanelVista"
        Me.PanelVista.Size = New System.Drawing.Size(643, 80)
        Me.PanelVista.TabIndex = 1
        Me.PanelVista.WrapContents = False
        '
        'PanelEncabezado
        '
        Me.PanelEncabezado.Controls.Add(Me.PanelTitulo)
        Me.PanelEncabezado.Controls.Add(Me.PanelVista)
        Me.PanelEncabezado.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelEncabezado.Location = New System.Drawing.Point(0, 0)
        Me.PanelEncabezado.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.PanelEncabezado.Name = "PanelEncabezado"
        Me.PanelEncabezado.Size = New System.Drawing.Size(2226, 80)
        Me.PanelEncabezado.TabIndex = 0
        '
        'Label10
        '
        Me.Label10.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label10.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label10.Location = New System.Drawing.Point(12, 0)
        Me.Label10.Margin = New System.Windows.Forms.Padding(0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(292, 34)
        Me.Label10.TabIndex = 0
        Me.Label10.Text = "Total Ingreso:"
        Me.Label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'LblIngreso
        '
        Me.LblIngreso.AutoSize = True
        Me.LblIngreso.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblIngreso.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblIngreso.ForeColor = System.Drawing.Color.Black
        Me.LblIngreso.Location = New System.Drawing.Point(304, 0)
        Me.LblIngreso.Margin = New System.Windows.Forms.Padding(0)
        Me.LblIngreso.Name = "LblIngreso"
        Me.LblIngreso.Size = New System.Drawing.Size(23, 34)
        Me.LblIngreso.TabIndex = 1
        Me.LblIngreso.Text = "0"
        Me.LblIngreso.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label5
        '
        Me.Label5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label5.Location = New System.Drawing.Point(12, 34)
        Me.Label5.Margin = New System.Windows.Forms.Padding(0)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(292, 34)
        Me.Label5.TabIndex = 2
        Me.Label5.Text = "Total Retorno:"
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'LblRetorno
        '
        Me.LblRetorno.AutoSize = True
        Me.LblRetorno.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblRetorno.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblRetorno.ForeColor = System.Drawing.Color.Black
        Me.LblRetorno.Location = New System.Drawing.Point(304, 34)
        Me.LblRetorno.Margin = New System.Windows.Forms.Padding(0)
        Me.LblRetorno.Name = "LblRetorno"
        Me.LblRetorno.Size = New System.Drawing.Size(23, 34)
        Me.LblRetorno.TabIndex = 3
        Me.LblRetorno.Text = "0"
        Me.LblRetorno.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label8
        '
        Me.Label8.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label8.Location = New System.Drawing.Point(12, 68)
        Me.Label8.Margin = New System.Windows.Forms.Padding(0)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(292, 34)
        Me.Label8.TabIndex = 4
        Me.Label8.Text = "Vendidos:"
        Me.Label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'LblVendidos
        '
        Me.LblVendidos.AutoSize = True
        Me.LblVendidos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblVendidos.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblVendidos.ForeColor = System.Drawing.Color.Green
        Me.LblVendidos.Location = New System.Drawing.Point(304, 68)
        Me.LblVendidos.Margin = New System.Windows.Forms.Padding(0)
        Me.LblVendidos.Name = "LblVendidos"
        Me.LblVendidos.Size = New System.Drawing.Size(23, 34)
        Me.LblVendidos.TabIndex = 5
        Me.LblVendidos.Text = "0"
        Me.LblVendidos.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'TablaAnimales
        '
        Me.TablaAnimales.ColumnCount = 2
        Me.TablaAnimales.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaAnimales.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TablaAnimales.Controls.Add(Me.Label10, 0, 0)
        Me.TablaAnimales.Controls.Add(Me.LblIngreso, 1, 0)
        Me.TablaAnimales.Controls.Add(Me.Label5, 0, 1)
        Me.TablaAnimales.Controls.Add(Me.LblRetorno, 1, 1)
        Me.TablaAnimales.Controls.Add(Me.Label8, 0, 2)
        Me.TablaAnimales.Controls.Add(Me.LblVendidos, 1, 2)
        Me.TablaAnimales.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TablaAnimales.Location = New System.Drawing.Point(0, 43)
        Me.TablaAnimales.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TablaAnimales.Name = "TablaAnimales"
        Me.TablaAnimales.Padding = New System.Windows.Forms.Padding(12, 0, 12, 3)
        Me.TablaAnimales.RowCount = 5
        Me.TablaAnimales.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.TablaAnimales.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.TablaAnimales.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.TablaAnimales.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.TablaAnimales.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaAnimales.Size = New System.Drawing.Size(339, 149)
        Me.TablaAnimales.TabIndex = 0
        '
        'TituloAnimales
        '
        Me.TituloAnimales.Dock = System.Windows.Forms.DockStyle.Top
        Me.TituloAnimales.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TituloAnimales.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TituloAnimales.Location = New System.Drawing.Point(0, 6)
        Me.TituloAnimales.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.TituloAnimales.Name = "TituloAnimales"
        Me.TituloAnimales.Padding = New System.Windows.Forms.Padding(9, 0, 0, 0)
        Me.TituloAnimales.Size = New System.Drawing.Size(339, 37)
        Me.TituloAnimales.TabIndex = 1
        Me.TituloAnimales.Text = "ANIMALES"
        Me.TituloAnimales.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'FranjaAnimales
        '
        Me.FranjaAnimales.BackColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.FranjaAnimales.Dock = System.Windows.Forms.DockStyle.Top
        Me.FranjaAnimales.Location = New System.Drawing.Point(0, 0)
        Me.FranjaAnimales.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.FranjaAnimales.Name = "FranjaAnimales"
        Me.FranjaAnimales.Size = New System.Drawing.Size(339, 6)
        Me.FranjaAnimales.TabIndex = 2
        '
        'TarjetaAnimales
        '
        Me.TarjetaAnimales.BackColor = System.Drawing.Color.White
        Me.TarjetaAnimales.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TarjetaAnimales.Controls.Add(Me.TablaAnimales)
        Me.TarjetaAnimales.Controls.Add(Me.TituloAnimales)
        Me.TarjetaAnimales.Controls.Add(Me.FranjaAnimales)
        Me.TarjetaAnimales.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TarjetaAnimales.Location = New System.Drawing.Point(15, 6)
        Me.TarjetaAnimales.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.TarjetaAnimales.Name = "TarjetaAnimales"
        Me.TarjetaAnimales.Size = New System.Drawing.Size(341, 194)
        Me.TarjetaAnimales.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(12, 0)
        Me.Label1.Margin = New System.Windows.Forms.Padding(0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(402, 34)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Mortalidad Total:"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'LblTotalMortalidad
        '
        Me.LblTotalMortalidad.AutoSize = True
        Me.LblTotalMortalidad.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblTotalMortalidad.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTotalMortalidad.ForeColor = System.Drawing.Color.Red
        Me.LblTotalMortalidad.Location = New System.Drawing.Point(414, 0)
        Me.LblTotalMortalidad.Margin = New System.Windows.Forms.Padding(0)
        Me.LblTotalMortalidad.Name = "LblTotalMortalidad"
        Me.LblTotalMortalidad.Size = New System.Drawing.Size(23, 34)
        Me.LblTotalMortalidad.TabIndex = 1
        Me.LblTotalMortalidad.Text = "0"
        Me.LblTotalMortalidad.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label2
        '
        Me.Label2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(12, 34)
        Me.Label2.Margin = New System.Windows.Forms.Padding(0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(402, 34)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "% Mortalidad Total:"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'PorcentajeMortalidadCampana
        '
        Me.PorcentajeMortalidadCampana.AutoSize = True
        Me.PorcentajeMortalidadCampana.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PorcentajeMortalidadCampana.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PorcentajeMortalidadCampana.ForeColor = System.Drawing.Color.Red
        Me.PorcentajeMortalidadCampana.Location = New System.Drawing.Point(414, 34)
        Me.PorcentajeMortalidadCampana.Margin = New System.Windows.Forms.Padding(0)
        Me.PorcentajeMortalidadCampana.Name = "PorcentajeMortalidadCampana"
        Me.PorcentajeMortalidadCampana.Size = New System.Drawing.Size(23, 34)
        Me.PorcentajeMortalidadCampana.TabIndex = 3
        Me.PorcentajeMortalidadCampana.Text = "0"
        Me.PorcentajeMortalidadCampana.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label15
        '
        Me.Label15.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label15.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label15.Location = New System.Drawing.Point(12, 68)
        Me.Label15.Margin = New System.Windows.Forms.Padding(0)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(402, 34)
        Me.Label15.TabIndex = 4
        Me.Label15.Text = "Emergencia:"
        Me.Label15.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'LblEmergencia
        '
        Me.LblEmergencia.AutoSize = True
        Me.LblEmergencia.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblEmergencia.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblEmergencia.ForeColor = System.Drawing.Color.Green
        Me.LblEmergencia.Location = New System.Drawing.Point(414, 68)
        Me.LblEmergencia.Margin = New System.Windows.Forms.Padding(0)
        Me.LblEmergencia.Name = "LblEmergencia"
        Me.LblEmergencia.Size = New System.Drawing.Size(23, 34)
        Me.LblEmergencia.TabIndex = 5
        Me.LblEmergencia.Text = "0"
        Me.LblEmergencia.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label6
        '
        Me.Label6.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label6.Location = New System.Drawing.Point(12, 102)
        Me.Label6.Margin = New System.Windows.Forms.Padding(0)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(402, 34)
        Me.Label6.TabIndex = 6
        Me.Label6.Text = "% Emergencia Total:"
        Me.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'PorcentajeEmergenciaCampaña
        '
        Me.PorcentajeEmergenciaCampaña.AutoSize = True
        Me.PorcentajeEmergenciaCampaña.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PorcentajeEmergenciaCampaña.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PorcentajeEmergenciaCampaña.ForeColor = System.Drawing.Color.Green
        Me.PorcentajeEmergenciaCampaña.Location = New System.Drawing.Point(414, 102)
        Me.PorcentajeEmergenciaCampaña.Margin = New System.Windows.Forms.Padding(0)
        Me.PorcentajeEmergenciaCampaña.Name = "PorcentajeEmergenciaCampaña"
        Me.PorcentajeEmergenciaCampaña.Size = New System.Drawing.Size(23, 34)
        Me.PorcentajeEmergenciaCampaña.TabIndex = 7
        Me.PorcentajeEmergenciaCampaña.Text = "0"
        Me.PorcentajeEmergenciaCampaña.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'TablaBajas
        '
        Me.TablaBajas.ColumnCount = 2
        Me.TablaBajas.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaBajas.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TablaBajas.Controls.Add(Me.Label1, 0, 0)
        Me.TablaBajas.Controls.Add(Me.LblTotalMortalidad, 1, 0)
        Me.TablaBajas.Controls.Add(Me.Label2, 0, 1)
        Me.TablaBajas.Controls.Add(Me.PorcentajeMortalidadCampana, 1, 1)
        Me.TablaBajas.Controls.Add(Me.Label15, 0, 2)
        Me.TablaBajas.Controls.Add(Me.LblEmergencia, 1, 2)
        Me.TablaBajas.Controls.Add(Me.Label6, 0, 3)
        Me.TablaBajas.Controls.Add(Me.PorcentajeEmergenciaCampaña, 1, 3)
        Me.TablaBajas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TablaBajas.Location = New System.Drawing.Point(0, 43)
        Me.TablaBajas.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TablaBajas.Name = "TablaBajas"
        Me.TablaBajas.Padding = New System.Windows.Forms.Padding(12, 0, 12, 3)
        Me.TablaBajas.RowCount = 5
        Me.TablaBajas.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.TablaBajas.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.TablaBajas.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.TablaBajas.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.TablaBajas.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaBajas.Size = New System.Drawing.Size(449, 149)
        Me.TablaBajas.TabIndex = 0
        '
        'TituloBajas
        '
        Me.TituloBajas.Dock = System.Windows.Forms.DockStyle.Top
        Me.TituloBajas.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TituloBajas.ForeColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.TituloBajas.Location = New System.Drawing.Point(0, 6)
        Me.TituloBajas.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.TituloBajas.Name = "TituloBajas"
        Me.TituloBajas.Padding = New System.Windows.Forms.Padding(9, 0, 0, 0)
        Me.TituloBajas.Size = New System.Drawing.Size(449, 37)
        Me.TituloBajas.TabIndex = 1
        Me.TituloBajas.Text = "MORTALIDAD Y EMERGENCIA"
        Me.TituloBajas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'FranjaBajas
        '
        Me.FranjaBajas.BackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.FranjaBajas.Dock = System.Windows.Forms.DockStyle.Top
        Me.FranjaBajas.Location = New System.Drawing.Point(0, 0)
        Me.FranjaBajas.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.FranjaBajas.Name = "FranjaBajas"
        Me.FranjaBajas.Size = New System.Drawing.Size(449, 6)
        Me.FranjaBajas.TabIndex = 2
        '
        'TarjetaBajas
        '
        Me.TarjetaBajas.BackColor = System.Drawing.Color.White
        Me.TarjetaBajas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TarjetaBajas.Controls.Add(Me.TablaBajas)
        Me.TarjetaBajas.Controls.Add(Me.TituloBajas)
        Me.TarjetaBajas.Controls.Add(Me.FranjaBajas)
        Me.TarjetaBajas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TarjetaBajas.Location = New System.Drawing.Point(368, 6)
        Me.TarjetaBajas.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.TarjetaBajas.Name = "TarjetaBajas"
        Me.TarjetaBajas.Size = New System.Drawing.Size(451, 194)
        Me.TarjetaBajas.TabIndex = 1
        '
        'Label9
        '
        Me.Label9.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label9.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label9.Location = New System.Drawing.Point(12, 0)
        Me.Label9.Margin = New System.Windows.Forms.Padding(0)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(380, 34)
        Me.Label9.TabIndex = 0
        Me.Label9.Text = "Peso Total Venta:"
        Me.Label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'LblPesoVenta
        '
        Me.LblPesoVenta.AutoSize = True
        Me.LblPesoVenta.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblPesoVenta.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblPesoVenta.ForeColor = System.Drawing.Color.Green
        Me.LblPesoVenta.Location = New System.Drawing.Point(392, 0)
        Me.LblPesoVenta.Margin = New System.Windows.Forms.Padding(0)
        Me.LblPesoVenta.Name = "LblPesoVenta"
        Me.LblPesoVenta.Size = New System.Drawing.Size(23, 34)
        Me.LblPesoVenta.TabIndex = 1
        Me.LblPesoVenta.Text = "0"
        Me.LblPesoVenta.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label11
        '
        Me.Label11.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label11.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label11.Location = New System.Drawing.Point(12, 34)
        Me.Label11.Margin = New System.Windows.Forms.Padding(0)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(380, 34)
        Me.Label11.TabIndex = 2
        Me.Label11.Text = "Peso Promedio Venta:"
        Me.Label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'LblPromedioPesoVenta
        '
        Me.LblPromedioPesoVenta.AutoSize = True
        Me.LblPromedioPesoVenta.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblPromedioPesoVenta.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblPromedioPesoVenta.ForeColor = System.Drawing.Color.Green
        Me.LblPromedioPesoVenta.Location = New System.Drawing.Point(392, 34)
        Me.LblPromedioPesoVenta.Margin = New System.Windows.Forms.Padding(0)
        Me.LblPromedioPesoVenta.Name = "LblPromedioPesoVenta"
        Me.LblPromedioPesoVenta.Size = New System.Drawing.Size(23, 34)
        Me.LblPromedioPesoVenta.TabIndex = 3
        Me.LblPromedioPesoVenta.Text = "0"
        Me.LblPromedioPesoVenta.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label13
        '
        Me.Label13.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label13.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label13.Location = New System.Drawing.Point(12, 68)
        Me.Label13.Margin = New System.Windows.Forms.Padding(0)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(380, 34)
        Me.Label13.TabIndex = 4
        Me.Label13.Text = "Edad Promedio Venta:"
        Me.Label13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'LblEdadPromedioLote
        '
        Me.LblEdadPromedioLote.AutoSize = True
        Me.LblEdadPromedioLote.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblEdadPromedioLote.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblEdadPromedioLote.ForeColor = System.Drawing.Color.Green
        Me.LblEdadPromedioLote.Location = New System.Drawing.Point(392, 68)
        Me.LblEdadPromedioLote.Margin = New System.Windows.Forms.Padding(0)
        Me.LblEdadPromedioLote.Name = "LblEdadPromedioLote"
        Me.LblEdadPromedioLote.Size = New System.Drawing.Size(23, 34)
        Me.LblEdadPromedioLote.TabIndex = 5
        Me.LblEdadPromedioLote.Text = "0"
        Me.LblEdadPromedioLote.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'TablaVenta
        '
        Me.TablaVenta.ColumnCount = 2
        Me.TablaVenta.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaVenta.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TablaVenta.Controls.Add(Me.Label9, 0, 0)
        Me.TablaVenta.Controls.Add(Me.LblPesoVenta, 1, 0)
        Me.TablaVenta.Controls.Add(Me.Label11, 0, 1)
        Me.TablaVenta.Controls.Add(Me.LblPromedioPesoVenta, 1, 1)
        Me.TablaVenta.Controls.Add(Me.Label13, 0, 2)
        Me.TablaVenta.Controls.Add(Me.LblEdadPromedioLote, 1, 2)
        Me.TablaVenta.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TablaVenta.Location = New System.Drawing.Point(0, 43)
        Me.TablaVenta.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TablaVenta.Name = "TablaVenta"
        Me.TablaVenta.Padding = New System.Windows.Forms.Padding(12, 0, 12, 3)
        Me.TablaVenta.RowCount = 5
        Me.TablaVenta.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.TablaVenta.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.TablaVenta.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.TablaVenta.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.TablaVenta.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaVenta.Size = New System.Drawing.Size(427, 149)
        Me.TablaVenta.TabIndex = 0
        '
        'TituloVenta
        '
        Me.TituloVenta.Dock = System.Windows.Forms.DockStyle.Top
        Me.TituloVenta.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TituloVenta.ForeColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.TituloVenta.Location = New System.Drawing.Point(0, 6)
        Me.TituloVenta.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.TituloVenta.Name = "TituloVenta"
        Me.TituloVenta.Padding = New System.Windows.Forms.Padding(9, 0, 0, 0)
        Me.TituloVenta.Size = New System.Drawing.Size(427, 37)
        Me.TituloVenta.TabIndex = 1
        Me.TituloVenta.Text = "VENTA"
        Me.TituloVenta.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'FranjaVenta
        '
        Me.FranjaVenta.BackColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.FranjaVenta.Dock = System.Windows.Forms.DockStyle.Top
        Me.FranjaVenta.Location = New System.Drawing.Point(0, 0)
        Me.FranjaVenta.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.FranjaVenta.Name = "FranjaVenta"
        Me.FranjaVenta.Size = New System.Drawing.Size(427, 6)
        Me.FranjaVenta.TabIndex = 2
        '
        'TarjetaVenta
        '
        Me.TarjetaVenta.BackColor = System.Drawing.Color.White
        Me.TarjetaVenta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TarjetaVenta.Controls.Add(Me.TablaVenta)
        Me.TarjetaVenta.Controls.Add(Me.TituloVenta)
        Me.TarjetaVenta.Controls.Add(Me.FranjaVenta)
        Me.TarjetaVenta.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TarjetaVenta.Location = New System.Drawing.Point(831, 6)
        Me.TarjetaVenta.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.TarjetaVenta.Name = "TarjetaVenta"
        Me.TarjetaVenta.Size = New System.Drawing.Size(429, 194)
        Me.TarjetaVenta.TabIndex = 2
        '
        'Label12
        '
        Me.Label12.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label12.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label12.Location = New System.Drawing.Point(12, 0)
        Me.Label12.Margin = New System.Windows.Forms.Padding(0)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(424, 34)
        Me.Label12.TabIndex = 0
        Me.Label12.Text = "Conversión Alimenticia:"
        Me.Label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'LblConversionAlimenticia
        '
        Me.LblConversionAlimenticia.AutoSize = True
        Me.LblConversionAlimenticia.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblConversionAlimenticia.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblConversionAlimenticia.ForeColor = System.Drawing.Color.Green
        Me.LblConversionAlimenticia.Location = New System.Drawing.Point(436, 0)
        Me.LblConversionAlimenticia.Margin = New System.Windows.Forms.Padding(0)
        Me.LblConversionAlimenticia.Name = "LblConversionAlimenticia"
        Me.LblConversionAlimenticia.Size = New System.Drawing.Size(23, 34)
        Me.LblConversionAlimenticia.TabIndex = 1
        Me.LblConversionAlimenticia.Text = "0"
        Me.LblConversionAlimenticia.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label7
        '
        Me.Label7.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label7.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label7.Location = New System.Drawing.Point(12, 34)
        Me.Label7.Margin = New System.Windows.Forms.Padding(0)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(424, 34)
        Me.Label7.TabIndex = 2
        Me.Label7.Text = "Ganancia Diaria Peso:"
        Me.Label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'GananciaDiariaPeso
        '
        Me.GananciaDiariaPeso.AutoSize = True
        Me.GananciaDiariaPeso.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GananciaDiariaPeso.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GananciaDiariaPeso.ForeColor = System.Drawing.Color.Green
        Me.GananciaDiariaPeso.Location = New System.Drawing.Point(436, 34)
        Me.GananciaDiariaPeso.Margin = New System.Windows.Forms.Padding(0)
        Me.GananciaDiariaPeso.Name = "GananciaDiariaPeso"
        Me.GananciaDiariaPeso.Size = New System.Drawing.Size(23, 34)
        Me.GananciaDiariaPeso.TabIndex = 3
        Me.GananciaDiariaPeso.Text = "0"
        Me.GananciaDiariaPeso.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label17
        '
        Me.Label17.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label17.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label17.Location = New System.Drawing.Point(12, 68)
        Me.Label17.Margin = New System.Windows.Forms.Padding(0)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(424, 34)
        Me.Label17.TabIndex = 4
        Me.Label17.Text = "Consumo Alimento Total (Desp. Molino):"
        Me.Label17.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'LblConsumoAlimentoTotalCampaña
        '
        Me.LblConsumoAlimentoTotalCampaña.AutoSize = True
        Me.LblConsumoAlimentoTotalCampaña.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblConsumoAlimentoTotalCampaña.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblConsumoAlimentoTotalCampaña.ForeColor = System.Drawing.Color.Green
        Me.LblConsumoAlimentoTotalCampaña.Location = New System.Drawing.Point(436, 68)
        Me.LblConsumoAlimentoTotalCampaña.Margin = New System.Windows.Forms.Padding(0)
        Me.LblConsumoAlimentoTotalCampaña.Name = "LblConsumoAlimentoTotalCampaña"
        Me.LblConsumoAlimentoTotalCampaña.Size = New System.Drawing.Size(23, 34)
        Me.LblConsumoAlimentoTotalCampaña.TabIndex = 5
        Me.LblConsumoAlimentoTotalCampaña.Text = "0"
        Me.LblConsumoAlimentoTotalCampaña.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label19
        '
        Me.Label19.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label19.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label19.Location = New System.Drawing.Point(12, 102)
        Me.Label19.Margin = New System.Windows.Forms.Padding(0)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(424, 34)
        Me.Label19.TabIndex = 6
        Me.Label19.Text = "Peso Total Bajada:"
        Me.Label19.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'LblPesoTotalBajada
        '
        Me.LblPesoTotalBajada.AutoSize = True
        Me.LblPesoTotalBajada.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblPesoTotalBajada.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblPesoTotalBajada.ForeColor = System.Drawing.Color.Green
        Me.LblPesoTotalBajada.Location = New System.Drawing.Point(436, 102)
        Me.LblPesoTotalBajada.Margin = New System.Windows.Forms.Padding(0)
        Me.LblPesoTotalBajada.Name = "LblPesoTotalBajada"
        Me.LblPesoTotalBajada.Size = New System.Drawing.Size(23, 34)
        Me.LblPesoTotalBajada.TabIndex = 7
        Me.LblPesoTotalBajada.Text = "0"
        Me.LblPesoTotalBajada.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'TablaRendimiento
        '
        Me.TablaRendimiento.ColumnCount = 2
        Me.TablaRendimiento.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaRendimiento.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TablaRendimiento.Controls.Add(Me.Label12, 0, 0)
        Me.TablaRendimiento.Controls.Add(Me.LblConversionAlimenticia, 1, 0)
        Me.TablaRendimiento.Controls.Add(Me.Label7, 0, 1)
        Me.TablaRendimiento.Controls.Add(Me.GananciaDiariaPeso, 1, 1)
        Me.TablaRendimiento.Controls.Add(Me.Label17, 0, 2)
        Me.TablaRendimiento.Controls.Add(Me.LblConsumoAlimentoTotalCampaña, 1, 2)
        Me.TablaRendimiento.Controls.Add(Me.Label19, 0, 3)
        Me.TablaRendimiento.Controls.Add(Me.LblPesoTotalBajada, 1, 3)
        Me.TablaRendimiento.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TablaRendimiento.Location = New System.Drawing.Point(0, 43)
        Me.TablaRendimiento.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TablaRendimiento.Name = "TablaRendimiento"
        Me.TablaRendimiento.Padding = New System.Windows.Forms.Padding(12, 0, 12, 3)
        Me.TablaRendimiento.RowCount = 5
        Me.TablaRendimiento.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.TablaRendimiento.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.TablaRendimiento.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.TablaRendimiento.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.TablaRendimiento.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaRendimiento.Size = New System.Drawing.Size(471, 149)
        Me.TablaRendimiento.TabIndex = 0
        '
        'TituloRendimiento
        '
        Me.TituloRendimiento.Dock = System.Windows.Forms.DockStyle.Top
        Me.TituloRendimiento.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TituloRendimiento.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.TituloRendimiento.Location = New System.Drawing.Point(0, 6)
        Me.TituloRendimiento.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.TituloRendimiento.Name = "TituloRendimiento"
        Me.TituloRendimiento.Padding = New System.Windows.Forms.Padding(9, 0, 0, 0)
        Me.TituloRendimiento.Size = New System.Drawing.Size(471, 37)
        Me.TituloRendimiento.TabIndex = 1
        Me.TituloRendimiento.Text = "ALIMENTO Y RENDIMIENTO"
        Me.TituloRendimiento.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'FranjaRendimiento
        '
        Me.FranjaRendimiento.BackColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.FranjaRendimiento.Dock = System.Windows.Forms.DockStyle.Top
        Me.FranjaRendimiento.Location = New System.Drawing.Point(0, 0)
        Me.FranjaRendimiento.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.FranjaRendimiento.Name = "FranjaRendimiento"
        Me.FranjaRendimiento.Size = New System.Drawing.Size(471, 6)
        Me.FranjaRendimiento.TabIndex = 2
        '
        'TarjetaRendimiento
        '
        Me.TarjetaRendimiento.BackColor = System.Drawing.Color.White
        Me.TarjetaRendimiento.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TarjetaRendimiento.Controls.Add(Me.TablaRendimiento)
        Me.TarjetaRendimiento.Controls.Add(Me.TituloRendimiento)
        Me.TarjetaRendimiento.Controls.Add(Me.FranjaRendimiento)
        Me.TarjetaRendimiento.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TarjetaRendimiento.Location = New System.Drawing.Point(1272, 6)
        Me.TarjetaRendimiento.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.TarjetaRendimiento.Name = "TarjetaRendimiento"
        Me.TarjetaRendimiento.Size = New System.Drawing.Size(473, 194)
        Me.TarjetaRendimiento.TabIndex = 3
        '
        'Label18
        '
        Me.Label18.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label18.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label18.Location = New System.Drawing.Point(12, 0)
        Me.Label18.Margin = New System.Windows.Forms.Padding(0)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(405, 34)
        Me.Label18.TabIndex = 0
        Me.Label18.Text = "Total Cons. / Dona.:"
        Me.Label18.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'LblTotalConsDona
        '
        Me.LblTotalConsDona.AutoSize = True
        Me.LblTotalConsDona.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblTotalConsDona.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTotalConsDona.ForeColor = System.Drawing.Color.Green
        Me.LblTotalConsDona.Location = New System.Drawing.Point(417, 0)
        Me.LblTotalConsDona.Margin = New System.Windows.Forms.Padding(0)
        Me.LblTotalConsDona.Name = "LblTotalConsDona"
        Me.LblTotalConsDona.Size = New System.Drawing.Size(23, 34)
        Me.LblTotalConsDona.TabIndex = 1
        Me.LblTotalConsDona.Text = "0"
        Me.LblTotalConsDona.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label16
        '
        Me.Label16.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label16.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label16.Location = New System.Drawing.Point(12, 34)
        Me.Label16.Margin = New System.Windows.Forms.Padding(0)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(405, 34)
        Me.Label16.TabIndex = 2
        Me.Label16.Text = "Peso Total Cons. / Dona.:"
        Me.Label16.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'LblPesoTotalConsDona
        '
        Me.LblPesoTotalConsDona.AutoSize = True
        Me.LblPesoTotalConsDona.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblPesoTotalConsDona.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblPesoTotalConsDona.ForeColor = System.Drawing.Color.Green
        Me.LblPesoTotalConsDona.Location = New System.Drawing.Point(417, 34)
        Me.LblPesoTotalConsDona.Margin = New System.Windows.Forms.Padding(0)
        Me.LblPesoTotalConsDona.Name = "LblPesoTotalConsDona"
        Me.LblPesoTotalConsDona.Size = New System.Drawing.Size(23, 34)
        Me.LblPesoTotalConsDona.TabIndex = 3
        Me.LblPesoTotalConsDona.Text = "0"
        Me.LblPesoTotalConsDona.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label14
        '
        Me.Label14.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label14.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label14.Location = New System.Drawing.Point(12, 68)
        Me.Label14.Margin = New System.Windows.Forms.Padding(0)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(405, 34)
        Me.Label14.TabIndex = 4
        Me.Label14.Text = "Peso Total Salida:"
        Me.Label14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'LblPesoTotalVentaConsDona
        '
        Me.LblPesoTotalVentaConsDona.AutoSize = True
        Me.LblPesoTotalVentaConsDona.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblPesoTotalVentaConsDona.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblPesoTotalVentaConsDona.ForeColor = System.Drawing.Color.Green
        Me.LblPesoTotalVentaConsDona.Location = New System.Drawing.Point(417, 68)
        Me.LblPesoTotalVentaConsDona.Margin = New System.Windows.Forms.Padding(0)
        Me.LblPesoTotalVentaConsDona.Name = "LblPesoTotalVentaConsDona"
        Me.LblPesoTotalVentaConsDona.Size = New System.Drawing.Size(23, 34)
        Me.LblPesoTotalVentaConsDona.TabIndex = 5
        Me.LblPesoTotalVentaConsDona.Text = "0"
        Me.LblPesoTotalVentaConsDona.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'TablaConsumo
        '
        Me.TablaConsumo.ColumnCount = 2
        Me.TablaConsumo.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaConsumo.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TablaConsumo.Controls.Add(Me.Label18, 0, 0)
        Me.TablaConsumo.Controls.Add(Me.LblTotalConsDona, 1, 0)
        Me.TablaConsumo.Controls.Add(Me.Label16, 0, 1)
        Me.TablaConsumo.Controls.Add(Me.LblPesoTotalConsDona, 1, 1)
        Me.TablaConsumo.Controls.Add(Me.Label14, 0, 2)
        Me.TablaConsumo.Controls.Add(Me.LblPesoTotalVentaConsDona, 1, 2)
        Me.TablaConsumo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TablaConsumo.Location = New System.Drawing.Point(0, 43)
        Me.TablaConsumo.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TablaConsumo.Name = "TablaConsumo"
        Me.TablaConsumo.Padding = New System.Windows.Forms.Padding(12, 0, 12, 3)
        Me.TablaConsumo.RowCount = 5
        Me.TablaConsumo.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.TablaConsumo.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.TablaConsumo.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.TablaConsumo.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.TablaConsumo.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaConsumo.Size = New System.Drawing.Size(452, 149)
        Me.TablaConsumo.TabIndex = 0
        '
        'TituloConsumo
        '
        Me.TituloConsumo.Dock = System.Windows.Forms.DockStyle.Top
        Me.TituloConsumo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TituloConsumo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(105, Byte), Integer))
        Me.TituloConsumo.Location = New System.Drawing.Point(0, 6)
        Me.TituloConsumo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.TituloConsumo.Name = "TituloConsumo"
        Me.TituloConsumo.Padding = New System.Windows.Forms.Padding(9, 0, 0, 0)
        Me.TituloConsumo.Size = New System.Drawing.Size(452, 37)
        Me.TituloConsumo.TabIndex = 1
        Me.TituloConsumo.Text = "CONSUMO / DONACIÓN"
        Me.TituloConsumo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'FranjaConsumo
        '
        Me.FranjaConsumo.BackColor = System.Drawing.Color.FromArgb(CType(CType(110, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(105, Byte), Integer))
        Me.FranjaConsumo.Dock = System.Windows.Forms.DockStyle.Top
        Me.FranjaConsumo.Location = New System.Drawing.Point(0, 0)
        Me.FranjaConsumo.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.FranjaConsumo.Name = "FranjaConsumo"
        Me.FranjaConsumo.Size = New System.Drawing.Size(452, 6)
        Me.FranjaConsumo.TabIndex = 2
        '
        'TarjetaConsumo
        '
        Me.TarjetaConsumo.BackColor = System.Drawing.Color.White
        Me.TarjetaConsumo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TarjetaConsumo.Controls.Add(Me.TablaConsumo)
        Me.TarjetaConsumo.Controls.Add(Me.TituloConsumo)
        Me.TarjetaConsumo.Controls.Add(Me.FranjaConsumo)
        Me.TarjetaConsumo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TarjetaConsumo.Location = New System.Drawing.Point(1757, 6)
        Me.TarjetaConsumo.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.TarjetaConsumo.Name = "TarjetaConsumo"
        Me.TarjetaConsumo.Size = New System.Drawing.Size(454, 194)
        Me.TarjetaConsumo.TabIndex = 4
        '
        'TablaTarjetas
        '
        Me.TablaTarjetas.ColumnCount = 5
        Me.TablaTarjetas.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.0!))
        Me.TablaTarjetas.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 21.0!))
        Me.TablaTarjetas.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TablaTarjetas.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22.0!))
        Me.TablaTarjetas.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 21.0!))
        Me.TablaTarjetas.Controls.Add(Me.TarjetaAnimales, 0, 0)
        Me.TablaTarjetas.Controls.Add(Me.TarjetaBajas, 1, 0)
        Me.TablaTarjetas.Controls.Add(Me.TarjetaVenta, 2, 0)
        Me.TablaTarjetas.Controls.Add(Me.TarjetaRendimiento, 3, 0)
        Me.TablaTarjetas.Controls.Add(Me.TarjetaConsumo, 4, 0)
        Me.TablaTarjetas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TablaTarjetas.Location = New System.Drawing.Point(0, 80)
        Me.TablaTarjetas.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.TablaTarjetas.Name = "TablaTarjetas"
        Me.TablaTarjetas.Padding = New System.Windows.Forms.Padding(9, 0, 9, 6)
        Me.TablaTarjetas.RowCount = 1
        Me.TablaTarjetas.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaTarjetas.Size = New System.Drawing.Size(2226, 212)
        Me.TablaTarjetas.TabIndex = 1
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.Panel2.Controls.Add(Me.TablaTarjetas)
        Me.Panel2.Controls.Add(Me.PanelEncabezado)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 40)
        Me.Panel2.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(2226, 292)
        Me.Panel2.TabIndex = 0
        '
        'dtgListado
        '
        Me.dtgListado.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dtgListado.Location = New System.Drawing.Point(0, 332)
        Me.dtgListado.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.dtgListado.Name = "dtgListado"
        Me.dtgListado.Size = New System.Drawing.Size(2226, 685)
        Me.dtgListado.TabIndex = 1
        '
        'Ptbx_Cargando
        '
        Me.Ptbx_Cargando.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Ptbx_Cargando.Image = Global.Formularios.My.Resources.Resources.loader
        Me.Ptbx_Cargando.Location = New System.Drawing.Point(1080, 646)
        Me.Ptbx_Cargando.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Ptbx_Cargando.Name = "Ptbx_Cargando"
        Me.Ptbx_Cargando.Size = New System.Drawing.Size(64, 57)
        Me.Ptbx_Cargando.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.Ptbx_Cargando.TabIndex = 0
        Me.Ptbx_Cargando.TabStop = False
        Me.Ptbx_Cargando.Visible = False
        '
        'BackgroundWorker1
        '
        '
        'BackgroundWorker2
        '
        '
        'Ayuda
        '
        Me.Ayuda.AutoPopDelay = 20000
        Me.Ayuda.InitialDelay = 250
        Me.Ayuda.ReshowDelay = 100
        '
        'FrmReporteAnimalesPlantel
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(2226, 1017)
        Me.Controls.Add(Me.Ptbx_Cargando)
        Me.Controls.Add(Me.dtgListado)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.ToolStrip1)
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.MinimizeBox = False
        Me.Name = "FrmReporteAnimalesPlantel"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "REPORTE DE LOTES POR PLANTEL"
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelTitulo.PerformLayout()
        Me.PanelVista.ResumeLayout(False)
        Me.PanelVista.PerformLayout()
        Me.PanelEncabezado.ResumeLayout(False)
        Me.PanelEncabezado.PerformLayout()
        Me.TablaAnimales.ResumeLayout(False)
        Me.TablaAnimales.PerformLayout()
        Me.TarjetaAnimales.ResumeLayout(False)
        Me.TablaBajas.ResumeLayout(False)
        Me.TablaBajas.PerformLayout()
        Me.TarjetaBajas.ResumeLayout(False)
        Me.TablaVenta.ResumeLayout(False)
        Me.TablaVenta.PerformLayout()
        Me.TarjetaVenta.ResumeLayout(False)
        Me.TablaRendimiento.ResumeLayout(False)
        Me.TablaRendimiento.PerformLayout()
        Me.TarjetaRendimiento.ResumeLayout(False)
        Me.TablaConsumo.ResumeLayout(False)
        Me.TablaConsumo.PerformLayout()
        Me.TarjetaConsumo.ResumeLayout(False)
        Me.TablaTarjetas.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        CType(Me.dtgListado, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Ptbx_Cargando, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents BtnExportar As System.Windows.Forms.ToolStripButton
    Friend WithEvents btnSalir As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStrip1 As System.Windows.Forms.ToolStrip
    Friend WithEvents LblCampaña As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents LblTotalAnimales As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents LblAproxVentaSemana As System.Windows.Forms.Label
    Friend WithEvents PanelTitulo As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents LblVer As System.Windows.Forms.Label
    Friend WithEvents RtnGeneral As System.Windows.Forms.RadioButton
    Friend WithEvents RtnMortalidad As System.Windows.Forms.RadioButton
    Friend WithEvents BtnConsulta As System.Windows.Forms.Button
    Friend WithEvents PanelVista As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents PanelEncabezado As System.Windows.Forms.Panel
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents LblIngreso As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents LblRetorno As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents LblVendidos As System.Windows.Forms.Label
    Friend WithEvents TablaAnimales As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents TituloAnimales As System.Windows.Forms.Label
    Friend WithEvents FranjaAnimales As System.Windows.Forms.Panel
    Friend WithEvents TarjetaAnimales As System.Windows.Forms.Panel
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents LblTotalMortalidad As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents PorcentajeMortalidadCampana As System.Windows.Forms.Label
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents LblEmergencia As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents PorcentajeEmergenciaCampaña As System.Windows.Forms.Label
    Friend WithEvents TablaBajas As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents TituloBajas As System.Windows.Forms.Label
    Friend WithEvents FranjaBajas As System.Windows.Forms.Panel
    Friend WithEvents TarjetaBajas As System.Windows.Forms.Panel
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents LblPesoVenta As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents LblPromedioPesoVenta As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents LblEdadPromedioLote As System.Windows.Forms.Label
    Friend WithEvents TablaVenta As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents TituloVenta As System.Windows.Forms.Label
    Friend WithEvents FranjaVenta As System.Windows.Forms.Panel
    Friend WithEvents TarjetaVenta As System.Windows.Forms.Panel
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents LblConversionAlimenticia As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents GananciaDiariaPeso As System.Windows.Forms.Label
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents LblConsumoAlimentoTotalCampaña As System.Windows.Forms.Label
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents LblPesoTotalBajada As System.Windows.Forms.Label
    Friend WithEvents TablaRendimiento As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents TituloRendimiento As System.Windows.Forms.Label
    Friend WithEvents FranjaRendimiento As System.Windows.Forms.Panel
    Friend WithEvents TarjetaRendimiento As System.Windows.Forms.Panel
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents LblTotalConsDona As System.Windows.Forms.Label
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents LblPesoTotalConsDona As System.Windows.Forms.Label
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents LblPesoTotalVentaConsDona As System.Windows.Forms.Label
    Friend WithEvents TablaConsumo As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents TituloConsumo As System.Windows.Forms.Label
    Friend WithEvents FranjaConsumo As System.Windows.Forms.Panel
    Friend WithEvents TarjetaConsumo As System.Windows.Forms.Panel
    Friend WithEvents TablaTarjetas As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents dtgListado As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents Ptbx_Cargando As System.Windows.Forms.PictureBox
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents BackgroundWorker2 As System.ComponentModel.BackgroundWorker
    Friend WithEvents Ayuda As System.Windows.Forms.ToolTip
End Class
