using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Wechat;
using Mallcoo.LiteApp.WechatEnity;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Job.Service
{
    public abstract class LiveInfoServiceBase : LiveGoodsServiceBase
    {
        //暂时不记录直播间查询的相关日志了
        protected SourceCodeUtil sourceUtil = new SourceCodeUtil(null);

        protected async Task<WxaGetLiveInfoResponse> GetLiveInfo(string appId, int start, int limit, string action = "", long roomId = 0)
        {
            var request = new WxaGetLiveInfoRequest()
            {
                access_token = await GetAccessToken(appId),
                start = start,
                limit = limit
            };
            if (!string.IsNullOrEmpty(action))
            {
                request.action = action;
            }
            if (roomId != 0)
            {
                request.room_id = roomId;
            }
            var result = await sourceUtil.GetLiveInfo(request, "JOB", appId);
            return result;
        }


    }
}
