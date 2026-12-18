using syncfusion.demoscommon.wpf;
using System.Windows;

namespace syncfusion.chartdemos.wpf
{
    /// <summary>
    /// Interaction logic for ViolinChartDemo.xaml
    /// </summary>
    public partial class ViolinChartDemo : DemoControl
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="ViolinChartDemo"/> class.
        /// </summary>
        public ViolinChartDemo()
        {
            InitializeComponent();
        }

        /// <inheritdoc/>
        protected override void Dispose(bool disposing)
        {
            violinChart.Dispose();
            grid.Children.Clear();
            base.Dispose(disposing);
        }

        private void ShowOutlierChanged(object sender, RoutedEventArgs e)
        {
            if (violinSeries == null)
                return;

            violinSeries.ShowOutlier = showOutlierCheckBox.IsChecked == true;
        }
    }
}

