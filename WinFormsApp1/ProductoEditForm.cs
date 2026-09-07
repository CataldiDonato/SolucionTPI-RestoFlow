using Application.Services;
using Domain.Model;
using DTOs;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestoFlow.WinForms
{
    public partial class ProductoEditForm : Form
    {
        private readonly IProductoService _productoService;
        private readonly ICategoriaService _categoriaService;
        public int? ProductoId { get; set; }

        public ProductoEditForm(IProductoService productoService, ICategoriaService categoriaService)
        {
            InitializeComponent();
            _productoService = productoService;
            _categoriaService = categoriaService;

            // 1. 👉 SUBIR EL MÁXIMO DEL PRECIO (para que no lo limite a 100):
            numPrecio.Maximum = 10000000; // Hasta 10 millones

            // 2. 👉 ENGANCHAR EL BOTÓN GUARDAR (por si no estaba conectado en el diseñador):
            btnGuardar.Click += btnGuardar_Click;

            // 3. 👉 ENGANCHAR LA CARGA DE COMBOS:
            this.Load += ProductoEditForm_Load;
        }

        private async void ProductoEditForm_Load(object sender, EventArgs e)
        {
            await CargarCombosAsync();
            await CargarDatosAsync();
        }

        private async Task CargarCombosAsync()
        {
            try
            {
                // 1. ENLAZAR EL ENUM AUTOMÁTICAMENTE:
                // Trae todas las opciones del Enum TipoProducto (Plato, Bebida, etc.)
                cbTipo.DataSource = Enum.GetNames(typeof(TipoProducto));

                // 2. ENLAZAR LAS CATEGORÍAS DE LA BASE DE DATOS:
                var categorias = (await _categoriaService.GetAllAsync()).ToList();

                if (categorias.Count == 0)
                {
                    MessageBox.Show(
                        "No hay categorías registradas en la base de datos.\nPrimero debe crear al menos una categoría desde el catálogo.",
                        "Atención",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // Configuramos qué muestra y qué guarda el ComboBox
                cbCategoria.DisplayMember = "Nombre"; // Lo que ve el usuario
                cbCategoria.ValueMember = "Id";       // El ID que se guarda en la base
                cbCategoria.DataSource = categorias;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar listas: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task CargarDatosAsync()
        {
            try
            {
                if (ProductoId.HasValue)
                {
                    this.Text = "Editar Producto";

                    var prod = await _productoService.GetByIdAsync(ProductoId.Value);
                    if (prod != null)
                    {
                        txtNombre.Text = prod.Nombre;
                        txtDescripcion.Text = prod.Descripcion;
                        cbTipo.SelectedItem = prod.Tipo;
                        cbCategoria.SelectedValue = prod.CategoriaId;
                        numPrecio.Value = prod.PrecioActual;
                    }
                }
                else
                {
                    this.Text = "Nuevo Producto";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos del producto: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || cbCategoria.SelectedValue == null)
            {
                MessageBox.Show("Por favor, complete el nombre y seleccione una categoría válida.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None;
                return;
            }

            try
            {
                int categoriaId = Convert.ToInt32(cbCategoria.SelectedValue);
                string tipo = cbTipo.SelectedItem?.ToString() ?? "Plato";

                if (ProductoId.HasValue)
                {
                    var dto = new ProductoDTO
                    {
                        Id = ProductoId.Value,
                        Nombre = txtNombre.Text.Trim(),
                        Descripcion = txtDescripcion.Text.Trim(),
                        Tipo = tipo,
                        CategoriaId = categoriaId,
                        PrecioActual = numPrecio.Value
                    };

                    await _productoService.UpdateAsync(ProductoId.Value, dto);
                }
                else
                {
                    var dto = new CrearProductoDTO
                    {
                        Nombre = txtNombre.Text.Trim(),
                        Descripcion = txtDescripcion.Text.Trim(),
                        Tipo = tipo,
                        CategoriaId = categoriaId,
                        PrecioInicial = numPrecio.Value
                    };

                    await _productoService.CreateAsync(dto);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el producto: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.None;
            }
        }
    }
}