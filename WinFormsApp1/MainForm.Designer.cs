using Microsoft.Extensions.DependencyInjection;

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
            btnCerrarSesion = new Button();
            SuspendLayout();
            // 
            // menuUsuarios
            // 
            menuUsuarios.Location = new Point(64, 44);
            menuUsuarios.Name = "menuUsuarios";
            menuUsuarios.Size = new Size(94, 29);
            menuUsuarios.TabIndex = 0;
            menuUsuarios.Text = "Usuarios";
            menuUsuarios.UseVisualStyleBackColor = true;
            menuUsuarios.Click += menuUsuarios_Click;
            // 
            // menuMesas
            // 
            menuMesas.Location = new Point(197, 44);
            menuMesas.Name = "menuMesas";
            menuMesas.Size = new Size(94, 29);
            menuMesas.TabIndex = 1;
            menuMesas.Text = "Mesas";
            menuMesas.UseMnemonic = false;
            menuMesas.UseVisualStyleBackColor = true;
            menuMesas.Click += menuMesas_Click_1;
            // 
            // menuReservas
            // 
            menuReservas.Location = new Point(345, 44);
            menuReservas.Name = "menuReservas";
            menuReservas.Size = new Size(94, 29);
            menuReservas.TabIndex = 2;
            menuReservas.Text = "Reservas";
            menuReservas.UseVisualStyleBackColor = true;
            menuReservas.Click += menuReservas_Click_1;
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.Location = new Point(64, 385);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(132, 29);
            btnCerrarSesion.TabIndex = 3;
            btnCerrarSesion.Text = "Cerrar Sesión";
            btnCerrarSesion.UseVisualStyleBackColor = true;
            btnCerrarSesion.Click += btnCerrarSesion_Click;
            
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCerrarSesion);
            Controls.Add(menuReservas);
            Controls.Add(menuMesas);
            Controls.Add(menuUsuarios);
            Name = "MainForm";
            Text = "Home";
            Load += MainForm_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button menuUsuarios;
        private Button menuMesas;
        private Button menuReservas;
        private Button btnCerrarSesion;
        private void btnDashboard_Click(object sender, EventArgs e)
        {
            var homeForm = _serviceProvider.GetRequiredService<HomeForm>();
            homeForm.ShowDialog();
        }
    }
}