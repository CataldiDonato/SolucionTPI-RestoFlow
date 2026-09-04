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
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuUsuarios);
            Name = "MainForm";
            Text = "Home";
            Load += MainForm_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button menuUsuarios;
    }
}