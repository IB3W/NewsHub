namespace NewsHub
{
    // Runs before an article is published and returns false to block it
    public delegate bool PrePublishHook(Article article);
}
