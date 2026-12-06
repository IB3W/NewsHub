namespace NewsHub
{
    // Represents a subscriber that can subscribe to publishers and receive notifications when articles are published
    public interface ISubscriber
    {
        string Name { get; }
        void Subscribe(Publisher publisher);
        void Unsubscribe(Publisher publisher);
    }
}