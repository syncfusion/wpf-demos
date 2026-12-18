namespace syncfusion.kanbandemos.wpf
{
    using System;
    using System.Collections.ObjectModel;
    using System.ComponentModel;
    using Syncfusion.UI.Xaml.Kanban;

    /// <summary>
    /// Represents a ViewModel that generates the large set of task details for the Virtualization sample.
    /// </summary>
    public class VirtualizationViewModel : INotifyPropertyChanged
    {
        #region Fields

        /// <summary>
        /// The total number of cards generated for the sample.
        /// </summary>
        private const int CardCount = 10000;

        private static readonly string[] Categories = { "To Do", "In Progress", "Testing", "Done" };

        private static readonly string[] Priorities = { "Low", "Normal", "High" };

        private static readonly string[] Actions =
        {
            "Fix", "Review", "Update", "Optimize", "Validate", "Document", "Migrate", "Automate"
        };

        private static readonly string[] Subjects =
        {
            "customer invoice export", "login session timeout", "order tracking dashboard", "payment gateway callback",
            "inventory sync job", "user role permissions", "email notification templates", "monthly sales report",
            "product catalog search", "shipping rate calculation", "audit log retention", "mobile checkout flow"
        };

        private static readonly string[] Details =
        {
            "Confirm the behavior with the product owner and update the acceptance criteria.",
            "Cover the change with regression tests before moving the card to review.",
            "Check the impact on existing customers and share the findings with the support team.",
            "Measure the response time before and after the change and record the results.",
            "Align the change with the latest design guidelines and security checklist."
        };

        private static readonly string[][] TagSets =
        {
            new[] { "Bug Fixing" },
            new[] { "Enhancement", "UI" },
            new[] { "New Feature" },
            new[] { "Performance", "Backend" },
            new[] { "Security" },
            new[] { "Documentation" },
            new[] { "Testing", "Automation" }
        };

        /// <summary>
        /// Stores the collection of <see cref="KanbanModel"/> objects.
        /// </summary>
        private ObservableCollection<KanbanModel> taskDetails;

        #endregion

        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="VirtualizationViewModel"/> class.
        /// </summary>
        public VirtualizationViewModel()
        {
            this.TaskDetails = this.GetTaskDetails();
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

        #endregion

        #region Private methods

        private static readonly string[] AvailableImages =
{
    "People_Circle0.png",
    "People_Circle1.png",
    "People_Circle2.png",
    "People_Circle3.png",
    "People_Circle4.png",
    "People_Circle5.png",
    "People_Circle6.png",
    "People_Circle7.png",
    "People_Circle8.png",
    "People_Circle9.png",
    "People_Circle10.png",
    "People_Circle11.png",
    "People_Circle12.png",
    "People_Circle13.png",
    "People_Circle14.png",
    "People_Circle15.png",
    "People_Circle16.png",
    "People_Circle17.png",
    "People_Circle18.png",
    "People_Circle19.png",
    "People_Circle20.png",
    "People_Circle21.png",
    "People_Circle22.png",
    "People_Circle23.png",
    "People_Circle24.png",
    "People_Circle25.png",
    "People_Circle26.png",
    "People_Circle27.png",
    "People_Circle28.png",
    "People_Circle29.png",
    "People_Circle31.png",
    "People_Circle32.png",
    "People_Circle33.png",
    "People_Circle34.png",
    "People_Circle35.png",
    "People_Circle36.png",
    "People_Circle37.png"
};

        /// <summary>
        /// Method to generate the kanban model collection with 10,000 cards.
        /// </summary>
        /// <returns>The kanban model collection.</returns>
        private ObservableCollection<KanbanModel> GetTaskDetails()
        {
            var tasks = new ObservableCollection<KanbanModel>();
            var random = new Random(2024);

            for (int i = 0; i < CardCount; i++)
            {
                string subject = Subjects[random.Next(Subjects.Length)];
                string action = Actions[random.Next(Actions.Length)];
                int imageIndex = random.Next(1, 36);

                if (imageIndex == 30)
                {
                    imageIndex = 29;
                }



                var task = new KanbanModel();
                task.ID = (1001 + i).ToString();
                task.Title = action + " " + subject;
                task.Description = action + " the " + subject + ". " + Details[random.Next(Details.Length)];
                task.Category = Categories[random.Next(Categories.Length)];
                task.ColorKey = Priorities[random.Next(Priorities.Length)];
                task.Tags = TagSets[random.Next(TagSets.Length)];
                task.ImageURL = new Uri(
    @"syncfusion.demoscommon.wpf;component/Assets/People/People_Circle"
    + imageIndex
    + ".png",
    UriKind.RelativeOrAbsolute);
                //task.ImageURL = new Uri(
                //    @"syncfusion.demoscommon.wpf;component/Assets/People/People_Circle" + random.Next(1, 36) + ".png",
                //    UriKind.RelativeOrAbsolute);
                tasks.Add(task);
            }

            return tasks;
        }

        /// <summary>
        /// Invokes the event when the value of a property has changed.
        /// </summary>
        /// <param name="propertyName">The name of the property that has changed.</param>
        private void OnPropertyChanged(string propertyName)
        {
            this.PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion
    }
}
