using Application.Services;
using DTOs;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RestoFlow.WinForms
{
    public partial class MesaEditForm : Form
    {
        private readonly IMesaService _mesaService;
        public int? MesaId { get; set; }

        private NumericUpDown numCapacidad;
        private Label lblCapacidad;
        private Button btnGuardar;
        private Button btnCancelar;

        public MesaEditForm(IMesaService mesaService)
        {
            InitializeComponentCustom();
            _mesaService = mesaService;

            this.Load += async (s, e) => await CargarDatosAsync();
        }

        private void InitializeComponentCustom()
        {
            this.Text = "Formulario de Mesa";
            this.Size = new System.Drawing.Size(300, 180);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            lblCapacidad = new Label { Text = "Capacidad (Comensales):", Top = 20, Left = 20, Width = 150 };
            numCapacidad = new NumericUpDown { Top = 45, Left = 20, Width = 100, Minimum = 1, Maximum = 30 };

            btnGuardar = new Button { Text = "Guardar", Top = 90, Left = 70, Width = 90, Height = 35, DialogResult = DialogResult.OK };
            btnCancelar = new Button { Text = "Cancelar", Top = 90, Left = 170, Width = 90, Height = 35, DialogResult = DialogResult.Cancel };

            this.Controls.AddRange(new Control[] { lblCapacidad, numCapacidad, btnGuardar, btnCancelar });

            btnGuardar.Click += async (s, e) => await GuardarAsync();
        }

        private async Task CargarDatosAsync()
        {
            if (MesaId.HasValue)
            {
                var mesa = await _mesaService.GetByIdAsync(MesaId.Value);
                if (mesa != null)
                {
                    numCapacidad.Value = mesa.Capacidad;
                }
            }
        }

        private async Task GuardarAsync()
        {
            try
            {
                if (MesaId.HasValue)
                {
                    var dto = new MesaDTO { Id = MesaId.Value, Capacidad = (int)numCapacidad.Value };
                    await _mesaService.UpdateAsync(MesaId.Value, dto);
                }
                else
                {
                    var dto = new CrearMesaDTO { Capacidad = (int)numCapacidad.Value };
                    await _mesaService.CreateAsync(dto);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.None; // Cancela el cierre del modal en caso de fallo
            }
        }
    }
}
