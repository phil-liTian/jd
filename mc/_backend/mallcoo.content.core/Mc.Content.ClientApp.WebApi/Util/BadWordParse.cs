using System.Collections;
using System.Collections.Specialized;
using System.Text;

namespace Mc.Content.ClientApp.WebApi.Util
{
    public class BadWordParse
    {
        private HashSet<string> hash = new HashSet<string>();

        private byte[] fastCheck = new byte[65535];

        private BitArray charCheck = new BitArray(65535);

        private int maxWordLength;

        private int minWordLength = int.MaxValue;

        private bool _isHave;

        private string _replaceString = "*";

        private string _splitString = "|";

        private string _newWord;

        private string _badWordFilePath;

        public bool IsHave => _isHave;

        public string ReplaceString
        {
            set
            {
                _replaceString = value;
            }
        }

        public string SplitString
        {
            set
            {
                _splitString = value;
            }
        }

        public string NewWord => _newWord;

        public string BadWordFilePath
        {
            get
            {
                return _badWordFilePath;
            }
            set
            {
                _badWordFilePath = value;
            }
        }

        public BadWordParse(string filePath, string splitString = "|")
        {
            _badWordFilePath = filePath;
            string text = string.Empty;
            if (File.Exists(_badWordFilePath))
            {
                StreamReader streamReader = new StreamReader(_badWordFilePath, Encoding.UTF8);
                text = streamReader.ReadToEnd();
                streamReader.Close();
                streamReader.Dispose();
            }

            string[] array = text.Split(splitString.ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
            foreach (string text2 in array)
            {
                maxWordLength = Math.Max(maxWordLength, text2.Length);
                minWordLength = Math.Min(minWordLength, text2.Length);
                for (int j = 0; j < 7 && j < text2.Length; j++)
                {
                    fastCheck[(uint)text2[j]] |= (byte)(1 << j);
                }

                for (int k = 7; k < text2.Length; k++)
                {
                    fastCheck[(uint)text2[k]] |= 128;
                }

                if (text2.Length == 1)
                {
                    charCheck[text2[0]] = true;
                }
                else
                {
                    hash.Add(text2);
                }
            }
        }

        public bool HasBadWord(string text)
        {
            for (int i = 0; i < text.Length; i++)
            {
                if ((fastCheck[(uint)text[i]] & 1) == 0)
                {
                    while (i < text.Length - 1 && (fastCheck[(uint)text[++i]] & 1) == 0)
                    {
                    }
                }

                if (minWordLength == 1 && charCheck[text[i]])
                {
                    return true;
                }

                for (int j = 1; j <= Math.Min(maxWordLength, text.Length - i - 1) && (fastCheck[(uint)text[i + j]] & (1 << Math.Min(j, 7))) != 0; j++)
                {
                    if (j + 1 >= minWordLength)
                    {
                        string item = text.Substring(i, j + 1);
                        if (hash.Contains(item))
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        public string ReplaceBadWord(string text)
        {
            int num = 0;
            for (num = 0; num < text.Length; num++)
            {
                if ((fastCheck[(uint)text[num]] & 1) == 0)
                {
                    while (num < text.Length - 1 && (fastCheck[(uint)text[++num]] & 1) == 0)
                    {
                    }
                }

                if (minWordLength == 1 && charCheck[text[num]])
                {
                    _isHave = true;
                    text = text.Replace(text[num], _replaceString[0]);
                    continue;
                }

                for (int i = 1; i <= Math.Min(maxWordLength, text.Length - num - 1) && (fastCheck[(uint)text[num + i]] & (1 << Math.Min(i, 7))) != 0; i++)
                {
                    if (i + 1 >= minWordLength)
                    {
                        string text2 = text.Substring(num, i + 1);
                        if (hash.Contains(text2))
                        {
                            _isHave = true;
                            char paddingChar = _replaceString[0];
                            string newValue = _replaceString.PadRight(i + 1, paddingChar);
                            text = text.Replace(text2, newValue);
                            num += i;
                            break;
                        }
                    }
                }
            }

            _newWord = text;
            return text;
        }
    }
}
