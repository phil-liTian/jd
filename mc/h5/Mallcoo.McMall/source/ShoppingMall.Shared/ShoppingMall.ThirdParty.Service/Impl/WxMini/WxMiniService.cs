using Newtonsoft.Json;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.ThirdParty.Service.Impl.WxMini.Response;
using ShoppingMall.ThirdParty.Service.ThridLog;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.WxMini
{
    /// <summary>
    /// 微信小程序
    /// </summary>
    public abstract class WxMiniService<TEntity, T> 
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
        /// 接口请求方式
        /// </summary>
        public abstract string Method { get ; set; }

        /// <summary>
        /// 服务地址
        /// </summary>
        public string WxMini_Url = "https://api.weixin.qq.com/cgi-bin/express/";

        /// <summary>
        /// 方法执行
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<TEntity> Execute(T request, long mallId, string accessToken, string searchId = "")
        {
            if (string.IsNullOrEmpty(searchId))
            {
                searchId = this.ActionUrl;
            }
            ThirdApiLog log = ThridApiLogService.GetInstance.GetLog(mallId, ThirdApiType.WxMiniExpress, ApiName, WxMini_Url + this.ActionUrl, searchId);

            string resStr = string.Empty;
            Stopwatch sw = new Stopwatch();
            try
            {
                sw.Start();
                if (Method == "get")
                {
                    resStr = await HttpHelper.GetAsync(WxMini_Url + this.ActionUrl + "?access_token=" + accessToken, headerDic: new Dictionary<string, string>(), timeOut: 10).ConfigureAwait(false);
                }
                else
                {
                    resStr = await HttpHelper.PostAsync(WxMini_Url + this.ActionUrl + "?access_token=" + accessToken, JsonConvert.SerializeObject(request), headerDict: new Dictionary<string, string>()).ConfigureAwait(false);
                }
                var result = JsonConvert.DeserializeObject<TEntity>(resStr);
                log.Response = resStr;
                log.Code = "";
                log.Desc = "";
                return result;
            }
            catch (Exception ex)
            {
                log.IsError = true;
                log.Code = "-1";
                log.Response = ex.Message + $"返回结果：{resStr}";
                return default(TEntity);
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
