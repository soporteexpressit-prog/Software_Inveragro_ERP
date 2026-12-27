<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmReporteProyeccionVenta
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
        Me.Label14 = New System.Windows.Forms.Label()
        Me.CmbAnios = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.LblTotalAnimales = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.LblAproxVentaSemana = New System.Windows.Forms.Label()
        Me.PanelTitulo = New System.Windows.Forms.FlowLayoutPanel()
        Me.BtnConsulta = New System.Windows.Forms.Button()
        Me.PanelAyuda = New System.Windows.Forms.FlowLayoutPanel()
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
        Me.TablaTarjetas = New System.Windows.Forms.TableLayoutPanel()
        Me.ChkSeleccionarTodo = New System.Windows.Forms.CheckBox()
        Me.LblSeleccionados = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.PanelLeyenda = New System.Windows.Forms.FlowLayoutPanel()
        Me.PanelMarcados = New System.Windows.Forms.FlowLayoutPanel()
        Me.PanelSeleccion = New System.Windows.Forms.Panel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.dtgListado = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.Ptbx_Cargando = New System.Windows.Forms.PictureBox()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.Ayuda = New System.Windows.Forms.ToolTip(Me.components)
        Me.ToolStrip1.SuspendLayout()
        Me.PanelTitulo.SuspendLayout()
        Me.PanelAyuda.SuspendLayout()
        Me.PanelEncabezado.SuspendLayout()
        Me.PanelLeyenda.SuspendLayout()
        Me.PanelMarcados.SuspendLayout()
        Me.PanelSeleccion.SuspendLayout()
        Me.TablaAnimales.SuspendLayout()
        Me.TarjetaAnimales.SuspendLayout()
        Me.TablaBajas.SuspendLayout()
        Me.TarjetaBajas.SuspendLayout()
        Me.TablaVenta.SuspendLayout()
        Me.TarjetaVenta.SuspendLayout()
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
        Me.btnSalir.Text = "Salir"
        '
        'ToolStrip1
        '
        Me.ToolStrip1.BackColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.ToolStrip1.Dock = System.Windows.Forms.DockStyle.Top
        Me.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BtnExportar, Me.btnSalir})
        Me.ToolStrip1.Location = New System.Drawing.Point(0, 0)
        Me.ToolStrip1.Size = New System.Drawing.Size(1384, 38)
        Me.ToolStrip1.TabIndex = 3
        Me.ToolStrip1.Name = "ToolStrip1"
        '
        'Label14
        '
        Me.Label14.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Verdana", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label14.Margin = New System.Windows.Forms.Padding(14, 16, 4, 0)
        Me.Label14.Text = "Seleccione año :"
        Me.Label14.Name = "Label14"
        '
        'CmbAnios
        '
        Me.CmbAnios.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbAnios.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmbAnios.Margin = New System.Windows.Forms.Padding(0, 12, 40, 0)
        Me.CmbAnios.Size = New System.Drawing.Size(100, 26)
        Me.CmbAnios.TabIndex = 0
        Me.CmbAnios.Name = "CmbAnios"
        '
        'Label3
        '
        Me.Label3.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Verdana", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label3.Margin = New System.Windows.Forms.Padding(0, 16, 4, 0)
        Me.Label3.Text = "DISPONIBLES PARA VENTA :"
        Me.Label3.Name = "Label3"
        '
        'LblTotalAnimales
        '
        Me.LblTotalAnimales.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LblTotalAnimales.AutoSize = True
        Me.LblTotalAnimales.Font = New System.Drawing.Font("Verdana", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTotalAnimales.ForeColor = System.Drawing.Color.Black
        Me.LblTotalAnimales.Margin = New System.Windows.Forms.Padding(0, 12, 24, 0)
        Me.LblTotalAnimales.Text = "0"
        Me.LblTotalAnimales.Name = "LblTotalAnimales"
        '
        'Label4
        '
        Me.Label4.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Verdana", 10.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label4.Margin = New System.Windows.Forms.Padding(0, 16, 4, 0)
        Me.Label4.Text = "CANT. APROX. VENTAS X SEMANA :"
        Me.Label4.Name = "Label4"
        '
        'LblAproxVentaSemana
        '
        Me.LblAproxVentaSemana.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.LblAproxVentaSemana.AutoSize = True
        Me.LblAproxVentaSemana.Font = New System.Drawing.Font("Verdana", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblAproxVentaSemana.ForeColor = System.Drawing.Color.Black
        Me.LblAproxVentaSemana.Margin = New System.Windows.Forms.Padding(0, 12, 0, 0)
        Me.LblAproxVentaSemana.Text = "0"
        Me.LblAproxVentaSemana.Name = "LblAproxVentaSemana"
        '
        'PanelTitulo
        '
        Me.PanelTitulo.Controls.Add(Me.Label14)
        Me.PanelTitulo.Controls.Add(Me.CmbAnios)
        Me.PanelTitulo.Controls.Add(Me.Label3)
        Me.PanelTitulo.Controls.Add(Me.LblTotalAnimales)
        Me.PanelTitulo.Controls.Add(Me.Label4)
        Me.PanelTitulo.Controls.Add(Me.LblAproxVentaSemana)
        Me.PanelTitulo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelTitulo.WrapContents = False
        Me.PanelTitulo.Name = "PanelTitulo"
        '
        'BtnConsulta
        '
        Me.BtnConsulta.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnConsulta.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnConsulta.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.BtnConsulta.Image = Global.Formularios.My.Resources.Resources.boton_de_informacion
        Me.BtnConsulta.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.BtnConsulta.Margin = New System.Windows.Forms.Padding(8, 7, 8, 0)
        Me.BtnConsulta.Padding = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.BtnConsulta.Size = New System.Drawing.Size(178, 36)
        Me.BtnConsulta.TabIndex = 1
        Me.BtnConsulta.Text = "¿Cómo se calcula?"
        Me.BtnConsulta.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.BtnConsulta.UseVisualStyleBackColor = True
        Me.BtnConsulta.Name = "BtnConsulta"
        '
        'PanelAyuda
        '
        Me.PanelAyuda.AutoSize = True
        Me.PanelAyuda.Controls.Add(Me.BtnConsulta)
        Me.PanelAyuda.Dock = System.Windows.Forms.DockStyle.Right
        Me.PanelAyuda.WrapContents = False
        Me.PanelAyuda.Name = "PanelAyuda"
        '
        'PanelEncabezado
        '
        Me.PanelEncabezado.Controls.Add(Me.PanelTitulo)
        Me.PanelEncabezado.Controls.Add(Me.PanelAyuda)
        Me.PanelEncabezado.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelEncabezado.Size = New System.Drawing.Size(1384, 52)
        Me.PanelEncabezado.TabIndex = 0
        Me.PanelEncabezado.Name = "PanelEncabezado"
        '
        'Label10
        '
        Me.Label10.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label10.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label10.Margin = New System.Windows.Forms.Padding(0)
        Me.Label10.Text = "Total Ingreso:"
        Me.Label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Label10.Name = "Label10"
        '
        'LblIngreso
        '
        Me.LblIngreso.AutoSize = True
        Me.LblIngreso.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblIngreso.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblIngreso.ForeColor = System.Drawing.Color.Black
        Me.LblIngreso.Margin = New System.Windows.Forms.Padding(0)
        Me.LblIngreso.Text = "0"
        Me.LblIngreso.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblIngreso.Name = "LblIngreso"
        '
        'Label5
        '
        Me.Label5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label5.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label5.Margin = New System.Windows.Forms.Padding(0)
        Me.Label5.Text = "Total Retorno:"
        Me.Label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Label5.Name = "Label5"
        '
        'LblRetorno
        '
        Me.LblRetorno.AutoSize = True
        Me.LblRetorno.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblRetorno.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblRetorno.ForeColor = System.Drawing.Color.Black
        Me.LblRetorno.Margin = New System.Windows.Forms.Padding(0)
        Me.LblRetorno.Text = "0"
        Me.LblRetorno.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblRetorno.Name = "LblRetorno"
        '
        'Label8
        '
        Me.Label8.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label8.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label8.Margin = New System.Windows.Forms.Padding(0)
        Me.Label8.Text = "Vendidos:"
        Me.Label8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Label8.Name = "Label8"
        '
        'LblVendidos
        '
        Me.LblVendidos.AutoSize = True
        Me.LblVendidos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblVendidos.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblVendidos.ForeColor = System.Drawing.Color.Green
        Me.LblVendidos.Margin = New System.Windows.Forms.Padding(0)
        Me.LblVendidos.Text = "0"
        Me.LblVendidos.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblVendidos.Name = "LblVendidos"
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
        Me.TablaAnimales.Padding = New System.Windows.Forms.Padding(8, 0, 8, 2)
        Me.TablaAnimales.RowCount = 5
        Me.TablaAnimales.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaAnimales.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaAnimales.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaAnimales.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaAnimales.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaAnimales.Name = "TablaAnimales"
        '
        'TituloAnimales
        '
        Me.TituloAnimales.Dock = System.Windows.Forms.DockStyle.Top
        Me.TituloAnimales.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TituloAnimales.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TituloAnimales.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        Me.TituloAnimales.Size = New System.Drawing.Size(280, 24)
        Me.TituloAnimales.Text = "ANIMALES"
        Me.TituloAnimales.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TituloAnimales.Name = "TituloAnimales"
        '
        'FranjaAnimales
        '
        Me.FranjaAnimales.BackColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.FranjaAnimales.Dock = System.Windows.Forms.DockStyle.Top
        Me.FranjaAnimales.Size = New System.Drawing.Size(280, 4)
        Me.FranjaAnimales.Name = "FranjaAnimales"
        '
        'TarjetaAnimales
        '
        Me.TarjetaAnimales.Controls.Add(Me.TablaAnimales)
        Me.TarjetaAnimales.Controls.Add(Me.TituloAnimales)
        Me.TarjetaAnimales.Controls.Add(Me.FranjaAnimales)
        Me.TarjetaAnimales.BackColor = System.Drawing.Color.White
        Me.TarjetaAnimales.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TarjetaAnimales.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TarjetaAnimales.Margin = New System.Windows.Forms.Padding(4)
        Me.TarjetaAnimales.Name = "TarjetaAnimales"
        '
        'Label1
        '
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label1.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label1.Margin = New System.Windows.Forms.Padding(0)
        Me.Label1.Text = "Mortalidad Total:"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Label1.Name = "Label1"
        '
        'LblTotalMortalidad
        '
        Me.LblTotalMortalidad.AutoSize = True
        Me.LblTotalMortalidad.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblTotalMortalidad.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTotalMortalidad.ForeColor = System.Drawing.Color.Red
        Me.LblTotalMortalidad.Margin = New System.Windows.Forms.Padding(0)
        Me.LblTotalMortalidad.Text = "0"
        Me.LblTotalMortalidad.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblTotalMortalidad.Name = "LblTotalMortalidad"
        '
        'Label2
        '
        Me.Label2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label2.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label2.Margin = New System.Windows.Forms.Padding(0)
        Me.Label2.Text = "% Mortalidad:"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Label2.Name = "Label2"
        '
        'PorcentajeMortalidadCampana
        '
        Me.PorcentajeMortalidadCampana.AutoSize = True
        Me.PorcentajeMortalidadCampana.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PorcentajeMortalidadCampana.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PorcentajeMortalidadCampana.ForeColor = System.Drawing.Color.Red
        Me.PorcentajeMortalidadCampana.Margin = New System.Windows.Forms.Padding(0)
        Me.PorcentajeMortalidadCampana.Text = "0"
        Me.PorcentajeMortalidadCampana.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.PorcentajeMortalidadCampana.Name = "PorcentajeMortalidadCampana"
        '
        'Label15
        '
        Me.Label15.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label15.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label15.Margin = New System.Windows.Forms.Padding(0)
        Me.Label15.Text = "Emergencia:"
        Me.Label15.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Label15.Name = "Label15"
        '
        'LblEmergencia
        '
        Me.LblEmergencia.AutoSize = True
        Me.LblEmergencia.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblEmergencia.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblEmergencia.ForeColor = System.Drawing.Color.Green
        Me.LblEmergencia.Margin = New System.Windows.Forms.Padding(0)
        Me.LblEmergencia.Text = "0"
        Me.LblEmergencia.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblEmergencia.Name = "LblEmergencia"
        '
        'Label6
        '
        Me.Label6.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label6.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label6.Margin = New System.Windows.Forms.Padding(0)
        Me.Label6.Text = "% Emergencia:"
        Me.Label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Label6.Name = "Label6"
        '
        'PorcentajeEmergenciaCampaña
        '
        Me.PorcentajeEmergenciaCampaña.AutoSize = True
        Me.PorcentajeEmergenciaCampaña.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PorcentajeEmergenciaCampaña.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PorcentajeEmergenciaCampaña.ForeColor = System.Drawing.Color.Green
        Me.PorcentajeEmergenciaCampaña.Margin = New System.Windows.Forms.Padding(0)
        Me.PorcentajeEmergenciaCampaña.Text = "0"
        Me.PorcentajeEmergenciaCampaña.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.PorcentajeEmergenciaCampaña.Name = "PorcentajeEmergenciaCampaña"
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
        Me.TablaBajas.Padding = New System.Windows.Forms.Padding(8, 0, 8, 2)
        Me.TablaBajas.RowCount = 5
        Me.TablaBajas.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaBajas.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaBajas.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaBajas.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaBajas.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaBajas.Name = "TablaBajas"
        '
        'TituloBajas
        '
        Me.TituloBajas.Dock = System.Windows.Forms.DockStyle.Top
        Me.TituloBajas.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TituloBajas.ForeColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.TituloBajas.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        Me.TituloBajas.Size = New System.Drawing.Size(280, 24)
        Me.TituloBajas.Text = "MORTALIDAD Y EMERGENCIA"
        Me.TituloBajas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TituloBajas.Name = "TituloBajas"
        '
        'FranjaBajas
        '
        Me.FranjaBajas.BackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(60, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.FranjaBajas.Dock = System.Windows.Forms.DockStyle.Top
        Me.FranjaBajas.Size = New System.Drawing.Size(280, 4)
        Me.FranjaBajas.Name = "FranjaBajas"
        '
        'TarjetaBajas
        '
        Me.TarjetaBajas.Controls.Add(Me.TablaBajas)
        Me.TarjetaBajas.Controls.Add(Me.TituloBajas)
        Me.TarjetaBajas.Controls.Add(Me.FranjaBajas)
        Me.TarjetaBajas.BackColor = System.Drawing.Color.White
        Me.TarjetaBajas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TarjetaBajas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TarjetaBajas.Margin = New System.Windows.Forms.Padding(4)
        Me.TarjetaBajas.Name = "TarjetaBajas"
        '
        'Label9
        '
        Me.Label9.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label9.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label9.Margin = New System.Windows.Forms.Padding(0)
        Me.Label9.Text = "Peso Total Venta:"
        Me.Label9.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Label9.Name = "Label9"
        '
        'LblPesoVenta
        '
        Me.LblPesoVenta.AutoSize = True
        Me.LblPesoVenta.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblPesoVenta.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblPesoVenta.ForeColor = System.Drawing.Color.Green
        Me.LblPesoVenta.Margin = New System.Windows.Forms.Padding(0)
        Me.LblPesoVenta.Text = "0"
        Me.LblPesoVenta.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblPesoVenta.Name = "LblPesoVenta"
        '
        'Label11
        '
        Me.Label11.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label11.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label11.Margin = New System.Windows.Forms.Padding(0)
        Me.Label11.Text = "Peso Promedio Venta:"
        Me.Label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Label11.Name = "Label11"
        '
        'LblPromedioPesoVenta
        '
        Me.LblPromedioPesoVenta.AutoSize = True
        Me.LblPromedioPesoVenta.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblPromedioPesoVenta.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblPromedioPesoVenta.ForeColor = System.Drawing.Color.Green
        Me.LblPromedioPesoVenta.Margin = New System.Windows.Forms.Padding(0)
        Me.LblPromedioPesoVenta.Text = "0"
        Me.LblPromedioPesoVenta.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblPromedioPesoVenta.Name = "LblPromedioPesoVenta"
        '
        'Label13
        '
        Me.Label13.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label13.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label13.Margin = New System.Windows.Forms.Padding(0)
        Me.Label13.Text = "Edad Promedio Lote Venta:"
        Me.Label13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Label13.Name = "Label13"
        '
        'LblEdadPromedioLote
        '
        Me.LblEdadPromedioLote.AutoSize = True
        Me.LblEdadPromedioLote.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblEdadPromedioLote.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblEdadPromedioLote.ForeColor = System.Drawing.Color.Green
        Me.LblEdadPromedioLote.Margin = New System.Windows.Forms.Padding(0)
        Me.LblEdadPromedioLote.Text = "0"
        Me.LblEdadPromedioLote.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblEdadPromedioLote.Name = "LblEdadPromedioLote"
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
        Me.TablaVenta.Padding = New System.Windows.Forms.Padding(8, 0, 8, 2)
        Me.TablaVenta.RowCount = 5
        Me.TablaVenta.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaVenta.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaVenta.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaVenta.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaVenta.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaVenta.Name = "TablaVenta"
        '
        'TituloVenta
        '
        Me.TituloVenta.Dock = System.Windows.Forms.DockStyle.Top
        Me.TituloVenta.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TituloVenta.ForeColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.TituloVenta.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        Me.TituloVenta.Size = New System.Drawing.Size(280, 24)
        Me.TituloVenta.Text = "VENTA"
        Me.TituloVenta.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TituloVenta.Name = "TituloVenta"
        '
        'FranjaVenta
        '
        Me.FranjaVenta.BackColor = System.Drawing.Color.FromArgb(CType(CType(230, Byte), Integer), CType(CType(140, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.FranjaVenta.Dock = System.Windows.Forms.DockStyle.Top
        Me.FranjaVenta.Size = New System.Drawing.Size(280, 4)
        Me.FranjaVenta.Name = "FranjaVenta"
        '
        'TarjetaVenta
        '
        Me.TarjetaVenta.Controls.Add(Me.TablaVenta)
        Me.TarjetaVenta.Controls.Add(Me.TituloVenta)
        Me.TarjetaVenta.Controls.Add(Me.FranjaVenta)
        Me.TarjetaVenta.BackColor = System.Drawing.Color.White
        Me.TarjetaVenta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TarjetaVenta.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TarjetaVenta.Margin = New System.Windows.Forms.Padding(4)
        Me.TarjetaVenta.Name = "TarjetaVenta"
        '
        'TablaTarjetas
        '
        Me.TablaTarjetas.ColumnCount = 3
        Me.TablaTarjetas.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33!))
        Me.TablaTarjetas.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33!))
        Me.TablaTarjetas.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33!))
        Me.TablaTarjetas.Controls.Add(Me.TarjetaAnimales, 0, 0)
        Me.TablaTarjetas.Controls.Add(Me.TarjetaBajas, 1, 0)
        Me.TablaTarjetas.Controls.Add(Me.TarjetaVenta, 2, 0)
        Me.TablaTarjetas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TablaTarjetas.Padding = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.TablaTarjetas.RowCount = 1
        Me.TablaTarjetas.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaTarjetas.TabIndex = 1
        Me.TablaTarjetas.Name = "TablaTarjetas"
        '
        'ChkSeleccionarTodo
        '
        Me.ChkSeleccionarTodo.AutoSize = True
        Me.ChkSeleccionarTodo.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ChkSeleccionarTodo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.ChkSeleccionarTodo.Margin = New System.Windows.Forms.Padding(12, 8, 20, 0)
        Me.ChkSeleccionarTodo.TabIndex = 0
        Me.ChkSeleccionarTodo.Text = "Seleccionar Todo"
        Me.ChkSeleccionarTodo.UseVisualStyleBackColor = True
        Me.ChkSeleccionarTodo.Name = "ChkSeleccionarTodo"
        '
        'LblSeleccionados
        '
        Me.LblSeleccionados.AutoSize = True
        Me.LblSeleccionados.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblSeleccionados.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.LblSeleccionados.Margin = New System.Windows.Forms.Padding(0, 10, 0, 0)
        Me.LblSeleccionados.Text = "-"
        Me.LblSeleccionados.Name = "LblSeleccionados"
        '
        'Label12
        '
        Me.Label12.BackColor = System.Drawing.Color.FromArgb(CType(CType(236, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(229, Byte), Integer))
        Me.Label12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label12.Margin = New System.Windows.Forms.Padding(0, 9, 4, 0)
        Me.Label12.Size = New System.Drawing.Size(18, 16)
        Me.Label12.Name = "Label12"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label7.Margin = New System.Windows.Forms.Padding(0, 10, 12, 0)
        Me.Label7.Text = "Lote vendido por completo"
        Me.Label7.Name = "Label7"
        '
        'PanelLeyenda
        '
        Me.PanelLeyenda.AutoSize = True
        Me.PanelLeyenda.Controls.Add(Me.Label12)
        Me.PanelLeyenda.Controls.Add(Me.Label7)
        Me.PanelLeyenda.Dock = System.Windows.Forms.DockStyle.Right
        Me.PanelLeyenda.WrapContents = False
        Me.PanelLeyenda.Name = "PanelLeyenda"
        '
        'PanelMarcados
        '
        Me.PanelMarcados.Controls.Add(Me.ChkSeleccionarTodo)
        Me.PanelMarcados.Controls.Add(Me.LblSeleccionados)
        Me.PanelMarcados.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelMarcados.WrapContents = False
        Me.PanelMarcados.Name = "PanelMarcados"
        '
        'PanelSeleccion
        '
        Me.PanelSeleccion.Controls.Add(Me.PanelMarcados)
        Me.PanelSeleccion.Controls.Add(Me.PanelLeyenda)
        Me.PanelSeleccion.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.PanelSeleccion.Size = New System.Drawing.Size(1384, 34)
        Me.PanelSeleccion.TabIndex = 2
        Me.PanelSeleccion.Name = "PanelSeleccion"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.TablaTarjetas)
        Me.Panel2.Controls.Add(Me.PanelSeleccion)
        Me.Panel2.Controls.Add(Me.PanelEncabezado)
        Me.Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 38)
        Me.Panel2.Size = New System.Drawing.Size(1384, 220)
        Me.Panel2.TabIndex = 0
        Me.Panel2.Name = "Panel2"
        '
        'dtgListado
        '
        Me.dtgListado.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dtgListado.Location = New System.Drawing.Point(0, 258)
        Me.dtgListado.Size = New System.Drawing.Size(1384, 503)
        Me.dtgListado.TabIndex = 1
        Me.dtgListado.Name = "dtgListado"
        '
        'Ptbx_Cargando
        '
        Me.Ptbx_Cargando.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Ptbx_Cargando.Image = Global.Formularios.My.Resources.Resources.loader
        Me.Ptbx_Cargando.Location = New System.Drawing.Point(720, 420)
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
        'FrmReporteProyeccionVenta
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1384, 761)
        Me.Controls.Add(Me.Ptbx_Cargando)
        Me.Controls.Add(Me.dtgListado)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.ToolStrip1)
        Me.MinimizeBox = False
        Me.Name = "FrmReporteProyeccionVenta"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "REPORTE DE PROYECCIÓN VENTA"
        CType(Me.dtgListado, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Ptbx_Cargando, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ToolStrip1.ResumeLayout(False)
        Me.PanelTitulo.ResumeLayout(False)
        Me.PanelAyuda.ResumeLayout(False)
        Me.PanelEncabezado.ResumeLayout(False)
        Me.PanelLeyenda.ResumeLayout(False)
        Me.PanelMarcados.ResumeLayout(False)
        Me.PanelSeleccion.ResumeLayout(False)
        Me.TablaAnimales.ResumeLayout(False)
        Me.TarjetaAnimales.ResumeLayout(False)
        Me.TablaBajas.ResumeLayout(False)
        Me.TarjetaBajas.ResumeLayout(False)
        Me.TablaVenta.ResumeLayout(False)
        Me.TarjetaVenta.ResumeLayout(False)
        Me.TablaTarjetas.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.PanelTitulo.PerformLayout()
        Me.PanelAyuda.PerformLayout()
        Me.PanelEncabezado.PerformLayout()
        Me.PanelLeyenda.PerformLayout()
        Me.PanelMarcados.PerformLayout()
        Me.PanelSeleccion.PerformLayout()
        Me.TablaAnimales.PerformLayout()
        Me.TablaBajas.PerformLayout()
        Me.TablaVenta.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents BtnExportar As System.Windows.Forms.ToolStripButton
    Friend WithEvents btnSalir As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStrip1 As System.Windows.Forms.ToolStrip
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents CmbAnios As System.Windows.Forms.ComboBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents LblTotalAnimales As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents LblAproxVentaSemana As System.Windows.Forms.Label
    Friend WithEvents PanelTitulo As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents BtnConsulta As System.Windows.Forms.Button
    Friend WithEvents PanelAyuda As System.Windows.Forms.FlowLayoutPanel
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
    Friend WithEvents TablaTarjetas As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents ChkSeleccionarTodo As System.Windows.Forms.CheckBox
    Friend WithEvents LblSeleccionados As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents PanelLeyenda As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents PanelMarcados As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents PanelSeleccion As System.Windows.Forms.Panel
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents dtgListado As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents Ptbx_Cargando As System.Windows.Forms.PictureBox
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents Ayuda As System.Windows.Forms.ToolTip
End Class
