using System;
using System.Collections.Generic;
using System.Text;

namespace PromptInvoker.Shared
{
    internal sealed class AsyncCsvIterator : IAsyncEnumerable<string>, IAsyncEnumerator<string>
    {
        private const string Comma = ",";

        private readonly IAsyncEnumerator<string> _iterator;
        private readonly StringBuilder _item = new();

        public AsyncCsvIterator(IAsyncEnumerable<string> collection)
        {
            ArgumentNullException.ThrowIfNull(collection);
            _iterator = collection.GetAsyncEnumerator();
        }

        public IAsyncEnumerator<string> GetAsyncEnumerator(CancellationToken _) => this;

        public string Current => _item.ToString().TrimStart();

        public async ValueTask<bool> MoveNextAsync()
        {
            _item.Clear();

            while (await _iterator.MoveNextAsync())
            {
                if (_iterator.Current.Equals(Comma))
                {
                    return true;
                }

                _item.Append(_iterator.Current);
            }

            return _item.Length != 0;
        }

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }
}
