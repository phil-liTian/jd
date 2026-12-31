using ShoppingMall.Entity;
using ShoppingMall.ThirdParty.Service.Impl.McMedal.Response;
using ShoppingMall.ThirdParty.Service.Impl.McMedal;
using ShoppingMall.ThirdParty.Service.ThridLog;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.Enum;
using Newtonsoft.Json;
using System.Configuration;

namespace ShoppingMall.ThirdParty.Service.Impl.OP
{
    /// <summary>
    /// 猫酷OP接口
    /// </summary>
    public abstract class OPService<TEntity, T>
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
        /// 服务地址
        /// </summary>
        public string OP_Url = ConfigurationManager.AppSettings["OP_Service"];

        private JsonSerializerSettings settings = new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore,
            MissingMemberHandling = MissingMemberHandling.Ignore,
        };

        /// <summary>
        /// 方法执行
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<ResultV0<TEntity>> Execute(T request, long mallId, string searchId = "")
        {
            if (string.IsNullOrEmpty(searchId))
            {
                searchId = this.ActionUrl;
            }
            ThirdApiLog log = ThridApiLogService.GetInstance.GetLog(mallId, ThirdApiType.OPService, ApiName, OP_Url + this.ActionUrl, searchId);
            var result = new ResultV0<TEntity>();
            string resStr = string.Empty;
            Stopwatch sw = new Stopwatch();
            try
            {
                sw.Start();
                resStr = await HttpHelper.PostAsync(OP_Url + this.ActionUrl, JsonConvert.SerializeObject(request), headerDict: new Dictionary<string, string>()).ConfigureAwait(false);
                result = JsonConvert.DeserializeObject<ResultV0<TEntity>>(resStr, settings);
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
                return new ResultV0<TEntity>()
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
