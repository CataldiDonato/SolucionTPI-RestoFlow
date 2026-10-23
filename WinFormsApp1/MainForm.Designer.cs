namespace RestoFlow.WinForms
{
    partial class MainForm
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
            menuUsuarios = new Button();
            menuMesas = new Button();
            menuReservas = new Button();
            menuProductos = new Button();
            menuComandas = new Button();
            menuCocina = new Button();
            menuDashboard = new Button();
            menuReportes = new Button();
            lblBienvenida = new Label();
            btnCerrarSesion = new Button();
            SuspendLayout();
            // 
            // menuUsuarios
            // 
            menuUsuarios.Location = new Point(20, 40);
            menuUsuarios.Name = "menuUsuarios";
            menuUsuarios.Size = new Size(95, 32);
            menuUsuarios.TabIndex = 0;
            menuUsuarios.Text = "Usuarios";
            menuUsuarios.UseVisualStyleBackColor = true;
            menuUsuarios.Click += menuUsuarios_Click;
            // 
            // menuMesas
            // 
            menuMesas.Location = new Point(125, 40);
            menuMesas.Name = "menuMesas";
            menuMesas.Size = new Size(95, 32);
            menuMesas.TabIndex = 1;
            menuMesas.Text = "Mesas";
            menuMesas.UseMnemonic = false;
            menuMesas.UseVisualStyleBackColor = true;
            menuMesas.Click += menuMesas_Click_1;
            // 
            // menuReservas
            // 
            menuReservas.Location = new Point(230, 40);
            menuReservas.Name = "menuReservas";
            menuReservas.Size = new Size(95, 32);
            menuReservas.TabIndex = 2;
            menuReservas.Text = "Reservas";
            menuReservas.UseVisualStyleBackColor = true;
            menuReservas.Click += menuReservas_Click_1;
            // 
            // menuProductos
            // 
            menuProductos.Location = new Point(335, 40);
            menuProductos.Name = "menuProductos";
            menuProductos.Size = new Size(95, 32);
            menuProductos.TabIndex = 3;
            menuProductos.Text = "Productos";
            menuProductos.UseVisualStyleBackColor = true;
            menuProductos.Click += menuProductos_Click;
            // 
            // menuComandas
            // 
            menuComandas.Location = new Point(440, 40);
            menuComandas.Name = "menuComandas";
            menuComandas.Size = new Size(100, 32);
            menuComandas.TabIndex = 4;
            menuComandas.Text = "Comandas";
            menuComandas.UseVisualStyleBackColor = true;
            menuComandas.Click += menuComandas_Click;
            // 
            // menuCocina
            // 
            menuCocina.Location = new Point(550, 40);
            menuCocina.Name = "menuCocina";
            menuCocina.Size = new Size(95, 32);
            menuCocina.TabIndex = 5;
            menuCocina.Text = "Cocina";
            menuCocina.UseVisualStyleBackColor = true;
            menuCocina.Click += menuCocina_Click;
            // 
            // menuDashboard
            // 
            menuDashboard.Location = new Point(655, 40);
            menuDashboard.Name = "menuDashboard";
            menuDashboard.Size = new Size(100, 32);
            menuDashboard.TabIndex = 6;
            menuDashboard.Text = "Dashboard";
            menuDashboard.UseVisualStyleBackColor = true;
            menuDashboard.Click += menuDashboard_Click;
            // 
            // menuReportes
            // 
            menuReportes.Location = new Point(765, 40);
            menuReportes.Name = "menuReportes";
            menuReportes.Size = new Size(100, 32);
            menuReportes.TabIndex = 8;
            menuReportes.Text = "Reportes";
            menuReportes.UseVisualStyleBackColor = true;
            menuReportes.Click += menuReportes_Click;
            // 
            // lblBienvenida
            // 
            lblBienvenida.Font = new Font("Segoe UI", 14F);
            lblBienvenida.Location = new Point(20, 140);
            lblBienvenida.Name = "lblBienvenida";
            lblBienvenida.Size = new Size(860, 160);
            lblBienvenida.TabIndex = 9;
            lblBienvenida.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.Location = new Point(20, 395);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(130, 32);
            btnCerrarSesion.TabIndex = 7;
            btnCerrarSesion.Text = "Cerrar Sesión";
            btnCerrarSesion.UseVisualStyleBackColor = true;
            btnCerrarSesion.Click += btnCerrarSesion_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 450);
            Controls.Add(lblBienvenida);
            Controls.Add(menuReportes);
            Controls.Add(btnCerrarSesion);
            Controls.Add(menuDashboard);
            Controls.Add(menuCocina);
            Controls.Add(menuComandas);
            Controls.Add(menuProductos);
            Controls.Add(menuReservas);
            Controls.Add(menuMesas);
            Controls.Add(menuUsuarios);
            Name = "MainForm";
            Text = "RestoFlow - Menú Principal";
            Load += MainForm_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button menuUsuarios;
        private Button menuMesas;
        private Button menuReservas;
        private Button menuProductos;
        private Button menuComandas;
        private Button menuCocina;
        private Button menuDashboard;
        private Button btnCerrarSesion;
        private Button menuReportes;
        private Label lblBienvenida;
    }
}