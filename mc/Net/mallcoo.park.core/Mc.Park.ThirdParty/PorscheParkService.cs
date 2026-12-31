using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 保时捷
    /// 金额：元
    /// </summary>
    public class PorscheParkService
    {
        private long mallID;
        /// <summary>
        /// 地址基地址
        /// </summary>
        //private static string baseUrl = "https://develop.porsche-preview.cn/pdc-api-gateway/smamo-unified-parking-backend/outer/";//dev
        //private static string baseUrl = "https://smartmobility.porsche-preview.cn:8443/pdc-api-gateway/smamo-unified-parking-backend/outer/";//preproduction
        //private static string baseUrl = "https://system.porsche-preview.cn/smamo-unified-parking-backend/outer/";//preproduction
        //private static string baseUrl = "https://parking-test.porsche-cloudservice.com/aga/outer/";
        //private const string appKey = "76h0ggEED9ScLNLjQ8xu";
        //private const string appSecret = "gt2XTzeGZXhq54gYCUHB";
        // 正式
        //private static string baseUrl = "https://system.porsche.cn/smamo-unified-parking-backend/outer/";//Production
        private static string baseUrl = "https://parking.porsche-cloudservice.com/aga/outer/";//Production
        private const string appKey = "rLow50C4P7svAbu";
        private const string appSecret = "Aez2sIHb9Rzx2u5";

        private const string contentType = "application/json";
        private const string accept = "application/json";

        public PorscheParkService(long mid)
        {
            mallID = mid;
        }

        /// <summary>
        /// 注册车牌
        /// </summary>
        /// <returns></returns>
        public async Task<bool> RegisterPlates(string uid, string plateNo, string parkId, string dedu = "1")
        {
            Dictionary<string, string> parms = new Dictionary<string, string>();
            parms.Add("uid", uid);
            parms.Add("plateNumber", plateNo);
            parms.Add("parkId", parkId);
            parms.Add("deductionFee", dedu);//身份标识 是否减免 0 不减免 1减免
            string method = "plates";
            var res = await DoPost(method, parms, "注册车牌");
            if (DataNotNull(res))
            {
                var jObject = JObject.Parse(res.Data);
                if ((int)jObject["code"] == 200)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 注销车牌
        /// </summary>
        /// <returns></returns>
        public async Task<bool> UnRegisterPlates(string uid, string plateNo)
        {
            Dictionary<string, string> parms = new Dictionary<string, string>();
            parms.Add("uid", uid);
            parms.Add("plateNumber", plateNo);
            string method = "plates";
            var res = await DoPost(method, parms, "注销车牌", "DELETE");
            if (DataNotNull(res))
            {
                var jObject = JObject.Parse(res.Data);
                if ((int)jObject["code"] == 200)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// 降锁成功通知
        /// </summary>
        /// <returns></returns>
        public async Task<bool> UnLockMessages(string uid, string plateNo, string parkId, string time, string orderNo)
        {
            Dictionary<string, string> parms = new Dictionary<string, string>();
            parms.Add("uid", uid);
            parms.Add("plateNumber", plateNo);
            parms.Add("parkId", parkId);
            parms.Add("time", time);
            parms.Add("orderNo", orderNo);
            string method = "notification/unlockMessages";
            var res = await DoPost(method, parms, "降锁成功通知");
            if (DataNotNull(res))
            {
                var jObject = JObject.Parse(res.Data);
                if ((int)jObject["code"] == 200)
                {
                    var jData = JObject.Parse((string)jObject["data"]);
                    return (string)jData["status"] == "up";
                }
            }
            return false;
        }

        /// <summary>
        ///  升锁成功通知
        /// </summary>
        /// <returns></returns>
        public async Task<bool> LockMessages(string uid, string plateNo, string parkId, string time, string orderNo)
        {
            Dictionary<string, string> parms = new Dictionary<string, string>();
            parms.Add("uid", uid);
            parms.Add("plateNumber", plateNo);
            parms.Add("parkId", parkId);
            parms.Add("time", time);
            parms.Add("orderNo", orderNo);
            string method = "notification/lockMessages";
            var res = await DoPost(method, parms, "升锁成功通知");
            if (DataNotNull(res))
            {
                var jObject = JObject.Parse(res.Data);
                if ((int)jObject["code"] == 200)
                {
                    var jData = JObject.Parse((string)jObject["data"]);
                    return (string)jData["status"] == "up";
                }
            }
            return false;
        }

        /// <summary>
        ///  订单查询
        /// </summary>
        /// <returns></returns>
        public async Task<bool> Orders(string uid, string plateNo, string parkId, string time, string orderNo)
        {
            Dictionary<string, string> parms = new Dictionary<string, string>();
            parms.Add("uid", uid);
            parms.Add("plateNumber", plateNo);
            string method = $"orders?uid={uid}&plateNumber={plateNo}";
            var res = await DoPost(method, parms, "在场订单查询", "GET");
            if (DataNotNull(res))
            {
                var jObject = JObject.Parse(res.Data);
                if ((int)jObject["code"] == 200)
                {
                    var jData = JObject.Parse((string)jObject["data"]);
                    return (string)jData["status"] == "up";
                }
            }
            return false;
        }

        /// <summary>
        /// GET当前地锁状态 地锁状态 up-已升锁,down-已降锁
        /// </summary>
        /// <returns></returns>
        public async Task<bool> GroundLock(string uid, string plateNo)
        {
            Dictionary<string, string> parms = new Dictionary<string, string>();
            parms.Add("uid", uid);
            parms.Add("plateNumber", plateNo);
            string method = $"groundLock?uid={uid}&plateNumber={plateNo}"; //System.Web.HttpUtility.UrlEncode
            var res = await DoPost(method, parms, "当前地锁状态", "GET");
            if (DataNotNull(res))
            {
                var jObject = JObject.Parse(res.Data);
                if ((int)jObject["code"] == 200)
                {
                    var jData = JObject.Parse((string)jObject["data"]);
                    return (string)jData["status"] == "up";
                }
            }
            return false;
        }

        /// <summary>
        /// 车辆进场通知
        /// </summary>
        /// <returns></returns>
        public async Task<bool> EntranceNotify(string orderNo, string uid, string plateNo, string parkId, string entranceTime)
        {
            Dictionary<string, string> parms = new Dictionary<string, string>();
            parms.Add("orderNo", orderNo);//第三方订单号
            parms.Add("uid", uid);
            //parms.Add("plateNumber", System.Web.HttpUtility.UrlEncode(plateNo));
            parms.Add("plateNumber", plateNo);
            parms.Add("parkId", parkId);
            parms.Add("entranceTime", entranceTime);//yyyyMMddHHmmss
            string method = "notification/entranceMessages";
            var res = await DoPost(method, parms, "车辆进场通知");
            if (DataNotNull(res))
            {
                var jObject = JObject.Parse(res.Data);
                // 200 正常，503 保时捷禁止再次调用，按成功处理
                return ((int)jObject["code"] == 200 || (int)jObject["code"] == 503);
            }
            return false;
        }

        /// <summary>
        /// 车辆离场通知
        /// </summary>
        /// <returns></returns>
        public async Task<bool> OutNotify(string orderNo, string plateNo, string totalFee, string paidTotalFee, string cpPaidTotalFee, string porschePaidTotalFee,
            string deductionFee, string outTime, string tempParkTime, string rentalTime)
        {
            //1、停车总费用：同一服务单下每笔支付订单的实际优惠总结和实付金额的汇总值 即ParkingFee值
            //2、临停时长：同一服务单下第一笔支付订单关联的入场时长与离场时长的差值 - 保时捷车位停放时长
            //3、deductionFee：字段定义为所有用户缴费实际总优惠金额

            Dictionary<string, string> parms = new Dictionary<string, string>();
            parms.Add("orderNo", orderNo);
            //parms.Add("plateNumber", System.Web.HttpUtility.UrlEncode(plateNo));
            parms.Add("plateNumber", plateNo);
            parms.Add("totalFee", totalFee);//停车应付总金额：进出场时段内停车场应收总费用
            parms.Add("paidTotalFee", paidTotalFee);//总支付金额：非保时捷渠道支付的总费用+保时捷渠道支付的总费用
            parms.Add("cpPaidTotalFee", cpPaidTotalFee);//非保时捷渠道支付金额：非保时捷渠道支付的总费用
            parms.Add("porschePaidTotalFee", porschePaidTotalFee);//保时捷渠道支付金额：保时捷渠道支付的总费用
            parms.Add("deductionFee", deductionFee);//抵扣金额：占用长租车位减免的费用
            parms.Add("outTime", outTime);//离场时间yyyyMMddHHmmss
            parms.Add("tempParkTime", tempParkTime);//临停时间 int
            parms.Add("rentalTime", rentalTime);//长租车位占用时间 int
            string method = "notification/outMessages";
            var res = await DoPost(method, parms, "车辆离场通知");
            if (DataNotNull(res))
            {
                var jObject = JObject.Parse(res.Data);
                // 200 正常，503 保时捷禁止再次调用，按成功处理
                return ((int)jObject["code"] == 200 || (int)jObject["code"] == 503);
            }
            return false;
        }

        /// <summary>
        /// 支付成功通知
        /// </summary>
        /// <returns></returns>
        public async Task<bool> PayNotify(string orderNo, string plateNo, string paidFee, string payTime)
        {
            Dictionary<string, string> parms = new Dictionary<string, string>();
            parms.Add("orderNo", orderNo);
            parms.Add("plateNumber", plateNo);
            parms.Add("paidFee", paidFee);//支付金额
            parms.Add("payTime", payTime);//支付时间yyyyMMddHHmmss
            string method = "notification/payMessages";
            var res = await DoPost(method, parms, "支付成功通知");
            if (DataNotNull(res))
            {
                var jObject = JObject.Parse(res.Data);
                return (int)jObject["code"] == 200;
            }
            return false;
        }

        private async Task<ResponseModel<string>> DoPost(string method, IDictionary<string, string> parameters, string memo = "", string httpMothod = "POST")
        {
            //请求时间戳1分钟就会过期，会返回参数异常
            ResponseModel<string> result = new ResponseModel<string>();
            //try
            //{
            string url = baseUrl + method;
            string timeStamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            string body = httpMothod.Equals("POST") ? Newtonsoft.Json.JsonConvert.SerializeObject(parameters) : "";
            parameters.Add("timeStamp", timeStamp);
            var sign = GetSign(parameters);

            string headers = GetHeader($"appKey:{appKey},timeStamp:{timeStamp},sign:{sign}");
            if (url.Contains("https"))
            {
                // set remote certificate Validation auto pass
                ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback(remoteCertificateValidate);
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls13 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            }
            var call = await ParkServiceProxy.Request(mallID, method, url, body, contentType, httpMothod, memo, Headers: headers, TimeOut: 10000, postData: $"headers-{headers}");
            result.Code = call.IsSuccess ? 1 : 0;
            result.Data = call.Response;
            result.Message = call.Exceptions;
            //}
            //catch (Exception)
            //{
            //    result.Code = 0;
            //    result.Message = "Occured Error [Porsche]";
            //}
            return result;
        }

        public string GetSign(IDictionary<string, string> parameters)
        {
            SortedDictionary<string, string> sortedDict = new SortedDictionary<string, string>(parameters);
            IEnumerator<KeyValuePair<string, string>> dem = sortedDict.GetEnumerator();

            // 第二步：把所有参数名和参数值串在一起
            StringBuilder data = new StringBuilder("");
            while (dem.MoveNext())
            {
                string key = dem.Current.Key;
                string value = dem.Current.Value;
                if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(value))
                {
                    data.Append(key).Append("=").Append(value).Append("&");
                }
            }
            data.Remove(data.Length - 1, 1);
            data.Append(appSecret);

            string sign = MD5Encrypt(data.ToString());
            return sign.ToUpper();
        }

        private string MD5Encrypt(string pwd)
        {
            MD5 md5 = new MD5CryptoServiceProvider();
            byte[] data = System.Text.Encoding.UTF8.GetBytes(pwd);
            byte[] md5data = md5.ComputeHash(data);
            md5.Clear();
            string str = "";
            for (int i = 0; i < md5data.Length; i++)
            {
                str += md5data[i].ToString("x").PadLeft(2, '0');
            }
            return str;
        }

        /// <summary>
        /// 远程证书验证
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="cert"></param>
        /// <param name="chain"></param>
        /// <param name="error"></param>
        /// <returns>验证是否通过，始终通过</returns>
        private bool remoteCertificateValidate(object sender, System.Security.Cryptography.X509Certificates.X509Certificate cert, System.Security.Cryptography.X509Certificates.X509Chain chain, System.Net.Security.SslPolicyErrors error)
        {
            return true;
        }

        private bool DataNotNull(ResponseModel<string> res)
        {
            return res.Code == 1 && res.Data != null && res.Data != "";
        }

        private string GetHeader(string header)
        {
            return $"<pre>{header}</pre>";
        }

    }
}
/*
 * 
请求
Production	fygs210HtTK86vASPz	N6KHULYdcjW2KHheMY	https://smamo.porsche.cn/pdc-api-gateway/smamo-unified-parking-backend/outer
dev	jd36bbf3adc675a1c6	xe36bbf3adc675a1c6	https://develop.porsche-preview.cn/pdc-api-gateway/smamo-unified-parking-backend/outer

验证
Production	rLow50C4P7svAbu	Aez2sIHb9Rzx2u5	https://m.mallcoo.cn/api/park
dev	76h0ggEED9ScLNLjQ8xu	gt2XTzeGZXhq54gYCUHB	https://m-t.mallcoo.cn/api/park

 */
