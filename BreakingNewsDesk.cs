namespace NewsHub
{
    // Represents a breaking news desk that can publish articles with high priority
    public class BreakingNewsDesk : Publisher
    {
        public BreakingNewsDesk(string name) : base(name)
        {
        }

        protected override bool CanPublish(Article article)
            => article.Priority >= Priority.High;
    }
}