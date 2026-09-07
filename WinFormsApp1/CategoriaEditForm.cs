using Application.Services;
using DTOs;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestoFlow.WinForms
{
    public partial class CategoriaEditForm : Form
    {
        private readonly ICategoriaService _categoriaService;
        public int? CategoriaId { get; set; }

        public CategoriaEditForm(ICategoriaService categoriaService)
        {
            InitializeComponent();
            _categoriaService = categoriaService;

            // 👉 Asegura que cuando entres a editar cargue el nombre de la categoría:
            this.Load += CategoriaEditForm_Load;
        }

        private async void CategoriaEditForm_Load(object sender, EventArgs e)
        {
            await CargarDatosAsync();
        }

        private async Task CargarDatosAsync()
        {
            try
            {
                if (CategoriaId.HasValue)
                {
                    this.Text = "Editar Categoría";

                    var cat = await _categoriaService.GetByIdAsync(CategoriaId.Value);
                    if (cat != null)
                    {
                        txtNombre.Text = cat.Nombre;
                    }
                }
                else
                {
                    this.Text = "Nueva Categoría";
                    txtNombre.Text = string.Empty;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            await GuardarAsync();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private async Task GuardarAsync()
        {
            string nombre = txtNombre.Text.Trim();

            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("El nombre de la categoría es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None;
                return;
            }

            try
            {
                if (CategoriaId.HasValue)
                {
                    var dto = new CategoriaDTO
                    {
                        Id = CategoriaId.Value,
                        Nombre = nombre
                    };
                    await _categoriaService.UpdateAsync(CategoriaId.Value, dto);
                }
                else
                {
                    var dto = new CrearCategoriaDTO
                    {
                        Nombre = nombre
                    };
                    await _categoriaService.CreateAsync(dto);
                }

                // Avisa a ProductoForm que se guardó con éxito para refrescar las pestañas
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.None;
            }
        }


    }
}