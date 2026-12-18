using System.Collections.Generic;

namespace syncfusion.chartdemos.wpf
{
    /// <summary>Represents a violin group with its sample values.</summary>
    public class ViolinChartModel
    {
        /// <summary>
        /// Gets or sets the sport name.
        /// </summary>
        public string Sport { get; set; }

        /// <summary>
        /// Gets or sets the athlete heights.
        /// </summary>
        public List<double> Heights { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="ViolinChartModel"/> class.
        /// </summary>
        public ViolinChartModel(string sport, List<double> heights)
        {
            Sport = sport;
            Heights = heights;
        }
    }
}
