using API.Clients;
using Domain.Model;
using DTOs;

namespace RestoFlow.WinForms
{
    // Alta y modificación de una comanda (maestro) con sus ítems (detalle)
    public partial class ComandaEditForm : Form
    {
        private readonly MesaApiClient _mesaClient;
        private readonly ProductoApiClient _productoClient;
        private readonly ComandaApiClient _comandaClient;

        // Si es null es "Alta", si tiene valor es "Edición" de una comanda abierta
        public int? ComandaId { get; set; }

        // Id de la comanda creada o editada (para que la grilla la seleccione al volver)
        public int? ComandaGuardadaId { get; private set; }

        // Clase auxiliar para la grilla temporal antes de confirmar
        private class ItemPedidoLocal
        {
            public int ProductoId { get; set; }
            public string NombreProducto { get; set; } = string.Empty;
            public decimal PrecioUnitario { get; set; }
            public int Cantidad { get; set; }
            public decimal Subtotal => PrecioUnitario * Cantidad;
            public EstadoDetalleComanda Estado { get; set; } = EstadoDetalleComanda.Pendiente;
        }

        private readonly List<ItemPedidoLocal> _items = new();
        private List<ItemPedidoLocal> _itemsOriginales = new();
        private int _mesaOriginal;
        private List<ProductoDTO> _catalogoProductos = new();

        public ComandaEditForm(MesaApiClient mesaClient, ProductoApiClient productoClient, ComandaApiClient comandaClient)
        {
            InitializeComponent();
            _mesaClient = mesaClient;
            _productoClient = productoClient;
            _comandaClient = comandaClient;
            this.Load += ComandaEditForm_Load;
            dgvItems.CellDoubleClick += dgvItems_CellDoubleClick;
        }

        private async void ComandaEditForm_Load(object? sender, EventArgs e)
        {
            await CargarCombosAsync();
            if (ComandaId.HasValue)
                await CargarComandaAsync(ComandaId.Value);
        }

