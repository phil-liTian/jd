using Newtonsoft.Json;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingERP.Request;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingERP.Response;
using ShoppingMall.ThirdParty.Service.ThridLog;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingERP
{
    public abstract class ERPService<TEntity, T> where T : ERPRequest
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
        public async Task<ERPBase<TEntity>> Execute(T request, long mallId, string searchId = "")
        {
            if (string.IsNullOrEmpty(searchId))
            {
                searchId = this.ActionUrl;
            }
            ThirdApiLog log = ThridApiLogService.GetInstance.GetLog(mallId, ThirdApiType.ShoppingERP, ApiName, ShoppingERPConfig.EPR_Url + this.ActionUrl, searchId);
            var result = new ERPBase<TEntity>();
            string resStr = string.Empty;
            Stopwatch sw = new Stopwatch();
            try
            {
                sw.Start();
                resStr = await HttpHelper.PostAsync(ShoppingERPConfig.EPR_Url + this.ActionUrl, JsonConvert.SerializeObject(request));
                var res = JsonConvert.DeserializeObject<ERPResponse<TEntity>>(resStr);
                log.Response = resStr;
                log.Code = res.Code + "";
                log.Desc = res.Msg;
                if (res.Code != 1) {
                    result.BizCode = -1;
                    result.Msg = "接口调用失败";
                }
                result = res.Data;
                return result;
            }
            catch (Exception ex)
            {
                log.IsError = true;
                log.Code = "-1";
                log.Response = ex.Message + $"返回结果：{resStr}";
                return new ERPBase<TEntity>()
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
