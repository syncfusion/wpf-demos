namespace syncfusion.kanbandemos.wpf
{
    using syncfusion.demoscommon.wpf;

    /// <summary>
    /// Interaction logic for Virtualization.xaml
    /// </summary>
    public partial class Virtualization : DemoControl
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Virtualization"/> class.
        /// </summary>
        /// <param name="themename">The name of the theme.</param>
        public Virtualization(string themename) : base(themename)
        {
            this.InitializeComponent();
        }

        /// <summary>
        /// Releases the resources used by the sample.
        /// </summary>
        /// <param name="disposing">True to release managed resources.</param>
        protected override void Dispose(bool disposing)
        {
            if (this.kanban != null)
            {
                this.kanban.Dispose();
                this.kanban = null;
            }

            base.Dispose(disposing);
        }
    }
}
