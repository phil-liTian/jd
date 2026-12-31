using Mallcoo.LiteApp.Enum;
using System.Text.RegularExpressions;

namespace Mallcoo.LiteApp.Job.Service
{
    public abstract class LiveGoodsServiceBase : BaseService
    {
        protected static string[] regexs = { "id%3D(\\d*)", "id%253D(\\d*)", "tid%3d(\\d*)", "tid%253D(\\d*)" };

        protected long AnalysisGoodsId(string url)
        {
            var result = "";
            foreach (var regex in regexs)
            {
                var resultId = MatchId(url, regex);
                if (!string.IsNullOrEmpty(resultId))
                {
                    result = resultId;
                    break;
                }
            }
            var resultlog = 0l;
            if (!long.TryParse(result, out resultlog)) return 0;
            return resultlog;
        }

        protected string MatchId(string str, string regex)
        {
            var match = new Regex(regex).Match(str);
            var result = match.Groups[1].Value;
            return result;
        }

        protected SystemType GetSytemType(string url)
        {
            if (url.Contains("shopping"))
            {
                return SystemType.Shopping;
            }
            else if (url.Contains("tuan"))
            {
                return SystemType.Tuan;
            }
            else
            {
                return SystemType.None;
            }
        }
    }
}
