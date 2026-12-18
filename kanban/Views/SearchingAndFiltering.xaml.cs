namespace syncfusion.kanbandemos.wpf
{
    using syncfusion.demoscommon.wpf;

    /// <summary>
    /// Interaction logic for SearchingAndFiltering.xaml
    /// </summary>
    public partial class SearchingAndFiltering : DemoControl
    {
        #region Properties

        /// <summary>
        /// Gets or sets the instance of <see cref="SearchingAndFilteringViewModel"/> that serves as the data context for this view.
        /// </summary>
        public SearchingAndFilteringViewModel ViewModel { get; set; }

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchingAndFiltering"/> class.
        /// </summary>
        /// <param name="themename">The name of the theme.</param>
        public SearchingAndFiltering(string themename) : base(themename)
        {
            this.InitializeComponent();
            this.ViewModel = this.DataContext as SearchingAndFilteringViewModel;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Dispose all the allocated resources.
        /// </summary>
        /// <param name="disposing">A boolean value indicating whether to release managed resources.</param>
        protected override void Dispose(bool disposing)
        {
            if (this.kanban != null)
            {
                this.kanban.Dispose();
                this.kanban = null;
            }

            base.Dispose(disposing);
        }

        #endregion
    }
}
