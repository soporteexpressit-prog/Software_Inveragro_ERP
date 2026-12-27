<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmReporteAlimentoReproduccion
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
        Me.btncerrar = New System.Windows.Forms.ToolStripButton()
        Me.ToolStrip1 = New System.Windows.Forms.ToolStrip()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.CmbModalidad = New System.Windows.Forms.ComboBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.DtpFechaDesde = New System.Windows.Forms.DateTimePicker()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.DtpFechaHasta = New System.Windows.Forms.DateTimePicker()
        Me.CbxOmitirArea = New System.Windows.Forms.CheckBox()
        Me.LblArea = New System.Windows.Forms.Label()
        Me.cmbArea = New Infragistics.Win.UltraWinGrid.UltraCombo()
        Me.GrupoArea = New System.Windows.Forms.FlowLayoutPanel()
        Me.btnBuscar = New System.Windows.Forms.Button()
        Me.GrupoFiltros = New System.Windows.Forms.FlowLayoutPanel()
        Me.BtnConsulta = New System.Windows.Forms.Button()
        Me.PanelAyuda = New System.Windows.Forms.FlowLayoutPanel()
        Me.PanelEncabezado = New System.Windows.Forms.Panel()
        Me.TitPeriodo = New System.Windows.Forms.Label()
        Me.LblPeriodo = New System.Windows.Forms.Label()
        Me.TitPeriodoTn = New System.Windows.Forms.Label()
        Me.LblPeriodoTn = New System.Windows.Forms.Label()
        Me.TitSinDetalle = New System.Windows.Forms.Label()
        Me.LblSinDetalle = New System.Windows.Forms.Label()
        Me.TablaPeriodo = New System.Windows.Forms.TableLayoutPanel()
        Me.TituloPeriodo = New System.Windows.Forms.Label()
        Me.FranjaPeriodo = New System.Windows.Forms.Panel()
        Me.TarjetaPeriodo = New System.Windows.Forms.Panel()
        Me.TitMolino = New System.Windows.Forms.Label()
        Me.LblMolino = New System.Windows.Forms.Label()
        Me.TitMolinoTn = New System.Windows.Forms.Label()
        Me.LblMolinoTn = New System.Windows.Forms.Label()
        Me.TitOtroAlimento = New System.Windows.Forms.Label()
        Me.LblOtroAlimento = New System.Windows.Forms.Label()
        Me.TablaMolino = New System.Windows.Forms.TableLayoutPanel()
        Me.TituloMolino = New System.Windows.Forms.Label()
        Me.FranjaMolino = New System.Windows.Forms.Panel()
        Me.TarjetaMolino = New System.Windows.Forms.Panel()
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
        Me.LblTituloDetalle = New System.Windows.Forms.Label()
        Me.Division = New System.Windows.Forms.SplitContainer()
        Me.Ptbx_Cargando = New System.Windows.Forms.PictureBox()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.Ayuda = New System.Windows.Forms.ToolTip(Me.components)
        Me.ToolStrip1.SuspendLayout()
        Me.GrupoArea.SuspendLayout()
        Me.GrupoFiltros.SuspendLayout()
        Me.PanelAyuda.SuspendLayout()
        Me.PanelEncabezado.SuspendLayout()
        Me.TablaPeriodo.SuspendLayout()
        Me.TarjetaPeriodo.SuspendLayout()
        Me.TablaMolino.SuspendLayout()
        Me.TarjetaMolino.SuspendLayout()
        Me.TablaDiferencia.SuspendLayout()
        Me.TarjetaDiferencia.SuspendLayout()
        Me.TablaTarjetas.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.cmbArea, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.BtnExportar.Text = "Exportar Detalle"
        Me.BtnExportar.Name = "BtnExportar"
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
        'ToolStrip1
        '
        Me.ToolStrip1.BackColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.ToolStrip1.Dock = System.Windows.Forms.DockStyle.Top
        Me.ToolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden
        Me.ToolStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.ToolStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.BtnExportarRaciones, Me.BtnExportar, Me.btncerrar})
        Me.ToolStrip1.Size = New System.Drawing.Size(1284, 38)
        Me.ToolStrip1.TabIndex = 9
        Me.ToolStrip1.Name = "ToolStrip1"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label1.Margin = New System.Windows.Forms.Padding(12, 19, 3, 0)
        Me.Label1.Text = "Modalidad :"
        Me.Label1.Name = "Label1"
        '
        'CmbModalidad
        '
        Me.CmbModalidad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbModalidad.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CmbModalidad.Items.AddRange(New Object() {"LOTE", "GALPÓN"})
        Me.CmbModalidad.Margin = New System.Windows.Forms.Padding(0, 15, 0, 0)
        Me.CmbModalidad.Size = New System.Drawing.Size(90, 24)
        Me.CmbModalidad.TabIndex = 0
        Me.CmbModalidad.Name = "CmbModalidad"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label7.Margin = New System.Windows.Forms.Padding(12, 19, 3, 0)
        Me.Label7.Text = "Desde :"
        Me.Label7.Name = "Label7"
        '
        'DtpFechaDesde
        '
        Me.DtpFechaDesde.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DtpFechaDesde.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DtpFechaDesde.Margin = New System.Windows.Forms.Padding(0, 15, 0, 0)
        Me.DtpFechaDesde.Size = New System.Drawing.Size(112, 24)
        Me.DtpFechaDesde.TabIndex = 1
        Me.DtpFechaDesde.Name = "DtpFechaDesde"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.Label9.Margin = New System.Windows.Forms.Padding(12, 19, 3, 0)
        Me.Label9.Text = "Hasta :"
        Me.Label9.Name = "Label9"
        '
        'DtpFechaHasta
        '
        Me.DtpFechaHasta.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DtpFechaHasta.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.DtpFechaHasta.Margin = New System.Windows.Forms.Padding(0, 15, 0, 0)
        Me.DtpFechaHasta.Size = New System.Drawing.Size(112, 24)
        Me.DtpFechaHasta.TabIndex = 2
        Me.DtpFechaHasta.Name = "DtpFechaHasta"
        '
        'CbxOmitirArea
        '
        Me.CbxOmitirArea.AutoSize = True
        Me.CbxOmitirArea.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CbxOmitirArea.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.CbxOmitirArea.Margin = New System.Windows.Forms.Padding(14, 18, 0, 0)
        Me.CbxOmitirArea.TabIndex = 3
        Me.CbxOmitirArea.Text = "Omitir Área"
        Me.CbxOmitirArea.UseVisualStyleBackColor = True
        Me.CbxOmitirArea.Name = "CbxOmitirArea"
        '
        'LblArea
        '
        Me.LblArea.AutoSize = True
        Me.LblArea.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblArea.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.LblArea.Margin = New System.Windows.Forms.Padding(12, 19, 3, 0)
        Me.LblArea.Text = "Área :"
        Me.LblArea.Name = "LblArea"
        '
        'cmbArea
        '
        Me.cmbArea.DropDownStyle = Infragistics.Win.UltraWinGrid.UltraComboStyle.DropDownList
        Me.cmbArea.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbArea.Margin = New System.Windows.Forms.Padding(0, 15, 0, 0)
        Me.cmbArea.Size = New System.Drawing.Size(140, 24)
        Me.cmbArea.TabIndex = 4
        Me.cmbArea.Name = "cmbArea"
        '
        'GrupoArea
        '
        Me.GrupoArea.Controls.Add(Me.LblArea)
        Me.GrupoArea.Controls.Add(Me.cmbArea)
        Me.GrupoArea.AutoSize = True
        Me.GrupoArea.Margin = New System.Windows.Forms.Padding(0, 0, 0, 0)
        Me.GrupoArea.TabIndex = 4
        Me.GrupoArea.WrapContents = False
        Me.GrupoArea.Name = "GrupoArea"
        '
        'btnBuscar
        '
        Me.btnBuscar.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBuscar.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBuscar.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.btnBuscar.Image = Global.Formularios.My.Resources.Resources.buscar16px
        Me.btnBuscar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnBuscar.Margin = New System.Windows.Forms.Padding(14, 8, 0, 0)
        Me.btnBuscar.Padding = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.btnBuscar.Size = New System.Drawing.Size(96, 36)
        Me.btnBuscar.TabIndex = 5
        Me.btnBuscar.Text = "Buscar"
        Me.btnBuscar.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnBuscar.UseVisualStyleBackColor = True
        Me.btnBuscar.Name = "btnBuscar"
        '
        'GrupoFiltros
        '
        Me.GrupoFiltros.Controls.Add(Me.Label1)
        Me.GrupoFiltros.Controls.Add(Me.CmbModalidad)
        Me.GrupoFiltros.Controls.Add(Me.Label7)
        Me.GrupoFiltros.Controls.Add(Me.DtpFechaDesde)
        Me.GrupoFiltros.Controls.Add(Me.Label9)
        Me.GrupoFiltros.Controls.Add(Me.DtpFechaHasta)
        Me.GrupoFiltros.Controls.Add(Me.CbxOmitirArea)
        Me.GrupoFiltros.Controls.Add(Me.GrupoArea)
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
        Me.PanelEncabezado.Size = New System.Drawing.Size(1284, 54)
        Me.PanelEncabezado.TabIndex = 0
        Me.PanelEncabezado.Name = "PanelEncabezado"
        '
        'TitPeriodo
        '
        Me.TitPeriodo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitPeriodo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitPeriodo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitPeriodo.Margin = New System.Windows.Forms.Padding(0)
        Me.TitPeriodo.Text = "Distribuido a los cerdos:"
        Me.TitPeriodo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitPeriodo.Name = "TitPeriodo"
        '
        'LblPeriodo
        '
        Me.LblPeriodo.AutoSize = True
        Me.LblPeriodo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblPeriodo.Font = New System.Drawing.Font("Verdana", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblPeriodo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.LblPeriodo.Margin = New System.Windows.Forms.Padding(0)
        Me.LblPeriodo.Text = "0"
        Me.LblPeriodo.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblPeriodo.Name = "LblPeriodo"
        '
        'TitPeriodoTn
        '
        Me.TitPeriodoTn.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitPeriodoTn.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitPeriodoTn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitPeriodoTn.Margin = New System.Windows.Forms.Padding(0)
        Me.TitPeriodoTn.Text = "En toneladas:"
        Me.TitPeriodoTn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitPeriodoTn.Name = "TitPeriodoTn"
        '
        'LblPeriodoTn
        '
        Me.LblPeriodoTn.AutoSize = True
        Me.LblPeriodoTn.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblPeriodoTn.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblPeriodoTn.ForeColor = System.Drawing.Color.Black
        Me.LblPeriodoTn.Margin = New System.Windows.Forms.Padding(0)
        Me.LblPeriodoTn.Text = "0"
        Me.LblPeriodoTn.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblPeriodoTn.Name = "LblPeriodoTn"
        '
        'TitSinDetalle
        '
        Me.TitSinDetalle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitSinDetalle.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitSinDetalle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitSinDetalle.Margin = New System.Windows.Forms.Padding(0)
        Me.TitSinDetalle.Text = "No sale en el detalle:"
        Me.TitSinDetalle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitSinDetalle.Name = "TitSinDetalle"
        '
        'LblSinDetalle
        '
        Me.LblSinDetalle.AutoSize = True
        Me.LblSinDetalle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblSinDetalle.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblSinDetalle.ForeColor = System.Drawing.Color.Black
        Me.LblSinDetalle.Margin = New System.Windows.Forms.Padding(0)
        Me.LblSinDetalle.Text = "0"
        Me.LblSinDetalle.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblSinDetalle.Name = "LblSinDetalle"
        '
        'TablaPeriodo
        '
        Me.TablaPeriodo.ColumnCount = 2
        Me.TablaPeriodo.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaPeriodo.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TablaPeriodo.Controls.Add(Me.TitPeriodo, 0, 0)
        Me.TablaPeriodo.Controls.Add(Me.LblPeriodo, 1, 0)
        Me.TablaPeriodo.Controls.Add(Me.TitPeriodoTn, 0, 1)
        Me.TablaPeriodo.Controls.Add(Me.LblPeriodoTn, 1, 1)
        Me.TablaPeriodo.Controls.Add(Me.TitSinDetalle, 0, 2)
        Me.TablaPeriodo.Controls.Add(Me.LblSinDetalle, 1, 2)
        Me.TablaPeriodo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TablaPeriodo.Padding = New System.Windows.Forms.Padding(8, 0, 8, 2)
        Me.TablaPeriodo.RowCount = 4
        Me.TablaPeriodo.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30.0!))
        Me.TablaPeriodo.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaPeriodo.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaPeriodo.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaPeriodo.Name = "TablaPeriodo"
        '
        'TituloPeriodo
        '
        Me.TituloPeriodo.Dock = System.Windows.Forms.DockStyle.Top
        Me.TituloPeriodo.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TituloPeriodo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TituloPeriodo.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        Me.TituloPeriodo.Size = New System.Drawing.Size(280, 24)
        Me.TituloPeriodo.Text = "TOTAL PERÍODO"
        Me.TituloPeriodo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TituloPeriodo.Name = "TituloPeriodo"
        '
        'FranjaPeriodo
        '
        Me.FranjaPeriodo.BackColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.FranjaPeriodo.Dock = System.Windows.Forms.DockStyle.Top
        Me.FranjaPeriodo.Size = New System.Drawing.Size(280, 4)
        Me.FranjaPeriodo.Name = "FranjaPeriodo"
        '
        'TarjetaPeriodo
        '
        Me.TarjetaPeriodo.Controls.Add(Me.TablaPeriodo)
        Me.TarjetaPeriodo.Controls.Add(Me.TituloPeriodo)
        Me.TarjetaPeriodo.Controls.Add(Me.FranjaPeriodo)
        Me.TarjetaPeriodo.BackColor = System.Drawing.Color.White
        Me.TarjetaPeriodo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TarjetaPeriodo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TarjetaPeriodo.Margin = New System.Windows.Forms.Padding(4)
        Me.TarjetaPeriodo.Name = "TarjetaPeriodo"
        '
        'TitMolino
        '
        Me.TitMolino.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitMolino.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitMolino.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitMolino.Margin = New System.Windows.Forms.Padding(0)
        Me.TitMolino.Text = "Recibido del molino:"
        Me.TitMolino.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitMolino.Name = "TitMolino"
        '
        'LblMolino
        '
        Me.LblMolino.AutoSize = True
        Me.LblMolino.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblMolino.Font = New System.Drawing.Font("Verdana", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblMolino.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.LblMolino.Margin = New System.Windows.Forms.Padding(0)
        Me.LblMolino.Text = "0"
        Me.LblMolino.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblMolino.Name = "LblMolino"
        '
        'TitMolinoTn
        '
        Me.TitMolinoTn.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitMolinoTn.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitMolinoTn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitMolinoTn.Margin = New System.Windows.Forms.Padding(0)
        Me.TitMolinoTn.Text = "En toneladas:"
        Me.TitMolinoTn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitMolinoTn.Name = "TitMolinoTn"
        '
        'LblMolinoTn
        '
        Me.LblMolinoTn.AutoSize = True
        Me.LblMolinoTn.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblMolinoTn.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblMolinoTn.ForeColor = System.Drawing.Color.Black
        Me.LblMolinoTn.Margin = New System.Windows.Forms.Padding(0)
        Me.LblMolinoTn.Text = "0"
        Me.LblMolinoTn.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblMolinoTn.Name = "LblMolinoTn"
        '
        'TitOtroAlimento
        '
        Me.TitOtroAlimento.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitOtroAlimento.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitOtroAlimento.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitOtroAlimento.Margin = New System.Windows.Forms.Padding(0)
        Me.TitOtroAlimento.Text = "Distribuido que no es del molino:"
        Me.TitOtroAlimento.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TitOtroAlimento.Name = "TitOtroAlimento"
        '
        'LblOtroAlimento
        '
        Me.LblOtroAlimento.AutoSize = True
        Me.LblOtroAlimento.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblOtroAlimento.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblOtroAlimento.ForeColor = System.Drawing.Color.Black
        Me.LblOtroAlimento.Margin = New System.Windows.Forms.Padding(0)
        Me.LblOtroAlimento.Text = "0"
        Me.LblOtroAlimento.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.LblOtroAlimento.Name = "LblOtroAlimento"
        '
        'TablaMolino
        '
        Me.TablaMolino.ColumnCount = 2
        Me.TablaMolino.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaMolino.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TablaMolino.Controls.Add(Me.TitMolino, 0, 0)
        Me.TablaMolino.Controls.Add(Me.LblMolino, 1, 0)
        Me.TablaMolino.Controls.Add(Me.TitMolinoTn, 0, 1)
        Me.TablaMolino.Controls.Add(Me.LblMolinoTn, 1, 1)
        Me.TablaMolino.Controls.Add(Me.TitOtroAlimento, 0, 2)
        Me.TablaMolino.Controls.Add(Me.LblOtroAlimento, 1, 2)
        Me.TablaMolino.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TablaMolino.Padding = New System.Windows.Forms.Padding(8, 0, 8, 2)
        Me.TablaMolino.RowCount = 4
        Me.TablaMolino.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30.0!))
        Me.TablaMolino.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaMolino.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.TablaMolino.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TablaMolino.Name = "TablaMolino"
        '
        'TituloMolino
        '
        Me.TituloMolino.Dock = System.Windows.Forms.DockStyle.Top
        Me.TituloMolino.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TituloMolino.ForeColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.TituloMolino.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        Me.TituloMolino.Size = New System.Drawing.Size(280, 24)
        Me.TituloMolino.Text = "TOTAL MOLINO"
        Me.TituloMolino.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.TituloMolino.Name = "TituloMolino"
        '
        'FranjaMolino
        '
        Me.FranjaMolino.BackColor = System.Drawing.Color.FromArgb(CType(CType(42, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.FranjaMolino.Dock = System.Windows.Forms.DockStyle.Top
        Me.FranjaMolino.Size = New System.Drawing.Size(280, 4)
        Me.FranjaMolino.Name = "FranjaMolino"
        '
        'TarjetaMolino
        '
        Me.TarjetaMolino.Controls.Add(Me.TablaMolino)
        Me.TarjetaMolino.Controls.Add(Me.TituloMolino)
        Me.TarjetaMolino.Controls.Add(Me.FranjaMolino)
        Me.TarjetaMolino.BackColor = System.Drawing.Color.White
        Me.TarjetaMolino.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TarjetaMolino.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TarjetaMolino.Margin = New System.Windows.Forms.Padding(4)
        Me.TarjetaMolino.Name = "TarjetaMolino"
        '
        'TitDiferencia
        '
        Me.TitDiferencia.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TitDiferencia.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TitDiferencia.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.TitDiferencia.Margin = New System.Windows.Forms.Padding(0)
        Me.TitDiferencia.Text = "Total Molino - Total Período:"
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
        Me.TitPorcentaje.Text = "% distribuido de lo recibido:"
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
        Me.TablaTarjetas.Controls.Add(Me.TarjetaPeriodo, 0, 0)
        Me.TablaTarjetas.Controls.Add(Me.TarjetaMolino, 1, 0)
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
        Me.LblNota.Text = "Total Período = alimento distribuido a los cerdos entre las dos fechas.   Total Molino = alimento recepcionado de los pedidos de esas fechas.   Diferencia = Total Molino - Total Período."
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
        'LblTituloDetalle
        '
        Me.LblTituloDetalle.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.LblTituloDetalle.Dock = System.Windows.Forms.DockStyle.Top
        Me.LblTituloDetalle.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTituloDetalle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.LblTituloDetalle.Padding = New System.Windows.Forms.Padding(8, 0, 0, 0)
        Me.LblTituloDetalle.Size = New System.Drawing.Size(600, 28)
        Me.LblTituloDetalle.Text = "DETALLE POR LOTE  -  abre el [+] para ver sus raciones"
        Me.LblTituloDetalle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.LblTituloDetalle.Name = "LblTituloDetalle"
        '
        'Division
        '
        Me.Division.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Division.Size = New System.Drawing.Size(1284, 461)
        Me.Division.Panel1.Controls.Add(Me.DtgListadoConsumoALimento)
        Me.Division.Panel1.Controls.Add(Me.LblTituloRacion)
        Me.Division.Panel2.Controls.Add(Me.DtgListado)
        Me.Division.Panel2.Controls.Add(Me.LblTituloDetalle)
        Me.Division.SplitterDistance = 700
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
        'FrmReporteAlimentoReproduccion
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1284, 701)
        Me.Controls.Add(Me.Ptbx_Cargando)
        Me.Controls.Add(Me.Division)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.ToolStrip1)
        Me.MinimizeBox = False
        Me.Name = "FrmReporteAlimentoReproduccion"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "REPORTE DE ALIMENTO DISTRIBUIDO - REPRODUCCIÓN"
        Me.Division.Panel1.ResumeLayout(False)
        Me.Division.Panel2.ResumeLayout(False)
        CType(Me.cmbArea, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DtgListadoConsumoALimento, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DtgListado, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Division, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Ptbx_Cargando, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ToolStrip1.ResumeLayout(False)
        Me.ToolStrip1.PerformLayout()
        Me.GrupoArea.ResumeLayout(False)
        Me.GrupoArea.PerformLayout()
        Me.GrupoFiltros.ResumeLayout(False)
        Me.GrupoFiltros.PerformLayout()
        Me.PanelAyuda.ResumeLayout(False)
        Me.PanelAyuda.PerformLayout()
        Me.PanelEncabezado.ResumeLayout(False)
        Me.PanelEncabezado.PerformLayout()
        Me.TablaPeriodo.ResumeLayout(False)
        Me.TablaPeriodo.PerformLayout()
        Me.TarjetaPeriodo.ResumeLayout(False)
        Me.TarjetaPeriodo.PerformLayout()
        Me.TablaMolino.ResumeLayout(False)
        Me.TablaMolino.PerformLayout()
        Me.TarjetaMolino.ResumeLayout(False)
        Me.TarjetaMolino.PerformLayout()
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
    Friend WithEvents btncerrar As System.Windows.Forms.ToolStripButton
    Friend WithEvents ToolStrip1 As System.Windows.Forms.ToolStrip
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents CmbModalidad As System.Windows.Forms.ComboBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents DtpFechaDesde As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents DtpFechaHasta As System.Windows.Forms.DateTimePicker
    Friend WithEvents CbxOmitirArea As System.Windows.Forms.CheckBox
    Friend WithEvents LblArea As System.Windows.Forms.Label
    Friend WithEvents cmbArea As Infragistics.Win.UltraWinGrid.UltraCombo
    Friend WithEvents GrupoArea As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents btnBuscar As System.Windows.Forms.Button
    Friend WithEvents GrupoFiltros As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents BtnConsulta As System.Windows.Forms.Button
    Friend WithEvents PanelAyuda As System.Windows.Forms.FlowLayoutPanel
    Friend WithEvents PanelEncabezado As System.Windows.Forms.Panel
    Friend WithEvents TitPeriodo As System.Windows.Forms.Label
    Friend WithEvents LblPeriodo As System.Windows.Forms.Label
    Friend WithEvents TitPeriodoTn As System.Windows.Forms.Label
    Friend WithEvents LblPeriodoTn As System.Windows.Forms.Label
    Friend WithEvents TitSinDetalle As System.Windows.Forms.Label
    Friend WithEvents LblSinDetalle As System.Windows.Forms.Label
    Friend WithEvents TablaPeriodo As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents TituloPeriodo As System.Windows.Forms.Label
    Friend WithEvents FranjaPeriodo As System.Windows.Forms.Panel
    Friend WithEvents TarjetaPeriodo As System.Windows.Forms.Panel
    Friend WithEvents TitMolino As System.Windows.Forms.Label
    Friend WithEvents LblMolino As System.Windows.Forms.Label
    Friend WithEvents TitMolinoTn As System.Windows.Forms.Label
    Friend WithEvents LblMolinoTn As System.Windows.Forms.Label
    Friend WithEvents TitOtroAlimento As System.Windows.Forms.Label
    Friend WithEvents LblOtroAlimento As System.Windows.Forms.Label
    Friend WithEvents TablaMolino As System.Windows.Forms.TableLayoutPanel
    Friend WithEvents TituloMolino As System.Windows.Forms.Label
    Friend WithEvents FranjaMolino As System.Windows.Forms.Panel
    Friend WithEvents TarjetaMolino As System.Windows.Forms.Panel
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
    Friend WithEvents LblTituloDetalle As System.Windows.Forms.Label
    Friend WithEvents Division As System.Windows.Forms.SplitContainer
    Friend WithEvents Ptbx_Cargando As System.Windows.Forms.PictureBox
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents Ayuda As System.Windows.Forms.ToolTip
End Class
