namespace FitZona
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            pnlEncabezado = new Panel();
            lblSubtitulo = new Label();
            lblTitulo = new Label();
            grpCliente = new GroupBox();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblTelefono = new Label();
            txtTelefono = new TextBox();
            lblEdad = new Label();
            nudEdad = new NumericUpDown();
            grpPlan = new GroupBox();
            rbBasico = new RadioButton();
            rbEstandar = new RadioButton();
            rbPremium = new RadioButton();
            grpServicios = new GroupBox();
            chkEntrenador = new CheckBox();
            chkCasillero = new CheckBox();
            chkSpinning = new CheckBox();
            grpPago = new GroupBox();
            rbEfectivo = new RadioButton();
            rbTarjeta = new RadioButton();
            rbTransferencia = new RadioButton();
            pnlResumen = new Panel();
            lblTextoSubtotal = new Label();
            lblSubtotal = new Label();
            lblTextoDescuento = new Label();
            lblDescuento = new Label();
            lblTextoRecargo = new Label();
            lblRecargo = new Label();
            lblTotal = new Label();
            pnlBotones = new Panel();
            btnCalcular = new Button();
            btnLimpiar = new Button();
            btnSalir = new Button();
            pnlEncabezado.SuspendLayout();
            grpCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudEdad).BeginInit();
            grpPlan.SuspendLayout();
            grpServicios.SuspendLayout();
            grpPago.SuspendLayout();
            pnlResumen.SuspendLayout();
            pnlBotones.SuspendLayout();
            SuspendLayout();
            // 
            // pnlEncabezado
            // 
            pnlEncabezado.BackColor = Color.FromArgb(23, 62, 105);
            pnlEncabezado.Controls.Add(lblSubtitulo);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Location = new Point(10, 10);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(650, 70);
            pnlEncabezado.TabIndex = 0;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.BackColor = Color.MidnightBlue;
            lblSubtitulo.Dock = DockStyle.Fill;
            lblSubtitulo.ForeColor = Color.White;
            lblSubtitulo.Location = new Point(0, 49);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(650, 21);
            lblSubtitulo.TabIndex = 0;
            lblSubtitulo.Text = "Formulario de inscripción mensual";
            lblSubtitulo.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblTitulo
            // 
            lblTitulo.BackColor = Color.MidnightBlue;
            lblTitulo.Dock = DockStyle.Top;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(0, 0);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(650, 49);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "GIMNASIO FITZONA";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            lblTitulo.Click += lblTitulo_Click;
            // 
            // grpCliente
            // 
            grpCliente.Controls.Add(lblNombre);
            grpCliente.Controls.Add(txtNombre);
            grpCliente.Controls.Add(lblTelefono);
            grpCliente.Controls.Add(txtTelefono);
            grpCliente.Controls.Add(lblEdad);
            grpCliente.Controls.Add(nudEdad);
            grpCliente.Location = new Point(10, 83);
            grpCliente.Name = "grpCliente";
            grpCliente.Size = new Size(650, 109);
            grpCliente.TabIndex = 1;
            grpCliente.TabStop = false;
            grpCliente.Text = "Datos del cliente";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(15, 30);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(123, 19);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre completo:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(151, 30);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(480, 25);
            txtNombre.TabIndex = 0;
            txtNombre.TextChanged += txtNombre_TextChanged;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(75, 79);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(63, 19);
            lblTelefono.TabIndex = 1;
            lblTelefono.Text = "Teléfono:";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(151, 76);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(200, 25);
            txtTelefono.TabIndex = 1;
            // 
            // lblEdad
            // 
            lblEdad.AutoSize = true;
            lblEdad.Location = new Point(439, 79);
            lblEdad.Name = "lblEdad";
            lblEdad.Size = new Size(42, 19);
            lblEdad.TabIndex = 2;
            lblEdad.Text = "Edad:";
            // 
            // nudEdad
            // 
            nudEdad.Location = new Point(501, 77);
            nudEdad.Maximum = new decimal(new int[] { 80, 0, 0, 0 });
            nudEdad.Minimum = new decimal(new int[] { 14, 0, 0, 0 });
            nudEdad.Name = "nudEdad";
            nudEdad.Size = new Size(80, 25);
            nudEdad.TabIndex = 2;
            nudEdad.Value = new decimal(new int[] { 14, 0, 0, 0 });
            // 
            // grpPlan
            // 
            grpPlan.Controls.Add(rbBasico);
            grpPlan.Controls.Add(rbEstandar);
            grpPlan.Controls.Add(rbPremium);
            grpPlan.Location = new Point(10, 221);
            grpPlan.Name = "grpPlan";
            grpPlan.Size = new Size(205, 119);
            grpPlan.TabIndex = 2;
            grpPlan.TabStop = false;
            grpPlan.Text = "Plan";
            // 
            // rbBasico
            // 
            rbBasico.AutoSize = true;
            rbBasico.Location = new Point(15, 30);
            rbBasico.Name = "rbBasico";
            rbBasico.Size = new Size(65, 23);
            rbBasico.TabIndex = 0;
            rbBasico.Text = "Básico";
            rbBasico.CheckedChanged += Plan_CheckedChanged;
            // 
            // rbEstandar
            // 
            rbEstandar.AutoSize = true;
            rbEstandar.Location = new Point(15, 63);
            rbEstandar.Name = "rbEstandar";
            rbEstandar.Size = new Size(80, 23);
            rbEstandar.TabIndex = 1;
            rbEstandar.Text = "Estándar";
            rbEstandar.CheckedChanged += Plan_CheckedChanged;
            // 
            // rbPremium
            // 
            rbPremium.AutoSize = true;
            rbPremium.Location = new Point(15, 96);
            rbPremium.Name = "rbPremium";
            rbPremium.Size = new Size(82, 23);
            rbPremium.TabIndex = 2;
            rbPremium.Text = "Premium";
            rbPremium.CheckedChanged += Plan_CheckedChanged;
            // 
            // grpServicios
            // 
            grpServicios.Controls.Add(chkEntrenador);
            grpServicios.Controls.Add(chkCasillero);
            grpServicios.Controls.Add(chkSpinning);
            grpServicios.Location = new Point(227, 221);
            grpServicios.Name = "grpServicios";
            grpServicios.Size = new Size(210, 119);
            grpServicios.TabIndex = 3;
            grpServicios.TabStop = false;
            grpServicios.Text = "Servicios";
            // 
            // chkEntrenador
            // 
            chkEntrenador.AutoSize = true;
            chkEntrenador.Location = new Point(15, 30);
            chkEntrenador.Name = "chkEntrenador";
            chkEntrenador.Size = new Size(152, 23);
            chkEntrenador.TabIndex = 0;
            chkEntrenador.Text = "Entrenador personal";
            // 
            // chkCasillero
            // 
            chkCasillero.AutoSize = true;
            chkCasillero.Location = new Point(15, 63);
            chkCasillero.Name = "chkCasillero";
            chkCasillero.Size = new Size(79, 23);
            chkCasillero.TabIndex = 1;
            chkCasillero.Text = "Casillero";
            // 
            // chkSpinning
            // 
            chkSpinning.AutoSize = true;
            chkSpinning.Location = new Point(15, 96);
            chkSpinning.Name = "chkSpinning";
            chkSpinning.Size = new Size(141, 23);
            chkSpinning.TabIndex = 2;
            chkSpinning.Text = "Clases de spinning";
            // 
            // grpPago
            // 
            grpPago.Controls.Add(rbEfectivo);
            grpPago.Controls.Add(rbTarjeta);
            grpPago.Controls.Add(rbTransferencia);
            grpPago.Location = new Point(449, 221);
            grpPago.Name = "grpPago";
            grpPago.Size = new Size(211, 119);
            grpPago.TabIndex = 4;
            grpPago.TabStop = false;
            grpPago.Text = "Forma de pago";
            // 
            // rbEfectivo
            // 
            rbEfectivo.AutoSize = true;
            rbEfectivo.Location = new Point(15, 30);
            rbEfectivo.Name = "rbEfectivo";
            rbEfectivo.Size = new Size(74, 23);
            rbEfectivo.TabIndex = 0;
            rbEfectivo.Text = "Efectivo";
            // 
            // rbTarjeta
            // 
            rbTarjeta.AutoSize = true;
            rbTarjeta.Location = new Point(15, 63);
            rbTarjeta.Name = "rbTarjeta";
            rbTarjeta.Size = new Size(66, 23);
            rbTarjeta.TabIndex = 1;
            rbTarjeta.Text = "Tarjeta";
            // 
            // rbTransferencia
            // 
            rbTransferencia.AutoSize = true;
            rbTransferencia.Location = new Point(15, 96);
            rbTransferencia.Name = "rbTransferencia";
            rbTransferencia.Size = new Size(106, 23);
            rbTransferencia.TabIndex = 2;
            rbTransferencia.Text = "Transferencia";
            // 
            // pnlResumen
            // 
            pnlResumen.BackColor = SystemColors.ActiveCaption;
            pnlResumen.BorderStyle = BorderStyle.FixedSingle;
            pnlResumen.Controls.Add(lblTextoSubtotal);
            pnlResumen.Controls.Add(lblSubtotal);
            pnlResumen.Controls.Add(lblTextoDescuento);
            pnlResumen.Controls.Add(lblDescuento);
            pnlResumen.Controls.Add(lblTextoRecargo);
            pnlResumen.Controls.Add(lblRecargo);
            pnlResumen.Controls.Add(lblTotal);
            pnlResumen.Location = new Point(10, 346);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new Size(650, 138);
            pnlResumen.TabIndex = 5;
            // 
            // lblTextoSubtotal
            // 
            lblTextoSubtotal.AutoSize = true;
            lblTextoSubtotal.Location = new Point(181, 15);
            lblTextoSubtotal.Name = "lblTextoSubtotal";
            lblTextoSubtotal.Size = new Size(63, 19);
            lblTextoSubtotal.TabIndex = 0;
            lblTextoSubtotal.Text = "Subtotal:";
            // 
            // lblSubtotal
            // 
            lblSubtotal.AutoSize = true;
            lblSubtotal.Location = new Point(345, 15);
            lblSubtotal.Name = "lblSubtotal";
            lblSubtotal.Size = new Size(66, 19);
            lblSubtotal.TabIndex = 1;
            lblSubtotal.Text = "RD$ 0.00";
            // 
            // lblTextoDescuento
            // 
            lblTextoDescuento.AutoSize = true;
            lblTextoDescuento.Location = new Point(167, 43);
            lblTextoDescuento.Name = "lblTextoDescuento";
            lblTextoDescuento.Size = new Size(77, 19);
            lblTextoDescuento.TabIndex = 2;
            lblTextoDescuento.Text = "Descuento:";
            lblTextoDescuento.Click += lblTextoDescuento_Click;
            // 
            // lblDescuento
            // 
            lblDescuento.AutoSize = true;
            lblDescuento.Location = new Point(345, 43);
            lblDescuento.Name = "lblDescuento";
            lblDescuento.Size = new Size(66, 19);
            lblDescuento.TabIndex = 3;
            lblDescuento.Text = "RD$ 0.00";
            // 
            // lblTextoRecargo
            // 
            lblTextoRecargo.AutoSize = true;
            lblTextoRecargo.Location = new Point(183, 71);
            lblTextoRecargo.Name = "lblTextoRecargo";
            lblTextoRecargo.Size = new Size(61, 19);
            lblTextoRecargo.TabIndex = 4;
            lblTextoRecargo.Text = "Recargo:";
            // 
            // lblRecargo
            // 
            lblRecargo.AutoSize = true;
            lblRecargo.Location = new Point(345, 71);
            lblRecargo.Name = "lblRecargo";
            lblRecargo.Size = new Size(66, 19);
            lblRecargo.TabIndex = 5;
            lblRecargo.Text = "RD$ 0.00";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(23, 62, 105);
            lblTotal.Location = new Point(167, 104);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(244, 25);
            lblTotal.TabIndex = 6;
            lblTotal.Text = "TOTAL A PAGAR: RD$ 0.00";
            // 
            // pnlBotones
            // 
            pnlBotones.BackColor = Color.DarkGray;
            pnlBotones.Controls.Add(btnCalcular);
            pnlBotones.Controls.Add(btnLimpiar);
            pnlBotones.Controls.Add(btnSalir);
            pnlBotones.Location = new Point(10, 479);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(650, 91);
            pnlBotones.TabIndex = 6;
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(21, 23);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(173, 59);
            btnCalcular.TabIndex = 0;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(232, 23);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(166, 59);
            btnLimpiar.TabIndex = 1;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(460, 23);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(150, 59);
            btnSalir.TabIndex = 2;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(670, 585);
            Controls.Add(pnlEncabezado);
            Controls.Add(grpCliente);
            Controls.Add(grpPlan);
            Controls.Add(grpServicios);
            Controls.Add(grpPago);
            Controls.Add(pnlResumen);
            Controls.Add(pnlBotones);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FitZona - Inscripción";
            Load += Form1_Load;
            pnlEncabezado.ResumeLayout(false);
            grpCliente.ResumeLayout(false);
            grpCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudEdad).EndInit();
            grpPlan.ResumeLayout(false);
            grpPlan.PerformLayout();
            grpServicios.ResumeLayout(false);
            grpServicios.PerformLayout();
            grpPago.ResumeLayout(false);
            grpPago.PerformLayout();
            pnlResumen.ResumeLayout(false);
            pnlResumen.PerformLayout();
            pnlBotones.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        // Contenedores
        private System.Windows.Forms.Panel pnlEncabezado;
        private System.Windows.Forms.Panel pnlResumen;
        private System.Windows.Forms.Panel pnlBotones;
        private System.Windows.Forms.GroupBox grpCliente;
        private System.Windows.Forms.GroupBox grpPlan;
        private System.Windows.Forms.GroupBox grpServicios;
        private System.Windows.Forms.GroupBox grpPago;

        // Encabezado
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;

        // Cliente
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.Label lblEdad;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.NumericUpDown nudEdad;

        // Plan
        private System.Windows.Forms.RadioButton rbBasico;
        private System.Windows.Forms.RadioButton rbEstandar;
        private System.Windows.Forms.RadioButton rbPremium;

        // Servicios
        private System.Windows.Forms.CheckBox chkEntrenador;
        private System.Windows.Forms.CheckBox chkCasillero;
        private System.Windows.Forms.CheckBox chkSpinning;

        // Forma de pago
        private System.Windows.Forms.RadioButton rbEfectivo;
        private System.Windows.Forms.RadioButton rbTarjeta;
        private System.Windows.Forms.RadioButton rbTransferencia;

        // Resumen
        private System.Windows.Forms.Label lblTextoSubtotal;
        private System.Windows.Forms.Label lblTextoDescuento;
        private System.Windows.Forms.Label lblTextoRecargo;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblDescuento;
        private System.Windows.Forms.Label lblRecargo;
        private System.Windows.Forms.Label lblTotal;

        // Botones
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnSalir;
    }
}