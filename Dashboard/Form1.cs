
using System.Printing;
using System.Reflection;
using System.Windows.Markup;
using LiveCharts;
using LiveCharts.Defaults;
using LiveCharts.Wpf;

namespace Dashboard
{
    public partial class Form1 : Form
    {
        private object cartesianChart1;
        private object pieChart1;

        public Form1()
        {
            InitializeComponent();

            SetupKPIS();

            SetupPieChart();

            SetupLineChart();
        }

        private void SetupPieChart()
        {
            var pieSeriesCollection = new SeriesCollection();
            pieSeriesCollection.Add(new PieSeries
            {
                Title = "Empresa A",
                Values = new ChartValues<ObservableValue> { new ObservableValue(25) },
                DataLabels = true,
                LabelPoint = chartPoint => $"{chartPoint.Y}%"
            });
            pieSeriesCollection.Add(new PieSeries
            {
                Title = "Empresa B",
                Values = new ChartValues<ObservableValue> { new ObservableValue(25) },
                DataLabels = true,
                LabelPoint = chartPoint => $"{chartPoint.Y}%"

            });
            pieSeriesCollection.Add(new PieSeries
            {
                Title = "Nossa Empresa",
                Values = new ChartValues<ObservableValue> { new ObservableValue(20) },
                DataLabels = true,
                LabelPoint = chartPoint => $"{chartPoint.Y}%"
            });
            pieSeriesCollection.Add(new PieSeries
            {
                Title = "Empresa C",
                Values = new ChartValues<ObservableValue> { new ObservableValue(15) },
                DataLabels = true,
                LabelPoint = chartPoint => $"{chartPoint.Y}%"
            });
            pieChart2.Series = pieSeriesCollection;
            pieChart2.InnerRadius = 50;
            pieChart2.LegendLocation = LegendLocation.Bottom;

        }

        private void SetupLineChart()
        {
            //Cria uma nova série do tipo line (linha)
            var lineseries = new LineSeries
            {
                Title = "Vendas Mensais",
                Values = new ChartValues<double> { 45623, 78945, 46548, 65479, 5466847, 1313121 },
                Fill = System.Windows.Media.Brushes.Transparent,
                StrokeThickness = 3,
                PointGeometry = DefaultGeometries.Circle,
                PointGeometrySize = 10,
                PointForeground = System.Windows.Media.Brushes.White
            };
            //Adiciona a série ao gráfico
            cartesianChart2.Series = new SeriesCollection { lineseries };
            //Define os Rótulos
            cartesianChart2.AxisX.Add(new Axis
            {
                Title = "Mês",
                Labels = new[] { "Jan", "Fev", "Mar", "Abr", "Mai", "Jun", "jul", }

            });
            //Define o eixo Y
            cartesianChart2.AxisY.Add(new Axis
            {
                Title = "Vendas (R$)",
                LabelFormatter = value => value.ToString("C0")
            });
            //Adiciona uma legenda
            cartesianChart2.LegendLocation = LegendLocation.Top;
        }


        private void SetupKPIS()
        {
            labelkpi1.Text = "R$ 2.153.304,00";
            labelkpi1Desc.Text = "Receita Total (Mês)";

            labelkpi2.Text = "1.306.284";
            labelkpi2Desc.Text = "Total de Vendas";

            labelkpi3.Text = "118,57";
            labelkpi3Desc.Text = "Ticket Médio";

            labelkpi4.Text = "12,4%";
            labelkpi4Desc.Text = "Crescimento Anual";
        }

        private void pieChart2_ChildChanged(object sender, System.Windows.Forms.Integration.ChildChangedEventArgs e)
        {

        }
    }
}
