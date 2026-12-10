namespace NewsHub
{
    // Delivers articles by email
    public class EmailSubscriber : Subscriber
    {
        public string Email { get; }

        public EmailSubscriber(string name, string email,
            Predicate<Article> filter, Func<Article, string> formatter)
            : base(name, filter, formatter)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(email);
            Email = email;
        }

        protected override void Deliver(string message)
            => Console.WriteLine($"   [Email to {Email}] {message}");
    }
}