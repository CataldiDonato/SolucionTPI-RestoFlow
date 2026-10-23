namespace RestoFlow.WinForms
{
    // Utilidad para mostrar solo algunas columnas de una grilla autogenerada, con títulos legibles
    public static class GridHelper
    {
        // columnas: (propiedad del DTO, título, formato opcional como "C2" o "dd/MM/yyyy HH:mm")
        public static void Configurar(DataGridView grid, params (string Propiedad, string Titulo, string? Formato)[] columnas)
        {
            // Primero se muestran las pedidas y después se ocultan las demás
            // (si se ocultaran todas primero, la grilla perdería la fila seleccionada)
            var pedidas = columnas.Select(c => c.Propiedad).ToHashSet();

            int orden = 0;
            foreach (var (propiedad, titulo, formato) in columnas)
            {
                var col = grid.Columns[propiedad];
                if (col == null) continue;

                col.Visible = true;
                col.HeaderText = titulo;
                col.DisplayIndex = orden++;
                if (formato != null)
                {
                    col.DefaultCellStyle.Format = formato;
                    if (formato.StartsWith("C") || formato.StartsWith("N"))
                        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }

            foreach (DataGridViewColumn col in grid.Columns)
                if (!pedidas.Contains(col.Name)) col.Visible = false;
        }
    }
}
