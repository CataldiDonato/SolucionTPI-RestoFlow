namespace RestoFlow.WinForms
{
    partial class MesaForm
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
            dgvMesas = new DataGridView();
            btnAgregar = new Button();
            btnEliminar = new Button();
            numCapacidad = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)dgvMesas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numCapacidad).BeginInit();
            SuspendLayout();
            // 
            // dgvMesas
            // 
            dgvMesas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMesas.Location = new Point(12, 57);
            dgvMesas.Name = "dgvMesas";
            dgvMesas.RowHeadersWidth = 51;
            dgvMesas.Size = new Size(776, 381);
            dgvMesas.TabIndex = 0;
            dgvMesas.CellContentClick += dgvMesas_CellContentClick;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(546, 20);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(94, 29);
            btnAgregar.TabIndex = 1;
            btnAgregar.Text = "Nueva +";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click_1;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(677, 20);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(94, 29);
            btnEliminar.TabIndex = 2;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // numCapacidad
            // 
            numCapacidad.Location = new Point(362, 20);
            numCapacidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numCapacidad.Name = "numCapacidad";
            numCapacidad.Size = new Size(150, 27);
            numCapacidad.TabIndex = 3;
            numCapacidad.Value = new decimal(new int[] { 4, 0, 0, 0 });
            // 
            // MesaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(numCapacidad);
            Controls.Add(btnEliminar);
            Controls.Add(btnAgregar);
            Controls.Add(dgvMesas);
            Name = "MesaForm";
            Text = "Gestión de Mesas";
            ((System.ComponentModel.ISupportInitialize)dgvMesas).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCapacidad).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvMesas;
        private Button btnAgregar;
        private Button btnEliminar;
        private NumericUpDown numCapacidad;
    }
}