using NewsHub;

var agency = new NewsAgency("Al Jazeera");
var desk = new BreakingNewsDesk("ِAl Fajer");

agency.ArticlePublished += (sender, e) => Console.WriteLine($"   got: {e.Article.Title}");
desk.ArticlePublished += (sender, e) => Console.WriteLine($"   got: {e.Article.Title}");

var low = new Article("Weather update", "Ibraheem", Category.General, Priority.Low);
var breaking = new Article("Earthquake hits", "Omar", Category.General, Priority.Breaking);

agency.Publish(low);
agency.Publish(breaking);
desk.Publish(low);
desk.Publish(breaking);

var history = new BoundedHistory<string>(3);
history.Add("first");
history.Add("second");
history.Add("third");
history.Add("fourth");

foreach (var item in history)
    Console.WriteLine(item);