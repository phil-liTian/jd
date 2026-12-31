using Mc.Mall.ClientApp.Business.Restaurant.RestaurantBus.QueueTac;
using Mc.Mall.ClientApp.Repository;
using Mc.Mall.Enum;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Business
{
    public class MeiWeiBuYongDengFoodLib
    {
        private readonly string MToken;  //"155ef499669b7878ae8f85f694af719179450d5f";//美味提供的合作方签名秘钥";
        private readonly string secret_key;   //"mallcoo_meiwei_20150323"; 
        private readonly string Url;// "http://114.80.119.74:1080";


        private readonly Raven.Rpc.HttpProtocol.RpcHttpClient _meiweiClient;

        private readonly TicketRepo _ticketRepo;

        public readonly IOptions<MeiWeiOptions> _options;

        public MeiWeiBuYongDengFoodLib(IOptions<MeiWeiOptions> options, TicketRepo ticketRepo)
        {
            _meiweiClient = new Raven.Rpc.HttpProtocol.RpcHttpClient("");
            _options = options;
            _ticketRepo = ticketRepo;

            if (options.Value != null)
            {
                MToken = options.Value.Token;
                secret_key = options.Value.SecretKey;
                Url = options.Value.Url;
            }
        }

        #region 用户取号
        public async Task<string> GetQueue(long millisecondsTime, string thirdId, string orderId, string mobile, int peopleNum)
        {
            //美味限制领号策略，每天一个手机号只能存在一个正常状态的号码
            var tlist = await _ticketRepo.GetListAsync(x => (x.TicketStatus == TicketStatus.Normal || x.TicketStatus == TicketStatus.Processing || x.TicketStatus == TicketStatus.Yelling) && x.Mobile == mobile && x.MillisecondsTime == millisecondsTime);
            if (tlist != null && tlist.Count() >= 1)
            {
                return "-5";
            }

            try
            {
                DateTime dt = DateTime.Now;
                JObject postdataJob = new JObject();
                System.DateTime startTime = TimeZone.CurrentTimeZone.ToLocalTime(new System.DateTime(1970, 1, 1));
                long timestmp = (long)(dt - startTime).TotalMilliseconds;//当前时间戳

                string postparam = "token=" + MToken + "&sid=" + thirdId + "&orderid=" + orderId + "&m=" + mobile + "&p=" + peopleNum + "&t=" + timestmp;
                string sn = StrToMd5All(timestmp + secret_key);  // Sigin(postparam, secret_key);

                string postUrl = Url + "/api/queue/req/?sn=" + sn + "&token=" + MToken + "&sid=" + thirdId + "&orderid=" + orderId + "&m=" + mobile + "&p=" + peopleNum + "&t=" + timestmp;

                byte[] postData = Encoding.GetEncoding("utf-8").GetBytes(postparam);
                string result = await _meiweiClient.PostAsync<string>(postUrl, postData);

                return result;
            }
            catch (Exception)
            {
                return "{\"errno\":-1,\"errmsg\":\"请求失败\"}";
            }
        }
        #endregion

        #region 取消排队
        /// <summary>
        /// 取消排队
        /// </summary>
        /// <param name="thirdId">第三方订单id</param>
        /// <param name="serialid">美味排号单id</param>
        /// <returns></returns>
        public async Task<string> CancelNumber(string thirdId, string serialid)
        {
            try
            {
                DateTime dt = DateTime.Now;
                JObject postdataJob = new JObject();
                System.DateTime startTime = TimeZone.CurrentTimeZone.ToLocalTime(new System.DateTime(1970, 1, 1));
                long timestmp = (long)(dt - startTime).TotalMilliseconds;//当前时间戳
                string postparam = StrToMd5All(timestmp + secret_key);  // "token="+MToken+"&ordered=" + thirdId + "&serialid=" + serialid + "&t=" + timestmp;
                string sn = StrToMd5All(timestmp + secret_key);  //Sigin(postparam, secret_key);

                string postUrl = Url + "/api/queue/cancel/?sn=" + sn + "&token=" + MToken + "&ordered=" + thirdId + "&serialid=" + serialid + "&t=" + timestmp;

                byte[] postData = Encoding.GetEncoding("utf-8").GetBytes(postparam);
                string result = await _meiweiClient.PostAsync<string>(url: postUrl, data: postData);

                return result;
            }
            catch (Exception)
            {
                return "{\"errno\":-1,\"errmsg\":\"请求失败\"}";
            }
        }
        #endregion

        #region 查询用户最新的排号信息
        /// <summary>
        /// 查询用户最新的排号信息
        /// </summary>
        /// <param name="thirdId">艾逛订单号</param>
        /// <param name="serialid">美味单号</param>
        /// <param name="mobile">手机</param>
        /// <returns></returns>
        public async Task<string> SelTheFirstInfo(string thirdId, string serialid, string mobile)
        {
            try
            {
                DateTime dt = DateTime.Now;
                JObject postdataJob = new JObject();
                System.DateTime startTime = TimeZone.CurrentTimeZone.ToLocalTime(new System.DateTime(1970, 1, 1));
                long timestmp = (long)(dt - startTime).TotalMilliseconds;//当前时间戳

                string postparam = "token=" + MToken + "&ordered=" + thirdId + "&serialid=" + serialid + "&m=" + mobile + "&t=" + timestmp;
                string sn = StrToMd5All(timestmp + secret_key);  // Sigin(postparam, secret_key);

                string postUrl = Url + "/api/queue/user/?sn=" + sn + "&token=" + MToken + "&ordered=" + thirdId + "&serialid=" + serialid + "&m=" + mobile + "&t=" + timestmp;

                byte[] postData = Encoding.GetEncoding("utf-8").GetBytes(postparam);
                string result = await _meiweiClient.PostAsync<string>(url: postUrl, data: postData);

                return result;
            }
            catch (Exception)
            {
                return "{\"errno\":-1,\"errmsg\":\"请求失败\"}";
            }

        }
        #endregion

        #region 商户排号情况
        /// <summary>
        /// 商户排号情况
        /// </summary>
        /// <param name="shopId"></param>
        /// <returns></returns>
        public async Task<string> SelAllLineUp(string shopId)
        {
            try
            {
                DateTime dt = DateTime.Now;
                JObject postdataJob = new JObject();
                System.DateTime startTime = TimeZone.CurrentTimeZone.ToLocalTime(new System.DateTime(1970, 1, 1));
                long timestmp = (long)(dt - startTime).TotalMilliseconds;//当前时间戳

                string postparam = "token=" + MToken + "&sid=" + shopId + "&t=" + timestmp;
                string sn = StrToMd5All(timestmp + secret_key);  // Sigin(postparam, secret_key);

                string postUrl = Url + "/api/queue/shops/?sn=" + sn + "&token=" + MToken + "&sid=" + shopId + "&t=" + timestmp;

                byte[] postData = Encoding.GetEncoding("utf-8").GetBytes(postparam);
                string result = await _meiweiClient.PostAsync<string>(url: postUrl, data: postData);

                return result;
            }
            catch (Exception)
            {
                return null;
            }
        }
        #endregion

        public string GetJsonValue(string trad_info, string strChart, string secondValue = "", string thirdValue = "")
        {
            try
            {
                JObject jo = JObject.Parse(trad_info);
                if (string.IsNullOrEmpty(secondValue))
                {
                    return jo.Value<string>(strChart);
                }
                else if (!string.IsNullOrEmpty(secondValue))
                {
                    return jo[secondValue].Value<string>(strChart);
                }
                else
                {
                    return jo[secondValue][thirdValue].Value<string>(strChart);
                }
            }
            catch (Exception)
            {
                return null;
            }
        }

        public string GetJsonValues(string trad_info, string strChart, string secondValue = "", string thirdValue = "")
        {
            try
            {
                string strReturn = "";
                JObject jo = JObject.Parse(trad_info);
                if (!string.IsNullOrEmpty(jo[strChart][secondValue].ToString()))
                {
                    JArray jarr = JArray.Parse(jo[strChart][secondValue].ToString());
                    foreach (var item in jarr)
                    {
                        strReturn = item[thirdValue].ToString();
                    }
                }
                return strReturn;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public static string StrToMd5All(string s)
        {
            //string tt = FormsAuthentication.HashPasswordForStoringInConfigFile(s, "MD5");
            //if (tt == "" || tt.Length < 30)
            //{
            //    return string.Empty;
            //}
            //else
            //{
            //    return tt;
            //}

            using (var md5 = MD5.Create())
            {
                var result = md5.ComputeHash(Encoding.UTF8.GetBytes(s));
                var strResult = BitConverter.ToString(result);
                return strResult.Replace("-", "").ToUpper();
            }
        }
    }
}
