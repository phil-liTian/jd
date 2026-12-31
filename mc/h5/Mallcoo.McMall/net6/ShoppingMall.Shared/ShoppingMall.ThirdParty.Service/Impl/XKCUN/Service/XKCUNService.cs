using Newtonsoft.Json;
using ShoppingMall.Entity;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using ShoppingMall.Repository.Mongo;
using ShoppingMall.ThirdParty.Service.Common;
using ShoppingMall.ThirdParty.Service.Impl.XKCUN.Request;
using ShoppingMall.ThirdParty.Service.Impl.XKCUN.Response;
using ShoppingMall.ThirdParty.Service.Repository;
using ShoppingMall.ThirdParty.Service.ThridLog;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.XKCUN.Service
{
    /// <summary>
    /// 惠本地基础Service
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <typeparam name="T"></typeparam>
    public abstract class XKCUNService<TEntity, T> where T : BaseRequest
    {

        /// <summary>
        /// 第三方日志 仓储
        /// </summary>
        public class ThirdPartyApiLogRepository : ShoppingMallBaseRepository_Mongo<ThirdPartyApiLog, long> { }

        ThirdSecretKeyRepository thirdSecretKeyRep => RepositoryContainer.Resolve<ThirdSecretKeyRepository>();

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
        /// <returns></returns>
        public async Task<XKCUNResponse<TEntity>> Execute(T request, long mallId, string searchId = "")
        {
            if (string.IsNullOrEmpty(searchId))
            {
                searchId = this.ActionUrl;
            }
            ThirdApiLog log = ThridApiLogService.GetInstance.GetLog(mallId, ThirdApiType.XKCUN, ApiName, XKCUNConfig.xkcun_url + this.ActionUrl, searchId);
            Stopwatch sw = new Stopwatch();
            var result = new XKCUNResponse<TEntity>();
            string resStr = string.Empty;
            try
            {
                string signStr = this.SetSignRSA(request);
                var headerDic = new Dictionary<string, string>();
                headerDic.Add("validation", "rsa");
                headerDic.Add("sign", signStr);
                sw.Start();
                resStr = await HttpHelper.PostAsync(XKCUNConfig.xkcun_url + this.ActionUrl, JsonConvert.SerializeObject(request), headerDic);
                result = JsonConvert.DeserializeObject<XKCUNResponse<TEntity>>(resStr);
                log.Response = resStr;
                log.Code = result.code + "";
                log.Desc = result.msg;
                return result;
            }
            catch (Exception ex)
            {
                log.IsError = true;
                log.Code = "-1";
                log.Response = ex.Message + $"返回结果：{resStr}";
                return new XKCUNResponse<TEntity>()
                {
                    code = -1,
                    msg = ex.Message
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
        /// md5加密
        /// </summary>
        /// <param name="request"></param>
        public void SetSignMD5(T request)
        {
            request.sourceType = XKCUNConfig.sourceType;
            request.appid = XKCUNConfig.appid;
            request.appsecret = XKCUNConfig.appsecret;
            request.timestamp = TimeStampHelper.GetTimeStamp().ToString();
            string str_md5_format = $"APPID={request.appid.ToUpper()}&APPSECRET={request.appsecret.ToUpper()}&TIMESTAMP={request.timestamp}";
            request.sign = Web.Util.Common.MD5_32(str_md5_format);
        }

        /// <summary>
        /// RSA 2048 PKCS8 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public string SetSignRSA(T request)
        {
            request.sourceType = XKCUNConfig.sourceType;
            request.appid = XKCUNConfig.appid;
            request.appsecret = XKCUNConfig.appsecret;
            request.timestamp = TimeStampHelper.GetTimeStamp().ToString();
            //参数排序
            var str = new StringBuilder();
            int index = 0;
            var parameters = GetSignSort(request);
            foreach (var kv in parameters)
            {
                if (index == 0)
                {
                    str.AppendFormat(@"{0}={1}", kv.Key, kv.Value);
                }
                else
                {
                    str.AppendFormat(@"&{0}={1}", kv.Key, kv.Value);
                }
                index++;
            }
            SetSecretKey();
            string md5_str = Web.Util.Common.MD5_32(str.ToString());
            var signStr = XKCUNRSA.RSAEncrypt(md5_str);
            return signStr;
        }

        public void SetSecretKey()
        {
            if (string.IsNullOrWhiteSpace(XKCUNRSA.pub_key) || string.IsNullOrWhiteSpace(XKCUNRSA.pri_key))
            {
                var info = thirdSecretKeyRep.GetKey(ThirdApiType.XKCUN);
                if (info == null)
                {
                    throw new Exception($"{ThirdApiType.XKCUN.GetDescription()}没有配置秘钥");
                }
                XKCUNRSA.pub_key = info.Pub_Key;
                XKCUNRSA.pri_key = info.Pri_Key;
            }
        }

        public Dictionary<string, string> GetSignSort(T request)
        {
            Dictionary<string, string> param = new Dictionary<string, string>();
            var getParasJson = CommonUtil.ToJson(request);
            var getParasDic = CommonUtil.JsonToDictionary(getParasJson);
            var keys = getParasDic.Keys.ToArray();
            Array.Sort(keys, string.CompareOrdinal);
            foreach (var k in keys)
            {
                if (k == "sign")
                {
                    continue;
                }
                object obj = GetObj(request, k);
                param.Add(k, obj.ToString());
            }

            return param;
        }

        private object GetObj(object obj, string name)
        {
            Type t = obj.GetType();
            if (t.GetProperties().Length > 0)
            {
                for (int x = 0; x < t.GetProperties().Length; x++)
                {
                    if (t.GetProperties()[x].Name == name)
                    {
                        return t.GetProperties()[x].GetValue(obj, null);
                    }
                }
            }
            return null;
        }


    }
}
