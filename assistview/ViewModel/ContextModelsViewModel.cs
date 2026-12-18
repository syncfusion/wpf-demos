using Syncfusion.UI.Xaml.Chat;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;

namespace syncfusion.assistviewdemo.wpf.ViewModel
{
    /// <summary>
    /// View model for the Context, Telemetry and Model Selector sample. Replies come from a script, so the sample works
    /// without an AI service. Each reply fills <see cref="ContextUsage"/> and <see cref="ResponseMetrics"/> the way a
    /// real service would report them.
    /// </summary>
    internal class ContextModelsViewModel : INotifyPropertyChanged
    {
        private const string FallbackText =
            "This sample answers a fixed set of questions offline: \"What is a context window?\", " +
            "\"Why would I switch models?\" and \"What do the response details show?\". Send any text " +
            "to see the token counts and metrics update. In your app, fill `ContextUsage` and `TextMessage.Metrics` " +
            "from the usage numbers your AI service returns.";

        // Simulated service latency per model, so the Response details popup shows different timings.
        private static readonly Dictionary<string, int> LatencyMs = new Dictionary<string, int>
        {
            ["fast-mini"] = 400,
            ["balanced"] = 900,
            ["deep-reasoning"] = 1800,
        };

        private readonly ScriptedResponder responder;
        private Author bot;
        private bool showTypingIndicator;
        private ModelSelectorItem selectedModel;

        public ContextModelsViewModel()
        {
            CurrentUser = new Author { Name = "John" };
            Chats = new ObservableCollection<object>();
            this.promptSuggestions = new ObservableCollection<string>();
            this.PromptSuggestions = new ObservableCollection<string>(new string[] { "What is a context window?", "Why would I switch models?", "What do the response details show?" });

            Models = new ObservableCollection<ModelSelectorItem>
            {
                new ModelSelectorItem
                {
                    Id = "fast-mini", DisplayName = "Fast Mini", Description = "Quick answers, small context window.",
                    ContextWindowSize = 32000,
                },
                new ModelSelectorItem
                {
                    Id = "balanced", DisplayName = "Balanced", Description = "Good quality at moderate speed.",
                    ContextWindowSize = 128000,
                },
                new ModelSelectorItem
                {
                    Id = "deep-reasoning", DisplayName = "Deep Reasoning", Description = "Slower, thinks before answering.",
                    ContextWindowSize = 200000, IsReasoningSupported = true,
                },
                new ModelSelectorItem
                {
                    Id = "legacy", DisplayName = "Legacy", IsAvailable = false,
                    UnavailableReason = "Retired. Choose another model.",
                },
            };

            SelectedModel = Models[1];
            ContextUsage = new ContextUsage
            {
                ModelName = SelectedModel.DisplayName,
                ContextWindowSize = SelectedModel.ContextWindowSize,
            };

            responder = new ScriptedResponder(new Dictionary<string, string>
            {
                ["What is a context window?"] =
                    "The **context window** is the number of tokens a model can read in one request. It holds your prompt, " +
                    "the earlier messages and the reply.\n\n" +
                    "- When usage nears the limit, the indicator turns to a warning, then to a critical state.\n" +
                    "- A larger window keeps more history but costs more per request.\n\n" +
                    "Try **Add 10,000 tokens** to watch the indicator change.",
                ["Why would I switch models?"] =
                    "Models trade speed, depth and window size:\n\n" +
                    "- **Fast Mini** answers in about 0.4 s and has a 32k window.\n" +
                    "- **Balanced** is the default with a 128k window.\n" +
                    "- **Deep Reasoning** is slowest and supports reasoning.\n\n" +
                    "The switch applies to the next request only. Open the selector in the composer footer to try it.",
                ["What do the response details show?"] =
                    "Select the **Response details** chip under a reply. It lists the duration, the time to first token, " +
                    "the output speed, the token counts and the model that answered. Your app sets these values on " +
                    "`TextMessage.Metrics`.",
            }, FallbackText);
        }

        private Author currentUser;
        public Author CurrentUser
        {
            get
            {
                return this.currentUser;
            }
            set
            {
                this.currentUser = value;
                RaisePropertyChanged("CurrentUser");
            }
        }

        private ObservableCollection<object> chats;
        public ObservableCollection<object> Chats
        {
            get
            {
                return this.chats;
            }
            set
            {
                this.chats = value;
                RaisePropertyChanged("Messages");
            }
        }

