using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.WeChat.Repository.Custom;

namespace WuYue.WeChat.Service
{
    public class WeChatAccessTokenService
    {
        private static MallInfoRepo mallInfoRepo => RepositoryContainer.Resolve<MallInfoRepo>();
        private static WeChatAccessTokenRepo weChatAccessTokenRepo => RepositoryContainer.Resolve<WeChatAccessTokenRepo>();


        /// <summary>
        /// 获取微信AccessToken,默认为服务号
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="type">1订阅号，2服务号</param>
        /// <returns></returns>
        public static async Task<string> GetAccessToken(long mallId, int type = 2)
        {
            switch (type)
            {
                case 1:
                    var mall = await mallInfoRepo.GetAsync(mallId);
                    if (mall == null)
                    {
                        throw new Exception("找不出商场信息");
                    }
                    if (mall.HasSub == false)
                    {
                        throw new Exception("无订阅号信息");
                    }
                    var accessToken = await weChatAccessTokenRepo.GetAccessToken(mallId, 1);
                    if (string.IsNullOrWhiteSpace(accessToken))
                    {
                        //获取AccessToken
                        var tuple = await WXService.GetAccessToken(mall.SubAppID, mall.SubAppSecret);
                        if (string.IsNullOrWhiteSpace(tuple.Item1))
                        {
                            throw new Exception("获取AccessToken失败," + Newtonsoft.Json.JsonConvert.SerializeObject(mall) + "," + tuple.Item2);
                        }
                        accessToken = tuple.Item1;
                        await weChatAccessTokenRepo.UpdateAccessToken(mallId, accessToken, 1);
                        return accessToken;
                    }
                    break;
                case 2:
                    var res = await Mc.OPService.Client.APIClient.GetInstance.GetAccessTokenAsync(new Mc.OPService.ContractModel.AccessTokenRequest()
                    {
                        MallID = mallId,
                        PlatForm = Mc.OPService.Enum.PlatForm.WeiXin,
                    });
                    return res.Data;
            }
            throw new Exception("获取AccessToken失败");
        }
    }
}
