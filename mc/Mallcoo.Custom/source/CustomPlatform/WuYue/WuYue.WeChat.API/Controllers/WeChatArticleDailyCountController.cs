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
    [RoutePrefix("WeChatArticle")]
    public class WeChatArticleDailyCountController : BaseAPIController
    {
        private static WeChatArticleDailyService wechatArticleServive => new WeChatArticleDailyService();
        private static WeChatArticleSubService wechatArticleSubServive => new WeChatArticleSubService();
        /// <summary>
        /// 图文列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("allarticlelist")]
        [CheckPermission(PermissionList.WuYueWeChat_Basic)]
        public async Task<ArticleListResponse> GetAllArticleList(WeChatRequest request)
        {

            switch (request.WeChatType)
            {
                case 1:
                    return await  wechatArticleSubServive.GetAllArticleList(request);
                case 2:
                    return await wechatArticleServive.GetAllArticleList(request);
                default:
                    var dic1 = await wechatArticleSubServive.GetAllArticleDic(request);
                    var dic2 = await wechatArticleServive.GetAllArticleDic(request);
                    foreach (var item in dic2)
                    {
                        var key = $"{item.Value.Date}_{item.Value.MallID}";
                        if (dic1.ContainsKey(item.Key))
                        {
                            dic1[item.Key].MallID = item.Value.MallID;
                            dic1[item.Key].MallName = item.Value.MallName;
                            dic1[item.Key].ReadUser += item.Value.ReadUser;
                            dic1[item.Key].ReadCount += item.Value.ReadCount;
                            dic1[item.Key].OriUser += item.Value.OriUser;
                            dic1[item.Key].OriCount += item.Value.OriCount;
                            dic1[item.Key].ShareUser += item.Value.ShareUser;
                            dic1[item.Key].ShareCount += item.Value.ShareCount;
                            dic1[item.Key].CollectUser += item.Value.CollectUser;
                            dic1[item.Key].CollectCount += item.Value.CollectCount;
                            dic1[item.Key].Date = item.Value.Date;
                           
                        }
                        else
                        {
                            dic1.Add(item.Key, item.Value);
                        }
                    }
                    return new ArticleListResponse() { Data = dic1.Values };
            }

        
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        //public async Task<WeChatArticleDailyResponse> GetRegisterUserDailyList(WeChatArticleDailyRequest request)
        //{
        //    return await WeChatArticleDailyService.GetWeChatArticleDailyDList(request);
        //}
    }
}
