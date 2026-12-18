using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace syncfusion.chartdemos.wpf
{
    /// <summary>
    /// Provides athlete height distribution data for the violin chart.
    /// </summary>
    public class ViolinChartViewModel : IDisposable
    {
        /// <summary>
        /// Gets or sets the collection of sports datasets.
        /// </summary>
        public ObservableCollection<ViolinChartModel> DataSets { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="ViolinChartViewModel"/> class.
        /// </summary>
        public ViolinChartViewModel()
        {
            DataSets = new ObservableCollection<ViolinChartModel>
            {
                new ViolinChartModel("Gymnastics", new List<double>
                {
                    147,150,155,158,160,
                    162,164,165,166,167,
                    168,168,169,169,170,
                    170,170,171,171,172,
                    173,175,178,182,188,198
                }),

                new ViolinChartModel("Swimming", new List<double>
                {
                    155,158,160,162,163,
                    164,165,165,166,166,
                    167,167,167,168,168,
                    168,169,169,170,170,
                    172,174,176,180
                }),

                new ViolinChartModel("Rowing", new List<double>
                {
                    162,168,172,176,178,
                    180,181,182,183,183,
                    184,184,184,185,185,
                    185,186,186,186,187,
                    187,188,188,189,190,
                    192,194,198,202,206
                }),

                new ViolinChartModel("Cycling", new List<double>
                {
                    152,155,158,160,162,
                    164,165,166,167,167,
                    168,168,168,169,169,
                    170,170,171,172,173,
                    175,178,182,188
                }),

                new ViolinChartModel("Handball", new List<double>
                {
                    155,160,165,168,169,
                    170,171,172,172,173,
                    173,174,174,175,175,
                    176,176,177,178,178,
                    180,182,184,188
                }),

                new ViolinChartModel("Volleyball", new List<double>
                {
                    155,165,170,175,178,
                    180,182,183,184,184,
                    185,185,186,186,186,
                    187,187,188,188,188,
                    189,190,190,192,194,
                    196,198,202,205
                })
            };
        }

        /// <summary>
        /// Releases resources and performs cleanup operations.
        /// </summary>
        public void Dispose()
        {
            DataSets?.Clear();
        }
    }
}