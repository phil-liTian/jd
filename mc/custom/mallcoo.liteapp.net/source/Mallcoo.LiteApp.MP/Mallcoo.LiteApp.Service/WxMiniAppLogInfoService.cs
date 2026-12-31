using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.DataAccess;
using Mallcoo.LiteApp.DataAccess.lite;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Wechat;
using Mallcoo.LiteApp.WechatEnity;
using Microsoft.Extensions.DependencyInjection;

namespace Mallcoo.LiteApp.Service
{
    public class WxMiniAppLogInfoService
    {
        private WxMiniAppLogInfoRepository appLogInfoRep = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppLogInfoRepository>();
        private WxMiniAppRepository miniAppRep = GlobalAppContext.ServiceProvider.GetRequiredService<WxMiniAppRepository>();
        private SourceCodeUtil sourceUtil = new SourceCodeUtil(new LiteLogService());
        /// <summary>
        /// 按条件查询小程序列表
        /// </summary>
        /// <returns></returns>
        public async Task<Pager<WxMiniAppLogInfo>> GetWxMiniAppLogs(WxMiniAppLogInfo appLog, int pageSize, int pageIndex)
        {
            var result = await appLogInfoRep.GetWxMiniAppLogs(appLog, pageSize, pageIndex);
            return result;
        }

        public async Task<Tuple<List<UserLogSearchResponseItem>,int>> GetTimesLogs(long liteAppId, string date, string beginTime,
           string endTime, string openId, string wxNumber, int errorType, int level, string traceId,
            string filterMsg, int pageSize, int pageIndex)
        {
            var app = await miniAppRep.GetAsync(liteAppId);
            if (app == null)
            {
                throw new McException(Code.ApiReponseCode.WxaQueryUserLogFail, "小程序数据不存在");
            }
            var beginDateTimeValue = date + " " + beginTime;
            var beginDateTime = DateTime.MinValue;
            if (!DateTime.TryParse(beginDateTimeValue, out beginDateTime))
            {
                throw new McException(Code.ApiReponseCode.WxaQueryUserLogFail, "开始时间格式不对");
            }
            
            var endDateTimeValue = date + " " + endTime;
            var endDateTime = DateTime.MinValue;

            if (!DateTime.TryParse(endDateTimeValue, out endDateTime))
            {
                throw new McException(Code.ApiReponseCode.WxaQueryUserLogFail, "结束时间格式不对");
            }
            var id = wxNumber;
            if (string.IsNullOrEmpty(id))
            {
                id = openId;
            }

            var request = new WxaUserLogSearchRequest()
            {
                access_token = await TokenUtils.GetMiniToken(app.AppID),
                date = beginDateTime.ToString("yyyyMMdd"),
                begintime = Convert.ToInt64(Util.DateTimeToUnixtimeStamp(beginDateTime)),
                endtime = Convert.ToInt64(Util.DateTimeToUnixtimeStamp(endDateTime)),
                start = pageIndex <1 ? 0: pageIndex -1,
                limit = pageSize,
                traceId = traceId,
                //url ="",
                id = id,
                filterMsg = filterMsg,
                level = level
            };

            var i = 0;
            WxaUserLogSearchResponse response = null;
            while (i < 10)
            {
                response = await sourceUtil.WxaUserLogSearch(request);
                if (response.errcode == -1)
                {
                    i++;
                    continue;
                }
                else if (response.errcode != 0)
                {
                    throw new McException(Code.ApiReponseCode.AddDraftToTemplateFail, response.errmsg);
                }
                break;
            }

            if (response.data == null) return  new Tuple<List<UserLogSearchResponseItem>, int>(null, 0);
            return  new Tuple<List<UserLogSearchResponseItem>, int>(response.data.list, response.data.total);
        }
    }
}
