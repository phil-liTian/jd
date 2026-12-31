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
    [RoutePrefix("WeChatSourceChannel")]
    public class WeChatSourceChannelController : BaseAPIController
    {
        private static WeChatSourceChannelCountService wechatSourceChannelServive => new WeChatSourceChannelCountService();
        private static WeChatSourceChannelCountSubService wechatSourceChannelSubServive => new WeChatSourceChannelCountSubService();

        /// <summary>
        /// 图文列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("allsourcechannellist")]
        [CheckPermission(PermissionList.WuYueWeChat_Basic)]
        public async Task<WeChatSourceChanneListResponse> GetAllSourceChannelList(WeChatRequest request)
        {

            switch (request.WeChatType)
            {
                case 1:
                    return await wechatSourceChannelSubServive.GetAllSourceChanneList(request);
                case 2:
                    return await wechatSourceChannelServive.GetAllSourceChanneList(request);
                default:
                    var dic1 = await wechatSourceChannelSubServive.GetAllSourceChannelDic(request);
                    var dic2 = await wechatSourceChannelServive.GetAllSourceChannelDic(request);
                    foreach (var item in dic2)
                    {
                        var key = $"{item.Value.Date}_{item.Value.MallID}";
                        if (dic1.ContainsKey(item.Key))
                        {
                            dic1[item.Key].MallID = item.Value.MallID;
                            //dic1[item.Key].MallName += item.Value.MallName;
                            dic1[item.Key].AccumulatePoints += item.Value.AccumulatePoints;
                            dic1[item.Key].DirectAttention += item.Value.DirectAttention;
                            dic1[item.Key].QRCode += item.Value.QRCode;
                            dic1[item.Key].AroundShake += item.Value.AroundShake;
                            dic1[item.Key].OneClickInternet += item.Value.OneClickInternet;
                            dic1[item.Key].CashBonus += item.Value.CashBonus;
                         
                            dic1[item.Key].Date = item.Value.Date;

                        }
                        else
                        {
                            dic1.Add(item.Key, item.Value);
                        }
                    }
                    return new WeChatSourceChanneListResponse() { Data = dic1.Values };
            }


        }
    }
}
