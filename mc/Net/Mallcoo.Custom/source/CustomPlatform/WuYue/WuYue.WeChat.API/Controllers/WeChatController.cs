using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using WuYue.WeChat.API.Filter;
using WuYue.WeChat.API.Util;
using WuYue.WeChat.ContractModel;
using WuYue.WeChat.Service;

namespace WuYue.WeChat.API.Controllers
{
    [RoutePrefix("wechat")]
    public class WeChatController : BaseAPIController
    {
        private static WeChatService wechatServive => new WeChatService();
        private static WeChatSubService wechatSubServive => new WeChatSubService();
        /// <summary>
        /// 公众号列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("allapplist")]
        [CheckPermission(PermissionList.WuYueWeChat_Basic)]
        public async Task<AppListResponse> GetAllAppList(WeChatRequest request)
        {
            switch (request.WeChatType)
            {
                case 1:
                    return await wechatSubServive.GetAllAppList(request);
                case 2:
                    return await wechatServive.GetAllAppList(request);
                default:
                    var dic1 = await wechatServive.GetAllAppDic(request);
                    var dic2 = await wechatSubServive.GetAllAppDic(request);
                    foreach (var item in dic2)
                    {
                        if (dic1.ContainsKey(item.Key))
                        {
                            dic1[item.Key].MallID = item.Value.MallID;
                            dic1[item.Key].MallName = item.Value.MallName;
                            dic1[item.Key].CancelCount += item.Value.CancelCount;
                            dic1[item.Key].FollowCount += item.Value.FollowCount;
                            dic1[item.Key].ReadCount += item.Value.ReadCount;
                            dic1[item.Key].WxCount += item.Value.WxCount;
                            dic1[item.Key].DisPathCount += item.Value.DisPathCount;
                            dic1[item.Key].TotalDisPathCount += item.Value.TotalDisPathCount;
                            dic1[item.Key].HeadLineCount += item.Value.HeadLineCount;
                            dic1[item.Key].NetFollowCount += item.Value.NetFollowCount;
                            dic1[item.Key].AvgCount += item.Value.AvgCount;
                        }
                        else
                        {
                            dic1.Add(item.Key, item.Value);
                        }
                    }
                    return new AppListResponse() { Data = dic1.Values };
            }
        }

    }
}