using Newtonsoft.Json;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Fulu;
using ShoppingMall.Enum;
using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.ThirdParty.Service.Impl.Fulu.Request;
using ShoppingMall.ThirdParty.Service.Impl.Fulu.Response;
using ShoppingMall.ThirdParty.Service.ThridLog;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Fulu.Service
{
    /// <summary>
    /// 福禄接口
    /// </summary>
    public abstract class FuluBaseService<TEntity, T>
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
        public async Task<FuluBaseReponse<TEntity>> Execute(T request, FuluAccountConfig config, long mallId, string searchId = "")
        {
            config = config ?? new FuluAccountConfig();
            if (string.IsNullOrWhiteSpace(searchId))
            {
                searchId = config.AppID;
            }
            string apiUrl = config.Url + this.ActionUrl;
            ThirdApiLog log = ThridApiLogService.GetInstance.GetLog(mallId, ThirdApiType.FuLu, ApiName, apiUrl, searchId);
            string resStr = string.Empty;
            Stopwatch sw = new Stopwatch();
            var req = new FuluBaseRequest<T>
            {
                appId = config.AppID,
                sign = "",
                timestamp = TimeStampHelper.GetNowTimeStamp(),
                bizContent = request
            };

            // 获取签名
            req.sign = GetSign(JsonConvert.SerializeObject(GetSignSort(req)), secret: config.AppSecret);
            try
            {
                sw.Start();
                resStr = await HttpHelper.PostAsync(apiUrl, JsonConvert.SerializeObject(req));
                var res = JsonConvert.DeserializeObject<FuluBaseReponse<TEntity>>(resStr, settings);
                log.Response = resStr;
                log.Code = res.code + "";
                log.Desc = res.msg;
                log.IsError = !res.IsSuccess();
                return res;
            }
            catch (Exception ex)
            {
                log.IsError = true;
                log.Code = "-504";
                log.Response = ex.Message + $"返回结果：{resStr}";
                return new FuluBaseReponse<TEntity>()
                {
                    code = 504,//报错当错超时处理
                    msg = ex.Message
                };
            }
            finally
            {
                sw.Stop();
                log.Request = JsonConvert.SerializeObject(req);
                log.Time = sw.ElapsedMilliseconds;
                ThridApiLogService.GetInstance.AddLog(log);
            }

        }



        public Dictionary<string, object> GetSignSort(FuluBaseRequest<T> request)
        {
            Dictionary<string, string> param = new Dictionary<string, string>();
            var getParasJson = CommonUtil.ToJson(request);
            var getParasDic = CommonUtil.JsonToDictionary(getParasJson);
            getParasDic.Remove("sign");
            return getParasDic;
        }

        public static string GetSign(string jsonStr, string secret)
        {
            // 将JSON字符串转换为CharArray数组后排序
            char[] s = jsonStr.ToCharArray();
            Array.Sort(s);

            // 将排序后的CharArray数组转换为字符串后拼接上秘钥
            string outputSignOriginalStr = (new string(s) + secret).Trim();

            // 使用MD5加密第四步生成的字符串
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(outputSignOriginalStr);
                byte[] hashBytes = md5.ComputeHash(inputBytes);
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("x2"));
                }
                return sb.ToString();
            }
        }
    }
}
