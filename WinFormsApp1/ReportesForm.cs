using API.Clients;
using DTOs;
using ScottPlot.WinForms;
using System.Globalization;
using System.Text;

namespace RestoFlow.WinForms
{
    // Reportes del administrador (datos obtenidos por la API con ADO.NET, gráficos con ScottPlot)
    //  1. Ventas por día (gráfico de barras + detalle por día)
    //  2. Ranking de productos más vendidos (gráfico de barras horizontales + tabla)
    public partial class ReportesForm : Form
    {
        private readonly ReporteApiClient _reporteClient;

        private DateTimePicker dtpDesde = null!;
        private DateTimePicker dtpHasta = null!;
        private NumericUpDown numTop = null!;
        private Button btnGenerar = null!;
        private Button btnExportar = null!;
        private TabControl tabs = null!;
        private FormsPlot plotVentas = null!;
        private FormsPlot plotProductos = null!;
        private DataGridView dgvVentas = null!;
        private DataGridView dgvProductos = null!;
        private Label lblResumenVentas = null!;
        private Label lblResumenProductos = null!;

        private List<VentaPorDiaDTO> _ventas = new();
        private List<ProductoMasVendidoDTO> _productos = new();

        private static readonly CultureInfo Cultura = new("es-AR");

        public ReportesForm(ReporteApiClient reporteClient)
        {
            _reporteClient = reporteClient;
            InitializeComponentCustom();
            this.Load += async (s, e) => await GenerarAsync();
        }

        private void InitializeComponentCustom()
        {
            Text = "Reportes de Ventas";
            Size = new Size(1100, 760);
            MinimumSize = new Size(900, 600);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5F);

