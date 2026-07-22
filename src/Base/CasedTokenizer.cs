using BERTTokenizers.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BERTTokenizers.Base
{
    public abstract class CasedTokenizer : TokenizerBase
    {
        private static readonly string[] _sentenceDelimiters = new string[] { " ", "   ", "\r\n" };
        private static readonly char[] _wordDelimiters = ".,;:\\/?!#$%()=+-*\"'–_`<>&^@{}[]|~'".ToArray();

        protected CasedTokenizer(string vocabularyFilePath) : base(vocabularyFilePath) { }

        protected override IEnumerable<string> TokenizeSentence(string text)
        {
            return text.Split(_sentenceDelimiters, StringSplitOptions.None)
                .SelectMany(o => o.SplitAndKeep(_wordDelimiters));
        }
    }
}
