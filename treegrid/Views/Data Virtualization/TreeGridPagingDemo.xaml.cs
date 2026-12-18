#region Copyright Syncfusion Inc. 2001 - 2026
// Copyright Syncfusion Inc. 2001 - 2026. All rights reserved.
// Use of this code is subject to the terms of our license.
// A copy of the current license can be obtained at any time by e-mailing
// licensing@syncfusion.com. Any infringement will be prosecuted under
// applicable laws.
#endregion
using syncfusion.demoscommon.wpf;

namespace syncfusion.treegriddemos.wpf
{
    /// <summary>
    /// Interaction logic for TreeGridDataPagingDemo.xaml
    /// </summary>
    public partial class TreeGridPagingDemo : DemoControl
    {
        public TreeGridPagingDemo()
        {
            InitializeComponent();
        }

        protected override void Dispose(bool disposing)
        {
            this.Resources.Clear();

            if (this.treeGridArea != null)
                this.treeGridArea = null;

            if (this.textBlock1 != null)
                this.textBlock1 = null;
            
            if (this.textBlock2 != null)
                this.textBlock2 = null;

            if (this.textBlock3 != null)
                this.textBlock3 = null;

            if (this.textBlock4 != null)
                this.textBlock4 = null;

            if (this.treeGridViewTypeComboBox != null)
               this.treeGridViewTypeComboBox = null;

            if (this.orientationComboBox != null)
                this.orientationComboBox = null;

            if (this.pageSizeModeComboBox != null)
                this.pageSizeModeComboBox = null;

            if (this.pageSizeTextBox != null)
                this.pageSizeTextBox = null;

            if (this.expandButton != null)
               this.expandButton = null;

            if (this.collapseButton != null)
               this.collapseButton = null;

            base.Dispose(disposing);
        }
    }
}