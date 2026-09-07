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
            this.Size = new System.Drawing.Size(320, 200);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            lblCapacidad = new Label { Text = "Capacidad (Comensales):", Top = 25, Left = 25, Width = 180 };
            numCapacidad = new NumericUpDown { Top = 50, Left = 25, Width = 120, Minimum = 1, Maximum = 50, Value = 4 };

            btnGuardar = new Button { Text = "Guardar", Top = 100, Left = 60, Width = 95, Height = 35 };
            btnCancelar = new Button { Text = "Cancelar", Top = 100, Left = 165, Width = 95, Height = 35, DialogResult = DialogResult.Cancel };

            this.Controls.AddRange(new Control[] { lblCapacidad, numCapacidad, btnGuardar, btnCancelar });

            btnGuardar.Click += async (s, e) => await GuardarAsync();
            btnCancelar.Click += (s, e) => this.Close();
        }

        private async Task CargarDatosAsync()
        {
            if (MesaId.HasValue)
            {
                this.Text = "Editar Mesa";
                var mesa = await _mesaService.GetByIdAsync(MesaId.Value);
                if (mesa != null)
                {
                    numCapacidad.Value = mesa.Capacidad;
                }
            }
            else
            {
                this.Text = "Nueva Mesa";
                numCapacidad.Value = 4;
            }
        }

        private async Task GuardarAsync()
        {
            btnGuardar.Enabled = false;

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

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                string msg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show($"Error al guardar: {msg}", "Error al guardar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnGuardar.Enabled = true;
            }
        }
    }
}