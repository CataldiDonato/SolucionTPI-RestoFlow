namespace RestoFlow.WinForms
{
    partial class ProductoEditForm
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
            txtNombre = new TextBox();
            txtDescripcion = new TextBox();
            cbTipo = new ComboBox();
            cbCategoria = new ComboBox();
            numPrecio = new NumericUpDown();
            btnGuardar = new Button();
            btnCancelar = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            Categoría = new Label();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)numPrecio).BeginInit();
            SuspendLayout();
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(242, 47);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(125, 27);
            txtNombre.TabIndex = 0;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(242, 101);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(125, 27);
            txtDescripcion.TabIndex = 1;
            // 
            // cbTipo
            // 
            cbTipo.FormattingEnabled = true;
            cbTipo.Location = new Point(242, 170);
            cbTipo.Name = "cbTipo";
            cbTipo.Size = new Size(151, 28);
            cbTipo.TabIndex = 2;
            // 
            // cbCategoria
            // 
            cbCategoria.FormattingEnabled = true;
            cbCategoria.Location = new Point(242, 223);
            cbCategoria.Name = "cbCategoria";
            cbCategoria.Size = new Size(151, 28);
            cbCategoria.TabIndex = 3;
            // 
            // numPrecio
            // 
            numPrecio.Location = new Point(242, 281);
            numPrecio.Name = "numPrecio";
            numPrecio.Size = new Size(150, 27);
            numPrecio.TabIndex = 4;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(244, 340);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 29);
            btnGuardar.TabIndex = 5;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(242, 387);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(94, 29);
            btnCancelar.TabIndex = 6;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(98, 50);
            label1.Name = "label1";
            label1.Size = new Size(129, 20);
            label1.TabIndex = 7;
            label1.Text = "Nombre producto";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(75, 104);
            label2.Name = "label2";
            label2.Size = new Size(152, 20);
            label2.TabIndex = 8;
            label2.Text = "Descripción producto";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(124, 173);
            label3.Name = "label3";
            label3.Size = new Size(103, 20);
            label3.TabIndex = 9;
            label3.Text = "Tipo Producto";
            // 
            // Categoría
            // 
            Categoría.AutoSize = true;
            Categoría.Location = new Point(153, 226);
            Categoría.Name = "Categoría";
            Categoría.Size = new Size(74, 20);
            Categoría.TabIndex = 10;
            Categoría.Text = "Categoría";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(177, 281);
            label4.Name = "label4";
            label4.Size = new Size(50, 20);
            label4.TabIndex = 11;
            label4.Text = "Precio";
            // 
            // ProductoEditForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(651, 440);
            Controls.Add(label4);
            Controls.Add(Categoría);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(numPrecio);
            Controls.Add(cbCategoria);
            Controls.Add(cbTipo);
            Controls.Add(txtDescripcion);
            Controls.Add(txtNombre);
            Name = "ProductoEditForm";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)numPrecio).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNombre;
        private TextBox txtDescripcion;
        private ComboBox cbTipo;
        private ComboBox cbCategoria;
        private NumericUpDown numPrecio;
        private Button btnGuardar;
        private Button btnCancelar;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label Categoría;
        private Label label4;
    }
}