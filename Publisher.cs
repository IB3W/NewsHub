
namespace NewsHub
{
    public abstract class Publisher
    {
        // Name of the publisher
        public string Name { get; }
        public event EventHandler<ArticlePublishedEventArgs>? ArticlePublished;
        private PrePublishHook? _hooks;
        // Log action to log messages, can be overridden by derived classes
        public Action<string> Log { get; set; } = Console.WriteLine;
        protected Publisher(string name)                             
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);//throw exception if name is null or whitespace
            Name = name;
        }
        public bool Publish(Article article)
        {
            if (!CanPublish(article))
            {
                Log($"[{Name}] rejected: {article.Title}");
                return false;
            }
            if (!RunHooks(article))
            {
                Log($"[{Name}] blocked by hook: {article.Title}");
                return false;
            }

            Log($"[{Name}] published: {article.Title}");
            OnArticlePublished(new ArticlePublishedEventArgs(article));
            return true;

        }
        // Add or remove prepublish hooks
        public void AddHook(PrePublishHook hook) => _hooks += hook;
        public void RemoveHook(PrePublishHook hook) => _hooks -= hook;

        protected virtual bool CanPublish(Article article) => true;
        // Run all prepublish hooks and return false if any of them return false
        private bool RunHooks(Article article)
        {
            if (_hooks == null)
                return true;

            foreach (PrePublishHook hook in _hooks.GetInvocationList())
            {
                if (!hook(article))
                    return false;
            }
            return true;
        }

        // Raise the ArticlePublished event and handle exceptions from subscribers
        protected virtual void OnArticlePublished(ArticlePublishedEventArgs e)
        {
            var handlers = ArticlePublished;
            if (handlers == null)
                return;

            foreach (EventHandler<ArticlePublishedEventArgs> handler in handlers.GetInvocationList())
            {
                try
                {
                    handler(this, e);
                }
                catch (Exception ex)
                {
                    Log($"[{Name}] a subscriber failed: {ex.Message}");
                }
            }
        }

        // Override Equals and GetHashCode to compare publishers by name so subscribers can subscribe to the same publisher only once
        public override bool Equals(object? obj)
            => obj is Publisher other && Name == other.Name;

        public override int GetHashCode() => Name.GetHashCode();



    }  
}      

    

