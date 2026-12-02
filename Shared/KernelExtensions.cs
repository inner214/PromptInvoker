using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Extensions.AI;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using Microsoft.SemanticKernel;

namespace PromptInvoker.Shared
{
    public static class KernelExtensions
    {
        private static readonly string CsvPromptTemplate = "Generate a comma-separated list of {0} items. Each item must be {1}." +
            $" If the request is ambiguous, unclear, or cannot be fulfilled, return an empty string.";

        public static async IAsyncEnumerable<T> GenerateMany<T>(this Kernel kernel,
            int count, string descriptor, ReasoningEffort effort = ReasoningEffort.Low) where T : IConvertible
        {
            ArgumentNullException.ThrowIfNull(kernel);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);
            ArgumentNullException.ThrowIfNullOrWhiteSpace(descriptor);

            string prompt = string.Format(CsvPromptTemplate, count, descriptor);
            OpenAIPromptExecutionSettings settings = new() { ReasoningEffort = effort.ToString() };

            FunctionResult result = await kernel.InvokePromptAsync(prompt, [with(settings)]);

            string[] values = Regex.Split(result.ToString(), ",");

            foreach (string value in values)
            {
                yield return (T)Convert.ChangeType(value.TrimStart(), typeof(T));
            }
        }

        public static IAsyncEnumerable<T> StreamMany<T>(this Kernel kernel,
            int count, string descriptor, ReasoningEffort effort = ReasoningEffort.Low) where T : IConvertible
        {
            ArgumentNullException.ThrowIfNull(kernel);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);
            ArgumentNullException.ThrowIfNullOrWhiteSpace(descriptor);

            string prompt = string.Format(CsvPromptTemplate, count, descriptor);
            OpenAIPromptExecutionSettings settings = new() { ReasoningEffort = effort.ToString() };

            IAsyncEnumerable<StreamingKernelContent> fragments = kernel.InvokePromptStreamingAsync(prompt, [with(settings)]);

            string pattern = @"(:|\[|\]|:|,|\.)";
            IAsyncEnumerable<string> tokens = fragments.Tokenize(pattern, x => x.TrimEnd('\r', '\n'));

            return new AsyncValueIterator<T>(new AsyncCsvIterator(tokens));
        }

        internal static async IAsyncEnumerable<string> Tokenize(this IAsyncEnumerable<StreamingKernelContent> fragments,
            string pattern, Func<string, string> transformer)
        {
            ArgumentNullException.ThrowIfNull(fragments);
            ArgumentNullException.ThrowIfNull(pattern);
            ArgumentNullException.ThrowIfNull(transformer);

            await foreach (StreamingKernelContent fragment in fragments)
            {
                string[] groups = Regex.Split(transformer(fragment.ToString()), pattern);

                foreach (string group in groups)
                {
                    if (string.IsNullOrEmpty(group))
                    {
                        continue;
                    }

                    yield return group;
                }
            }
        }
    }
}
