using Mc.PayCenter.Entity.Logs;
using Mc.PayCenter.Util;
using System.Text.RegularExpressions;

namespace Mc.PayCenter.Repository
{

    [DependencyIoc(typeof(CallBackLogRepository))]
    public class CallBackLogRepository : BaseRepositoryAsync<CallBackLog, string>
    {
        public async Task<string> GetNotifyAppId(string orderNo)
        {
            var appid = string.Empty;
            var filter = Filter.Eq(nameof(CallBackLog.OrderNo), orderNo);
            var result = await this.GetAsync(filter);
            if (result != null)
            {
                //<sub_appid><![CDATA[wx4b113214fdb36908]]></sub_appid>
                Regex regex = new Regex("<sub_appid><!\\[CDATA\\[(.*)\\]\\]></sub_appid>");
                var match = regex.Match(result.Notify);
                if (match.Success)
                {
                    appid = match.Groups[1].Value;
                }
            }
            return appid;
        }
    }
}
