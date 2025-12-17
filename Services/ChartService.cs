using System.Windows.Forms.DataVisualization.Charting;
using MaintenanceApp.Models;
using System.Drawing;

namespace MaintenanceApp.Services
{
    public class ChartService
    {
        public Chart CreateMaintenanceByTypeChart(List<Maintenance> maintenances)
        {
            var chart = new Chart
            {
                Width = 600,
                Height = 400
            };

            var chartArea = new ChartArea("MainArea");
            chart.ChartAreas.Add(chartArea);

            var series = new Series("Maintenances")
            {
                ChartType = SeriesChartType.Column
            };

            var grouped = maintenances.GroupBy(m => m.TypeMaintenance)
                .Select(g => new { Type = g.Key, Count = g.Count() })
                .ToList();

            foreach (var item in grouped)
            {
                series.Points.AddXY(item.Type, item.Count);
            }

            chart.Series.Add(series);
            chart.Titles.Add("Maintenances par Type");
            chart.ChartAreas[0].AxisX.Title = "Type de Maintenance";
            chart.ChartAreas[0].AxisY.Title = "Nombre";

            return chart;
        }

        public Chart CreateMaintenanceByStatusPieChart(List<Maintenance> maintenances)
        {
            var chart = new Chart
            {
                Width = 600,
                Height = 400
            };

            var chartArea = new ChartArea("MainArea");
            chart.ChartAreas.Add(chartArea);

            var series = new Series("Maintenances")
            {
                ChartType = SeriesChartType.Pie
            };

            var grouped = maintenances.GroupBy(m => m.Statut)
                .Select(g => new { Statut = g.Key, Count = g.Count() })
                .ToList();

            foreach (var item in grouped)
            {
                var pointIndex = series.Points.AddXY(item.Statut, item.Count);
                var point = series.Points[pointIndex];
                point.Label = $"{item.Statut}\n{item.Count}";
                point.Font = new Font("Arial", 8);
            }

            chart.Series.Add(series);
            chart.Titles.Add("Répartition des Maintenances par Statut");
            chart.Legends.Add(new Legend("Legend"));

            return chart;
        }

        public Chart CreateMaintenanceCostOverTimeChart(List<Maintenance> maintenances)
        {
            var chart = new Chart
            {
                Width = 800,
                Height = 400
            };

            var chartArea = new ChartArea("MainArea");
            chart.ChartAreas.Add(chartArea);

            var series = new Series("Coûts")
            {
                ChartType = SeriesChartType.Line,
                Color = Color.Blue,
                BorderWidth = 2
            };

            var grouped = maintenances
                .Where(m => m.Cout.HasValue && m.DateMaintenance != default)
                .GroupBy(m => m.DateMaintenance.Date)
                .Select(g => new { Date = g.Key, Total = g.Sum(m => m.Cout!.Value) })
                .OrderBy(x => x.Date)
                .ToList();

            foreach (var item in grouped)
            {
                series.Points.AddXY(item.Date.ToString("dd/MM/yyyy"), item.Total);
            }

            chart.Series.Add(series);
            chart.Titles.Add("Évolution des Coûts de Maintenance");
            chart.ChartAreas[0].AxisX.Title = "Date";
            chart.ChartAreas[0].AxisY.Title = "Coût Total (€)";
            chart.ChartAreas[0].AxisX.IntervalType = DateTimeIntervalType.Days;
            chart.ChartAreas[0].AxisX.LabelStyle.Format = "dd/MM/yyyy";

            return chart;
        }

        public Chart CreateEquipementStatusChart(List<Equipement> equipements)
        {
            var chart = new Chart
            {
                Width = 600,
                Height = 400
            };

            var chartArea = new ChartArea("MainArea");
            chart.ChartAreas.Add(chartArea);

            var series = new Series("Équipements")
            {
                ChartType = SeriesChartType.Column
            };

            var grouped = equipements.GroupBy(e => e.Statut)
                .Select(g => new { Statut = g.Key, Count = g.Count() })
                .ToList();

            foreach (var item in grouped)
            {
                series.Points.AddXY(item.Statut, item.Count);
            }

            chart.Series.Add(series);
            chart.Titles.Add("Répartition des Équipements par Statut");
            chart.ChartAreas[0].AxisX.Title = "Statut";
            chart.ChartAreas[0].AxisY.Title = "Nombre";

            return chart;
        }
    }
}
