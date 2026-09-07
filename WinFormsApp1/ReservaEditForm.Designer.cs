namespace RestoFlow.WinForms
{
    partial class ReservaEditForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dtpFecha = new DateTimePicker();
            txtCliente = new TextBox();
            txtTelefono = new TextBox();
            nombreCompleto = new Label();
            label1 = new Label();
            label2 = new Label();
            cbMesa = new ComboBox();
            label3 = new Label();
            btnGuardar = new Button();
            btnCancelar = new Button();
            numComensales = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)numComensales).BeginInit();
            SuspendLayout();
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(12, 411);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(291, 27);
            dtpFecha.TabIndex = 0;
            dtpFecha.ValueChanged += dtpFecha_ValueChanged;
            // 
            // txtCliente
            // 
            txtCliente.Location = new Point(211, 34);
            txtCliente.Name = "txtCliente";
            txtCliente.Size = new Size(125, 27);
            txtCliente.TabIndex = 1;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(211, 100);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(125, 27);
            txtTelefono.TabIndex = 2;
            // 
            // nombreCompleto
            // 
            nombreCompleto.AutoSize = true;
            nombreCompleto.Location = new Point(54, 41);
            nombreCompleto.Name = "nombreCompleto";
            nombreCompleto.Size = new Size(134, 20);
            nombreCompleto.TabIndex = 3;
            nombreCompleto.Text = "Nombre Completo";
            nombreCompleto.Click += label1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(121, 107);
            label1.Name = "label1";
            label1.Size = new Size(67, 20);
            label1.TabIndex = 4;
            label1.Text = "Telefono";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(36, 169);
            label2.Name = "label2";
            label2.Size = new Size(152, 20);
            label2.TabIndex = 6;
            label2.Text = "Cantidad Comensales";
            // 
            // cbMesa
            // 
            cbMesa.FormattingEnabled = true;
            cbMesa.Location = new Point(211, 236);
            cbMesa.Name = "cbMesa";
            cbMesa.Size = new Size(125, 28);
            cbMesa.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(144, 239);
            label3.Name = "label3";
            label3.Size = new Size(44, 20);
            label3.TabIndex = 8;
            label3.Text = "mesa";
            label3.Click += label3_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(92, 308);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(195, 29);
            btnGuardar.TabIndex = 9;
            btnGuardar.Text = "Cargar Reserva";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(94, 356);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(193, 29);
            btnCancelar.TabIndex = 10;
            btnCancelar.Text = "Cancelar ";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // numComensales
            // 
            numComensales.Location = new Point(211, 167);
            numComensales.Name = "numComensales";
            numComensales.Size = new Size(150, 27);
            numComensales.TabIndex = 11;
            numComensales.ValueChanged += numComensales_ValueChanged;
            // 
            // ReservaEditForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(numComensales);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(label3);
            Controls.Add(cbMesa);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(nombreCompleto);
            Controls.Add(txtTelefono);
            Controls.Add(txtCliente);
            Controls.Add(dtpFecha);
            Name = "ReservaEditForm";
            Text = "Form1";
            Load += ReservaEditForm_Load;
            ((System.ComponentModel.ISupportInitialize)numComensales).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dtpFecha;
        private TextBox txtCliente;
        private TextBox txtTelefono;
        private Label nombreCompleto;
        private Label label1;
        private Label label2;
        private ComboBox cbMesa;
        private Label label3;
        private Button btnGuardar;
        private Button btnCancelar;
        private NumericUpDown numComensales;
    }
}