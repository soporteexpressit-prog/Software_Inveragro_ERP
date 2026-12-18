<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmRptCostoxKiloDetalleF16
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
        Me.LblNotaBruto = New System.Windows.Forms.Label()
        Me.PnlCostoLechon = New System.Windows.Forms.Panel()
        Me.LblCostoLechonNota = New System.Windows.Forms.Label()
        Me.LblCostoLechon = New System.Windows.Forms.Label()
        Me.LblCostoLechonTitulo = New System.Windows.Forms.Label()
        Me.TabResultados = New System.Windows.Forms.TabControl()
        Me.TabPlanillas = New System.Windows.Forms.TabPage()
        Me.dtgPlanillas = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.LblAyudaPlanillas = New System.Windows.Forms.Label()
        Me.TabPersonal = New System.Windows.Forms.TabPage()
        Me.dtgPersonal = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.FlpLeyendaOrigen = New System.Windows.Forms.FlowLayoutPanel()
        Me.TabAgregados = New System.Windows.Forms.TabPage()
        Me.dtgAgregadosDetalle = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.LblDetalleAgregado = New System.Windows.Forms.Label()
        Me.dtgAgregados = New Infragistics.Win.UltraWinGrid.UltraGrid()
        Me.LblAyudaAgregados = New System.Windows.Forms.Label()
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
        Me.PnlCostoLechon.SuspendLayout()
        Me.TabResultados.SuspendLayout()
        Me.TabPlanillas.SuspendLayout()
        CType(Me.dtgPlanillas, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabPersonal.SuspendLayout()
        CType(Me.dtgPersonal, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TabAgregados.SuspendLayout()
        CType(Me.dtgAgregadosDetalle, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dtgAgregados, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.PnlCabecera.Size = New System.Drawing.Size(1300, 62)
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
        Me.LblTitle.Text = "COSTO DE PERSONAL POR CERDO VENDIDO - ENGORDE"
        '
        'FlpLineaTiempo
        '
        Me.FlpLineaTiempo.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.FlpLineaTiempo.Dock = System.Windows.Forms.DockStyle.Top
        Me.FlpLineaTiempo.Location = New System.Drawing.Point(0, 62)
        Me.FlpLineaTiempo.Name = "FlpLineaTiempo"
        Me.FlpLineaTiempo.Padding = New System.Windows.Forms.Padding(16, 0, 16, 4)
        Me.FlpLineaTiempo.Size = New System.Drawing.Size(1300, 76)
        Me.FlpLineaTiempo.TabIndex = 1
        Me.FlpLineaTiempo.WrapContents = False
        '
        'PnlResultado
        '
        Me.PnlResultado.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.PnlResultado.Controls.Add(Me.PnlDesglose)
        Me.PnlResultado.Controls.Add(Me.PnlCostoLechon)
        Me.PnlResultado.Dock = System.Windows.Forms.DockStyle.Top
        Me.PnlResultado.Location = New System.Drawing.Point(0, 138)
        Me.PnlResultado.Name = "PnlResultado"
        Me.PnlResultado.Padding = New System.Windows.Forms.Padding(20, 4, 20, 8)
        Me.PnlResultado.Size = New System.Drawing.Size(1300, 196)
        Me.PnlResultado.TabIndex = 2
        '
        'PnlDesglose
        '
        Me.PnlDesglose.BackColor = System.Drawing.Color.White
        Me.PnlDesglose.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PnlDesglose.Controls.Add(Me.LblNotaBruto)
        Me.PnlDesglose.Dock = System.Windows.Forms.DockStyle.Fill
        Me.PnlDesglose.Location = New System.Drawing.Point(370, 4)
        Me.PnlDesglose.Name = "PnlDesglose"
        Me.PnlDesglose.Padding = New System.Windows.Forms.Padding(14, 8, 14, 6)
        Me.PnlDesglose.Size = New System.Drawing.Size(910, 184)
        Me.PnlDesglose.TabIndex = 1
        '
        'LblNotaBruto
        '
        Me.LblNotaBruto.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.LblNotaBruto.Font = New System.Drawing.Font("Verdana", 7.5!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblNotaBruto.ForeColor = System.Drawing.Color.Gray
        Me.LblNotaBruto.Location = New System.Drawing.Point(14, 146)
        Me.LblNotaBruto.Name = "LblNotaBruto"
        Me.LblNotaBruto.Size = New System.Drawing.Size(880, 30)
        Me.LblNotaBruto.TabIndex = 0
        Me.LblNotaBruto.Text = "-"
        '
        'PnlCostoLechon
        '
        Me.PnlCostoLechon.BackColor = System.Drawing.Color.FromArgb(CType(CType(54, Byte), Integer), CType(CType(89, Byte), Integer), CType(CType(60, Byte), Integer))
        Me.PnlCostoLechon.Controls.Add(Me.LblCostoLechonNota)
        Me.PnlCostoLechon.Controls.Add(Me.LblCostoLechon)
        Me.PnlCostoLechon.Controls.Add(Me.LblCostoLechonTitulo)
        Me.PnlCostoLechon.Dock = System.Windows.Forms.DockStyle.Left
        Me.PnlCostoLechon.Location = New System.Drawing.Point(20, 4)
        Me.PnlCostoLechon.Name = "PnlCostoLechon"
        Me.PnlCostoLechon.Padding = New System.Windows.Forms.Padding(12)
        Me.PnlCostoLechon.Size = New System.Drawing.Size(350, 184)
        Me.PnlCostoLechon.TabIndex = 0
        '
        'LblCostoLechonNota
        '
        Me.LblCostoLechonNota.Dock = System.Windows.Forms.DockStyle.Fill
        Me.LblCostoLechonNota.Font = New System.Drawing.Font("Verdana", 8.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblCostoLechonNota.ForeColor = System.Drawing.Color.FromArgb(CType(CType(226, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(167, Byte), Integer))
        Me.LblCostoLechonNota.Location = New System.Drawing.Point(12, 104)
        Me.LblCostoLechonNota.Name = "LblCostoLechonNota"
        Me.LblCostoLechonNota.Size = New System.Drawing.Size(326, 68)
        Me.LblCostoLechonNota.TabIndex = 2
        Me.LblCostoLechonNota.Text = "-"
        Me.LblCostoLechonNota.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'LblCostoLechon
        '
        Me.LblCostoLechon.Dock = System.Windows.Forms.DockStyle.Top
        Me.LblCostoLechon.Font = New System.Drawing.Font("Verdana", 28.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblCostoLechon.ForeColor = System.Drawing.Color.White
        Me.LblCostoLechon.Location = New System.Drawing.Point(12, 40)
        Me.LblCostoLechon.Name = "LblCostoLechon"
        Me.LblCostoLechon.Size = New System.Drawing.Size(326, 64)
        Me.LblCostoLechon.TabIndex = 1
        Me.LblCostoLechon.Text = "-"
        Me.LblCostoLechon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LblCostoLechonTitulo
        '
        Me.LblCostoLechonTitulo.Dock = System.Windows.Forms.DockStyle.Top
        Me.LblCostoLechonTitulo.Font = New System.Drawing.Font("Verdana", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblCostoLechonTitulo.ForeColor = System.Drawing.Color.White
        Me.LblCostoLechonTitulo.Location = New System.Drawing.Point(12, 12)
        Me.LblCostoLechonTitulo.Name = "LblCostoLechonTitulo"
        Me.LblCostoLechonTitulo.Size = New System.Drawing.Size(326, 28)
        Me.LblCostoLechonTitulo.TabIndex = 0
        Me.LblCostoLechonTitulo.Text = "COSTO DE PERSONAL POR CERDO VENDIDO"
        Me.LblCostoLechonTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'TabResultados
        '
        Me.TabResultados.Controls.Add(Me.TabPlanillas)
        Me.TabResultados.Controls.Add(Me.TabPersonal)
        Me.TabResultados.Controls.Add(Me.TabAgregados)
        Me.TabResultados.Controls.Add(Me.TabGuia)
        Me.TabResultados.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TabResultados.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TabResultados.Location = New System.Drawing.Point(0, 334)
        Me.TabResultados.Name = "TabResultados"
        Me.TabResultados.Padding = New System.Drawing.Point(12, 5)
        Me.TabResultados.SelectedIndex = 0
        Me.TabResultados.Size = New System.Drawing.Size(1300, 368)
        Me.TabResultados.TabIndex = 3
        '
        'TabPlanillas
        '
        Me.TabPlanillas.Controls.Add(Me.dtgPlanillas)
        Me.TabPlanillas.Controls.Add(Me.LblAyudaPlanillas)
        Me.TabPlanillas.Location = New System.Drawing.Point(4, 26)
        Me.TabPlanillas.Name = "TabPlanillas"
        Me.TabPlanillas.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPlanillas.Size = New System.Drawing.Size(1292, 338)
        Me.TabPlanillas.TabIndex = 0
        Me.TabPlanillas.Text = "Detalle por planilla"
        Me.TabPlanillas.UseVisualStyleBackColor = True
        '
        'dtgPlanillas
        '
        Me.dtgPlanillas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dtgPlanillas.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtgPlanillas.Location = New System.Drawing.Point(3, 41)
        Me.dtgPlanillas.Name = "dtgPlanillas"
        Me.dtgPlanillas.Size = New System.Drawing.Size(1286, 294)
        Me.dtgPlanillas.TabIndex = 1
        '
        'LblAyudaPlanillas
        '
        Me.LblAyudaPlanillas.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.LblAyudaPlanillas.Dock = System.Windows.Forms.DockStyle.Top
        Me.LblAyudaPlanillas.Font = New System.Drawing.Font("Verdana", 7.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblAyudaPlanillas.Location = New System.Drawing.Point(3, 3)
        Me.LblAyudaPlanillas.Name = "LblAyudaPlanillas"
        Me.LblAyudaPlanillas.Padding = New System.Windows.Forms.Padding(6, 3, 6, 3)
        Me.LblAyudaPlanillas.Size = New System.Drawing.Size(1286, 38)
        Me.LblAyudaPlanillas.TabIndex = 0
        Me.LblAyudaPlanillas.Text = "Cada fila es una planilla (pago) que cruza el rango del personal. Monto Prorrateado = (Base + Extra) x % Área x % Días." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Filas en naranja = pagos EVENTUALES (se cuentan días pagados). Filas en gris = planillas sin nadie del área (aportan 0). Pase el mouse por los títulos de columna para ver qué significa cada una."
        '
        'TabPersonal
        '
        Me.TabPersonal.Controls.Add(Me.dtgPersonal)
        Me.TabPersonal.Controls.Add(Me.FlpLeyendaOrigen)
        Me.TabPersonal.Location = New System.Drawing.Point(4, 26)
        Me.TabPersonal.Name = "TabPersonal"
        Me.TabPersonal.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPersonal.Size = New System.Drawing.Size(1292, 338)
        Me.TabPersonal.TabIndex = 1
        Me.TabPersonal.Text = "Personal considerado"
        Me.TabPersonal.UseVisualStyleBackColor = True
        '
        'dtgPersonal
        '
        Me.dtgPersonal.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dtgPersonal.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtgPersonal.Location = New System.Drawing.Point(3, 37)
        Me.dtgPersonal.Name = "dtgPersonal"
        Me.dtgPersonal.Size = New System.Drawing.Size(1286, 298)
        Me.dtgPersonal.TabIndex = 1
        '
        'FlpLeyendaOrigen
        '
        Me.FlpLeyendaOrigen.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.FlpLeyendaOrigen.Dock = System.Windows.Forms.DockStyle.Top
        Me.FlpLeyendaOrigen.Location = New System.Drawing.Point(3, 3)
        Me.FlpLeyendaOrigen.Name = "FlpLeyendaOrigen"
        Me.FlpLeyendaOrigen.Padding = New System.Windows.Forms.Padding(4, 4, 4, 0)
        Me.FlpLeyendaOrigen.Size = New System.Drawing.Size(1286, 34)
        Me.FlpLeyendaOrigen.TabIndex = 0
        Me.FlpLeyendaOrigen.WrapContents = False
        '
        'TabAgregados
        '
        Me.TabAgregados.Controls.Add(Me.dtgAgregadosDetalle)
        Me.TabAgregados.Controls.Add(Me.LblDetalleAgregado)
        Me.TabAgregados.Controls.Add(Me.dtgAgregados)
        Me.TabAgregados.Controls.Add(Me.LblAyudaAgregados)
        Me.TabAgregados.Location = New System.Drawing.Point(4, 26)
        Me.TabAgregados.Name = "TabAgregados"
        Me.TabAgregados.Padding = New System.Windows.Forms.Padding(3)
        Me.TabAgregados.Size = New System.Drawing.Size(1292, 338)
        Me.TabAgregados.TabIndex = 2
        Me.TabAgregados.Text = "Personas agregadas"
        Me.TabAgregados.UseVisualStyleBackColor = True
        '
        'dtgAgregadosDetalle
        '
        Me.dtgAgregadosDetalle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dtgAgregadosDetalle.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtgAgregadosDetalle.Location = New System.Drawing.Point(3, 215)
        Me.dtgAgregadosDetalle.Name = "dtgAgregadosDetalle"
        Me.dtgAgregadosDetalle.Size = New System.Drawing.Size(1286, 120)
        Me.dtgAgregadosDetalle.TabIndex = 3
        '
        'LblDetalleAgregado
        '
        Me.LblDetalleAgregado.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.LblDetalleAgregado.Dock = System.Windows.Forms.DockStyle.Top
        Me.LblDetalleAgregado.Font = New System.Drawing.Font("Verdana", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblDetalleAgregado.ForeColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(49, Byte), Integer))
        Me.LblDetalleAgregado.Location = New System.Drawing.Point(3, 191)
        Me.LblDetalleAgregado.Name = "LblDetalleAgregado"
        Me.LblDetalleAgregado.Padding = New System.Windows.Forms.Padding(6, 0, 0, 0)
        Me.LblDetalleAgregado.Size = New System.Drawing.Size(1286, 24)
        Me.LblDetalleAgregado.TabIndex = 2
        Me.LblDetalleAgregado.Text = "Seleccione una persona para ver sus planillas"
        Me.LblDetalleAgregado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'dtgAgregados
        '
        Me.dtgAgregados.Dock = System.Windows.Forms.DockStyle.Top
        Me.dtgAgregados.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtgAgregados.Location = New System.Drawing.Point(3, 41)
        Me.dtgAgregados.Name = "dtgAgregados"
        Me.dtgAgregados.Size = New System.Drawing.Size(1286, 150)
        Me.dtgAgregados.TabIndex = 1
        '
        'LblAyudaAgregados
        '
        Me.LblAyudaAgregados.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(230, Byte), Integer))
        Me.LblAyudaAgregados.Dock = System.Windows.Forms.DockStyle.Top
        Me.LblAyudaAgregados.Font = New System.Drawing.Font("Verdana", 7.5!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblAyudaAgregados.Location = New System.Drawing.Point(3, 3)
        Me.LblAyudaAgregados.Name = "LblAyudaAgregados"
        Me.LblAyudaAgregados.Padding = New System.Windows.Forms.Padding(6, 3, 6, 3)
        Me.LblAyudaAgregados.Size = New System.Drawing.Size(1286, 38)
        Me.LblAyudaAgregados.TabIndex = 0
        Me.LblAyudaAgregados.Text = "Trabajadores agregados a mano al cálculo. Verde = se sumó al costo. Gris = ya estaba incluido por su área (su monto NO se vuelve a sumar). Rojo = no se incluye." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Seleccione una persona para ver abajo en qué planillas se le consideró. Las filas OMITIDAS no suman porque esas fechas ya estaban pagadas en otra planilla."
        '
        'TabGuia
        '
        Me.TabGuia.Controls.Add(Me.RtbGuia)
        Me.TabGuia.Location = New System.Drawing.Point(4, 26)
        Me.TabGuia.Name = "TabGuia"
        Me.TabGuia.Padding = New System.Windows.Forms.Padding(3)
        Me.TabGuia.Size = New System.Drawing.Size(1292, 338)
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
        Me.RtbGuia.Size = New System.Drawing.Size(1286, 332)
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
        Me.BarraOpciones.Location = New System.Drawing.Point(0, 702)
        Me.BarraOpciones.Name = "BarraOpciones"
        Me.BarraOpciones.Padding = New System.Windows.Forms.Padding(0, 0, 2, 0)
        Me.BarraOpciones.Size = New System.Drawing.Size(1300, 38)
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
        Me.Ptbx_Cargando.Location = New System.Drawing.Point(628, 480)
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
        'FrmRptCostoxKiloDetalleF16
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1300, 740)
        Me.Controls.Add(Me.Ptbx_Cargando)
        Me.Controls.Add(Me.TabResultados)
        Me.Controls.Add(Me.PnlResultado)
        Me.Controls.Add(Me.FlpLineaTiempo)
        Me.Controls.Add(Me.PnlCabecera)
        Me.Controls.Add(Me.BarraOpciones)
        Me.MaximizeBox = True
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(1100, 700)
        Me.Name = "FrmRptCostoxKiloDetalleF16"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "REPORTE DETALLADO - COSTO DE PERSONAL (ENGORDE)"
        Me.PnlCabecera.ResumeLayout(False)
        Me.PnlCabecera.PerformLayout()
        Me.PnlResultado.ResumeLayout(False)
        Me.PnlDesglose.ResumeLayout(False)
        Me.PnlCostoLechon.ResumeLayout(False)
        Me.TabResultados.ResumeLayout(False)
        Me.TabPlanillas.ResumeLayout(False)
        CType(Me.dtgPlanillas, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabPersonal.ResumeLayout(False)
        CType(Me.dtgPersonal, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TabAgregados.ResumeLayout(False)
        CType(Me.dtgAgregadosDetalle, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dtgAgregados, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents PnlCostoLechon As Panel
    Friend WithEvents LblCostoLechonTitulo As Label
    Friend WithEvents LblCostoLechon As Label
    Friend WithEvents LblCostoLechonNota As Label
    Friend WithEvents PnlDesglose As Panel
    Friend WithEvents LblNotaBruto As Label
    Friend WithEvents TabResultados As TabControl
    Friend WithEvents TabPlanillas As TabPage
    Friend WithEvents dtgPlanillas As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents LblAyudaPlanillas As Label
    Friend WithEvents TabPersonal As TabPage
    Friend WithEvents dtgPersonal As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents FlpLeyendaOrigen As FlowLayoutPanel
    Friend WithEvents TabAgregados As TabPage
    Friend WithEvents dtgAgregados As Infragistics.Win.UltraWinGrid.UltraGrid
    Friend WithEvents LblAyudaAgregados As Label
    Friend WithEvents LblDetalleAgregado As Label
    Friend WithEvents dtgAgregadosDetalle As Infragistics.Win.UltraWinGrid.UltraGrid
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
