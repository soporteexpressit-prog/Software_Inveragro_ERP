<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmReporteSeguimientoAlimento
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
        Me.LblDesde = New System.Windows.Forms.Label()
        Me.DtpDesde = New System.Windows.Forms.DateTimePicker()
        Me.LblHasta = New System.Windows.Forms.Label()
        Me.DtpHasta = New System.Windows.Forms.DateTimePicker()
        Me.LblPlantel = New System.Windows.Forms.Label()
        Me.CmbUbicacion = New System.Windows.Forms.ComboBox()
        Me.LblUnidad = New System.Windows.Forms.Label()
        Me.CmbUnidad = New System.Windows.Forms.ComboBox()
        Me.LblCampaña = New System.Windows.Forms.Label()
        Me.CmbCampaña = New System.Windows.Forms.ComboBox()
        Me.ChkTodaCampaña = New System.Windows.Forms.CheckBox()
        Me.BtnBuscar = New System.Windows.Forms.Button()
        Me.GrupoFiltros = New System.Windows.Forms.GroupBox()
        Me.LblTitulo = New System.Windows.Forms.Label()
        Me.BtnExportar = New System.Windows.Forms.ToolStripButton()
        Me.BtnCerrar = New System.Windows.Forms.ToolStripButton()
        Me.BarraOpciones = New System.Windows.Forms.ToolStrip()
        Me.PanelSuperior = New System.Windows.Forms.Panel()
        Me.LblTotalPedido = New System.Windows.Forms.Label()
        Me.LblCaptionPedido = New System.Windows.Forms.Label()
        Me.PanelPedido = New System.Windows.Forms.Panel()
        Me.LblTotalEnviado = New System.Windows.Forms.Label()
        Me.LblCaptionEnviado = New System.Windows.Forms.Label()
        Me.PanelEnviado = New System.Windows.Forms.Panel()
        Me.LblTotalEnCamino = New System.Windows.Forms.Label()
        Me.LblCaptionEnCamino = New System.Windows.Forms.Label()
        Me.PanelEnCamino = New System.Windows.Forms.Panel()
        Me.LblTotalRecepcionado = New System.Windows.Forms.Label()
        Me.LblCaptionRecepcionado = New System.Windows.Forms.Label()
        Me.PanelRecepcionado = New System.Windows.Forms.Panel()
        Me.LblTotalDistribuido = New System.Windows.Forms.Label()
        Me.LblCaptionDistribuido = New System.Windows.Forms.Label()
        Me.PanelDistribuido = New System.Windows.Forms.Panel()
        Me.TablaTotales = New System.Windows.Forms.TableLayoutPanel()
        Me.LblNota = New System.Windows.Forms.Label()
        Me.DtgPedidos = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.TabPedidos = New System.Windows.Forms.TabPage()
        Me.DtgRaciones = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.TabRaciones = New System.Windows.Forms.TabPage()
        Me.TabDetalle = New System.Windows.Forms.TabControl()
        Me.Ptbx_Cargando = New System.Windows.Forms.PictureBox()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.GrupoFiltros.SuspendLayout()
        Me.BarraOpciones.SuspendLayout()
        Me.PanelSuperior.SuspendLayout()
        Me.TablaTotales.SuspendLayout()
        Me.TabPedidos.SuspendLayout()
        Me.TabRaciones.SuspendLayout()
        Me.TabDetalle.SuspendLayout()
        Me.PanelPedido.SuspendLayout()
        Me.PanelEnviado.SuspendLayout()
        Me.PanelEnCamino.SuspendLayout()
        Me.PanelRecepcionado.SuspendLayout()
        Me.PanelDistribuido.SuspendLayout()
        CType(Me.DtgPedidos, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DtgRaciones, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Ptbx_Cargando, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'LblDesde
        '
        Me.LblDesde.AutoSize = True
        Me.LblDesde.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblDesde.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.LblDesde.Location = New System.Drawing.Point(15, 31)
        Me.LblDesde.Text = "Desde :"
        Me.LblDesde.Name = "LblDesde"
        '
        'DtpDesde
        '
        Me.DtpDesde.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DtpDesde.Location = New System.Drawing.Point(78, 28)
        Me.DtpDesde.Size = New System.Drawing.Size(110, 21)
        Me.DtpDesde.TabIndex = 1
        Me.DtpDesde.Name = "DtpDesde"
        '
        'LblHasta
        '
        Me.LblHasta.AutoSize = True
        Me.LblHasta.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblHasta.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.LblHasta.Location = New System.Drawing.Point(205, 31)
        Me.LblHasta.Text = "Hasta :"
        Me.LblHasta.Name = "LblHasta"
        '
        'DtpHasta
        '
        Me.DtpHasta.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DtpHasta.Location = New System.Drawing.Point(264, 28)
        Me.DtpHasta.Size = New System.Drawing.Size(110, 21)
        Me.DtpHasta.TabIndex = 2
        Me.DtpHasta.Name = "DtpHasta"
        '
        'LblPlantel
        '
        Me.LblPlantel.AutoSize = True
        Me.LblPlantel.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblPlantel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.LblPlantel.Location = New System.Drawing.Point(395, 31)
        Me.LblPlantel.Text = "Plantel :"
        Me.LblPlantel.Name = "LblPlantel"
        '
        'CmbUbicacion
        '
        Me.CmbUbicacion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbUbicacion.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmbUbicacion.Location = New System.Drawing.Point(462, 27)
        Me.CmbUbicacion.Size = New System.Drawing.Size(165, 23)
        Me.CmbUbicacion.TabIndex = 3
        Me.CmbUbicacion.Name = "CmbUbicacion"
        '
        'LblUnidad
        '
        Me.LblUnidad.AutoSize = True
        Me.LblUnidad.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblUnidad.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.LblUnidad.Location = New System.Drawing.Point(645, 31)
        Me.LblUnidad.Text = "Unidad :"
        Me.LblUnidad.Name = "LblUnidad"
        '
        'CmbUnidad
        '
        Me.CmbUnidad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbUnidad.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmbUnidad.Location = New System.Drawing.Point(713, 27)
        Me.CmbUnidad.Size = New System.Drawing.Size(65, 23)
        Me.CmbUnidad.TabIndex = 4
        Me.CmbUnidad.Name = "CmbUnidad"
        '
        'LblCampaña
        '
        Me.LblCampaña.AutoSize = True
        Me.LblCampaña.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblCampaña.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.LblCampaña.Location = New System.Drawing.Point(15, 68)
        Me.LblCampaña.Text = "Campaña :"
        Me.LblCampaña.Name = "LblCampaña"
        '
        'CmbCampaña
        '
        Me.CmbCampaña.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbCampaña.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmbCampaña.Location = New System.Drawing.Point(95, 64)
        Me.CmbCampaña.Size = New System.Drawing.Size(240, 23)
        Me.CmbCampaña.TabIndex = 5
        Me.CmbCampaña.Name = "CmbCampaña"
        '
        'ChkTodaCampaña
        '
        Me.ChkTodaCampaña.AutoSize = True
        Me.ChkTodaCampaña.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ChkTodaCampaña.Location = New System.Drawing.Point(350, 67)
        Me.ChkTodaCampaña.TabIndex = 6
        Me.ChkTodaCampaña.Text = "Ver toda la campaña (sin límite de fechas)"
        Me.ChkTodaCampaña.UseVisualStyleBackColor = True
        Me.ChkTodaCampaña.Name = "ChkTodaCampaña"
        '
        'BtnBuscar
        '
        Me.BtnBuscar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnBuscar.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnBuscar.Image = Global.Formularios.My.Resources.Resources.buscar16px
        Me.BtnBuscar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.BtnBuscar.Location = New System.Drawing.Point(805, 24)
        Me.BtnBuscar.Size = New System.Drawing.Size(95, 41)
        Me.BtnBuscar.Padding = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.BtnBuscar.TabIndex = 7
        Me.BtnBuscar.Text = "Buscar"
        Me.BtnBuscar.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.BtnBuscar.UseVisualStyleBackColor = True
        Me.BtnBuscar.Name = "BtnBuscar"
        '
        'GrupoFiltros
        '
        Me.GrupoFiltros.Controls.Add(Me.LblDesde)
        Me.GrupoFiltros.Controls.Add(Me.DtpDesde)
        Me.GrupoFiltros.Controls.Add(Me.LblHasta)
        Me.GrupoFiltros.Controls.Add(Me.DtpHasta)
        Me.GrupoFiltros.Controls.Add(Me.LblPlantel)
        Me.GrupoFiltros.Controls.Add(Me.CmbUbicacion)
        Me.GrupoFiltros.Controls.Add(Me.LblUnidad)
        Me.GrupoFiltros.Controls.Add(Me.CmbUnidad)
        Me.GrupoFiltros.Controls.Add(Me.LblCampaña)
        Me.GrupoFiltros.Controls.Add(Me.CmbCampaña)
        Me.GrupoFiltros.Controls.Add(Me.ChkTodaCampaña)
        Me.GrupoFiltros.Controls.Add(Me.BtnBuscar)
        Me.GrupoFiltros.Location = New System.Drawing.Point(21, 48)
        Me.GrupoFiltros.Size = New System.Drawing.Size(920, 100)
        Me.GrupoFiltros.TabIndex = 0
        Me.GrupoFiltros.TabStop = False
        Me.GrupoFiltros.Text = "Filtros de Búsqueda (por fecha del pedido)"
        Me.GrupoFiltros.Name = "GrupoFiltros"
        '
        'LblTitulo
        '
        Me.LblTitulo.AutoSize = True
        Me.LblTitulo.Font = New System.Drawing.Font("Verdana", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTitulo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.LblTitulo.Location = New System.Drawing.Point(18, 16)
        Me.LblTitulo.Text = "SEGUIMIENTO DE ALIMENTO DE CERDO"
        Me.LblTitulo.Name = "LblTitulo"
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
        'BtnCerrar
        '
        Me.BtnCerrar.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BtnCerrar.ForeColor = System.Drawing.Color.White
        Me.BtnCerrar.Image = Global.Formularios.My.Resources.Resources.salir
        Me.BtnCerrar.ImageTransparentColor = System.Drawing.Color.Magenta
        Me.BtnCerrar.Margin = New System.Windows.Forms.Padding(5)
        Me.BtnCerrar.Name = "BtnCerrar"
        Me.BtnCerrar.Padding = New System.Windows.Forms.Padding(2)
        Me.BtnCerrar.Text = "Salir"
        '
        'BarraOpciones
        '
        Me.BarraOpciones.BackColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.BarraOpciones.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.BarraOpciones.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.BarraOpciones.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.BarraOpciones.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BtnExportar, Me.BtnCerrar})
        Me.BarraOpciones.Location = New System.Drawing.Point(0, 160)
        Me.BarraOpciones.Size = New System.Drawing.Size(1292, 38)
        Me.BarraOpciones.TabIndex = 1
        Me.BarraOpciones.Name = "BarraOpciones"
        '
        'PanelSuperior
        '
        Me.PanelSuperior.Controls.Add(Me.GrupoFiltros)
        Me.PanelSuperior.Controls.Add(Me.LblTitulo)
        Me.PanelSuperior.Controls.Add(Me.BarraOpciones)
        Me.PanelSuperior.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.PanelSuperior.Dock = System.Windows.Forms.DockStyle.Top
        Me.PanelSuperior.Location = New System.Drawing.Point(0, 0)
        Me.PanelSuperior.Size = New System.Drawing.Size(1292, 198)
        Me.PanelSuperior.TabIndex = 0
        Me.PanelSuperior.Name = "PanelSuperior"
        '
        'LblTotalPedido
        '
        Me.LblTotalPedido.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblTotalPedido.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTotalPedido.ForeColor = System.Drawing.Color.Black
        Me.LblTotalPedido.Text = "-"
        Me.LblTotalPedido.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.LblTotalPedido.Name = "LblTotalPedido"
        '
        'LblCaptionPedido
        '
        Me.LblCaptionPedido.Dock = System.Windows.Forms.DockStyle.Top
        Me.LblCaptionPedido.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblCaptionPedido.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.LblCaptionPedido.Size = New System.Drawing.Size(240, 22)
        Me.LblCaptionPedido.Text = "PEDIDO"
        Me.LblCaptionPedido.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.LblCaptionPedido.Name = "LblCaptionPedido"
        '
        'PanelPedido
        '
        Me.PanelPedido.Controls.Add(Me.LblTotalPedido)
        Me.PanelPedido.Controls.Add(Me.LblCaptionPedido)
        Me.PanelPedido.BackColor = System.Drawing.Color.White
        Me.PanelPedido.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PanelPedido.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelPedido.Margin = New System.Windows.Forms.Padding(5)
        Me.PanelPedido.Name = "PanelPedido"
        '
        'LblTotalEnviado
        '
        Me.LblTotalEnviado.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblTotalEnviado.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTotalEnviado.ForeColor = System.Drawing.Color.Black
        Me.LblTotalEnviado.Text = "-"
        Me.LblTotalEnviado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.LblTotalEnviado.Name = "LblTotalEnviado"
        '
        'LblCaptionEnviado
        '
        Me.LblCaptionEnviado.Dock = System.Windows.Forms.DockStyle.Top
        Me.LblCaptionEnviado.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblCaptionEnviado.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.LblCaptionEnviado.Size = New System.Drawing.Size(240, 22)
        Me.LblCaptionEnviado.Text = "ENVIADO"
        Me.LblCaptionEnviado.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.LblCaptionEnviado.Name = "LblCaptionEnviado"
        '
        'PanelEnviado
        '
        Me.PanelEnviado.Controls.Add(Me.LblTotalEnviado)
        Me.PanelEnviado.Controls.Add(Me.LblCaptionEnviado)
        Me.PanelEnviado.BackColor = System.Drawing.Color.White
        Me.PanelEnviado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PanelEnviado.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelEnviado.Margin = New System.Windows.Forms.Padding(5)
        Me.PanelEnviado.Name = "PanelEnviado"
        '
        'LblTotalEnCamino
        '
        Me.LblTotalEnCamino.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblTotalEnCamino.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTotalEnCamino.ForeColor = System.Drawing.Color.Black
        Me.LblTotalEnCamino.Text = "-"
        Me.LblTotalEnCamino.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.LblTotalEnCamino.Name = "LblTotalEnCamino"
        '
        'LblCaptionEnCamino
        '
        Me.LblCaptionEnCamino.Dock = System.Windows.Forms.DockStyle.Top
        Me.LblCaptionEnCamino.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblCaptionEnCamino.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.LblCaptionEnCamino.Size = New System.Drawing.Size(240, 22)
        Me.LblCaptionEnCamino.Text = "EN CAMINO"
        Me.LblCaptionEnCamino.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.LblCaptionEnCamino.Name = "LblCaptionEnCamino"
        '
        'PanelEnCamino
        '
        Me.PanelEnCamino.Controls.Add(Me.LblTotalEnCamino)
        Me.PanelEnCamino.Controls.Add(Me.LblCaptionEnCamino)
        Me.PanelEnCamino.BackColor = System.Drawing.Color.White
        Me.PanelEnCamino.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PanelEnCamino.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelEnCamino.Margin = New System.Windows.Forms.Padding(5)
        Me.PanelEnCamino.Name = "PanelEnCamino"
        '
        'LblTotalRecepcionado
        '
        Me.LblTotalRecepcionado.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblTotalRecepcionado.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTotalRecepcionado.ForeColor = System.Drawing.Color.Black
        Me.LblTotalRecepcionado.Text = "-"
        Me.LblTotalRecepcionado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.LblTotalRecepcionado.Name = "LblTotalRecepcionado"
        '
        'LblCaptionRecepcionado
        '
        Me.LblCaptionRecepcionado.Dock = System.Windows.Forms.DockStyle.Top
        Me.LblCaptionRecepcionado.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblCaptionRecepcionado.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.LblCaptionRecepcionado.Size = New System.Drawing.Size(240, 22)
        Me.LblCaptionRecepcionado.Text = "RECEPCIONADO"
        Me.LblCaptionRecepcionado.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.LblCaptionRecepcionado.Name = "LblCaptionRecepcionado"
        '
        'PanelRecepcionado
        '
        Me.PanelRecepcionado.Controls.Add(Me.LblTotalRecepcionado)
        Me.PanelRecepcionado.Controls.Add(Me.LblCaptionRecepcionado)
        Me.PanelRecepcionado.BackColor = System.Drawing.Color.White
        Me.PanelRecepcionado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PanelRecepcionado.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelRecepcionado.Margin = New System.Windows.Forms.Padding(5)
        Me.PanelRecepcionado.Name = "PanelRecepcionado"
        '
        'LblTotalDistribuido
        '
        Me.LblTotalDistribuido.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblTotalDistribuido.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTotalDistribuido.ForeColor = System.Drawing.Color.Black
        Me.LblTotalDistribuido.Text = "-"
        Me.LblTotalDistribuido.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.LblTotalDistribuido.Name = "LblTotalDistribuido"
        '
        'LblCaptionDistribuido
        '
        Me.LblCaptionDistribuido.Dock = System.Windows.Forms.DockStyle.Top
        Me.LblCaptionDistribuido.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblCaptionDistribuido.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.LblCaptionDistribuido.Size = New System.Drawing.Size(240, 22)
        Me.LblCaptionDistribuido.Text = "DISTRIBUIDO AL CERDO"
        Me.LblCaptionDistribuido.TextAlign = System.Drawing.ContentAlignment.BottomCenter
        Me.LblCaptionDistribuido.Name = "LblCaptionDistribuido"
        '
        'PanelDistribuido
        '
        Me.PanelDistribuido.Controls.Add(Me.LblTotalDistribuido)
        Me.PanelDistribuido.Controls.Add(Me.LblCaptionDistribuido)
        Me.PanelDistribuido.BackColor = System.Drawing.Color.White
        Me.PanelDistribuido.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PanelDistribuido.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PanelDistribuido.Margin = New System.Windows.Forms.Padding(5)
        Me.PanelDistribuido.Name = "PanelDistribuido"
        '
        'TablaTotales
        '
        Me.TablaTotales.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.TablaTotales.ColumnCount = 5
        Me.TablaTotales.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TablaTotales.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TablaTotales.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TablaTotales.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TablaTotales.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TablaTotales.Controls.Add(Me.PanelPedido, 0, 0)
        Me.TablaTotales.Controls.Add(Me.PanelEnviado, 1, 0)
        Me.TablaTotales.Controls.Add(Me.PanelEnCamino, 2, 0)
        Me.TablaTotales.Controls.Add(Me.PanelRecepcionado, 3, 0)
        Me.TablaTotales.Controls.Add(Me.PanelDistribuido, 4, 0)
        Me.TablaTotales.Dock = System.Windows.Forms.DockStyle.Top
        Me.TablaTotales.Location = New System.Drawing.Point(0, 198)
        Me.TablaTotales.Name = "TablaTotales"
        Me.TablaTotales.Padding = New System.Windows.Forms.Padding(14, 2, 14, 2)
        Me.TablaTotales.RowCount = 1
        Me.TablaTotales.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaTotales.Size = New System.Drawing.Size(1292, 82)
        Me.TablaTotales.TabIndex = 1
        '
        'LblNota
        '
        Me.LblNota.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.LblNota.Dock = System.Windows.Forms.DockStyle.Top
        Me.LblNota.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblNota.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.LblNota.Location = New System.Drawing.Point(0, 280)
        Me.LblNota.Size = New System.Drawing.Size(1292, 24)
        Me.LblNota.Padding = New System.Windows.Forms.Padding(18, 0, 0, 0)
        Me.LblNota.Text = "Lo enviado y recepcionado se muestra en la fecha de su pedido, aunque haya llegado después. Lo distribuido usa la fecha en que se entregó al cerdo."
        Me.LblNota.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.LblNota.Name = "LblNota"
        '
        'DtgPedidos
        '
        Me.DtgPedidos.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DtgPedidos.TabIndex = 0
        Me.DtgPedidos.Name = "DtgPedidos"
        '
        'TabPedidos
        '
        Me.TabPedidos.Controls.Add(Me.DtgPedidos)
        Me.TabPedidos.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPedidos.TabIndex = 0
        Me.TabPedidos.Text = "Pedidos y sus viajes"
        Me.TabPedidos.UseVisualStyleBackColor = True
        Me.TabPedidos.Name = "TabPedidos"
        '
        'DtgRaciones
        '
        Me.DtgRaciones.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DtgRaciones.TabIndex = 0
        Me.DtgRaciones.Name = "DtgRaciones"
        '
        'TabRaciones
        '
        Me.TabRaciones.Controls.Add(Me.DtgRaciones)
        Me.TabRaciones.Padding = New System.Windows.Forms.Padding(3)
        Me.TabRaciones.TabIndex = 1
        Me.TabRaciones.Text = "Raciones"
        Me.TabRaciones.UseVisualStyleBackColor = True
        Me.TabRaciones.Name = "TabRaciones"
        '
        'TabDetalle
        '
        Me.TabDetalle.Controls.Add(Me.TabPedidos)
        Me.TabDetalle.Controls.Add(Me.TabRaciones)
        Me.TabDetalle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabDetalle.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabDetalle.Location = New System.Drawing.Point(0, 304)
        Me.TabDetalle.Size = New System.Drawing.Size(1292, 394)
        Me.TabDetalle.SelectedIndex = 0
        Me.TabDetalle.TabIndex = 2
        Me.TabDetalle.Name = "TabDetalle"
        '
        'Ptbx_Cargando
        '
        Me.Ptbx_Cargando.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.Ptbx_Cargando.Image = Global.Formularios.My.Resources.Resources.loader
        Me.Ptbx_Cargando.Location = New System.Drawing.Point(624, 470)
        Me.Ptbx_Cargando.Size = New System.Drawing.Size(43, 37)
        Me.Ptbx_Cargando.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.Ptbx_Cargando.TabStop = False
        Me.Ptbx_Cargando.Visible = False
        Me.Ptbx_Cargando.Name = "Ptbx_Cargando"
        '
        'BackgroundWorker1
        '
        '
        'FrmReporteSeguimientoAlimento
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1292, 698)
        Me.Controls.Add(Me.Ptbx_Cargando)
        Me.Controls.Add(Me.TabDetalle)
        Me.Controls.Add(Me.LblNota)
        Me.Controls.Add(Me.TablaTotales)
        Me.Controls.Add(Me.PanelSuperior)
        Me.MinimizeBox = False
        Me.Name = "FrmReporteSeguimientoAlimento"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SEGUIMIENTO DE ALIMENTO"
        CType(Me.DtgPedidos, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DtgRaciones, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Ptbx_Cargando, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GrupoFiltros.ResumeLayout(False)
        Me.BarraOpciones.ResumeLayout(False)
        Me.PanelSuperior.ResumeLayout(False)
        Me.TablaTotales.ResumeLayout(False)
        Me.TabPedidos.ResumeLayout(False)
        Me.TabRaciones.ResumeLayout(False)
        Me.TabDetalle.ResumeLayout(False)
        Me.PanelPedido.ResumeLayout(False)
        Me.PanelEnviado.ResumeLayout(False)
        Me.PanelEnCamino.ResumeLayout(False)
        Me.PanelRecepcionado.ResumeLayout(False)
        Me.PanelDistribuido.ResumeLayout(False)
        Me.GrupoFiltros.PerformLayout()
        Me.BarraOpciones.PerformLayout()
        Me.PanelSuperior.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents LblDesde As System.Windows.Forms.Label
    Friend WithEvents DtpDesde As System.Windows.Forms.DateTimePicker
    Friend WithEvents LblHasta As System.Windows.Forms.Label
    Friend WithEvents DtpHasta As System.Windows.Forms.DateTimePicker
    Friend WithEvents LblPlantel As System.Windows.Forms.Label
    Friend WithEvents CmbUbicacion As System.Windows.Forms.ComboBox
    Friend WithEvents LblUnidad As System.Windows.Forms.Label
    Friend WithEvents CmbUnidad As System.Windows.Forms.ComboBox
    Friend WithEvents LblCampaña As System.Windows.Forms.Label
    Friend WithEvents CmbCampaña As System.Windows.Forms.ComboBox
    Friend WithEvents ChkTodaCampaña As System.Windows.Forms.CheckBox
    Friend WithEvents BtnBuscar As System.Windows.Forms.Button
    Friend WithEvents GrupoFiltros As System.Windows.Forms.GroupBox
    Friend WithEvents LblTitulo As System.Windows.Forms.Label
    Friend WithEvents BtnExportar As System.Windows.Forms.ToolStripButton
    Friend WithEvents BtnCerrar As System.Windows.Forms.ToolStripButton
    Friend WithEvents BarraOpciones As System.Windows.Forms.ToolStrip
    Friend WithEvents PanelSuperior As System.Windows.Forms.Panel
    Friend WithEvents LblTotalPedido As System.Windows.Forms.Label
    Friend WithEvents LblCaptionPedido As System.Windows.Forms.Label
    Friend WithEvents PanelPedido As System.Windows.Forms.Panel
    Friend WithEvents LblTotalEnviado As System.Windows.Forms.Label
    Friend WithEvents LblCaptionEnviado As System.Windows.Forms.Label
    Friend WithEvents PanelEnviado As System.Windows.Forms.Panel
    Friend WithEvents LblTotalEnCamino As System.Windows.Forms.Label
    Friend WithEvents LblCaptionEnCamino As System.Windows.Forms.Label
    Friend WithEvents PanelEnCamino As System.Windows.Forms.Panel
    Friend WithEvents LblTotalRecepcionado As System.Windows.Forms.Label
    Friend WithEvents LblCaptionRecepcionado As System.Windows.Forms.Label
    Friend WithEvents PanelRecepcionado As System.Windows.Forms.Panel
    Friend WithEvents LblTotalDistribuido As System.Windows.Forms.Label
    Friend WithEvents LblCaptionDistribuido As System.Windows.Forms.Label
    Friend WithEvents PanelDistribuido As System.Windows.Forms.Panel
    Friend WithEvents TablaTotales As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents LblNota As System.Windows.Forms.Label
    Friend WithEvents DtgPedidos As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents TabPedidos As System.Windows.Forms.TabPage
    Friend WithEvents DtgRaciones As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents TabRaciones As System.Windows.Forms.TabPage
    Friend WithEvents TabDetalle As System.Windows.Forms.TabControl
    Friend WithEvents Ptbx_Cargando As System.Windows.Forms.PictureBox
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
End Class