        public bool ShowTypingIndicator
        {
            get
            {
                return this.showTypingIndicator;
            }
            set
            {
                this.showTypingIndicator = value;
                RaisePropertyChanged("ShowTypingIndicator");
            }
        }
        private IEnumerable<string> promptSuggestions;
        public IEnumerable<string> PromptSuggestions
        {
            get
            {
                return this.promptSuggestions;
            }
            set
            {
                this.promptSuggestions = value;
                RaisePropertyChanged("PromptSuggestions");
            }
        }

        /// <summary>The icon template of the assistant. XAML sets it after the constructor has run.</summary>
        public DataTemplate AIIcon { get; set; }

        public ObservableCollection<ModelSelectorItem> Models { get; }

        public ContextUsage ContextUsage { get; }

        public ModelSelectorItem SelectedModel
        {
            get => selectedModel;
            set => Set(ref selectedModel, value);
        }

        // The author of assistant messages. It is created on first use because AIIcon is set after the constructor.
        private Author Bot => bot ?? (bot = new Author { Name = "Bot", ContentTemplate = AIIcon });

        public async Task SendAsync(string prompt)
        {
            if (string.IsNullOrWhiteSpace(prompt))
            {
                return;
            }

            var model = SelectedModel;
            int latency = LatencyMs.TryGetValue(model?.Id ?? string.Empty, out var ms) ? ms : 600;

            ShowTypingIndicator = true;
            string text;
            try
            {
                text = await responder.RespondAsync(prompt, TimeSpan.FromMilliseconds(latency));
            }
            finally
            {
                ShowTypingIndicator = false;
            }

            long inputTokens = ScriptedResponder.EstimateTokens(prompt) + 40;
            long outputTokens = ScriptedResponder.EstimateTokens(text);
            long cached = (long)(inputTokens * 0.3);
            double generating = Math.Max(0.1, latency * 0.7 / 1000d);

            var metrics = new ResponseMetrics
            {
                Duration = TimeSpan.FromMilliseconds(latency),
                TimeToFirstToken = TimeSpan.FromMilliseconds(latency * 0.3),
                OutputTokensPerSecond = Math.Round(outputTokens / generating, 1),
                InputTokens = inputTokens,
                CachedInputTokens = cached,
                OutputTokens = outputTokens,
                ReasoningTokens = model != null && model.IsReasoningSupported ? outputTokens / 2 : (long?)null,
                IsUsageEstimated = true,
                ModelId = model?.DisplayName,
                CompletedAt = DateTimeOffset.Now,
            };

            ContextUsage.InputTokens += inputTokens;
            ContextUsage.CachedInputTokens += cached;
            ContextUsage.OutputTokens += outputTokens;
            ContextUsage.IsEstimated = true;

            Chats.Add(new TextMessage
            {
                Author = Bot,
                DateTime = DateTime.Now,
                Text = text,
                ModelId = model?.Id,
                Metrics = metrics,
            });
        }

        private void Set<T>(ref T field, T value, [CallerMemberName] string name = null)
        {
            if (!EqualityComparer<T>.Default.Equals(field, value))
            {
                field = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
            }
        }
        public event PropertyChangedEventHandler PropertyChanged;
        public void RaisePropertyChanged(string propName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propName));
            }
        }
    }


    /// <summary>
    /// Offline reply source for the sample. A prompt that matches a scripted question gets its scripted answer,
    /// and any other prompt gets the fallback text.
    /// </summary>
    internal sealed class ScriptedResponder
    {
        private readonly Dictionary<string, string> script;
        private readonly string fallback;

        public ScriptedResponder(Dictionary<string, string> script, string fallback)
        {
            this.script = script ?? throw new ArgumentNullException(nameof(script));
            this.fallback = fallback ?? throw new ArgumentNullException(nameof(fallback));
        }

        public async Task<string> RespondAsync(string prompt, TimeSpan delay)
        {
            await Task.Delay(delay);
            return script.TryGetValue(prompt ?? string.Empty, out var answer) ? answer : fallback;
        }

        /// <summary>Estimates a token count from the text length. Real services report exact counts.</summary>
        public static long EstimateTokens(string text)
        {
            return string.IsNullOrEmpty(text) ? 0 : Math.Max(1, text.Length / 4);
        }
    }
}