            // --- Filtros ---
            var pnlFiltros = new Panel { Dock = DockStyle.Top, Height = 56 };
            var lblDesde = new Label { Text = "Desde:", Location = new Point(15, 18), AutoSize = true };
            dtpDesde = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Location = new Point(70, 14), Width = 130, Value = DateTime.Today.AddDays(-29) };
            var lblHasta = new Label { Text = "Hasta:", Location = new Point(220, 18), AutoSize = true };
            dtpHasta = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Location = new Point(272, 14), Width = 130, Value = DateTime.Today };
            var lblTop = new Label { Text = "Top productos:", Location = new Point(425, 18), AutoSize = true };
            numTop = new NumericUpDown { Location = new Point(530, 14), Width = 60, Minimum = 3, Maximum = 50, Value = 10 };
            btnGenerar = new Button { Text = "Generar", Location = new Point(615, 11), Size = new Size(110, 34), BackColor = Color.SteelBlue, ForeColor = Color.White, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            btnExportar = new Button { Text = "Exportar a CSV", Location = new Point(735, 11), Size = new Size(140, 34) };
            pnlFiltros.Controls.AddRange(new Control[] { lblDesde, dtpDesde, lblHasta, dtpHasta, lblTop, numTop, btnGenerar, btnExportar });

            btnGenerar.Click += async (s, e) => await GenerarAsync();
            btnExportar.Click += (s, e) => ExportarCsv();

            // --- Pestañas ---
            tabs = new TabControl { Dock = DockStyle.Fill };
            tabs.TabPages.Add(CrearPestania("Ventas por día", out plotVentas, out dgvVentas, out lblResumenVentas));
            tabs.TabPages.Add(CrearPestania("Productos más vendidos", out plotProductos, out dgvProductos, out lblResumenProductos));

            Controls.Add(tabs);
            Controls.Add(pnlFiltros);
        }

        private static TabPage CrearPestania(string titulo, out FormsPlot plot, out DataGridView grid, out Label resumen)
        {
            var page = new TabPage(titulo) { Padding = new Padding(8) };
            var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 330 };

            plot = new FormsPlot { Dock = DockStyle.Fill };
            split.Panel1.Controls.Add(plot);

            grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                RowHeadersVisible = false
            };
            resumen = new Label { Dock = DockStyle.Bottom, Height = 32, Font = new Font("Segoe UI", 10.5F, FontStyle.Bold), ForeColor = Color.MidnightBlue, TextAlign = ContentAlignment.MiddleRight };
            split.Panel2.Controls.Add(grid);
            split.Panel2.Controls.Add(resumen);

            page.Controls.Add(split);
            return page;
        }

        private async Task GenerarAsync()
        {
            // Validación de UI antes de llamar a la API
            if (dtpDesde.Value.Date > dtpHasta.Value.Date)
            {
                MessageBox.Show("La fecha 'Desde' no puede ser posterior a la fecha 'Hasta'.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnGenerar.Enabled = false;
            Cursor = Cursors.WaitCursor;
            try
            {
                _ventas = await _reporteClient.GetVentasPorDiaAsync(dtpDesde.Value.Date, dtpHasta.Value.Date);
                _productos = await _reporteClient.GetProductosMasVendidosAsync(dtpDesde.Value.Date, dtpHasta.Value.Date, (int)numTop.Value);

                MostrarVentas();
                MostrarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo generar el reporte: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnGenerar.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        // ---------- Reporte 1: ventas por día ----------
        private void MostrarVentas()
        {
            var plt = plotVentas.Plot;
            plt.Clear();

            if (_ventas.Any())
            {
                double[] valores = _ventas.Select(v => (double)v.Total).ToArray();
                var barras = plt.Add.Bars(valores);
                foreach (var bar in barras.Bars)
                {
                    bar.FillColor = ScottPlot.Color.FromHex("#2E6DB4");
                    bar.LineWidth = 0;
                }

                var ticks = _ventas.Select((v, i) => new ScottPlot.Tick(i, v.Dia.ToString("dd/MM"))).ToArray();
                plt.Axes.Bottom.TickGenerator = new ScottPlot.TickGenerators.NumericManual(ticks);
                plt.Axes.Bottom.TickLabelStyle.Rotation = -45;
                plt.Axes.Bottom.TickLabelStyle.Alignment = ScottPlot.Alignment.MiddleRight;
                plt.Axes.Bottom.MinimumSize = 50;
                plt.Axes.Left.TickGenerator = new ScottPlot.TickGenerators.NumericAutomatic
                {
                    LabelFormatter = v => v.ToString("$#,0", Cultura)
                };
                plt.Axes.Margins(bottom: 0);
            }

            plt.Title($"Ventas por día ({dtpDesde.Value:dd/MM/yyyy} al {dtpHasta.Value:dd/MM/yyyy})");
            plt.YLabel("Total vendido ($)");
            plotVentas.Refresh();

            dgvVentas.DataSource = _ventas;
            GridHelper.Configurar(dgvVentas,
                ("Dia", "Día", "dddd dd/MM/yyyy"),
                ("CantidadComandas", "Comandas cobradas", null),
                ("TicketPromedio", "Ticket promedio", "C2"),
                ("Total", "Total vendido", "C2"));

            lblResumenVentas.Text = _ventas.Any()
                ? $"Total del período: {_ventas.Sum(v => v.Total).ToString("C2", Cultura)}   ·   Comandas: {_ventas.Sum(v => v.CantidadComandas)}   ·   Promedio diario: {_ventas.Average(v => v.Total).ToString("C2", Cultura)}"
                : "No hay ventas en el período seleccionado.";
        }

        // ---------- Reporte 2: productos más vendidos ----------
        private void MostrarProductos()
        {
            var plt = plotProductos.Plot;
            plt.Clear();

            if (_productos.Any())
            {
                // Se dibuja de abajo hacia arriba, así el más vendido queda arriba
                var orden = _productos.AsEnumerable().Reverse().ToList();
                var barras = plt.Add.Bars(orden.Select(p => (double)p.CantidadVendida).ToArray());
                barras.Horizontal = true;
                foreach (var bar in barras.Bars)
                {
                    bar.FillColor = ScottPlot.Color.FromHex("#E07B39");
                    bar.LineWidth = 0;
                }

                var ticks = orden.Select((p, i) => new ScottPlot.Tick(i, p.Producto)).ToArray();
                plt.Axes.Left.TickGenerator = new ScottPlot.TickGenerators.NumericManual(ticks);
                plt.Axes.Margins(left: 0);
            }

            plt.Title($"Top {_productos.Count} productos más vendidos (unidades)");
            plt.XLabel("Unidades vendidas");
            plotProductos.Refresh();

            dgvProductos.DataSource = _productos;
            GridHelper.Configurar(dgvProductos,
                ("Puesto", "#", null),
                ("Producto", "Producto", null),
                ("Categoria", "Categoría", null),
                ("CantidadVendida", "Unidades", null),
                ("TotalFacturado", "Facturado", "C2"));

            lblResumenProductos.Text = _productos.Any()
                ? $"Unidades: {_productos.Sum(p => p.CantidadVendida)}   ·   Facturado por estos productos: {_productos.Sum(p => p.TotalFacturado).ToString("C2", Cultura)}"
                : "No hay ventas en el período seleccionado.";
        }

        private void ExportarCsv()
        {
            bool esVentas = tabs.SelectedIndex == 0;
            using var dialogo = new SaveFileDialog
            {
                Filter = "Archivo CSV (*.csv)|*.csv",
                FileName = esVentas ? $"ventas_por_dia_{DateTime.Today:yyyyMMdd}.csv" : $"productos_mas_vendidos_{DateTime.Today:yyyyMMdd}.csv"
            };
            if (dialogo.ShowDialog(this) != DialogResult.OK) return;

            var sb = new StringBuilder();
            if (esVentas)
            {
                sb.AppendLine("Dia;Comandas;TicketPromedio;Total");
                foreach (var v in _ventas)
                    sb.AppendLine($"{v.Dia:yyyy-MM-dd};{v.CantidadComandas};{v.TicketPromedio.ToString(Cultura)};{v.Total.ToString(Cultura)}");
            }
            else
            {
                sb.AppendLine("Puesto;Producto;Categoria;Unidades;Facturado");
                foreach (var p in _productos)
                    sb.AppendLine($"{p.Puesto};{p.Producto};{p.Categoria};{p.CantidadVendida};{p.TotalFacturado.ToString(Cultura)}");
            }

            File.WriteAllText(dialogo.FileName, sb.ToString(), new UTF8Encoding(true));
            MessageBox.Show("Reporte exportado correctamente.", "Exportar", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
