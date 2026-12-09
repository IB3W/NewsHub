using System.Collections;

namespace NewsHub
{
    // Represents an archive of articles with the ability to add, categorize, and undo the last addition.
    public class ArticleArchive
    {
        private readonly List<Article> _articles = new();
        private readonly Dictionary<Category, List<Article>> _byCategory = new();
        private readonly Stack<Article> _undo = new();
        private int _version;

        public int Count => _articles.Count;

        public void Add(Article article)
        {
            _articles.Add(article);

            if (!_byCategory.ContainsKey(article.Category))
                _byCategory[article.Category] = new List<Article>();
            _byCategory[article.Category].Add(article);

            _undo.Push(article);
            _version++;
        }

        public bool Undo()
        {
            if (_undo.Count == 0)
                return false;

            Article last = _undo.Pop();
            _articles.Remove(last);
            _byCategory[last.Category].Remove(last);
            _version++;
            return true;
        }
    }
}