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
            this.pnlTop = new System.Windows.Forms.Panel();
            this.btnRefrescar = new System.Windows.Forms.Button();
            this.pnlCocina = new System.Windows.Forms.Panel();
            this.lblPedidosCocina = new System.Windows.Forms.Label();
            this.lblTituloCocina = new System.Windows.Forms.Label();
            this.pnlVentas = new System.Windows.Forms.Panel();
            this.lblVentasDia = new System.Windows.Forms.Label();
            this.lblTituloVentas = new System.Windows.Forms.Label();
            this.pnlMesas = new System.Windows.Forms.Panel();
            this.lblMesasEstado = new System.Windows.Forms.Label();
            this.lblTituloMesas = new System.Windows.Forms.Label();
            this.pnlContenido = new System.Windows.Forms.TableLayoutPanel();
            this.grpMesas = new System.Windows.Forms.GroupBox();
            this.dgvMesasActivas = new System.Windows.Forms.DataGridView();
            this.grpReservas = new System.Windows.Forms.GroupBox();
            this.dgvReservasHoy = new System.Windows.Forms.DataGridView();
            this.pnlTop.SuspendLayout();
            this.pnlCocina.SuspendLayout();
            this.pnlVentas.SuspendLayout();
            this.pnlMesas.SuspendLayout();
            this.pnlContenido.SuspendLayout();
            this.grpMesas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMesasActivas)).BeginInit();
            this.grpReservas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReservasHoy)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.btnRefrescar);
            this.pnlTop.Controls.Add(this.pnlCocina);
            this.pnlTop.Controls.Add(this.pnlVentas);
            this.pnlTop.Controls.Add(this.pnlMesas);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(950, 130);
            this.pnlTop.TabIndex = 0;
            // 
            // btnRefrescar
            // 
            this.btnRefrescar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefrescar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefrescar.Location = new System.Drawing.Point(820, 35);
            this.btnRefrescar.Name = "btnRefrescar";
            this.btnRefrescar.Size = new System.Drawing.Size(110, 50);
            this.btnRefrescar.TabIndex = 3;
            this.btnRefrescar.Text = "🔄 Actualizar";
            this.btnRefrescar.UseVisualStyleBackColor = true;
            this.btnRefrescar.Click += new System.EventHandler(this.btnRefrescar_Click);
            // 
            // pnlCocina
            // 
            this.pnlCocina.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCocina.Controls.Add(this.lblPedidosCocina);
            this.pnlCocina.Controls.Add(this.lblTituloCocina);
            this.pnlCocina.Location = new System.Drawing.Point(540, 20);
            this.pnlCocina.Name = "pnlCocina";
            this.pnlCocina.Size = new System.Drawing.Size(240, 85);
            this.pnlCocina.TabIndex = 2;
            // 
            // lblPedidosCocina
            // 
            this.lblPedidosCocina.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPedidosCocina.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblPedidosCocina.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblPedidosCocina.Location = new System.Drawing.Point(0, 25);
            this.lblPedidosCocina.Name = "lblPedidosCocina";
            this.lblPedidosCocina.Size = new System.Drawing.Size(238, 58);
            this.lblPedidosCocina.TabIndex = 1;
            this.lblPedidosCocina.Text = "0 en espera";
            this.lblPedidosCocina.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTituloCocina
            // 
            this.lblTituloCocina.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloCocina.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTituloCocina.Location = new System.Drawing.Point(0, 0);
            this.lblTituloCocina.Name = "lblTituloCocina";
            this.lblTituloCocina.Size = new System.Drawing.Size(238, 25);
            this.lblTituloCocina.TabIndex = 0;
            this.lblTituloCocina.Text = "🍳 Pedidos en Cocina";
            this.lblTituloCocina.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlVentas
            // 
            this.pnlVentas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlVentas.Controls.Add(this.lblVentasDia);
            this.pnlVentas.Controls.Add(this.lblTituloVentas);
            this.pnlVentas.Location = new System.Drawing.Point(280, 20);
            this.pnlVentas.Name = "pnlVentas";
            this.pnlVentas.Size = new System.Drawing.Size(240, 85);
            this.pnlVentas.TabIndex = 1;
            // 
            // lblVentasDia
            // 
            this.lblVentasDia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblVentasDia.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblVentasDia.ForeColor = System.Drawing.Color.SeaGreen;
            this.lblVentasDia.Location = new System.Drawing.Point(0, 25);
            this.lblVentasDia.Name = "lblVentasDia";
            this.lblVentasDia.Size = new System.Drawing.Size(238, 58);
            this.lblVentasDia.TabIndex = 1;
            this.lblVentasDia.Text = "$ 0.00";
            this.lblVentasDia.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTituloVentas
            // 
            this.lblTituloVentas.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloVentas.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTituloVentas.Location = new System.Drawing.Point(0, 0);
            this.lblTituloVentas.Name = "lblTituloVentas";
            this.lblTituloVentas.Size = new System.Drawing.Size(238, 25);
            this.lblTituloVentas.TabIndex = 0;
            this.lblTituloVentas.Text = "💵 Ventas del Día";
            this.lblTituloVentas.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlMesas
            // 
            this.pnlMesas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMesas.Controls.Add(this.lblMesasEstado);
            this.pnlMesas.Controls.Add(this.lblTituloMesas);
            this.pnlMesas.Location = new System.Drawing.Point(20, 20);
            this.pnlMesas.Name = "pnlMesas";
            this.pnlMesas.Size = new System.Drawing.Size(240, 85);
            this.pnlMesas.TabIndex = 0;
            // 
            // lblMesasEstado
            // 
            this.lblMesasEstado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMesasEstado.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblMesasEstado.ForeColor = System.Drawing.Color.DodgerBlue;
            this.lblMesasEstado.Location = new System.Drawing.Point(0, 25);
            this.lblMesasEstado.Name = "lblMesasEstado";
            this.lblMesasEstado.Size = new System.Drawing.Size(238, 58);
            this.lblMesasEstado.TabIndex = 1;
            this.lblMesasEstado.Text = "0 / 0";
            this.lblMesasEstado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTituloMesas
            // 
            this.lblTituloMesas.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloMesas.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTituloMesas.Location = new System.Drawing.Point(0, 0);
            this.lblTituloMesas.Name = "lblTituloMesas";
            this.lblTituloMesas.Size = new System.Drawing.Size(238, 25);
            this.lblTituloMesas.TabIndex = 0;
            this.lblTituloMesas.Text = "🍽️ Estado del Salón";
            this.lblTituloMesas.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlContenido
            // 
            this.pnlContenido.ColumnCount = 2;
            this.pnlContenido.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.pnlContenido.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.pnlContenido.Controls.Add(this.grpMesas, 0, 0);
            this.pnlContenido.Controls.Add(this.grpReservas, 1, 0);
            this.pnlContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContenido.Location = new System.Drawing.Point(0, 130);
            this.pnlContenido.Name = "pnlContenido";
            this.pnlContenido.Padding = new System.Windows.Forms.Padding(15);
            this.pnlContenido.RowCount = 1;
            this.pnlContenido.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlContenido.Size = new System.Drawing.Size(950, 450);
            this.pnlContenido.TabIndex = 1;
            // 
            // grpMesas
            // 
            this.grpMesas.Controls.Add(this.dgvMesasActivas);
            this.grpMesas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpMesas.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpMesas.Location = new System.Drawing.Point(18, 18);
            this.grpMesas.Name = "grpMesas";
            this.grpMesas.Padding = new System.Windows.Forms.Padding(10);
            this.grpMesas.Size = new System.Drawing.Size(454, 414);
            this.grpMesas.TabIndex = 0;
            this.grpMesas.TabStop = false;
            this.grpMesas.Text = "Mesas Activas (Comandas en curso)";
            // 
            // dgvMesasActivas
            // 
            this.dgvMesasActivas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMesasActivas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMesasActivas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMesasActivas.Location = new System.Drawing.Point(10, 28);
            this.dgvMesasActivas.Name = "dgvMesasActivas";
            this.dgvMesasActivas.RowHeadersWidth = 51;
            this.dgvMesasActivas.Size = new System.Drawing.Size(434, 376);
            this.dgvMesasActivas.TabIndex = 0;
            // 
            // grpReservas
            // 
            this.grpReservas.Controls.Add(this.dgvReservasHoy);
            this.grpReservas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpReservas.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpReservas.Location = new System.Drawing.Point(478, 18);
            this.grpReservas.Name = "grpReservas";
            this.grpReservas.Padding = new System.Windows.Forms.Padding(10);
            this.grpReservas.Size = new System.Drawing.Size(454, 414);
            this.grpReservas.TabIndex = 1;
            this.grpReservas.TabStop = false;
            this.grpReservas.Text = "Reservas del Día";
            // 
            // dgvReservasHoy
            // 
            this.dgvReservasHoy.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReservasHoy.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReservasHoy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReservasHoy.Location = new System.Drawing.Point(10, 28);
            this.dgvReservasHoy.Name = "dgvReservasHoy";
            this.dgvReservasHoy.RowHeadersWidth = 51;
            this.dgvReservasHoy.Size = new System.Drawing.Size(434, 376);
            this.dgvReservasHoy.TabIndex = 0;
            // 
            // HomeForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(950, 580);
            this.Controls.Add(this.pnlContenido);
            this.Controls.Add(this.pnlTop);
            this.Name = "HomeForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dashboard - Estado del Restaurante";
            this.pnlTop.ResumeLayout(false);
            this.pnlCocina.ResumeLayout(false);
            this.pnlVentas.ResumeLayout(false);
            this.pnlMesas.ResumeLayout(false);
            this.pnlContenido.ResumeLayout(false);
            this.grpMesas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMesasActivas)).EndInit();
            this.grpReservas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReservasHoy)).EndInit();
            this.ResumeLayout(false);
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