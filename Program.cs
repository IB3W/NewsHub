using NewsHub;

var agency = new NewsAgency("Al Jazeera");
var desk = new BreakingNewsDesk("Al Fajer");
// Set up a logger that writes to console and keeps a bounded history of the last 5 messages
var systemLog = new BoundedHistory<string>(5);
Action<string> logger = message =>
{
    Console.WriteLine(message);
    systemLog.Add(message);
};
agency.Log = logger;
desk.Log = logger;

// Archive keeps every published article
var archive = new ArticleArchive();
agency.ArticlePublished += (sender, e) => archive.Add(e.Article);
desk.ArticlePublished += (sender, e) => archive.Add(e.Article);
var email = new EmailSubscriber("Ibraheem", "ibraheem@mail.com",
    article => article.Category == Category.Sports,
    article => $"[{article.Category}] {article.Title}");

var sms = new SmsSubscriber("Omar", "0599123456",
    article => article.Priority >= Priority.High,
    article => $"URGENT: {article.Title}");

var audit = new AuditLogSubscriber("Audit",
    article => true,
    article => $"#{article.Id} {article.Title} by {article.Author}");

email.Subscribe(agency);
sms.Subscribe(agency);
sms.Subscribe(desk);
audit.Subscribe(agency);
audit.Subscribe(desk);
sms.Subscribe(agency);

var match = new Article("Atletico Madrid 5-6 Real Betis", "Ibraheem", Category.Sports, Priority.Normal);
var quake = new Article("Earthquake hits", "Omar", Category.General, Priority.Breaking);

agency.Publish(match);
desk.Publish(quake);

sms.Unsubscribe(desk);
desk.Publish(quake);

foreach (var line in audit.History)
    Console.WriteLine(line);

var copy = new NewsAgency("Al Jazeera");
email.Subscribe(copy);

var broken = new AuditLogSubscriber("Broken",
    article => true,
    article => throw new InvalidOperationException("formatter crashed"));

var tech = new NewsAgency("Tech Daily");
tech.Log = logger;
tech.ArticlePublished += (sender, e) => archive.Add(e.Article);
broken.Subscribe(tech);
audit.Subscribe(tech);

tech.Publish(new Article("New iPhone is here", "Ibraheem", Category.Technology, Priority.Normal));
email.GoOffline();
agency.Publish(new Article("Rob Run the new game reaches 2 million downloads", "Ibraheem", Category.Technology, Priority.Normal));
agency.Publish(new Article("Barcelona wins derby", "Ibraheem", Category.Sports, Priority.Normal));
email.GoOnline();
PrePublishHook noFake = article => !article.Title.Contains("fake", StringComparison.OrdinalIgnoreCase);
agency.AddHook(noFake);
agency.Publish(new Article("This is fake news", "Ibraheem", Category.General, Priority.Normal));

agency.RemoveHook(noFake);
agency.Publish(new Article("This is fake news", "Omar", Category.General, Priority.Normal));
// Display the system log
Console.WriteLine("--- System log (last 5) ---");
foreach (var entry in systemLog)
    Console.WriteLine(entry);

Console.WriteLine("--- Archive (hand-written enumerator) ---");
foreach (var article in archive)
    Console.WriteLine($"#{article.Id} {article.Title}");

Console.WriteLine("--- Newest first (yield) ---");
foreach (var article in archive.NewestFirst())
    Console.WriteLine($"#{article.Id} {article.Title}");

Console.WriteLine("--- Sports only (yield + Dictionary) ---");
foreach (var article in archive.ByCategory(Category.Sports))
    Console.WriteLine($"#{article.Id} {article.Title}");

Console.WriteLine("--- Pages of 3 (yield) ---");
int pageNumber = 1;
foreach (var page in archive.Pages(3))
{
    Console.WriteLine($"Page {pageNumber}:");
    foreach (var article in page)
        Console.WriteLine($"   #{article.Id} {article.Title}");
    pageNumber++;
}

Console.WriteLine("--- Undo (Stack) ---");
archive.Undo();
Console.WriteLine($"Count after undo: {archive.Count}");

Console.WriteLine("--- Modify during foreach ---");
try
{
    foreach (var article in archive)
        archive.Add(new Article("Sneaky article", "Ibraheem", Category.General, Priority.Low));
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Caught: {ex.Message}");
}