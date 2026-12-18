namespace syncfusion.kanbandemos.wpf
{
    using System.Collections.Generic;
    using System.Windows;
    using System.Windows.Controls;
    using Microsoft.Xaml.Behaviors;
    using Syncfusion.UI.Xaml.Kanban;

    /// <summary>
    /// Provides behavior logic for the <see cref="SearchingAndFiltering"/> sample.
    /// This behavior applies the search text and the priority and status filters to the Kanban board.
    /// </summary>
    public class SearchingAndFilteringBehavior : Behavior<SearchingAndFiltering>
    {
        #region Fields

        /// <summary>
        /// The value of the combo box items that represents no filtering.
        /// </summary>
        private const string NoFilterValue = "None";

        /// <summary>
        /// Holds a reference to the <see cref="SfKanban"/> control.
        /// </summary>
        private SfKanban kanban;

        /// <summary>
        /// Holds the priority combo box.
        /// </summary>
        private ComboBox priorityComboBox;

        /// <summary>
        /// Holds the status combo box.
        /// </summary>
        private ComboBox statusComboBox;

        /// <summary>
        /// Holds the search text box.
        /// </summary>
        private TextBox searchTextBox;

        /// <summary>
        /// Holds the reset button.
        /// </summary>
        private Button resetButton;

        /// <summary>
        /// Indicates whether the filters are being reset, to avoid applying them for every combo box change.
        /// </summary>
        private bool isResetting;

        /// <summary>
        /// Indicates whether the one-time initialization of the sample is completed.
        /// The Loaded event is raised again when the theme is changed, so the initialization must not be repeated.
        /// </summary>
        private bool isInitialized;

        #endregion

        #region Override methods

        /// <summary>
        /// Invoked when behavior is attached to a view.
        /// </summary>
        protected override void OnAttached()
        {
            base.OnAttached();
            this.AssociatedObject.Loaded += this.OnAssociatedObjectLoaded;
        }

        /// <summary>
        /// Invoked when behavior is detached from a view.
        /// </summary>
        protected override void OnDetaching()
        {
            if (this.AssociatedObject != null)
            {
                this.AssociatedObject.Loaded -= this.OnAssociatedObjectLoaded;
            }

            this.UnWireEvents();
            base.OnDetaching();
        }

        #endregion

        #region Event handlers

        /// <summary>
        /// Handles the Loaded event of the AssociatedObject control.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void OnAssociatedObjectLoaded(object sender, RoutedEventArgs e)
        {
            this.UnWireEvents();

            this.kanban = this.AssociatedObject.kanban;
            this.priorityComboBox = this.AssociatedObject.priorityComboBox;
            this.statusComboBox = this.AssociatedObject.statusComboBox;
            this.searchTextBox = this.AssociatedObject.searchTextBox;
            this.resetButton = this.AssociatedObject.resetButton;

            if (this.kanban == null)
            {
                return;
            }

            if (!this.isInitialized)
            {
                this.kanban.SearchFields = new List<string> { "Title", "Description", "Tags" };
                this.isInitialized = true;
            }

            this.WireEvents();
        }

        /// <summary>
        /// Handles the selection changed event of the priority and status combo boxes.
        /// </summary>
        /// <param name="sender">The object.</param>
        /// <param name="e">The <see cref="SelectionChangedEventArgs"/> instance containing the event data.</param>
        private void OnFilterSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!this.isResetting && this.kanban != null)
            {
                this.ApplyFilters();
            }
        }

        /// <summary>
        /// Handles the text changed event of the search text box.
        /// </summary>
        /// <param name="sender">The object.</param>
        /// <param name="e">The <see cref="TextChangedEventArgs"/> instance containing the event data.</param>
        private void OnSearchTextChanged(object sender, TextChangedEventArgs e)
        {
            if (this.kanban != null)
            {
                this.kanban.SearchText = this.searchTextBox.Text;
            }
        }

        /// <summary>
        /// Handles the click event of the reset button, to clear the filters and the search text.
        /// </summary>
        /// <param name="sender">The object.</param>
        /// <param name="e">The <see cref="RoutedEventArgs"/> instance containing the event data.</param>
        private void OnResetButtonClicked(object sender, RoutedEventArgs e)
        {
            if (this.kanban == null)
            {
                return;
            }

            this.isResetting = true;
            this.priorityComboBox.SelectedIndex = 0;
            this.statusComboBox.SelectedIndex = 0;
            this.searchTextBox.Text = string.Empty;
            this.isResetting = false;

            this.kanban.ClearFilters();
            this.kanban.ClearSearch();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Rebuilds the kanban filter criteria from the selected priority and status.
        /// </summary>
        private void ApplyFilters()
        {
            this.kanban.ClearFilters();

            string priority = this.priorityComboBox.SelectedItem as string;
            if (!string.IsNullOrEmpty(priority) && priority != NoFilterValue)
            {
                this.kanban.Filters.Add(new KanbanFilterCriteria { Field = "ColorKey", Value = priority, Match = KanbanFilterMatch.Equals });
            }

            string status = this.statusComboBox.SelectedItem as string;
            if (!string.IsNullOrEmpty(status) && status != NoFilterValue)
            {
                this.kanban.Filters.Add(new KanbanFilterCriteria { Field = "Category", Value = status, Match = KanbanFilterMatch.Equals });
            }
        }

        /// <summary>
        /// Method to wire the events.
        /// </summary>
        private void WireEvents()
        {
            if (this.priorityComboBox != null)
            {
                this.priorityComboBox.SelectionChanged += this.OnFilterSelectionChanged;
            }

            if (this.statusComboBox != null)
            {
                this.statusComboBox.SelectionChanged += this.OnFilterSelectionChanged;
            }

            if (this.searchTextBox != null)
            {
                this.searchTextBox.TextChanged += this.OnSearchTextChanged;
            }

            if (this.resetButton != null)
            {
                this.resetButton.Click += this.OnResetButtonClicked;
            }
        }

        /// <summary>
        /// Method to unwire the events.
        /// </summary>
        private void UnWireEvents()
        {
            if (this.priorityComboBox != null)
            {
                this.priorityComboBox.SelectionChanged -= this.OnFilterSelectionChanged;
            }

            if (this.statusComboBox != null)
            {
                this.statusComboBox.SelectionChanged -= this.OnFilterSelectionChanged;
            }

            if (this.searchTextBox != null)
            {
                this.searchTextBox.TextChanged -= this.OnSearchTextChanged;
            }

            if (this.resetButton != null)
            {
                this.resetButton.Click -= this.OnResetButtonClicked;
            }
        }

        #endregion
    }
}
