namespace RestoFlow.WinForms
{
    partial class HomeForm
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
            pnlTop = new Panel();
            btnRefrescar = new Button();
            pnlCocina = new Panel();
            lblPedidosCocina = new Label();
            lblTituloCocina = new Label();
            pnlVentas = new Panel();
            lblVentasDia = new Label();
            lblTituloVentas = new Label();
            pnlMesas = new Panel();
            lblMesasEstado = new Label();
            lblTituloMesas = new Label();
            pnlContenido = new TableLayoutPanel();
            grpMesas = new GroupBox();
            dgvMesasActivas = new DataGridView();
            grpReservas = new GroupBox();
            dgvReservasHoy = new DataGridView();
            pnlTop.SuspendLayout();
            pnlCocina.SuspendLayout();
            pnlVentas.SuspendLayout();
            pnlMesas.SuspendLayout();
            pnlContenido.SuspendLayout();
            grpMesas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMesasActivas).BeginInit();
            grpReservas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReservasHoy).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.Controls.Add(btnRefrescar);
            pnlTop.Controls.Add(pnlCocina);
            pnlTop.Controls.Add(pnlVentas);
            pnlTop.Controls.Add(pnlMesas);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(950, 130);
            pnlTop.TabIndex = 0;
            // 
            // btnRefrescar
            // 
            btnRefrescar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefrescar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRefrescar.Location = new Point(820, 35);
            btnRefrescar.Name = "btnRefrescar";
            btnRefrescar.Size = new Size(110, 50);
            btnRefrescar.TabIndex = 3;
            btnRefrescar.Text = "🔄 Actualizar";
            btnRefrescar.UseVisualStyleBackColor = true;
            btnRefrescar.Click += btnRefrescar_Click;
            // 
            // pnlCocina
            // 
            pnlCocina.BorderStyle = BorderStyle.FixedSingle;
            pnlCocina.Controls.Add(lblPedidosCocina);
            pnlCocina.Controls.Add(lblTituloCocina);
            pnlCocina.Location = new Point(540, 20);
            pnlCocina.Name = "pnlCocina";
            pnlCocina.Size = new Size(240, 85);
            pnlCocina.TabIndex = 2;
            // 
            // lblPedidosCocina
            // 
            lblPedidosCocina.Dock = DockStyle.Fill;
            lblPedidosCocina.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblPedidosCocina.ForeColor = Color.DarkOrange;
            lblPedidosCocina.Location = new Point(0, 25);
            lblPedidosCocina.Name = "lblPedidosCocina";
            lblPedidosCocina.Size = new Size(238, 58);
            lblPedidosCocina.TabIndex = 1;
            lblPedidosCocina.Text = "0 en espera";
            lblPedidosCocina.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTituloCocina
            // 
            lblTituloCocina.Dock = DockStyle.Top;
            lblTituloCocina.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTituloCocina.Location = new Point(0, 0);
            lblTituloCocina.Name = "lblTituloCocina";
            lblTituloCocina.Size = new Size(238, 25);
            lblTituloCocina.TabIndex = 0;
            lblTituloCocina.Text = "🍳 Pedidos en Cocina";
            lblTituloCocina.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlVentas
            // 
            pnlVentas.BorderStyle = BorderStyle.FixedSingle;
            pnlVentas.Controls.Add(lblVentasDia);
            pnlVentas.Controls.Add(lblTituloVentas);
            pnlVentas.Location = new Point(280, 20);
            pnlVentas.Name = "pnlVentas";
            pnlVentas.Size = new Size(240, 85);
            pnlVentas.TabIndex = 1;
            // 
            // lblVentasDia
            // 
            lblVentasDia.Dock = DockStyle.Fill;
            lblVentasDia.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblVentasDia.ForeColor = Color.SeaGreen;
            lblVentasDia.Location = new Point(0, 25);
            lblVentasDia.Name = "lblVentasDia";
            lblVentasDia.Size = new Size(238, 58);
            lblVentasDia.TabIndex = 1;
            lblVentasDia.Text = "$ 0.00";
            lblVentasDia.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTituloVentas
            // 
            lblTituloVentas.Dock = DockStyle.Top;
            lblTituloVentas.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTituloVentas.Location = new Point(0, 0);
            lblTituloVentas.Name = "lblTituloVentas";
            lblTituloVentas.Size = new Size(238, 25);
            lblTituloVentas.TabIndex = 0;
            lblTituloVentas.Text = "💵 Ventas del Día";
            lblTituloVentas.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlMesas
            // 
            pnlMesas.BorderStyle = BorderStyle.FixedSingle;
            pnlMesas.Controls.Add(lblMesasEstado);
            pnlMesas.Controls.Add(lblTituloMesas);
            pnlMesas.Location = new Point(20, 20);
            pnlMesas.Name = "pnlMesas";
            pnlMesas.Size = new Size(240, 85);
            pnlMesas.TabIndex = 0;
            // 
            // lblMesasEstado
            // 
            lblMesasEstado.Dock = DockStyle.Fill;
            lblMesasEstado.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblMesasEstado.ForeColor = Color.DodgerBlue;
            lblMesasEstado.Location = new Point(0, 25);
            lblMesasEstado.Name = "lblMesasEstado";
            lblMesasEstado.Size = new Size(238, 58);
            lblMesasEstado.TabIndex = 1;
            lblMesasEstado.Text = "0 / 0";
            lblMesasEstado.TextAlign = ContentAlignment.MiddleCenter;
            lblMesasEstado.Click += this.lblMesasEstado_Click;
            // 
            // lblTituloMesas
            // 
            lblTituloMesas.Dock = DockStyle.Top;
            lblTituloMesas.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTituloMesas.Location = new Point(0, 0);
            lblTituloMesas.Name = "lblTituloMesas";
            lblTituloMesas.Size = new Size(238, 25);
            lblTituloMesas.TabIndex = 0;
            lblTituloMesas.Text = "🍽️ Estado del Salón";
            lblTituloMesas.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlContenido
            // 
            pnlContenido.ColumnCount = 2;
            pnlContenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            pnlContenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            pnlContenido.Controls.Add(grpMesas, 0, 0);
            pnlContenido.Controls.Add(grpReservas, 1, 0);
            pnlContenido.Dock = DockStyle.Fill;
            pnlContenido.Location = new Point(0, 130);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Padding = new Padding(15);
            pnlContenido.RowCount = 1;
            pnlContenido.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlContenido.Size = new Size(950, 450);
            pnlContenido.TabIndex = 1;
            // 
            // grpMesas
            // 
            grpMesas.Controls.Add(dgvMesasActivas);
            grpMesas.Dock = DockStyle.Fill;
            grpMesas.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpMesas.Location = new Point(18, 18);
            grpMesas.Name = "grpMesas";
            grpMesas.Padding = new Padding(10);
            grpMesas.Size = new Size(454, 414);
            grpMesas.TabIndex = 0;
            grpMesas.TabStop = false;
            grpMesas.Text = "Mesas Activas (Comandas en curso)";
            // 
            // dgvMesasActivas
            // 
            dgvMesasActivas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMesasActivas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMesasActivas.Dock = DockStyle.Fill;
            dgvMesasActivas.Location = new Point(10, 33);
            dgvMesasActivas.Name = "dgvMesasActivas";
            dgvMesasActivas.RowHeadersWidth = 51;
            dgvMesasActivas.Size = new Size(434, 371);
            dgvMesasActivas.TabIndex = 0;
            // 
            // grpReservas
            // 
            grpReservas.Controls.Add(dgvReservasHoy);
            grpReservas.Dock = DockStyle.Fill;
            grpReservas.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpReservas.Location = new Point(478, 18);
            grpReservas.Name = "grpReservas";
            grpReservas.Padding = new Padding(10);
            grpReservas.Size = new Size(454, 414);
            grpReservas.TabIndex = 1;
            grpReservas.TabStop = false;
            grpReservas.Text = "Reservas del Día";
            // 
            // dgvReservasHoy
            // 
            dgvReservasHoy.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvReservasHoy.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReservasHoy.Dock = DockStyle.Fill;
            dgvReservasHoy.Location = new Point(10, 33);
            dgvReservasHoy.Name = "dgvReservasHoy";
            dgvReservasHoy.RowHeadersWidth = 51;
            dgvReservasHoy.Size = new Size(434, 371);
            dgvReservasHoy.TabIndex = 0;
            // 
            // HomeForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(950, 580);
            Controls.Add(pnlContenido);
            Controls.Add(pnlTop);
            Name = "HomeForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dashboard - Estado del Restaurante";
            pnlTop.ResumeLayout(false);
            pnlCocina.ResumeLayout(false);
            pnlVentas.ResumeLayout(false);
            pnlMesas.ResumeLayout(false);
            pnlContenido.ResumeLayout(false);
            grpMesas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMesasActivas).EndInit();
            grpReservas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvReservasHoy).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Panel pnlMesas;
        private System.Windows.Forms.Label lblTituloMesas;
        private System.Windows.Forms.Label lblMesasEstado;
        private System.Windows.Forms.Panel pnlVentas;
        private System.Windows.Forms.Label lblTituloVentas;
        private System.Windows.Forms.Label lblVentasDia;
        private System.Windows.Forms.Panel pnlCocina;
        private System.Windows.Forms.Label lblTituloCocina;
        private System.Windows.Forms.Label lblPedidosCocina;
        private System.Windows.Forms.Button btnRefrescar;
        private System.Windows.Forms.TableLayoutPanel pnlContenido;
        private System.Windows.Forms.GroupBox grpMesas;
        private System.Windows.Forms.DataGridView dgvMesasActivas;
        private System.Windows.Forms.GroupBox grpReservas;
        private System.Windows.Forms.DataGridView dgvReservasHoy;
    }
}