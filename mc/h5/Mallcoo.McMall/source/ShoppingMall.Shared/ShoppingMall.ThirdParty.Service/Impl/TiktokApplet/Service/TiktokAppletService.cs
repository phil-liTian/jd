using Newtonsoft.Json;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.ThirdParty.Service.Impl.TiktokApplet.Model;
using ShoppingMall.ThirdParty.Service.ThridLog;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.TiktokApplet
{
    /// <summary>
    /// 抖音小程序相关
    /// </summary>
    public abstract class TiktokAppletService<TEntity, T> where TEntity : TiktokAppletBaseModel
    {
        /// <summary>
        /// 接口访问地址
        /// </summary>
        public  string BaseUrl { get; set; } = "https://open.douyin.com/";

        /// <summary>
        /// 请求地址
        /// </summary>
        public abstract string ActionUrl { get; set; }

        /// <summary>
        /// 接口名称
        /// </summary>
        public abstract string ApiName { get; set; }

        /// <summary>
        /// json字符串反编译设置
        /// </summary>
        private JsonSerializerSettings settings = new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore,
            MissingMemberHandling = MissingMemberHandling.Ignore
        };

        /// <summary>
        /// 接口请求
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="request"></param>
        /// <param name="mallId"></param>
        /// <param name="searchId"></param>
        /// <returns></returns>
        public async Task<TiktokAppletBaseResponse<TEntity>> Execute(T request, long mallId, string accessToken, string searchId = "")
        {

            string porstUrl = $"{BaseUrl}{ActionUrl}";
            if (string.IsNullOrEmpty(searchId))
            {
                searchId = this.ApiName;
            }
            Dictionary<string, string> headDict = new Dictionary<string, string>();
            if (!string.IsNullOrWhiteSpace(accessToken))
            {
                headDict.Add("access-token", accessToken);
            }
            ThirdApiLog log = ThridApiLogService.GetInstance.GetLog(mallId, ThirdApiType.TiktokApplet, ApiName, porstUrl, searchId);
            var result = new TiktokAppletBaseResponse<TEntity>();

            string resStr = string.Empty;
            Stopwatch sw = new Stopwatch();
            try
            {
                sw.Start();
                resStr = await HttpHelper.PostAsync(porstUrl, JsonConvert.SerializeObject(request), headerDict: headDict).ConfigureAwait(false);
                log.Response = resStr;
                result = JsonConvert.DeserializeObject<TiktokAppletBaseResponse<TEntity>>(resStr, settings);
                log.Code = "1";
                log.Desc = result.Message;
                return result;
            }
            catch (Exception ex)
            {
                log.IsError = true;
                log.Code = "-1";
                log.Response = ex.Message + $"返回结果：{resStr}";
                return new TiktokAppletBaseResponse<TEntity>();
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
