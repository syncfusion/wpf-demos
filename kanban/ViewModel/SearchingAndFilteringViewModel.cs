namespace syncfusion.kanbandemos.wpf
{
    using System;
    using System.Collections.ObjectModel;
    using System.ComponentModel;
    using Syncfusion.UI.Xaml.Kanban;

    /// <summary>
    /// Represents a ViewModel that manages the task details and the filter options for the Searching and Filtering sample.
    /// </summary>
    public class SearchingAndFilteringViewModel : INotifyPropertyChanged
    {
        #region Fields

        /// <summary>
        /// Stores the collection of <see cref="KanbanModel"/> objects.
        /// </summary>
        private ObservableCollection<KanbanModel> taskDetails;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchingAndFilteringViewModel"/> class.
        /// </summary>
        public SearchingAndFilteringViewModel()
        {
            this.TaskDetails = this.GetTaskDetails();
            this.PriorityOptions = new ObservableCollection<string> { "None", "Low", "Normal", "High" };
            this.StatusOptions = new ObservableCollection<string> { "None", "To Do", "In Progress", "Testing", "Done" };
        }

        #endregion

        #region Events

        /// <summary>
        /// Occurs when a property value changes.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the collection of <see cref="KanbanModel"/> objects representing tasks in various stages.
        /// </summary>
        public ObservableCollection<KanbanModel> TaskDetails
        {
            get
            {
                return this.taskDetails;
            }

            set
            {
                this.taskDetails = value;
                this.OnPropertyChanged(nameof(this.TaskDetails));
            }
        }

        /// <summary>
        /// Gets or sets the priority options available for filtering.
        /// </summary>
        public ObservableCollection<string> PriorityOptions { get; set; }

        /// <summary>
        /// Gets or sets the status options available for filtering.
        /// </summary>
        public ObservableCollection<string> StatusOptions { get; set; }

        #endregion

        #region Private methods

        /// <summary>
        /// Method to get the kanban model collections.
        /// </summary>
        /// <returns>The kanban model collections.</returns>
        private ObservableCollection<KanbanModel> GetTaskDetails()
        {
            var taskDetails = new ObservableCollection<KanbanModel>();

            KanbanModel task = new KanbanModel();
            task.Title = "Login page crash";
            task.ID = "1";
            task.Assignee = "Andrew Fuller";
            task.Description = "Fix the crash that occurs when the login page is opened in offline mode.";
            task.Category = "Done";
            task.ColorKey = "High";
            task.Tags = new string[] { "Bug Fixing" };
            task.ImageURL = new Uri(@"syncfusion.demoscommon.wpf;component/Assets/People/People_Circle31.png", UriKind.RelativeOrAbsolute);
            taskDetails.Add(task);

            task = new KanbanModel();
            task.Title = "Search box validation";
            task.ID = "2";
            task.Assignee = "Janet Leverling";
            task.Description = "Validate the search box input and trim the extra spaces before searching.";
            task.Category = "Testing";
            task.ColorKey = "Normal";
            task.Tags = new string[] { "Validation", "Search" };
            task.ImageURL = new Uri(@"syncfusion.demoscommon.wpf;component/Assets/People/People_Circle17.png", UriKind.RelativeOrAbsolute);
            taskDetails.Add(task);

            task = new KanbanModel();
            task.Title = "Filter panel design";
            task.ID = "3";
            task.Assignee = "Laura Callahan";
            task.Description = "Design the filter panel with priority and status options.";
            task.Category = "In Progress";
            task.ColorKey = "Normal";
            task.Tags = new string[] { "Design", "Filter" };
            task.ImageURL = new Uri(@"syncfusion.demoscommon.wpf;component/Assets/People/People_Circle13.png", UriKind.RelativeOrAbsolute);
            taskDetails.Add(task);

            task = new KanbanModel();
            task.Title = "Card tooltip";
            task.ID = "4";
            task.Assignee = "Margaret Hamilt";
            task.Description = "Show the card details in a tooltip when hovering over a card.";
            task.Category = "In Progress";
            task.ColorKey = "Low";
            task.Tags = new string[] { "Enhancement" };
            task.ImageURL = new Uri(@"syncfusion.demoscommon.wpf;component/Assets/People/People_Circle9.png", UriKind.RelativeOrAbsolute);
            taskDetails.Add(task);

            task = new KanbanModel();
            task.Title = "Search suggestions";
            task.ID = "5";
            task.Assignee = "Michael Smith";
            task.Description = "Provide search suggestions based on the previously searched text.";
            task.Category = "To Do";
            task.ColorKey = "High";
            task.Tags = new string[] { "Search", "New Feature" };
            task.ImageURL = new Uri(@"syncfusion.demoscommon.wpf;component/Assets/People/People_Circle35.png", UriKind.RelativeOrAbsolute);
            taskDetails.Add(task);

            task = new KanbanModel();
            task.Title = "Priority filter issue";
            task.ID = "6";
            task.Assignee = "Andrew Fuller";
            task.Description = "Fix the priority filter not showing the High priority cards.";
            task.Category = "Done";
            task.ColorKey = "High";
            task.Tags = new string[] { "Bug Fixing", "Filter" };
            task.ImageURL = new Uri(@"syncfusion.demoscommon.wpf;component/Assets/People/People_Circle31.png", UriKind.RelativeOrAbsolute);
            taskDetails.Add(task);

            task = new KanbanModel();
            task.Title = "Search by title";
            task.ID = "7";
            task.Assignee = "Janet Leverling";
            task.Description = "Test the search by title with partial and case-insensitive text.";
            task.Category = "Testing";
            task.ColorKey = "Normal";
            task.Tags = new string[] { "Testing", "Search" };
            task.ImageURL = new Uri(@"syncfusion.demoscommon.wpf;component/Assets/People/People_Circle17.png", UriKind.RelativeOrAbsolute);
            taskDetails.Add(task);

            task = new KanbanModel();
            task.Title = "Status filter testing";
            task.ID = "8";
            task.Assignee = "Laura Callahan";
            task.Description = "Verify that the status filter shows only the cards of the selected column.";
            task.Category = "Testing";
            task.ColorKey = "Low";
            task.Tags = new string[] { "Testing", "Filter" };
            task.ImageURL = new Uri(@"syncfusion.demoscommon.wpf;component/Assets/People/People_Circle13.png", UriKind.RelativeOrAbsolute);
            taskDetails.Add(task);

            task = new KanbanModel();
            task.Title = "Export board report";
            task.ID = "9";
            task.Assignee = "Margaret Hamilt";
            task.Description = "Export the board tasks to an Excel report.";
            task.Category = "In Progress";
            task.ColorKey = "Low";
            task.Tags = new string[] { "Export" };
            task.ImageURL = new Uri(@"syncfusion.demoscommon.wpf;component/Assets/People/People_Circle9.png", UriKind.RelativeOrAbsolute);
            taskDetails.Add(task);

            task = new KanbanModel();
            task.Title = "User permissions";
            task.ID = "10";
            task.Assignee = "Michael Smith";
            task.Description = "Restrict the card editing based on the user role.";
            task.Category = "To Do";
            task.ColorKey = "High";
            task.Tags = new string[] { "Security" };
            task.ImageURL = new Uri(@"syncfusion.demoscommon.wpf;component/Assets/People/People_Circle35.png", UriKind.RelativeOrAbsolute);
            taskDetails.Add(task);

            task = new KanbanModel();
            task.Title = "Dark theme support";
            task.ID = "11";
            task.Assignee = "Andrew Fuller";
            task.Description = "Update the card colors for the dark themes.";
            task.Category = "Done";
            task.ColorKey = "Normal";
            task.Tags = new string[] { "Theme", "Design" };
            task.ImageURL = new Uri(@"syncfusion.demoscommon.wpf;component/Assets/People/People_Circle31.png", UriKind.RelativeOrAbsolute);
            taskDetails.Add(task);

            task = new KanbanModel();
            task.Title = "Search result highlight";
            task.ID = "12";
            task.Assignee = "Janet Leverling";
            task.Description = "Highlight the matching text in the search results.";
            task.Category = "Done";
            task.ColorKey = "Normal";
            task.Tags = new string[] { "Search", "Enhancement" };
            task.ImageURL = new Uri(@"syncfusion.demoscommon.wpf;component/Assets/People/People_Circle17.png", UriKind.RelativeOrAbsolute);
            taskDetails.Add(task);

            task = new KanbanModel();
            task.Title = "Reset button behavior";
            task.ID = "13";
            task.Assignee = "Laura Callahan";
            task.Description = "Test that the Reset button clears both the filters and the search text.";
            task.Category = "Testing";
            task.ColorKey = "Low";
            task.Tags = new string[] { "Testing", "Filter" };
            task.ImageURL = new Uri(@"syncfusion.demoscommon.wpf;component/Assets/People/People_Circle13.png", UriKind.RelativeOrAbsolute);
            taskDetails.Add(task);

            task = new KanbanModel();
            task.Title = "Slow board loading";
            task.ID = "14";
            task.Assignee = "Margaret Hamilt";
            task.Description = "Improve the board loading time for large number of cards.";
            task.Category = "In Progress";
            task.ColorKey = "High";
            task.Tags = new string[] { "Performance", "Bug Fixing" };
            task.ImageURL = new Uri(@"syncfusion.demoscommon.wpf;component/Assets/People/People_Circle9.png", UriKind.RelativeOrAbsolute);
            taskDetails.Add(task);

            task = new KanbanModel();
            task.Title = "Email notifications";
            task.ID = "15";
            task.Assignee = "Michael Smith";
            task.Description = "Send an email notification when a card is assigned to a user.";
            task.Category = "To Do";
            task.ColorKey = "High";
            task.Tags = new string[] { "New Feature" };
            task.ImageURL = new Uri(@"syncfusion.demoscommon.wpf;component/Assets/People/People_Circle35.png", UriKind.RelativeOrAbsolute);
            taskDetails.Add(task);

            task = new KanbanModel();
            task.Title = "Keyboard navigation";
            task.ID = "16";
            task.Assignee = "Andrew Fuller";
            task.Description = "Support keyboard navigation between the cards and columns.";
            task.Category = "To Do";
            task.ColorKey = "Normal";
            task.Tags = new string[] { "Accessibility" };
            task.ImageURL = new Uri(@"syncfusion.demoscommon.wpf;component/Assets/People/People_Circle31.png", UriKind.RelativeOrAbsolute);
            taskDetails.Add(task);

            task = new KanbanModel();
            task.Title = "Localization support";
            task.ID = "17";
            task.Assignee = "Janet Leverling";
            task.Description = "Add localization support for the board header and column titles.";
            task.Category = "Done";
            task.ColorKey = "Low";
            task.Tags = new string[] { "Localization" };
            task.ImageURL = new Uri(@"syncfusion.demoscommon.wpf;component/Assets/People/People_Circle17.png", UriKind.RelativeOrAbsolute);
            taskDetails.Add(task);

            task = new KanbanModel();
            task.Title = "Combined filter testing";
            task.ID = "18";
            task.Assignee = "Laura Callahan";
            task.Description = "Test the search text together with the priority and status filters.";
            task.Category = "Testing";
            task.ColorKey = "Low";
            task.Tags = new string[] { "Testing", "Search", "Filter" };
            task.ImageURL = new Uri(@"syncfusion.demoscommon.wpf;component/Assets/People/People_Circle13.png", UriKind.RelativeOrAbsolute);
            taskDetails.Add(task);

            task = new KanbanModel();
            task.Title = "Memory leak in cards";
            task.ID = "19";
            task.Assignee = "Margaret Hamilt";
            task.Description = "Fix the memory leak when the cards are added and removed frequently.";
            task.Category = "In Progress";
            task.ColorKey = "High";
            task.Tags = new string[] { "Bug Fixing", "Performance" };
            task.ImageURL = new Uri(@"syncfusion.demoscommon.wpf;component/Assets/People/People_Circle9.png", UriKind.RelativeOrAbsolute);
            taskDetails.Add(task);

            task = new KanbanModel();
            task.Title = "Filter by assignee";
            task.ID = "20";
            task.Assignee = "Michael Smith";
            task.Description = "Add the assignee filter to show the cards of a particular user.";
            task.Category = "In Progress";
            task.ColorKey = "Normal";
            task.Tags = new string[] { "Filter", "New Feature" };
            task.ImageURL = new Uri(@"syncfusion.demoscommon.wpf;component/Assets/People/People_Circle35.png", UriKind.RelativeOrAbsolute);
            taskDetails.Add(task);

            task = new KanbanModel();
            task.Title = "Documentation update";
            task.ID = "21";
            task.Assignee = "Andrew Fuller";
            task.Description = "Update the help documentation with the search and filter details.";
            task.Category = "To Do";
            task.ColorKey = "Normal";
            task.Tags = new string[] { "Documentation" };
            task.ImageURL = new Uri(@"syncfusion.demoscommon.wpf;component/Assets/People/People_Circle31.png", UriKind.RelativeOrAbsolute);
            taskDetails.Add(task);

            task = new KanbanModel();
            task.Title = "Card color indicator";
            task.ID = "22";
            task.Assignee = "Janet Leverling";
            task.Description = "Use the priority colors for the card indicator.";
            task.Category = "Done";
            task.ColorKey = "Low";
            task.Tags = new string[] { "Design" };
            task.ImageURL = new Uri(@"syncfusion.demoscommon.wpf;component/Assets/People/People_Circle17.png", UriKind.RelativeOrAbsolute);
            taskDetails.Add(task);

            task = new KanbanModel();
            task.Title = "Search crash with empty column";
            task.ID = "23";
            task.Assignee = "Laura Callahan";
            task.Description = "Fix the crash while searching when a column has no matching cards.";
            task.Category = "Testing";
            task.ColorKey = "High";
            task.Tags = new string[] { "Bug Fixing", "Search" };
            task.ImageURL = new Uri(@"syncfusion.demoscommon.wpf;component/Assets/People/People_Circle13.png", UriKind.RelativeOrAbsolute);
            taskDetails.Add(task);

            task = new KanbanModel();
            task.Title = "Filter state persistence";
            task.ID = "24";
            task.Assignee = "Margaret Hamilt";
            task.Description = "Retain the filter selection when the board data is refreshed.";
            task.Category = "Testing";
            task.ColorKey = "High";
            task.Tags = new string[] { "Filter", "Bug Fixing" };
            task.ImageURL = new Uri(@"syncfusion.demoscommon.wpf;component/Assets/People/People_Circle9.png", UriKind.RelativeOrAbsolute);
            taskDetails.Add(task);

            task = new KanbanModel();
            task.Title = "Drag and drop restriction";
            task.ID = "25";
            task.Assignee = "Michael Smith";
            task.Description = "Restrict moving the cards to the invalid workflow stages.";
            task.Category = "In Progress";
            task.ColorKey = "Normal";
            task.Tags = new string[] { "Workflow" };
            task.ImageURL = new Uri(@"syncfusion.demoscommon.wpf;component/Assets/People/People_Circle35.png", UriKind.RelativeOrAbsolute);
            taskDetails.Add(task);

            task = new KanbanModel();
            task.Title = "Release notes";
            task.ID = "26";
            task.Assignee = "Andrew Fuller";
            task.Description = "Prepare the release notes for the upcoming release.";
            task.Category = "To Do";
            task.ColorKey = "Low";
            task.Tags = new string[] { "Documentation" };
            task.ImageURL = new Uri(@"syncfusion.demoscommon.wpf;component/Assets/People/People_Circle31.png", UriKind.RelativeOrAbsolute);
            taskDetails.Add(task);

            task = new KanbanModel();
            task.Title = "Unit tests for search";
            task.ID = "27";
            task.Assignee = "Janet Leverling";
            task.Description = "Add unit tests for the search and filter operations.";
            task.Category = "Done";
            task.ColorKey = "Low";
            task.Tags = new string[] { "Testing", "Search" };
            task.ImageURL = new Uri(@"syncfusion.demoscommon.wpf;component/Assets/People/People_Circle17.png", UriKind.RelativeOrAbsolute);
            taskDetails.Add(task);

            task = new KanbanModel();
            task.Title = "Tag search issue";
            task.ID = "28";
            task.Assignee = "Laura Callahan";
            task.Description = "Fix the search not matching the card tags.";
            task.Category = "Done";
            task.ColorKey = "High";
            task.Tags = new string[] { "Bug Fixing", "Search" };
            task.ImageURL = new Uri(@"syncfusion.demoscommon.wpf;component/Assets/People/People_Circle13.png", UriKind.RelativeOrAbsolute);
            taskDetails.Add(task);

            task = new KanbanModel();
            task.Title = "Responsive layout";
            task.ID = "29";
            task.Assignee = "Margaret Hamilt";
            task.Description = "Verify the board layout for different window sizes.";
            task.Category = "Testing";
            task.ColorKey = "Normal";
            task.Tags = new string[] { "Testing", "Design" };
            task.ImageURL = new Uri(@"syncfusion.demoscommon.wpf;component/Assets/People/People_Circle9.png", UriKind.RelativeOrAbsolute);
            taskDetails.Add(task);

            task = new KanbanModel();
            task.Title = "Sprint planning";
            task.ID = "30";
            task.Assignee = "Michael Smith";
            task.Description = "Plan the tasks for the next sprint with the team.";
            task.Category = "In Progress";
            task.ColorKey = "Normal";
            task.Tags = new string[] { "Planning" };
            task.ImageURL = new Uri(@"syncfusion.demoscommon.wpf;component/Assets/People/People_Circle35.png", UriKind.RelativeOrAbsolute);
            taskDetails.Add(task);

            return taskDetails;
        }

        /// <summary>
        /// Raises the <see cref="PropertyChanged"/> event.
        /// </summary>
        /// <param name="propertyName">The name of the property that changed.</param>
        private void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion
    }
}
