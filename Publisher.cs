
namespace NewsHub
{
    public abstract class Publisher
    {
        // Name of the publisher
        public string Name { get; }
        public event EventHandler<ArticlePublishedEventArgs>? ArticlePublished;  
        protected Publisher(string name)                             
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(name);//throw exception if name is null or whitespace
            Name = name;
        }
        public bool Publish(Article article)
        {
            if (!CanPublish(article))
            {
                Console.WriteLine($"[{Name}] rejected: {article.Title}");
                return false;
            }

            Console.WriteLine($"[{Name}] published: {article.Title}");
            OnArticlePublished(new ArticlePublishedEventArgs(article));
            return true;
        }
        protected virtual bool CanPublish(Article article) => true;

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
                    Console.WriteLine($"[{Name}] a subscriber failed: {ex.Message}");
                }
            }
        }

        // Override Equals and GetHashCode to compare publishers by name so subscribers can subscribe to the same publisher only once
        public override bool Equals(object? obj)
            => obj is Publisher other && Name == other.Name;

        public override int GetHashCode() => Name.GetHashCode();



    }  
}      

    

