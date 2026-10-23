namespace RestoFlow.WinForms
{
    partial class ComandaForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlFiltros = new Panel();
            btnNuevaComanda = new Button(); 
            btnRefrescar = new Button();
            rbTodas = new RadioButton();
            rbCerradas = new RadioButton();
            rbActivas = new RadioButton();
            pnlInferior = new Panel();
            lblTotalComanda = new Label();
            btnEditarComanda = new Button();
            btnCobrar = new Button();
            btnCancelarComanda = new Button();
            btnEliminarComanda = new Button();
            splitContenedor = new SplitContainer();
            grpMaestro = new GroupBox();
            dgvComandas = new DataGridView();
            grpDetalle = new GroupBox();
            dgvDetalles = new DataGridView();
            pnlFiltros.SuspendLayout();
            pnlInferior.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContenedor).BeginInit();
            splitContenedor.Panel1.SuspendLayout();
            splitContenedor.Panel2.SuspendLayout();
            splitContenedor.SuspendLayout();
            grpMaestro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvComandas).BeginInit();
            grpDetalle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalles).BeginInit();
            SuspendLayout();
            // 
            // pnlFiltros
            // 
            pnlFiltros.Controls.Add(btnNuevaComanda); // 👈 Agregado al panel
            pnlFiltros.Controls.Add(btnRefrescar);
            pnlFiltros.Controls.Add(rbTodas);
            pnlFiltros.Controls.Add(rbCerradas);
            pnlFiltros.Controls.Add(rbActivas);
            pnlFiltros.Dock = DockStyle.Top;
            pnlFiltros.Location = new Point(0, 0);
            pnlFiltros.Name = "pnlFiltros";
            pnlFiltros.Size = new Size(980, 60);
            pnlFiltros.TabIndex = 0;
            // 
            // btnNuevaComanda
            // 
            btnNuevaComanda.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNuevaComanda.BackColor = Color.ForestGreen;
            btnNuevaComanda.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNuevaComanda.ForeColor = Color.White;
            btnNuevaComanda.Location = new Point(680, 14);
            btnNuevaComanda.Name = "btnNuevaComanda";
            btnNuevaComanda.Size = new Size(165, 33);
            btnNuevaComanda.TabIndex = 4;
            btnNuevaComanda.Text = "Nueva Comanda";
            btnNuevaComanda.UseVisualStyleBackColor = false;
            btnNuevaComanda.Click += btnNuevaComanda_Click; 
            // 
            // btnRefrescar
            // 
            btnRefrescar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefrescar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefrescar.Location = new Point(860, 15);
            btnRefrescar.Name = "btnRefrescar";
            btnRefrescar.Size = new Size(100, 32);
            btnRefrescar.TabIndex = 3;
            btnRefrescar.Text = "Actualizar";
            btnRefrescar.UseVisualStyleBackColor = true;
            btnRefrescar.Click += btnRefrescar_Click;
            // 
            // rbTodas
            // 
            rbTodas.AutoSize = true;
            rbTodas.Font = new Font("Segoe UI", 10F);
            rbTodas.Location = new Point(370, 18);
            rbTodas.Name = "rbTodas";
            rbTodas.Size = new Size(74, 27);
            rbTodas.TabIndex = 2;
            rbTodas.Text = "Todas";
            rbTodas.UseVisualStyleBackColor = true;
            rbTodas.CheckedChanged += Filtro_CheckedChanged;
            // 
            // rbCerradas
            // 
            rbCerradas.AutoSize = true;
            rbCerradas.Font = new Font("Segoe UI", 10F);
            rbCerradas.Location = new Point(200, 18);
            rbCerradas.Name = "rbCerradas";
            rbCerradas.Size = new Size(160, 27);
            rbCerradas.TabIndex = 1;
            rbCerradas.Text = "Cerradas (Cobro)";
            rbCerradas.UseVisualStyleBackColor = true;
            rbCerradas.CheckedChanged += Filtro_CheckedChanged;
            // 
            // rbActivas
            // 
            rbActivas.AutoSize = true;
            rbActivas.Checked = true;
            rbActivas.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            rbActivas.ForeColor = Color.SeaGreen;
            rbActivas.Location = new Point(20, 18);
            rbActivas.Name = "rbActivas";
            rbActivas.Size = new Size(171, 27);
            rbActivas.TabIndex = 0;
            rbActivas.TabStop = true;
            rbActivas.Text = "Activas (En curso)";
            rbActivas.UseVisualStyleBackColor = true;
            rbActivas.CheckedChanged += Filtro_CheckedChanged;
            // 
            // pnlInferior
            // 
            pnlInferior.Controls.Add(lblTotalComanda);
            pnlInferior.Controls.Add(btnEditarComanda);
            pnlInferior.Controls.Add(btnCobrar);
            pnlInferior.Controls.Add(btnCancelarComanda);
            pnlInferior.Controls.Add(btnEliminarComanda);
            pnlInferior.Dock = DockStyle.Bottom;
            pnlInferior.Location = new Point(0, 560);
            pnlInferior.Name = "pnlInferior";
            pnlInferior.Size = new Size(980, 50);
            pnlInferior.TabIndex = 1;
            // 
            // lblTotalComanda
            // 
            lblTotalComanda.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTotalComanda.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalComanda.ForeColor = Color.MidnightBlue;
            lblTotalComanda.Location = new Point(560, 10);
            lblTotalComanda.Name = "lblTotalComanda";
            lblTotalComanda.Size = new Size(410, 30);
            lblTotalComanda.TabIndex = 0;
            lblTotalComanda.Text = "Total Comanda: $ 0.00";
            lblTotalComanda.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnEditarComanda
            // 
            btnEditarComanda.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEditarComanda.Location = new Point(10, 9);
            btnEditarComanda.Name = "btnEditarComanda";
            btnEditarComanda.Size = new Size(170, 32);
            btnEditarComanda.Text = "Editar / Agregar ítems";
            btnEditarComanda.UseVisualStyleBackColor = true;
            btnEditarComanda.Click += btnEditarComanda_Click;
            // 
            // btnCobrar
            // 
            btnCobrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCobrar.Location = new Point(190, 9);
            btnCobrar.Name = "btnCobrar";
            btnCobrar.Size = new Size(100, 32);
            btnCobrar.Text = "Cobrar";
            btnCobrar.UseVisualStyleBackColor = false;
            btnCobrar.BackColor = Color.SteelBlue;
            btnCobrar.ForeColor = Color.White;
            btnCobrar.Click += btnCobrar_Click;
            // 
            // btnCancelarComanda
            // 
            btnCancelarComanda.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancelarComanda.Location = new Point(300, 9);
            btnCancelarComanda.Name = "btnCancelarComanda";
            btnCancelarComanda.Size = new Size(140, 32);
            btnCancelarComanda.Text = "Cancelar comanda";
            btnCancelarComanda.UseVisualStyleBackColor = true;
            btnCancelarComanda.Click += btnCancelarComanda_Click;
            // 
            // btnEliminarComanda
            // 
            btnEliminarComanda.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEliminarComanda.Location = new Point(450, 9);
            btnEliminarComanda.Name = "btnEliminarComanda";
            btnEliminarComanda.Size = new Size(100, 32);
            btnEliminarComanda.Text = "Eliminar";
            btnEliminarComanda.UseVisualStyleBackColor = true;
            btnEliminarComanda.ForeColor = Color.Firebrick;
            btnEliminarComanda.Click += btnEliminarComanda_Click;
            // 
            // splitContenedor
            // 
            splitContenedor.Dock = DockStyle.Fill;
            splitContenedor.Location = new Point(0, 60);
            splitContenedor.Name = "splitContenedor";
            splitContenedor.Orientation = Orientation.Horizontal;
            // 
            // splitContenedor.Panel1
            // 
            splitContenedor.Panel1.Controls.Add(grpMaestro);
            splitContenedor.Panel1.Padding = new Padding(10, 5, 10, 5);
            // 
            // splitContenedor.Panel2
            // 
            splitContenedor.Panel2.Controls.Add(grpDetalle);
            splitContenedor.Panel2.Padding = new Padding(10, 5, 10, 5);
            splitContenedor.Size = new Size(980, 500);
            splitContenedor.SplitterDistance = 260;
            splitContenedor.TabIndex = 2;
            // 
            // grpMaestro
            // 
            grpMaestro.Controls.Add(dgvComandas);
            grpMaestro.Dock = DockStyle.Fill;
            grpMaestro.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpMaestro.Location = new Point(10, 5);
            grpMaestro.Name = "grpMaestro";
            grpMaestro.Padding = new Padding(8);
            grpMaestro.Size = new Size(960, 250);
            grpMaestro.TabIndex = 0;
            grpMaestro.TabStop = false;
            grpMaestro.Text = "Comandas (Cabecera)";
            // 
            // dgvComandas
            // 
            dgvComandas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvComandas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvComandas.Dock = DockStyle.Fill;
            dgvComandas.Location = new Point(8, 30);
            dgvComandas.MultiSelect = false;
            dgvComandas.Name = "dgvComandas";
            dgvComandas.ReadOnly = true;
            dgvComandas.RowHeadersWidth = 51;
            dgvComandas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvComandas.Size = new Size(944, 212);
            dgvComandas.TabIndex = 0;
            dgvComandas.SelectionChanged += dgvComandas_SelectionChanged;
            // 
            // grpDetalle
            // 
            grpDetalle.Controls.Add(dgvDetalles);
            grpDetalle.Dock = DockStyle.Fill;
            grpDetalle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpDetalle.Location = new Point(10, 5);
            grpDetalle.Name = "grpDetalle";
            grpDetalle.Padding = new Padding(8);
            grpDetalle.Size = new Size(960, 226);
            grpDetalle.TabIndex = 0;
            grpDetalle.TabStop = false;
            grpDetalle.Text = "Detalle de Productos (Ítems pedidos)";
            // 
            // dgvDetalles
            // 
            dgvDetalles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalles.Dock = DockStyle.Fill;
            dgvDetalles.Location = new Point(8, 30);
            dgvDetalles.Name = "dgvDetalles";
            dgvDetalles.ReadOnly = true;
            dgvDetalles.RowHeadersWidth = 51;
            dgvDetalles.Size = new Size(944, 188);
            dgvDetalles.TabIndex = 0;
            // 
            // ComandaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(980, 610);
            Controls.Add(splitContenedor);
            Controls.Add(pnlInferior);
            Controls.Add(pnlFiltros);
            Name = "ComandaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de Comandas (Maestro / Detalle)";
            pnlFiltros.ResumeLayout(false);
            pnlFiltros.PerformLayout();
            pnlInferior.ResumeLayout(false);
            splitContenedor.Panel1.ResumeLayout(false);
            splitContenedor.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContenedor).EndInit();
            splitContenedor.ResumeLayout(false);
            grpMaestro.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvComandas).EndInit();
            grpDetalle.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDetalles).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlFiltros;
        private System.Windows.Forms.RadioButton rbTodas;
        private System.Windows.Forms.RadioButton rbCerradas;
        private System.Windows.Forms.RadioButton rbActivas;
        private System.Windows.Forms.Button btnRefrescar;
        private System.Windows.Forms.Button btnNuevaComanda; 
        private System.Windows.Forms.Panel pnlInferior;
        private System.Windows.Forms.Label lblTotalComanda;
        private System.Windows.Forms.Button btnEditarComanda;
        private System.Windows.Forms.Button btnCobrar;
        private System.Windows.Forms.Button btnCancelarComanda;
        private System.Windows.Forms.Button btnEliminarComanda;
        private System.Windows.Forms.SplitContainer splitContenedor;
        private System.Windows.Forms.GroupBox grpMaestro;
        private System.Windows.Forms.DataGridView dgvComandas;
        private System.Windows.Forms.GroupBox grpDetalle;
        private System.Windows.Forms.DataGridView dgvDetalles;
    }
}