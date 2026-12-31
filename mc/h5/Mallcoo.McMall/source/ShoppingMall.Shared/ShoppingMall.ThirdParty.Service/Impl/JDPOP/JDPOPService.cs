using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;
using Repository.IEntity;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.ThirdParty.Service.Impl.JDPOP.Request;
using ShoppingMall.ThirdParty.Service.Impl.JDPOP.Response;
using ShoppingMall.ThirdParty.Service.Impl.JDVOP;
using ShoppingMall.ThirdParty.Service.Impl.ShoppingDistribute;
using ShoppingMall.ThirdParty.Service.ThridLog;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ShoppingMall.ThirdParty.Service.Impl.JDPOP
{
    /// <summary>
    /// 京东POP店商品（还是按照，按照海库的类型来下单）
    /// </summary>
    public abstract class JDPOPService<TEntity, T>
    {


        /// <summary>
        /// 接口访问地址
        /// </summary>
        private string BaseUrl = "https://api.hicoolchina.com/ecmhx/";

        /// <summary>
        /// /消息类型
        /// </summary>

        public abstract int MsgType { get; set; }

        /// <summary>
        /// 请求地址
        /// </summary>
        public string ActionUrl = "/omsinf/maokubusiJdAirwallex/receive";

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
        public async Task<JavaDataBase<TEntity>> Execute(T request, long mallId, string searchId = "")
        {
            var time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string timestamp = HttpUtility.UrlEncode(time);
            string porstUrl = $"{BaseUrl}{ActionUrl}?userid={JDPOPUtil.AppKey}&timestamp={timestamp}&msgtype={MsgType}&sign={JDPOPUtil.GetSign(time)}";
            if (string.IsNullOrEmpty(searchId))
            {
                searchId = this.ApiName;
            }
            ThirdApiLog log = ThridApiLogService.GetInstance.GetLog(mallId, ThirdApiType.JDPOP, ApiName, porstUrl, searchId);
            var result = new JavaDataBase<TEntity>();
            result.BizCode = 1;
            string resStr = string.Empty;
            Stopwatch sw = new Stopwatch();
            try
            {
                sw.Start();
                resStr = await HttpHelper.PostAsync(porstUrl, JsonConvert.SerializeObject(request));
                log.Response = resStr;
                var res = JsonConvert.DeserializeObject<JDPOPBaseResponse>(resStr, settings);
                log.Code = res.Flag == "success" ? "1" : "-1";
                log.Desc = res.Message;
                if (log.Code != "1")
                {
                    result.BizCode = -1;
                    result.Msg = "接口调用失败";
                }
                result.Data = JsonConvert.DeserializeObject<TEntity>(res.Data, settings);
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
