using Newtonsoft.Json;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.ThirdParty.Service.Impl.Aigc.Request;
using ShoppingMall.ThirdParty.Service.Impl.EnterpriseWX;
using ShoppingMall.ThirdParty.Service.ThridLog;
using ShoppingMall.Web.Util;
using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Aigc.Service
{
    /// <summary>
    /// Aigc 
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="T"></typeparam>
    public abstract class AigcService<TEntity, T> where T : AigcBaseRequest

    {
        /// <summary>
        /// 接口地址
        /// </summary>
        public abstract string ActionUrl { get; set; }

        /// <summary>
        /// 接口名称
        /// </summary>
        public abstract string ApiName { get; set; }

        private JsonSerializerSettings settings = new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore,
            MissingMemberHandling = MissingMemberHandling.Ignore
        };

        /// <summary>
        /// 方法执行
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<JavaDataBase<TEntity>> Execute(T request, long mallId, string searchId = "")
        {
            if (string.IsNullOrEmpty(searchId))
            {
                searchId = this.ActionUrl;
            }
            ThirdApiLog log = ThridApiLogService.GetInstance.GetLog(mallId, ThirdApiType.Aigc, ApiName, EnterpriseWXConfig.Base_Url + this.ActionUrl, searchId);
            var result = new JavaDataBase<TEntity>();
            string resStr = string.Empty;
            Stopwatch sw = new Stopwatch();
            try
            {
                sw.Start();
                resStr = await HttpHelper.PostAsync(AigcConfig.Base_Url + this.ActionUrl, JsonConvert.SerializeObject(request));
                var res = JsonConvert.DeserializeObject<JavaBaseResponse<TEntity>>(resStr, settings);
                log.Response = resStr;
                log.Code = res.Code + "";
                log.Desc = res.Msg;
                if (res.Code != 1)
                {
                    result.BizCode = -1;
                    result.Msg = "接口调用失败";
                }
                if (res.Data != null)
                {
                    result = res.Data;
                }
                return result;
            }
            catch (Exception ex)
            {
                log.IsError = true;
                log.Code = "-1";
                log.Response = ex.Message + $"返回结果：{resStr}";
                return new JavaDataBase<TEntity>()
                {
                    BizCode = -1,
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
