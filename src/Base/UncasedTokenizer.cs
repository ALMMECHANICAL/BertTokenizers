using BERTTokenizers.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BERTTokenizers.Base
{
    public abstract class UncasedTokenizer : TokenizerBase
    {
        private static readonly string[] _sentenceSplitters = new string[] { " ", "   ", "\r\n" };
        private static readonly char[] _wordDelimiters = ".,;:\\/?!#$%()=+-*\"'–_`<>&^@{}[]|~'".ToArray();

        protected UncasedTokenizer(string vocabularyFilePath) : base(vocabularyFilePath)
        {
        }

        protected override IEnumerable<string> TokenizeSentence(string text)
        {
            return text.Split(_sentenceSplitters, StringSplitOptions.None)
                .SelectMany(o => o.SplitAndKeep(_wordDelimiters))
                .Select(o => o.ToLower());
        }
    }
}
