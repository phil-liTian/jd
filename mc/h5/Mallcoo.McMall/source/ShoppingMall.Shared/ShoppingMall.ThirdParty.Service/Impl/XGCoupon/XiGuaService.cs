using Newtonsoft.Json;
using Org.BouncyCastle.Ocsp;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.ThirdParty.Service.Impl.AllinPay.Response;
using ShoppingMall.ThirdParty.Service.Impl.XGCoupon.Response;
using ShoppingMall.ThirdParty.Service.ThridLog;
using ShoppingMall.Web.Util;
using ShoppingMall.Web.Util.RSA;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.XGCoupon
{
    /// <summary>
    /// 西瓜券
    /// </summary>
    public abstract class XiGuaService<TEntity, T>
    {
        /// <summary>
        /// 接口名称
        /// </summary>
        public abstract string method { get; set; }

        public abstract string api_url { get; set; }

        //public string appId = "cc4666c7-7db2-49a7-bc50-fcc521c59cfe";
        //public string appSecret = "yD8RZouom6vcNkkPt6GfVDTBz2F6YD2NbbRH6YWPKqG2eBKD74oPm9HX8FGn1k6";

        private JsonSerializerSettings settings = new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore,
            MissingMemberHandling = MissingMemberHandling.Ignore
        };

        //private static string BASE_URL = "http://sc-happypay.ktest.happay.cn";

        public async Task<XiGuaResponse<TEntity>> Execute(T request, XiGuaCouponConfig config, string searchId = "")
        {
            if (string.IsNullOrEmpty(searchId))
            {
                searchId = this.method;
            }
            ThirdApiLog log = ThridApiLogService.GetInstance.GetLog(config.MallID, ThirdApiType.XiGuaCoupon, method, api_url, searchId);
            string resStr = string.Empty;
            Stopwatch sw = new Stopwatch();
            try
            {
                sw.Start();
                var timeStamp = TimeStampHelper.GetNowTimeStamp().ToString();
                var signStr = config.AppID + timeStamp + RSAUtil.GenerateSignString(RSAUtil.GetEntityFields(request));
                var sign= RSAUtil.SHA512(signStr, config.AppSecret);
                var headerDict = new Dictionary<string, string>();
                headerDict.Add("HMAC-KEY", config.AppID);
                headerDict.Add("HMAC-SEND-MS", timeStamp);
                headerDict.Add("HMAC-SIGNATURE", sign);
                log.Request = JsonConvert.SerializeObject(request);
                resStr = await HttpHelper.PostAsync(config.Url + api_url, JsonConvert.SerializeObject(request), headerDict);
                log.Response = resStr;
                var res = JsonConvert.DeserializeObject<XiGuaResponse<TEntity>>(resStr, settings);
                log.Code = res.code + "";
                log.Desc = res.message;
                return res;
            }
            catch (Exception ex)
            {
                log.IsError = true;
                log.Code = "-1";
                log.Response = ex.Message + $"返回结果：{resStr}";
                return new XiGuaResponse<TEntity> { code = "-1", message = ex.Message };
            }
            finally
            {
                sw.Stop();
                log.Time = sw.ElapsedMilliseconds;
                ThridApiLogService.GetInstance.AddLog(log);
            }
        }
    }
}
