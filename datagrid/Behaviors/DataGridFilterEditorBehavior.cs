using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using Microsoft.Xaml.Behaviors;
using Syncfusion.Data.FilterEditor;
using Syncfusion.UI.Xaml.Grid;

namespace syncfusion.datagriddemos.wpf
{
    public class DataGridFilterEditorBehavior : Behavior<FilterEditorDemo>
    {
        protected override void OnAttached()
        {
            base.OnAttached();
            this.AssociatedObject.Loaded += AssociatedObject_Loaded;
        }

        private void AssociatedObject_Loaded(object sender, System.Windows.RoutedEventArgs e)
        {
            if(this.AssociatedObject.sfgrid.FilterEditor != null)
                this.AssociatedObject.sfgrid.FilterEditor.QueryFilterFields += FilterEditor_QueryFilterFields;
            this.AssociatedObject.showRecentFiltersCheckBox.IsChecked = true;
            this.AssociatedObject.showRecentFiltersCheckBox.Click += ShowRecentFiltersCheckBox_Click;
            if (this.AssociatedObject.sfgrid.FilterPanel != null)
                this.AssociatedObject.sfgrid.FilterPanel.ShowRecentFilters = true;
        }

        private void ShowRecentFiltersCheckBox_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            if(this.AssociatedObject.sfgrid.FilterPanel != null)
                this.AssociatedObject.sfgrid.FilterPanel.ShowRecentFilters = this.AssociatedObject.showRecentFiltersCheckBox.IsChecked ?? false;
        }

        private void FilterEditor_QueryFilterFields(object sender, Syncfusion.Data.FilterEditor.QueryFilterFieldsEventArgs e)
        {
            e.Fields.Remove(e.Fields["OrderID"]);
            e.Fields.Remove(e.Fields["CustomerID"]);
            e.Fields.Remove(e.Fields["ProductName"]);
            e.Fields.Remove(e.Fields["ShipCityID"]);
            e.Fields.Remove(e.Fields["IsShipped"]);

            FieldItem orderDetails = new FieldItem("Order Details");
            orderDetails.Children.Add(e.Fields["OrderID"]);
            orderDetails.Children.Add(e.Fields["CustomerID"]);
            orderDetails.Children.Add(e.Fields["ProductName"]);
            orderDetails.ForeColor = Colors.RoyalBlue;
            e.Fields.Add(orderDetails);

            FieldItem shipmentDetails = new FieldItem("Shipment Details");
            shipmentDetails.Children.Add(e.Fields["ShipCityID"]);
            shipmentDetails.Children.Add(e.Fields["IsShipped"]);
            e.Fields.Add(shipmentDetails);
            shipmentDetails.ForeColor = Colors.Orange;

            e.Fields["IsShipped"].Caption = "Shipped";

        }

        /// <summary>
        /// Detaching event from SfDataGrid.
        /// </summary>
        protected override void OnDetaching()
        {
            this.AssociatedObject.Loaded -= AssociatedObject_Loaded;
            this.AssociatedObject.sfgrid.FilterEditor.QueryFilterFields -= FilterEditor_QueryFilterFields;
        }
    }
}
