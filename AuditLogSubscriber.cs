namespace NewsHub
{
    // Records every delivered article in an audit log
    public class AuditLogSubscriber : Subscriber
    {
        public AuditLogSubscriber(string name,
            Predicate<Article> filter, Func<Article, string> formatter)
            : base(name, filter, formatter)
        {
        }

        protected override void Deliver(string message)
            => Console.WriteLine($"   [Audit] {message}");
    }
}