        private async Task CargarCombosAsync()
        {
            try
            {
                // 1. Mesas libres (sin comanda abierta). En edición también se incluye la mesa actual.
                var mesas = await _mesaClient.GetAllAsync();
                var comandas = await _comandaClient.GetAllAsync();
                var ocupadas = comandas.Where(c => c.Estado == EstadoComanda.Abierta && c.Id != ComandaId)
                                       .Select(c => c.IdMesa).ToHashSet();

                cboMesas.DataSource = mesas
                    .Where(m => !ocupadas.Contains(m.Id))
                    .Select(m => new { m.Id, Texto = $"Mesa {m.Id} ({m.Capacidad} personas)" })
                    .ToList();
                cboMesas.DisplayMember = "Texto";
                cboMesas.ValueMember = "Id";

                // 2. Productos
                _catalogoProductos = await _productoClient.GetAllAsync();
                cboProductos.DataSource = _catalogoProductos
                    .Select(p => new { p.Id, Texto = $"{p.Nombre} - {p.PrecioActual:C0}" })
                    .ToList();
                cboProductos.DisplayMember = "Texto";
                cboProductos.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task CargarComandaAsync(int id)
        {
            try
            {
                var comanda = await _comandaClient.GetByIdAsync(id);
                if (comanda == null)
                {
                    MessageBox.Show("La comanda ya no existe.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Close();
                    return;
                }

                this.Text = $"Editar Comanda #{id}";
                btnConfirmar.Text = "Guardar Cambios";
                _mesaOriginal = comanda.IdMesa;
                cboMesas.SelectedValue = comanda.IdMesa;

                var detalles = await _comandaClient.GetDetallesByComandaIdAsync(id);
                _itemsOriginales = detalles.Select(d => new ItemPedidoLocal
                {
                    ProductoId = d.IdProducto,
                    NombreProducto = d.ProductoNombre,
                    PrecioUnitario = d.PrecioUnitario,
                    Cantidad = d.Cantidad,
                    Estado = d.Estado
                }).ToList();

                _items.Clear();
                _items.AddRange(_itemsOriginales.Select(i => new ItemPedidoLocal
                {
                    ProductoId = i.ProductoId,
                    NombreProducto = i.NombreProducto,
                    PrecioUnitario = i.PrecioUnitario,
                    Cantidad = i.Cantidad,
                    Estado = i.Estado
                }));
                RefrescarGrilla();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar la comanda: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAgregarItem_Click(object? sender, EventArgs e)
        {
            var prodSeleccionado = _catalogoProductos.FirstOrDefault(p => p.Id == (cboProductos.SelectedValue as int? ?? 0));
            if (prodSeleccionado == null)
            {
                MessageBox.Show("Seleccione un producto válido.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int cantidad = (int)numCantidad.Value;
            if (cantidad < 1)
            {
                MessageBox.Show("La cantidad debe ser al menos 1.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Si ya lo había agregado antes en este mismo pedido, sumamos la cantidad
            var itemExistente = _items.FirstOrDefault(i => i.ProductoId == prodSeleccionado.Id);
            if (itemExistente != null)
            {
                if (itemExistente.Cantidad + cantidad > 50)
                {
                    MessageBox.Show("No se pueden pedir más de 50 unidades de un mismo producto.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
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
            GridHelper.Configurar(dgvItems,
                ("NombreProducto", "Producto", null),
                ("Cantidad", "Cantidad", null),
                ("PrecioUnitario", "Precio unit.", "C2"),
                ("Subtotal", "Subtotal", "C2"),
                ("Estado", "Cocina", null));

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
                if (ComandaId.HasValue)
                {
                    await GuardarCambiosAsync(ComandaId.Value, mesaId);
                    ComandaGuardadaId = ComandaId;
                    MessageBox.Show("Comanda actualizada.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Armamos el paquete completo (Cabecera + Detalles). El mozo lo toma la API del token.
                    var nuevaComandaDTO = new CrearComandaDTO
                    {
                        IdMesa = mesaId,
                        IdMozo = SesionActual.UsuarioId,
                        Fecha = DateTime.Now,
                        Detalles = _items.Select(i => new CrearDetallesComandaDTO
                        {
                            IdProducto = i.ProductoId,
                            Cantidad = i.Cantidad
                        }).ToList()
                    };

                    // Un solo llamado a la API con maestro + detalle
                    var creada = await _comandaClient.CreateAsync(nuevaComandaDTO);
                    ComandaGuardadaId = creada.Id;
                    MessageBox.Show($"¡Comanda #{creada.Id} enviada a cocina con éxito!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar la comanda: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Si algo falló a mitad de camino, recargamos lo que quedó guardado
                if (ComandaId.HasValue) await CargarComandaAsync(ComandaId.Value);
            }
            finally
            {
                btnConfirmar.Enabled = true;
            }
        }

        // Compara lo que había con lo que quedó y manda a la API solo las diferencias
        private async Task GuardarCambiosAsync(int comandaId, int mesaId)
        {
            if (mesaId != _mesaOriginal)
                await _comandaClient.UpdateAsync(comandaId, new ComandaDTO { Id = comandaId, IdMesa = mesaId });

            // Primero se agregan/modifican (así la comanda nunca queda sin ítems) y después se quitan
            foreach (var item in _items)
            {
                var original = _itemsOriginales.FirstOrDefault(o => o.ProductoId == item.ProductoId);
                if (original == null)
                    await _comandaClient.AgregarProductoAsync(comandaId, item.ProductoId, item.Cantidad);
                else if (item.Cantidad != original.Cantidad)
                {
                    if (original.Estado == EstadoDetalleComanda.Pendiente)
                        await _comandaClient.ModificarCantidadAsync(comandaId, item.ProductoId, item.Cantidad);
                    else // ya estaba en cocina: se piden las unidades nuevas
                        await _comandaClient.AgregarProductoAsync(comandaId, item.ProductoId, item.Cantidad - original.Cantidad);
                }
            }

            foreach (var original in _itemsOriginales.Where(o => !_items.Any(i => i.ProductoId == o.ProductoId)))
                await _comandaClient.QuitarProductoAsync(comandaId, original.ProductoId);
        }

        private void btnCancelar_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void dgvItems_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            // Verificamos que se haya hecho clic en una fila válida y no en los títulos
            if (e.RowIndex < 0) return;

            var item = (ItemPedidoLocal)dgvItems.Rows[e.RowIndex].DataBoundItem;
            var original = _itemsOriginales.FirstOrDefault(o => o.ProductoId == item.ProductoId);
            if (original != null && original.Estado != EstadoDetalleComanda.Pendiente)
            {
                MessageBox.Show($"'{item.NombreProducto}' ya está en cocina ({original.Estado}); no se puede quitar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirmacion = MessageBox.Show($"¿Desea quitar '{item.NombreProducto}' del pedido?", "Quitar producto", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmacion == DialogResult.Yes)
            {
                _items.Remove(item);
                RefrescarGrilla();
            }
        }
    }
}
