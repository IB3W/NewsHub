# NewsHub

## Design decisions

### Article: record
- An article does not change after it is created. It only holds data.
- A record gives me a ready ToString and matches articles by their values.
- I did not use a struct because articles are saved in many places, and a struct gets copied each time.
- PublishedAt is set when the article is created, because it is published right after.
- Title and Author cannot be empty. If they are, an ArgumentException is thrown.

## Questions

### 1. Why use an event instead of a public delegate field?
A public delegate field is not a good choice in our case, because any code outside
the class could change it or delete all the subscribers, and that is not practical.
With an event, code outside the class can only add or remove a subscriber (+= and -=).
Only the publisher itself can raise the event.
In NewsHub, ArticlePublished is an event, so Program can only subscribe,
and Publisher raises it inside OnArticlePublished.

### 2. Why use ?.Invoke?
If there are no subscribers, the event is null.
To avoid a NullReferenceException in that case, I used ?.Invoke,
which means: if it is null, do nothing and continue.
Later, when I added failure isolation, I changed it to `if (handlers == null) return;`,
which does the same check in a different way.

### 3. What does a multicast delegate return?
A multicast delegate calls all its methods in order,
but if they return a value, it only returns the value of the last one.
The other results are lost.
For example, if the first hook returns false (fake news) and the last one returns true,
the result is true and the fake article gets published.
In NewsHub, PrePublishHook returns bool, so in RunHooks I use GetInvocationList
to call the hooks one by one, and I stop at the first false.

### 4. Where can a memory leak happen with events?
When a subscriber uses +=, the publisher keeps a reference to it.
If we never remove it with -=, the Garbage Collector cannot delete the subscriber
while the publisher is still alive, so it keeps taking memory for nothing.
To prevent this in NewsHub, Subscriber has Unsubscribe, which uses -=.
That is why I subscribed with a named method (OnArticlePublished) and not an inline lambda,
because an inline lambda cannot be removed later.

### 5. What does the compiler generate for yield?
When a method uses yield return, the compiler turns it into a hidden class
that implements IEnumerator. It works like a state machine that remembers where it stopped.
Each time foreach calls MoveNext(), the code continues from where it stopped
until the next yield return, then pauses again.
So the work is deferred: nothing runs until foreach asks for the next item.
In NewsHub, NewestFirst, ByCategory and Pages use yield.
I also wrote ArchiveEnumerator by hand, which looks like what the compiler generates:
an index that remembers the position, MoveNext and Current.

### 6. What happens if you use a HashSet without overriding GetHashCode?
GetHashCode decides where the object is stored, and Equals compares objects in that place.
If I only override Equals, two equal objects can go to different places,
so they are never compared and the duplicate is added.
In NewsHub, I overrode both in Publisher by Name,
so a second new NewsAgency("Al Jazeera") is rejected.