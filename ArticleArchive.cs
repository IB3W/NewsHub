using System.Collections;

namespace NewsHub
{
    // Represents an archive of articles with the ability to add, categorize, and undo the last addition.
    public class ArticleArchive : IEnumerable<Article>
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

        public IEnumerator<Article> GetEnumerator() => new ArchiveEnumerator(this);

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        // Enumerator for the ArticleArchive that checks for modifications during enumeration.
        private class ArchiveEnumerator : IEnumerator<Article>
        {
            private readonly ArticleArchive _archive;
            private readonly int _version;
            private int _index = -1;

            public ArchiveEnumerator(ArticleArchive archive)
            {
                _archive = archive;
                _version = archive._version;
            }

            public Article Current => _archive._articles[_index];

            object IEnumerator.Current => Current;

            public bool MoveNext()
            {
                if (_version != _archive._version)
                    throw new InvalidOperationException("Archive was modified during enumeration.");

                _index++;
                return _index < _archive._articles.Count;
            }

            public void Reset()
            {
                if (_version != _archive._version)
                    throw new InvalidOperationException("Archive was modified during enumeration.");
                _index = -1;
            }

            public void Dispose() { }
        }
    }
}