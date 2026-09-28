using Application.Services;
using DTOs;

namespace RestoFlow.WinForms
{
    public partial class ComandaEditForm : Form
    {
        private readonly IMesaService _mesaService;
        private readonly IProductoService _productoService;
        private readonly IComandaServices _comandaService;

        // Clase auxiliar para la grilla temporal antes de confirmar
        private class ItemPedidoLocal
        {
            public int ProductoId { get; set; }
            public string NombreProducto { get; set; } = string.Empty;
            public decimal PrecioUnitario { get; set; }
            public int Cantidad { get; set; }
            public decimal Subtotal => PrecioUnitario * Cantidad;
        }

        private readonly List<ItemPedidoLocal> _items = new();
        private List<ProductoDTO> _catalogoProductos = new();

        public ComandaEditForm(IMesaService mesaService, IProductoService productoService, IComandaServices comandaService)
        {
            InitializeComponent();
            _mesaService = mesaService;
            _productoService = productoService;
            _comandaService = comandaService;
            this.Load += ComandaEditForm_Load;
            dgvItems.CellDoubleClick += dgvItems_CellDoubleClick;
        }

        private async void ComandaEditForm_Load(object? sender, EventArgs e)
        {
            await CargarCombosAsync();
        }

        private async Task CargarCombosAsync()
        {
            try
            {
                // 1. Cargar Mesas
                var mesas = await _mesaService.GetAllAsync();
                cboMesas.DataSource = mesas.ToList();
                cboMesas.DisplayMember = "Id";
                cboMesas.ValueMember = "Id";

                // 2. Cargar Productos
                var productos = await _productoService.GetAllAsync();
                _catalogoProductos = productos.ToList();
                cboProductos.DataSource = _catalogoProductos;
                cboProductos.DisplayMember = "Nombre";
                cboProductos.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAgregarItem_Click(object? sender, EventArgs e)
        {
            if (cboProductos.SelectedItem is not ProductoDTO prodSeleccionado)
            {
                MessageBox.Show("Seleccione un producto válido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int cantidad = (int)numCantidad.Value;

            // Si ya lo había agregado antes en este mismo pedido, sumamos la cantidad
            var itemExistente = _items.FirstOrDefault(i => i.ProductoId == prodSeleccionado.Id);
            if (itemExistente != null)
            {
                itemExistente.Cantidad += cantidad;
            }
            else
            {
                _items.Add(new ItemPedidoLocal
                {
                    ProductoId = prodSeleccionado.Id,
                    NombreProducto = prodSeleccionado.Nombre,
                    PrecioUnitario = prodSeleccionado.PrecioActual,
                    Cantidad = cantidad
                });
            }

            RefrescarGrilla();
            numCantidad.Value = 1; // Reiniciamos el contador
        }

        private void RefrescarGrilla()
        {
            dgvItems.DataSource = null;
            dgvItems.DataSource = _items.ToList();

            decimal total = _items.Sum(i => i.Subtotal);
            lblTotal.Text = $"Total Pedido: {total:C2}";
        }

        private async void btnConfirmar_Click(object? sender, EventArgs e)
        {
            if (cboMesas.SelectedValue is not int mesaId)
            {
                MessageBox.Show("Por favor seleccione una mesa.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!_items.Any())
            {
                MessageBox.Show("Debe agregar al menos un producto a la comanda.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnConfirmar.Enabled = false;

            try
            {
                int mozoId = SesionActual.UsuarioId > 0 ? SesionActual.UsuarioId : 1;

                // Armamos el paquete completo (Cabecera + Detalles)
                var nuevaComandaDTO = new CrearComandaDTO
                {
                    IdMesa = mesaId,
                    IdMozo = mozoId,
                    Fecha = DateTime.Now,
                    Detalles = _items.Select(i => new CrearDetallesComandaDTO
                    {
                        IdProducto = i.ProductoId,
                        Cantidad = i.Cantidad
                    }).ToList()
                };

                // Un solo llamado transaccional al servicio
                var comandaCreada = await _comandaService.CreateAsync(nuevaComandaDTO);

                MessageBox.Show($"¡Comanda enviada a cocina con éxito!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al crear la comanda: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnConfirmar.Enabled = true;
            }
        }


        private void btnCancelar_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }


        private void dgvItems_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            // Verificamos que se haya hecho clic en una fila válida y no en los títulos
            if (e.RowIndex >= 0)
            {
                var item = (ItemPedidoLocal)dgvItems.Rows[e.RowIndex].DataBoundItem;

                var confirmacion = MessageBox.Show($"¿Desea quitar '{item.NombreProducto}' del pedido?", "Quitar producto", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirmacion == DialogResult.Yes)
                {
                    _items.Remove(item);
                    RefrescarGrilla();
                }
            }
        }
    }
}


