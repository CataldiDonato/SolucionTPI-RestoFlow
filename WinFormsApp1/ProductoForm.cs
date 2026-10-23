using API.Clients;
using DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestoFlow.WinForms
{
    public partial class ProductoForm : Form
    {
        private readonly ProductoApiClient _productoService;
        private readonly CategoriaApiClient _categoriaService;
        private readonly IServiceProvider _serviceProvider;

            public ProductoForm(ProductoApiClient productoService, CategoriaApiClient categoriaService, IServiceProvider serviceProvider)
            {
                InitializeComponent();
                this.Text = "Catálogo de Productos y Categorías";
                _productoService = productoService;
                _categoriaService = categoriaService;
                _serviceProvider = serviceProvider;

                // 👉 Asegura que apenas se abra la ventana cargue las categorías y productos:
                //this.Load += ProductoForm_Load;
            }

        private async void ProductoForm_Load(object sender, EventArgs e)
        {
            await CargarCatalogoAsync();
        }

        private async void btnNuevaCategoria_Click(object sender, EventArgs e)
        {
            await AbrirCategoriaModalAsync(null);
        }

        private async void btnEditarCategoria_Click(object sender, EventArgs e)
        {
            var catId = ObtenerCategoriaSeleccionadaId();
            if (catId.HasValue)
            {
                await AbrirCategoriaModalAsync(catId.Value);
            }
            else
            {
                MessageBox.Show("Seleccione una pestaña de categoría para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void btnEliminarCategoria_Click(object sender, EventArgs e)
        {
            await EliminarCategoriaAsync();
        }

        private async void btnNuevoProducto_Click(object sender, EventArgs e)
        {
            await AbrirProductoModalAsync(null);
        }

        private async void btnEditarProducto_Click(object sender, EventArgs e)
        {
            var prodId = ObtenerProductoSeleccionadoId();
            if (prodId.HasValue)
            {
                await AbrirProductoModalAsync(prodId.Value);
            }
            else
            {
                MessageBox.Show("Seleccione un producto de la grilla para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void btnEliminarProducto_Click(object sender, EventArgs e)
        {
            await EliminarProductoAsync();
        }

        // --- LÓGICA DE CARGA DINÁMICA ---
        private async Task CargarCatalogoAsync()
        {
            try
            {
                tabControlCategorias.TabPages.Clear();

                var categorias = await _categoriaService.GetAllAsync();
                var productos = await _productoService.GetAllAsync();

                foreach (var cat in categorias)
                {
                    // Creamos la pestaña por código ya que depende de la DB
                    var tabPage = new TabPage(cat.Nombre) { Tag = cat.Id };

                    var grid = new DataGridView
                    {
                        Dock = DockStyle.Fill,
                        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                        MultiSelect = false,
                        ReadOnly = true,
                        AllowUserToAddRows = false,
                        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                    };

                    // Filtramos los productos que pertenecen físicamente a esta categoría
                    var productosFiltrados = productos.Where(p => p.CategoriaId == cat.Id).ToList();
                    grid.DataSource = productosFiltrados;
                    // Las columnas se generan recién cuando la grilla se muestra
                    grid.DataBindingComplete += (s, e) => GridHelper.Configurar(grid,
                        ("Id", "Id", null),
                        ("Nombre", "Nombre", null),
                        ("Descripcion", "Descripción", null),
                        ("Tipo", "Tipo", null),
                        ("PrecioActual", "Precio actual", "C2"));

                    tabPage.Controls.Add(grid);
                    tabControlCategorias.TabPages.Add(tabPage);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar el catálogo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int? ObtenerCategoriaSeleccionadaId()
        {
            if (tabControlCategorias.SelectedTab == null) return null;
            return (int)tabControlCategorias.SelectedTab.Tag;
        }

        private int? ObtenerProductoSeleccionadoId()
        {
            if (tabControlCategorias.SelectedTab == null) return null;
            var grid = tabControlCategorias.SelectedTab.Controls.OfType<DataGridView>().FirstOrDefault();
            if (grid == null || grid.SelectedRows.Count == 0) return null;

            var fila = grid.SelectedRows[0];
            return (int)fila.Cells["Id"].Value;
        }

        private async Task AbrirCategoriaModalAsync(int? id)
        {
            var form = (CategoriaEditForm)_serviceProvider.GetService(typeof(CategoriaEditForm));
            form.CategoriaId = id;

            if (form.ShowDialog() == DialogResult.OK)
            {
                await CargarCatalogoAsync();
            }
        }

        private async Task AbrirProductoModalAsync(int? id)
        {
            var form = (ProductoEditForm)_serviceProvider.GetService(typeof(ProductoEditForm));
            form.ProductoId = id;

            if (form.ShowDialog() == DialogResult.OK)
            {
                await CargarCatalogoAsync();
            }
        }

        private async Task EliminarCategoriaAsync()
        {
            var id = ObtenerCategoriaSeleccionadaId();
            if (!id.HasValue) return;

            var confirmResult = MessageBox.Show("¿Está seguro de eliminar esta categoría? (Solo se puede eliminar si no tiene productos.)", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirmResult == DialogResult.Yes)
            {
                try
                {
                    await _categoriaService.DeleteAsync(id.Value);
                    await CargarCatalogoAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar categoría: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async Task EliminarProductoAsync()
        {
            var id = ObtenerProductoSeleccionadoId();
            if (!id.HasValue) return;

            var confirmResult = MessageBox.Show("¿Está seguro de eliminar este producto del catálogo?", "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirmResult == DialogResult.Yes)
            {
                try
                {
                    await _productoService.DeleteAsync(id.Value);
                    await CargarCatalogoAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar producto: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}