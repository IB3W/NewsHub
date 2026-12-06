namespace NewsHub
{
    // Base class with shared logic: filter, format, history, subscriptions
    public abstract class Subscriber : ISubscriber
    {
        private readonly HashSet<Publisher> _publishers = new();

        public string Name { get; }
        public Predicate<Article> Filter { get; }
        public Func<Article, string> Formatter { get; }
        public BoundedHistory<string> History { get; } = new(5);

        protected Subscriber(string name, Predicate<Article> filter, Func<Article, string> formatter)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);
            Name = name;
            Filter = filter;
            Formatter = formatter;
     
        }
        public void Subscribe(Publisher publisher)
        {
            if (!_publishers.Add(publisher))
            {
                Console.WriteLine($"[{Name}] already subscribed to {publisher.Name}");
                return;
            }
            publisher.ArticlePublished += OnArticlePublished;
        }

        public void Unsubscribe(Publisher publisher)
        {
            if (_publishers.Remove(publisher))
                publisher.ArticlePublished -= OnArticlePublished;
        }

        private void OnArticlePublished(object? sender, ArticlePublishedEventArgs e)
        {
            if (!Filter(e.Article))
                return;

            string message = Formatter(e.Article);
            Deliver(message);
            History.Add(message);
        }

        protected abstract void Deliver(string message);
    }
}