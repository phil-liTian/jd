using Mc.Custom.ClientApp.Service.ContractModel.OuterAPI;
using Newtonsoft.Json;
using OuterApi.Models.JinMao;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace OuterApi.Controllers
{
    [RoutePrefix("user")]
    public class UserController : BaseApiController
    {
        /// <summary>
        /// 测试接口
        /// </summary>
        /// <returns></returns>
        [Route("invoke")]
        [HttpGet]
        public IHttpActionResult Invoke(long mid)
        {
            return ResponseMessage(new HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = new StringContent(mid + "") });
        }

        [Route("ytposgetmallcard")]
        [HttpPost]
        public async Task<OuterAPIYTGetMallcardResponse> YTPosGetMallcard(OuterAPIYTGetMallcardRequest request)
        {
            long exMallID = 10863L;
            if (Util.Config.EnvironmentType != "2")
            {
                exMallID = 10008;
            }
            long storeNo = 0;
            long.TryParse(request.data.storeno, out storeNo);
            if (storeNo == 0)
            {
                return new OuterAPIYTGetMallcardResponse() { Code = 300, Message = "参数错误" };
            }

            //获取配置的隐射字典
            var config = await Mc.Custom.Client.APIClient.GetInstance.GetMallExtentionConfigAsync(new Mc.Custom.ClientApp.Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                MallID = exMallID,
                ConfigKey = "YT_PosGetMallcard",
            });
            if (config.Code != 1)
            {
                return new OuterAPIYTGetMallcardResponse() { Code = 400, Message = "不支持此功能" };
            }

            Dictionary<long, long> mallIdDic;
            try
            {
                mallIdDic = JsonConvert.DeserializeObject<Dictionary<long, long>>(config.Data.ConfigValue);
                if (mallIdDic.ContainsKey(storeNo))
                {
                    request.MallID = mallIdDic[storeNo];
                }
                else
                {
                    return new OuterAPIYTGetMallcardResponse() { Code = 300, Message = "参数错误" };
                }
            }
            catch
            {
                return new OuterAPIYTGetMallcardResponse() { Code = 400, Message = "不支持此功能" };
            }

            return await Mc.Custom.Client.APIClient.GetInstance.OuterAPIYTGetMallcard(request);
        }

        /// <summary>
        /// 金茂用户同步接口
        /// </summary>
        /// <returns></returns>
        [Route("usersync")]
        [HttpPost]
        public async Task<SyncUserResponse> JmUserSync(SyncUserRequest request)
        {
            return new SyncUserResponse { };
        }
    }
}