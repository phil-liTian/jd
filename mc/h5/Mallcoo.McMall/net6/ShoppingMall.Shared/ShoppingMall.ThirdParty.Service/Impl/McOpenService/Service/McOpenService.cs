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
using ShoppingMall.ThirdParty.Service.Impl.McOpenService.Response;
using ShoppingMall.Enum;
using Newtonsoft.Json;

namespace ShoppingMall.ThirdParty.Service.Impl.McOpenService.Service
{
    /// <summary>
    /// 猫酷open service
    /// </summary>
    public abstract class McOpenService<TEntity, T>
    {
        /// <summary>
        /// 接口地址
        /// </summary>
        public abstract string ActionUrl { get; }

        /// <summary>
        /// 接口名称
        /// </summary>
        public abstract string ApiName { get; }

        /// <summary>
        /// 方法执行
        /// </summary>
        /// <param name="request"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<McOpenResponse<TEntity>> Execute(T request, long mallId, string searchId = "")
        {
            if (string.IsNullOrEmpty(searchId))
            {
                searchId = this.ActionUrl;
            }
            ThirdApiLog log = ThridApiLogService.GetInstance.GetLog(mallId, ThirdApiType.McOpenService, ApiName, McOpenServiceConfig.mcOpen_url + this.ActionUrl, searchId);
            var result = new McOpenResponse<TEntity>();
            string resStr = string.Empty;
            Stopwatch sw = new Stopwatch();
            try
            {
                sw.Start();
                resStr = await HttpHelper.PostAsync(McOpenServiceConfig.mcOpen_url + this.ActionUrl, JsonConvert.SerializeObject(request));
                result = JsonConvert.DeserializeObject<McOpenResponse<TEntity>>(resStr);
                log.Response = resStr;
                log.Code = result.Code + "";
                log.Desc = result.Message;
                return result;
            }
            catch (Exception ex)
            {
                log.IsError = true;
                log.Code = "-1";
                log.Response = ex.Message + $"返回结果：{resStr}";
                return new McOpenResponse<TEntity>()
                {
                    Code = -1,
                    Message = ex.Message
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
