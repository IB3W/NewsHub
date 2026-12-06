namespace NewsHub
{
    // Delivers articles by SMS
    public class SmsSubscriber : Subscriber
    {
        public string Phone { get; }

        public SmsSubscriber(string name, string phone,
            Predicate<Article> filter, Func<Article, string> formatter)
            : base(name, filter, formatter)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(phone);
            Phone = phone;
        }

        protected override void Deliver(string message)
            => Console.WriteLine($"   [SMS to {Phone}] {message}");
    }
}