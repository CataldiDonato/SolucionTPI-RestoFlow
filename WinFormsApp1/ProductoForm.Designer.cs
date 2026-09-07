namespace RestoFlow.WinForms
{
    partial class ProductoForm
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
            panelCategorias = new Panel();
            btnEliminarCategoria = new Button();
            btnEditarCategoria = new Button();
            btnNuevaCategoria = new Button();
            btnEliminarProducto = new Button();
            btnEditarProducto = new Button();
            btnNuevoProducto = new Button();
            tabControlCategorias = new TabControl();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            panelCategorias.SuspendLayout();
            tabControlCategorias.SuspendLayout();
            SuspendLayout();
            // 
            // panelCategorias
            // 
            panelCategorias.Controls.Add(btnEliminarCategoria);
            panelCategorias.Controls.Add(btnEditarCategoria);
            panelCategorias.Controls.Add(btnNuevaCategoria);
            panelCategorias.Controls.Add(btnEliminarProducto);
            panelCategorias.Controls.Add(btnEditarProducto);
            panelCategorias.Controls.Add(btnNuevoProducto);
            panelCategorias.Dock = DockStyle.Right;
            panelCategorias.Location = new Point(645, 0);
            panelCategorias.Name = "panelCategorias";
            panelCategorias.Size = new Size(155, 450);
            panelCategorias.TabIndex = 0;
            // 
            // btnEliminarCategoria
            // 
            btnEliminarCategoria.Location = new Point(3, 345);
            btnEliminarCategoria.Name = "btnEliminarCategoria";
            btnEliminarCategoria.Size = new Size(150, 29);
            btnEliminarCategoria.TabIndex = 5;
            btnEliminarCategoria.Text = "Eliminar Categoría";
            btnEliminarCategoria.UseVisualStyleBackColor = true;
            btnEliminarCategoria.Click += btnEliminarCategoria_Click;
            // 
            // btnEditarCategoria
            // 
            btnEditarCategoria.Location = new Point(3, 288);
            btnEditarCategoria.Name = "btnEditarCategoria";
            btnEditarCategoria.Size = new Size(150, 29);
            btnEditarCategoria.TabIndex = 4;
            btnEditarCategoria.Text = "Editar Categoría";
            btnEditarCategoria.UseVisualStyleBackColor = true;
            btnEditarCategoria.Click += btnEditarCategoria_Click;
            // 
            // btnNuevaCategoria
            // 
            btnNuevaCategoria.Location = new Point(3, 228);
            btnNuevaCategoria.Name = "btnNuevaCategoria";
            btnNuevaCategoria.Size = new Size(150, 29);
            btnNuevaCategoria.TabIndex = 3;
            btnNuevaCategoria.Text = "Nueva Categoría";
            btnNuevaCategoria.UseVisualStyleBackColor = true;
            btnNuevaCategoria.Click += btnNuevaCategoria_Click;
            // 
            // btnEliminarProducto
            // 
            btnEliminarProducto.Location = new Point(3, 172);
            btnEliminarProducto.Name = "btnEliminarProducto";
            btnEliminarProducto.Size = new Size(150, 29);
            btnEliminarProducto.TabIndex = 2;
            btnEliminarProducto.Text = "Eliminar Producto";
            btnEliminarProducto.UseVisualStyleBackColor = true;
            btnEliminarProducto.Click += btnEliminarProducto_Click;
            // 
            // btnEditarProducto
            // 
            btnEditarProducto.Location = new Point(3, 114);
            btnEditarProducto.Name = "btnEditarProducto";
            btnEditarProducto.Size = new Size(150, 29);
            btnEditarProducto.TabIndex = 1;
            btnEditarProducto.Text = "Editar Producto";
            btnEditarProducto.UseVisualStyleBackColor = true;
            btnEditarProducto.Click += btnEditarProducto_Click;
            // 
            // btnNuevoProducto
            // 
            btnNuevoProducto.Location = new Point(3, 50);
            btnNuevoProducto.Name = "btnNuevoProducto";
            btnNuevoProducto.Size = new Size(150, 29);
            btnNuevoProducto.TabIndex = 0;
            btnNuevoProducto.Text = "Nuevo Producto";
            btnNuevoProducto.UseVisualStyleBackColor = true;
            btnNuevoProducto.Click += btnNuevoProducto_Click;
            // 
            // tabControlCategorias
            // 
            tabControlCategorias.Controls.Add(tabPage1);
            tabControlCategorias.Controls.Add(tabPage2);
            tabControlCategorias.Dock = DockStyle.Left;
            tabControlCategorias.Location = new Point(0, 0);
            tabControlCategorias.Name = "tabControlCategorias";
            tabControlCategorias.SelectedIndex = 0;
            tabControlCategorias.Size = new Size(642, 450);
            tabControlCategorias.TabIndex = 1;
            // 
            // tabPage1
            // 
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(634, 417);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "tabPage1";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(634, 417);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "tabPage2";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // ProductoForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tabControlCategorias);
            Controls.Add(panelCategorias);
            Name = "ProductoForm";
            Text = "Form1";
            Load += ProductoForm_Load;
            panelCategorias.ResumeLayout(false);
            tabControlCategorias.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelCategorias;
        private TabControl tabControlCategorias;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Button btnEliminarCategoria;
        private Button btnEditarCategoria;
        private Button btnNuevaCategoria;
        private Button btnEliminarProducto;
        private Button btnEditarProducto;
        private Button btnNuevoProducto;
    }
}