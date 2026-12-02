using System;
using System.Collections.Generic;
using System.Text;

namespace PromptInvoker.Shared
{
    public sealed class AsyncValueIterator<T> : IAsyncEnumerable<T>, IAsyncEnumerator<T>
        where T : IConvertible
    {
        private readonly IAsyncEnumerator<string> _iterator;

        public AsyncValueIterator(IAsyncEnumerable<string> colletion)
        {
            ArgumentNullException.ThrowIfNull(colletion);
            _iterator = colletion.GetAsyncEnumerator();
        }

        public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken _) => this;

        public T Current => (T)Convert.ChangeType(_iterator.Current, typeof(T));

        public ValueTask<bool> MoveNextAsync() => _iterator.MoveNextAsync();

        public ValueTask DisposeAsync() => _iterator.DisposeAsync();
    }
}
