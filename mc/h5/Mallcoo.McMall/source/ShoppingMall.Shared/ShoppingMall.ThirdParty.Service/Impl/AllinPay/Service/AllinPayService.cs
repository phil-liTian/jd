using Newtonsoft.Json;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Ocsp;
using Org.BouncyCastle.Security;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.ThirdParty.Service.Impl.AllinPay.Request;
using ShoppingMall.ThirdParty.Service.Impl.AllinPay.Response;
using ShoppingMall.ThirdParty.Service.ThridLog;
using ShoppingMall.Web.Util;
using ShoppingMall.Web.Util.RSA;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace ShoppingMall.ThirdParty.Service.Impl.AllinPay.Service
{
    /// <summary>
    /// 通联支付
    /// </summary>
    public abstract class AllinPayService<T,TEntity>
    {
        /// <summary>
        /// 接口名称
        /// </summary>
        public abstract string method { get; set; }

        private JsonSerializerSettings settings = new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore,
            MissingMemberHandling = MissingMemberHandling.Ignore
        };

        /// <summary>
        /// 请求地址
        /// </summary>
        //public string url = "https://dms-api-test.shopoint.cn/shopoint-openapis-web/standard/api/index";
        //public string url = "https://dms-api.shopoint.cn/shopoint-openapis-web/standard/api/index";
       //private static string AllinPay_ApiUrl= ConfigurationManager.AppSettings[nameof(AllinPay_ApiUrl)];

        public async Task<AllinPayResponse<TEntity>> Execute(T request, AllinPayConfig config,string searchId="")
        {
            if (string.IsNullOrEmpty(searchId))
            {
                searchId = this.method;
            }
            var result = new AllinPayResponse<TEntity>();
            ThirdApiLog log = ThridApiLogService.GetInstance.GetLog(config.MallID, ThirdApiType.AllinPay, method, method, searchId);
            string resStr = string.Empty;
            Stopwatch sw = new Stopwatch();
            try
            {
                sw.Start();
                AllinPayRequest req = new AllinPayRequest();
                req.bizContent = JsonConvert.SerializeObject(request);
                req.timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                //req.timestamp = "2024-01-04 20:09:08";
                req.method = method;
                req.appId = config.AppID;
                var dict = RSAUtil.GetEntityFields(req);
                req.sign = RSAUtil.Sign(GenerateSignString(dict), RSAKeyJava2DotNet.RSAPrivateKeyJava2DotNet(config.PrivateKey));
                Dictionary<string, string> dist = new Dictionary<string, string>();
                dist.Add("appId", req.appId);
                dist.Add("bizContent", req.bizContent);
                dist.Add("charset", req.charset);
                dist.Add("format", req.format);
                dist.Add("method", req.method);
                dist.Add("sign", req.sign);
                dist.Add("timestamp", req.timestamp);
                dist.Add("version", req.version);
                log.Request = JsonConvert.SerializeObject(req);
                resStr = await HttpHelper.PostAsync(config.Url, JsonConvert.SerializeObject(dist));
                log.Response = resStr;
                var res = JsonConvert.DeserializeObject<AllinPayResponse<TEntity>>(resStr, settings);
                log.Code = res.code + "";
                log.Desc = res.msg;
                Dictionary<string, string> resDict = new Dictionary<string, string>() {
                    {"code", res.code },
                };
                if (res.msg != null) { 
                    resDict.Add("msg", res.msg);
                }
                if (res.data != null)
                {
                    resDict.Add("data", res.data);
                }
                if (!string.IsNullOrWhiteSpace(res.data)) {
                    res.currentData=JsonConvert.DeserializeObject<TEntity>(res.data);
                }
                var isValidate = RSAUtil.Verify(JsonConvert.SerializeObject(resDict), res.sign, RSAKeyJava2DotNet.RSAPublicKeyJava2DotNet(config.PublicKey));
                return res;
            }
            catch (Exception ex)
            {
                log.IsError = true;
                log.Code = "-1";
                log.Response = ex.Message + $"返回结果：{resStr}";
                return new AllinPayResponse<TEntity> { code = "-1", msg = ex.Message };
            }
            finally
            {
                sw.Stop();
                log.Time = sw.ElapsedMilliseconds;
                ThridApiLogService.GetInstance.AddLog(log);
            }
        }


        public static string GenerateSignString(Dictionary<string, string> parameters)
        {
            var sortedParameters = parameters
           .Where(p => !string.IsNullOrEmpty(p.Value) && p.Key != "sign" && p.Key != "signType")
           .OrderBy(p => p.Key, new AsciiComparer())
           .ToDictionary(p => p.Key, p => p.Value);
            return string.Join("&", sortedParameters.Select(p => $"{p.Key}={p.Value}"));
        }


        private class AsciiComparer : IComparer<string>
        {
            public int Compare(string x, string y)
            {
                for (int i = 0; i < Math.Min(x.Length, y.Length); i++)
                {
                    if (x[i] != y[i])
                        return x[i].CompareTo(y[i]);
                }

                return x.Length.CompareTo(y.Length);
            }
        }


    }



}
