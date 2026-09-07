namespace RestoFlow.WinForms
{
    partial class CocinaForm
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
            components = new System.ComponentModel.Container();
            pnlTop = new Panel();
            btnRefrescar = new Button();
            btnListo = new Button();
            btnPreparar = new Button();
            lblCocinero = new Label();
            lblTitulo = new Label();
            grpPedidos = new GroupBox();
            dgvCocina = new DataGridView();
            tmrActualizar = new System.Windows.Forms.Timer(components);
            pnlTop.SuspendLayout();
            grpPedidos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCocina).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.Controls.Add(btnRefrescar);
            pnlTop.Controls.Add(btnListo);
            pnlTop.Controls.Add(btnPreparar);
            pnlTop.Controls.Add(lblCocinero);
            pnlTop.Controls.Add(lblTitulo);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(980, 85);
            pnlTop.TabIndex = 0;
            // 
            // btnRefrescar
            // 
            btnRefrescar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefrescar.BackColor = Color.LightSlateGray;
            btnRefrescar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefrescar.ForeColor = Color.White;
            btnRefrescar.Location = new Point(540, 20);
            btnRefrescar.Name = "btnRefrescar";
            btnRefrescar.Size = new Size(110, 45);
            btnRefrescar.TabIndex = 4;
            btnRefrescar.Text = "Actualizar";
            btnRefrescar.UseVisualStyleBackColor = false;
            btnRefrescar.Click += btnRefrescar_Click;
            // 
            // btnListo
            // 
            btnListo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnListo.BackColor = Color.ForestGreen;
            btnListo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnListo.ForeColor = Color.White;
            btnListo.Location = new Point(825, 20);
            btnListo.Name = "btnListo";
            btnListo.Size = new Size(140, 45);
            btnListo.TabIndex = 3;
            btnListo.Text = "Marcar Listo";
            btnListo.UseVisualStyleBackColor = false;
            btnListo.Click += btnListo_Click;
            // 
            // btnPreparar
            // 
            btnPreparar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPreparar.BackColor = Color.DarkOrange;
            btnPreparar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnPreparar.ForeColor = Color.White;
            btnPreparar.Location = new Point(665, 20);
            btnPreparar.Name = "btnPreparar";
            btnPreparar.Size = new Size(150, 45);
            btnPreparar.TabIndex = 2;
            btnPreparar.Text = "En Preparación";
            btnPreparar.UseVisualStyleBackColor = false;
            btnPreparar.Click += btnPreparar_Click;
            // 
            // lblCocinero
            // 
            lblCocinero.AutoSize = true;
            lblCocinero.Font = new Font("Segoe UI", 10F);
            lblCocinero.ForeColor = Color.Black;
            lblCocinero.Location = new Point(20, 48);
            lblCocinero.Name = "lblCocinero";
            lblCocinero.Size = new Size(168, 23);
            lblCocinero.TabIndex = 1;
            lblCocinero.Text = "Cocinero de Turno: ";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.Black;
            lblTitulo.Location = new Point(18, 14);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(340, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Monitor de Cocina";
            lblTitulo.Click += lblTitulo_Click;
            // 
            // grpPedidos
            // 
            grpPedidos.Controls.Add(dgvCocina);
            grpPedidos.Dock = DockStyle.Fill;
            grpPedidos.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpPedidos.Location = new Point(0, 85);
            grpPedidos.Name = "grpPedidos";
            grpPedidos.Padding = new Padding(12);
            grpPedidos.Size = new Size(980, 475);
            grpPedidos.TabIndex = 1;
            grpPedidos.TabStop = false;
            grpPedidos.Text = "Platos Pendientes y en Marcha";
            // 
            // dgvCocina
            // 
            dgvCocina.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCocina.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCocina.Dock = DockStyle.Fill;
            dgvCocina.Location = new Point(12, 35);
            dgvCocina.MultiSelect = false;
            dgvCocina.Name = "dgvCocina";
            dgvCocina.ReadOnly = true;
            dgvCocina.RowHeadersWidth = 51;
            dgvCocina.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCocina.Size = new Size(956, 428);
            dgvCocina.TabIndex = 0;
            // 
            // tmrActualizar
            // 
            tmrActualizar.Interval = 10000;
            tmrActualizar.Tick += tmrActualizar_Tick;
            // 
            // CocinaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(980, 560);
            Controls.Add(grpPedidos);
            Controls.Add(pnlTop);
            Name = "CocinaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Monitor de Cocina (KDS)";
            Load += CocinaForm_Load_1;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            grpPedidos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCocina).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblCocinero;
        private System.Windows.Forms.Button btnPreparar;
        private System.Windows.Forms.Button btnListo;
        private System.Windows.Forms.Button btnRefrescar;
        private System.Windows.Forms.GroupBox grpPedidos;
        private System.Windows.Forms.DataGridView dgvCocina;
        private System.Windows.Forms.Timer tmrActualizar;
    }
}