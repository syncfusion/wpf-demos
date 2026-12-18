#region Copyright Syncfusion Inc. 2001 - 2026
// Copyright Syncfusion Inc. 2001 - 2026. All rights reserved.
// Use of this code is subject to the terms of our license.
// A copy of the current license can be obtained at any time by e-mailing
// licensing@syncfusion.com. Any infringement will be prosecuted under
// applicable laws.
#endregion
using Microsoft.Xaml.Behaviors;
using Syncfusion.UI.Xaml.Controls.DataPager;
using Syncfusion.UI.Xaml.TreeGrid;
using Syncfusion.Windows.Shared;
using System.Windows;
using System.Windows.Controls;

namespace syncfusion.treegriddemos.wpf
{ 
    public class TreeGridPagingBehavior : Behavior<TreeGridPagingDemo>
    {
        protected override void OnAttached()
        {
            base.OnAttached();
            this.AssociatedObject.Loaded += AssociatedObject_Loaded;
        }

        private void AssociatedObject_Loaded(object sender, RoutedEventArgs e)
        {
            this.AssociatedObject.treeGridViewTypeComboBox.SelectionChanged += TreeGridViewTypeComboBox_SelectionChanged;
            this.AssociatedObject.expandButton.Click += ExpandButton_Click;
            this.AssociatedObject.collapseButton.Click += CollapseButton_Click;
            this.AssociatedObject.orientationComboBox.SelectionChanged += OrientationComboBox_SelectionChanged;
            this.AssociatedObject.pageSizeModeComboBox.SelectionChanged += PageSizeModeComboBox_SelectionChanged;
            ((IntegerTextBox)this.AssociatedObject.pageSizeTextBox).ValueChanged += PageSizeTextBox_TextChanged;

        }

        private void OrientationComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (this.AssociatedObject.orientationComboBox.SelectedItem is ComboBoxItem item)
            {
                switch (this.AssociatedObject.treeGridArea.Content)
                {
                    case SelfRelationalPagingView selfView:
                        ApplyOrientation(selfView.sfDataPager, item.Content.ToString());
                        break;
                    case NestedPagingView nestedView:
                        ApplyOrientation(nestedView.sfDataPager, item.Content.ToString());
                        break;
                }
            }
        }

        private void ApplyOrientation(SfDataPager pager, string orientation)
        {
            if (orientation.Equals("Horizontal"))
            {
                pager.Orientation = Orientation.Horizontal;
                Grid.SetRow(pager, 1);
                Grid.SetColumn(pager, 0);
            }
            else
            {
                pager.Orientation = Orientation.Vertical;
                Grid.SetRow(pager, 0);
                Grid.SetColumn(pager, 1);
            }
        }

        private void PageSizeModeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (this.AssociatedObject.pageSizeModeComboBox.SelectedItem is ComboBoxItem item)
            {
                var pageSizeMode = item.Content.ToString().Equals("Root") ? PageSizeMode.Root : PageSizeMode.All;
                switch (this.AssociatedObject.treeGridArea.Content)
                {
                    case SelfRelationalPagingView selfView:
                        selfView.treeGrid.PageSizeMode = pageSizeMode;
                        break;
                    case NestedPagingView nestedView:
                        nestedView.treeGrid.PageSizeMode = pageSizeMode;
                        break;
                }
            }
        }

        private void PageSizeTextBox_TextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var pageSize = ((IntegerTextBox)this.AssociatedObject.pageSizeTextBox).Value;

            if (!pageSize.HasValue)
                return;
            switch (this.AssociatedObject.treeGridArea.Content)
            {
                case SelfRelationalPagingView selfView:
                    selfView.sfDataPager.PageSize = (int)pageSize.Value;
                    break;

                case NestedPagingView nestedView:
                    nestedView.sfDataPager.PageSize = (int)pageSize.Value;
                    break;
            }
        }

        private void CollapseButton_Click(object sender, RoutedEventArgs e)
        {
            HandleExpandCollapse(false);
        }

        private void ExpandButton_Click(object sender, RoutedEventArgs e)
        {
            HandleExpandCollapse(true);
        }

        private void HandleExpandCollapse(bool expand)
        {
            switch (this.AssociatedObject.treeGridArea.Content)
            {
                case SelfRelationalPagingView selfView:
                    {
                        if (expand) selfView.treeGrid.ExpandAllNodes();
                        else selfView.treeGrid.CollapseAllNodes();
                        break;
                    }
                case NestedPagingView nestedView:
                    {
                        if (expand) nestedView.treeGrid.ExpandAllNodes();
                        else nestedView.treeGrid.CollapseAllNodes();
                        break;
                    }
            }
        }

        private void TreeGridViewTypeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (this.AssociatedObject.treeGridViewTypeComboBox.SelectedItem is ComboBoxItem item)
            {
                string content = item.Content.ToString();
                object view = null;
                if (content.Equals("Self Relational View") && !(this.AssociatedObject.treeGridArea.Content is SelfRelationalPagingView))
                    view = new SelfRelationalPagingView();
                else if (content.Equals("Nested Collection View") && !(this.AssociatedObject.treeGridArea.Content is NestedPagingView))
                    view = new NestedPagingView();

                this.AssociatedObject.treeGridArea.Content = view;
                SyncViewWithCurrentSettings(view);
            }
        }

        private void SyncViewWithCurrentSettings(object view)
        {
            switch (view)
            {
                case SelfRelationalPagingView selfView:
                    {
                        ApplyOrientation(selfView.sfDataPager, ((ComboBoxItem)this.AssociatedObject.orientationComboBox.SelectedItem).Content.ToString());
                        selfView.sfDataPager.PageSize = (int)((IntegerTextBox)this.AssociatedObject.pageSizeTextBox).Value; ;
                        selfView.treeGrid.PageSizeMode = ((ComboBoxItem)this.AssociatedObject.pageSizeModeComboBox.SelectedItem).Content.ToString() == "Root" ? PageSizeMode.Root : PageSizeMode.All;
                        break;
                    }

                case NestedPagingView nestedView:
                    {
                        ApplyOrientation(nestedView.sfDataPager, ((ComboBoxItem)this.AssociatedObject.orientationComboBox.SelectedItem).Content.ToString());
                        nestedView.sfDataPager.PageSize = (int)((IntegerTextBox)this.AssociatedObject.pageSizeTextBox).Value;
                        nestedView.treeGrid.PageSizeMode = ((ComboBoxItem)this.AssociatedObject.pageSizeModeComboBox.SelectedItem).Content.ToString() == "Root" ? PageSizeMode.Root : PageSizeMode.All;
                        break;
                    }
            }
        }

        protected override void OnDetaching()
        {
            base.OnDetaching();
            this.AssociatedObject.Loaded -= AssociatedObject_Loaded;
            this.AssociatedObject.treeGridViewTypeComboBox.SelectionChanged -= TreeGridViewTypeComboBox_SelectionChanged;
            this.AssociatedObject.expandButton.Click -= ExpandButton_Click;
            this.AssociatedObject.collapseButton.Click -= CollapseButton_Click;
            this.AssociatedObject.orientationComboBox.SelectionChanged -= OrientationComboBox_SelectionChanged;
            this.AssociatedObject.pageSizeModeComboBox.SelectionChanged -= PageSizeModeComboBox_SelectionChanged;
            ((IntegerTextBox)this.AssociatedObject.pageSizeTextBox).ValueChanged -= PageSizeTextBox_TextChanged;
        }
    }
}