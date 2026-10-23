// Interop de Blazor con Chart.js para los gráficos de la página de Reportes
window.restoflowCharts = {
    _charts: {},

    // Dibuja (o redibuja) un gráfico de barras en el <canvas> indicado
    barras: function (canvasId, etiquetas, valores, titulo, color, horizontal, formatoMoneda) {
        const canvas = document.getElementById(canvasId);
        if (!canvas) return;

        if (this._charts[canvasId]) {
            this._charts[canvasId].destroy();
        }

        const formatear = formatoMoneda
            ? (v) => '$ ' + Number(v).toLocaleString('es-AR', { maximumFractionDigits: 0 })
            : (v) => Number(v).toLocaleString('es-AR');

        this._charts[canvasId] = new Chart(canvas, {
            type: 'bar',
            data: {
                labels: etiquetas,
                datasets: [{
                    label: titulo,
                    data: valores,
                    backgroundColor: color,
                    borderRadius: 4
                }]
            },
            options: {
                indexAxis: horizontal ? 'y' : 'x',
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: { display: false },
                    title: { display: true, text: titulo, font: { size: 15 } },
                    tooltip: { callbacks: { label: (ctx) => formatear(ctx.parsed[horizontal ? 'x' : 'y']) } }
                },
                scales: {
                    [horizontal ? 'x' : 'y']: { beginAtZero: true, ticks: { callback: (v) => formatear(v) } }
                }
            }
        });
    }
};
