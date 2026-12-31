using Newtonsoft.Json;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.ThirdParty.Service.Impl.McMedal.Request;
using ShoppingMall.ThirdParty.Service.Impl.McMedal.Response;
using ShoppingMall.ThirdParty.Service.ThridLog;
using ShoppingMall.Web.Util;
using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.McMedal.Service
{
    /// <summary>
    /// 勋章 
    /// </summary>
    public abstract class McMedalService<TEntity,T> where T:BaseRequest
    {

        /// <summary>
        /// 接口地址
        /// </summary>
        public abstract string ActionUrl { get; set; }

        /// <summary>
        /// 接口名称
        /// </summary>
        public abstract string ApiName { get; set; }

        /// <summary>
        /// 方法执行
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<MedalResponse<TEntity>> Execute(T request, long mallId,string searchId="")
        {
            if (string.IsNullOrEmpty(searchId))
            {
                searchId = this.ActionUrl;
            }
            ThirdApiLog log = ThridApiLogService.GetInstance.GetLog(mallId, ThirdApiType.McMedal, ApiName, McMedalConfig.medal_url + this.ActionUrl, searchId);
            var result = new MedalResponse<TEntity>();
            string resStr = string.Empty;
            Stopwatch sw = new Stopwatch();
            try
            {
                sw.Start();
                resStr = await HttpHelper.PostAsync(McMedalConfig.medal_url + this.ActionUrl, JsonConvert.SerializeObject(request));
                result = JsonConvert.DeserializeObject<MedalResponse<TEntity>>(resStr);
                log.Response = resStr;
                log.Code = result.Code + "";
                log.Desc = result.Msg;
                return result;
            }
            catch (Exception ex)
            {
                log.IsError = true;
                log.Code = "-1";
                log.Response = ex.Message + $"返回结果：{resStr}";
                return new MedalResponse<TEntity>()
                {
                    Code = -1,
                    Msg = ex.Message
                };
            }
            finally
            {
                sw.Stop();
                log.Request = JsonConvert.SerializeObject(request);
                log.Time = sw.ElapsedMilliseconds;
                ThridApiLogService.GetInstance.AddLog(log);
            }

        }
    }
}
