using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;
using Repository.IEntity;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.ThirdParty.Service.Impl.ChengQuan.Request;
using ShoppingMall.ThirdParty.Service.Impl.ChengQuan.Response;
using ShoppingMall.ThirdParty.Service.Impl.EnterpriseWX;
using ShoppingMall.ThirdParty.Service.ThridLog;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ChengQuan.Service
{
    public abstract class CQBaseService<TData, T> where T : CQBaseRequest
    {
        /// <summary>
        /// 接口地址
        /// </summary>
        public abstract string ActionUrl { get; }

        /// <summary>
        /// 接口名称
        /// </summary>
        public abstract string ApiName { get; }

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
        public async Task<CQBaseResponse<TData>> Execute(T request, long mallId, string searchId = "")
        {
            if (string.IsNullOrEmpty(searchId))
            {
                searchId = this.ActionUrl;
            }
            ThirdApiLog log = ThridApiLogService.GetInstance.GetLog(mallId, ThirdApiType.ChengQuan, ApiName, ChengQuanBaseConfig.Base_Url + this.ActionUrl, searchId);
            var result = new CQBaseResponse<TData>();
            string resStr = string.Empty;
            request.timestamp = TimeStampHelper.GetNowTimeStamp();
            request.app_id = ChengQuanBaseConfig.App_Id;
            string paramString = ChengQuanBaseConfig.GetParamString(request);
            //加签
            request.sign = ChengQuanBaseConfig.GenerateSign(paramString);
            paramString += "&sign=" + request.sign;
            Stopwatch sw = new Stopwatch();
            try
            {
                sw.Start();
                resStr = await HttpHelper.PostAsync(ChengQuanBaseConfig.Base_Url + this.ActionUrl + "?" + paramString, "");
                result = JsonConvert.DeserializeObject<CQBaseResponse<TData>>(resStr, settings);
                log.Response = resStr;
                log.Code = result.code + "";
                log.Desc = result.message;
                return result;
            }
            catch (Exception ex)
            {
                log.IsError = true;
                log.Code = "-1";
                log.Response = ex.Message + $"返回结果：{resStr}";
                return new CQBaseResponse<TData>()
                {
                    code = -1,
                    message = ex.Message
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

        /// <summary>
        /// 获取签名
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public string GetSign(T request)
        {
            string paramString = ChengQuanBaseConfig.GetParamString(request);
            //加签
            return ChengQuanBaseConfig.GenerateSign(paramString);
        }


    }
}
