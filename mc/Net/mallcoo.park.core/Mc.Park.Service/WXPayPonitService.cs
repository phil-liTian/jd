using Mc.Mall.Code;
using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.Enum;
using System;
using System.Threading.Tasks;
using Mc.Park.Service.ContractModel;
using Mc.Park.Service.HttpHandlerUtil;
using Mc.Park.ThirdParty.Util;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Protocol;
using MongoDB.Driver;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Web;
using McThird = Mc.Park.ThirdParty;
using Mc.PayCenter.Protocol.Std.Responses;
using Mc.PayCenter.Protocol.Std;
using Mc.PayCenter.Enum.Std;

namespace Mc.Park.Service
{
    public class WXPayPonitService : BasicParkService
    {
        #region 构造

        /// <summary>
        /// 微信小程序开通地址
        /// </summary>
        private static string pathTo = "/pages/auth-creditpay/auth-creditpay";

        /// <summary>
        /// 服务商号
        /// </summary>
        private string parentMchId = "";
        /// <summary>
        /// 商户号
        /// </summary>
        private string mchId = "";
        /// <summary>
        ///  证书文件
        /// </summary>
        private byte[] certificate;

        /// <summary>
        /// 证书密钥
        /// </summary>
        private string certificatePwd;

        private byte[] platformCert;

        private string platformCertSerialNo;

        /// <summary>
        /// 
        /// </summary>
        private long mallID { get; set; }

        /// <summary>
        /// 公众账号id
        /// </summary>
        private string appid { get; set; }

        /// <summary>
        /// 公众账号id
        /// </summary>
        private string sub_appid { get; set; }

        /// <summary>
        /// 商户号
        /// </summary>
        private string mch_id { get; set; }

        /// <summary>
        /// 商户号
        /// </summary>
        private string sub_mch_id { get; set; }

        /// <summary>
        /// 签名类型
        /// </summary>
        private string sign_type { get; set; }

        /// <summary>
        /// 交易场景,传PARKING
        /// </summary>
        private string trade_scene { get; set; }

        /// <summary>
        /// 场景信息 
        /// </summary>
        private string scene_info { get; set; }

        private string charset { get; set; }

        private string format { get; set; }

        /// <summary>
        /// 随机字符串
        /// </summary>
        private string nonce_str { get; set; }

        public WXPayPonitService() { }

        #endregion

        /// <summary>
        /// 获取商户账号信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pid"></param>
        /// <returns></returns>
        public async Task<PayAccountWxResponse> GetPayCenterAccount(long mallID, long pid)
        {
            PayAccountWxResponse res = null;
            PayAccountCommonRequest payRequest = new PayAccountCommonRequest()
            {
                MallId = mallID,
                PayTarget = 3,
                Channel = PayCenter.Enum.Std.PayChannel.WxPointNoSec.GetValue(),
                RouteParam = new Dictionary<string, string>() { }
            };
            payRequest.RouteParam = new Dictionary<string, string>();
            payRequest.RouteParam.Add("ParkID", pid.ToString());
            payRequest.RouteParam.Add("parkingid", pid.ToString());
            var account = await Mc.PayCenter.Client.PayService.Instance.GetPayAccountCommonAsync(payRequest);

            if (account.Code == 1 && account.Data != null && account.Data.WxPointNoSecPayAccount != null)
            {
                res = account.Data.WxPointNoSecPayAccount;
                parentMchId = account.Data.WxPointNoSecPayAccount.ParentMchId;
                mchId = account.Data.WxPointNoSecPayAccount.MchId;
                certificate = Convert.FromBase64String(account.Data.WxPointNoSecPayAccount.CertificateString);
                appid = account.Data.WxPointNoSecPayAccount.AppId;

                certificatePwd = account.Data.WxPointNoSecPayAccount.CertificatePwd;
                if (!string.IsNullOrWhiteSpace(account.Data.WxPointNoSecPayAccount.PlatformCertString))
                {
                    platformCert = Convert.FromBase64String(account.Data.WxPointNoSecPayAccount.PlatformCertString);
                }
                platformCertSerialNo = account.Data.WxPointNoSecPayAccount.PlatformCertSerialNo;
            }
            return res;
        }

        /// <summary>
        /// 获取中心配置信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pid"></param>
        /// <returns></returns>
        public async Task<string> GetPayParam(long mallID, long pid)
        {
            StringBuilder sb = new StringBuilder();
            var res = await GetPayCenterAccount(mallID, pid);
            if (res == null)
            {
                return $"{pathTo}?mch_id=&sub_mch_id=";
            }
            sb.Append($"{pathTo}?mch_id={parentMchId}&sub_mch_id={mchId}");
            return sb.ToString();
        }

        #region 用户状态查询接口

        public async Task<ResponseModel<string>> QueryState(long mallID, long pid, string plateNo, string openid, bool isWXApp = false,
           string wxappID = "")
        {
            ResponseModel<string> res = new ResponseModel<string>();
            var resAccount = await GetPayCenterAccount(mallID, pid);
            if (resAccount == null)
            {
                res.Code = 1100;
                res.Message = "账号未找到";
                return res;
            }
            res.Data = $"{pathTo}?mch_id={parentMchId}&sub_mch_id={mchId}";

            string url = "https://api.mch.weixin.qq.com/v3/vehicle/parking/services/find";
            StringBuilder sb = new StringBuilder();
            var plateNoParam = HttpUtility.UrlEncode(plateNo);
            if (isWXApp && !string.IsNullOrWhiteSpace(wxappID))
            {
                appid = wxappID; // appid 必须和openid一一对应
            }
            sb.AppendFormat($"{url}?appid={appid}&sub_mchid={mchId}&plate_number={plateNoParam}&plate_color={getPlateNoColor(plateNo)}&openid={openid}");

            try
            {
                //验证证书合法性
                X509KeyStorageFlags flags = X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.PersistKeySet | X509KeyStorageFlags.Exportable;
                var x509 = new X509Certificate2(certificate, certificatePwd, flags);
                if (x509 == null || x509.PrivateKey == null)
                {
                    res.Code = 1100;
                    res.Message = "服务商证书不合法";
                    return res;
                }
                var queryRes = await GetAsync<WxPointQueryStateResult>(x509, sb.ToString());
                if (queryRes.IsSuccess)
                {
                    res.Code = queryRes.service_state == "NORMAL" ? 1 : 0;
                }
                else
                {
                    res.Code = 1101;
                    res.Message = $"{queryRes.code}_{queryRes.message}";
                    return res;
                }
            }
            catch (Exception ex)
            {
                res.Code = 1100;
                res.Message = "用户状态查询失败";
                return res;
            }

            return res;
        }

        #endregion


        #region 用户入场通知接口

        static string wxpoint_enter_notify_url = !string.IsNullOrWhiteSpace(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["WXPointEnterNotifyUrl"]) ? Mallcoo.AspNetCore.ConfigurationManager.AppSettings["WXPointEnterNotifyUrl"] 
            : $"https://m{CommonUtil.GetPlaceHolder()}.mallcoo.cn/api/park/BindCar/WXPointEnterCB";

        public async Task<ContractModel.ResponseModel<string>> EnterInfoNotify(long mallID, long pid, string plateNo, DateTime inTime, string parkName, string outParkingNo)
        {
            ResponseModel<string> res = new ResponseModel<string>();
            res.Code = 0;

            var resAccount = await GetPayCenterAccount(mallID, pid);
            if (resAccount == null)
            {
                res.Code = 1100;
                res.Message = "微信方入场失败,账号信息不存在";
                return res;
            }
            string url = "https://api.mch.weixin.qq.com/v3/vehicle/parking/parkings";

            StringBuilder sb = new StringBuilder();
            var args = new
            {
                sub_mchid = mchId,
                out_parking_no = outParkingNo,
                plate_number = plateNo,
                plate_color = getPlateNoColor(plateNo),
                notify_url = wxpoint_enter_notify_url,
                start_time = inTime.ToString("yyyy-MM-ddTHH:mm:sszzz"),
                parking_name = parkName,
                free_duration = 0
            };

            try
            {
                //验证证书合法性
                X509KeyStorageFlags flags = X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.PersistKeySet | X509KeyStorageFlags.Exportable;
                var x509 = new X509Certificate2(certificate, certificatePwd, flags);
                if (x509 == null || x509.PrivateKey == null)
                {
                    res.Code = 1100;
                    res.Message = "服务商证书不合法";
                    return res;
                }
                string Body = JsonConvert.SerializeObject(args);
                var payResult = await PostAsync<WxPointEnterResult>(x509, Body, url);
                if (payResult.IsSuccess)
                {
                    res.Data = $"{payResult.id}";
                    if (payResult.state == "NORMAL")
                    {
                        res.Code = 1;
                        res.Message = "微信方入场成功";
                    }
                    else if (payResult.state == "BLOCKED")
                    {
                        res.Code = 1;
                        if (payResult.block_reason == "PAUSE")
                        {
                            res.Message = "已暂停微信支付分停车服务";
                        }
                        else if (payResult.block_reason == "OVERDUE")
                        {
                            res.Message = "已授权签约但欠费，不能提供服务";
                        }
                        else if (payResult.block_reason == "OUT_SERVICE")
                        {
                            res.Message = "车牌未开通微信支付分停车服务";
                        }
                        else if (payResult.block_reason == "OUT_SERVICE")
                        {
                            res.Message = "综合评估未通过，用户支付分不可用的情况，会返回该状态";
                        }
                    }
                }
                else
                {
                    res.Code = 1100;
                    res.Message = "微信方入场失败";
                    return res;
                }
            }
            catch (Exception ex)
            {
                res.Code = 1100;
                res.Message = "微信入场失败";
                return res;
            }

            return res;
        }
        #endregion

        #region

        /// <summary>
        /// Get
        /// </summary>
        /// <typeparam name="TResponse"></typeparam>
        /// <param name="x509"></param>
        /// <param name="url"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        static async Task<TResponse> GetAsync<TResponse>(X509Certificate2 x509, string url) where TResponse : WxPointNoSecPayResultBase
        {
            using (var httpClient = new HttpClient(new WxPayPointHttpHandler(x509)))
            {
                var response = await httpClient.GetAsync(url);
                var responseData = await response.Content.ReadAsStringAsync();
                var result = JsonConvert.DeserializeObject<TResponse>(responseData);
                await AddLogInfo("", url, responseData);
                return result;
            }
        }

        /// <summary>
        /// post提交
        /// </summary>
        /// <typeparam name="TResponse"></typeparam>
        /// <param name="x509"></param>
        /// <param name="body"></param>
        /// <param name="url"></param>
        /// <param name="isNeedEncrypt"></param>
        /// <param name="platformSeriaNo"></param>
        /// <returns></returns>
        static async Task<TResponse> PostAsync<TResponse>(X509Certificate2 x509, string body, string url, bool isNeedEncrypt = false, string platformSeriaNo = "") where TResponse : WxPointNoSecPayResultBase
        {
            using (var httpClient = new HttpClient(new WxPayPointHttpHandler(x509, "", isNeedEncrypt, platformSeriaNo)))
            {
                var content = new StringContent(body, Encoding.UTF8, "application/json");
                var response = await httpClient.PostAsync(url, content);
                var responseData = await response.Content.ReadAsStringAsync();
                var result = Newtonsoft.Json.JsonConvert.DeserializeObject<TResponse>(responseData);
                await AddLogInfo(body, url, responseData);
                return result;
            }
        }

        #endregion

        #region
        /// <summary>
        /// 获取车牌颜色
        /// </summary>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        public static string getPlateNoColor(string plateNo)
        {
            string color = "BLUE";
            if (plateNo.Length == 8)
            {
                color = "GREEN";
            }
            return color;
        }

        /// <summary>
        /// 支付中心车牌颜色枚举
        /// </summary>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        public static PlateColorType getPlateNoColorType(string plateNo)
        {
            PlateColorType plateColorType = PlateColorType.Blue;
            if (plateNo.Length == 8)
            {
                plateColorType = PlateColorType.Green;
            }
            return plateColorType;
        }

        #endregion

        #region 日志

        public static BaseRepository.ParkExternCallRepo parkExternCallRepo = RepositoryContainer.Resolve<BaseRepository.ParkExternCallRepo>();

        /// <summary>
        /// 添加回调日志
        /// </summary>
        /// <param name="content"></param>
        /// <returns></returns>
        public static async Task AddLogInfo(string content, string url, string responseData)
        {
            try
            {
                await parkExternCallRepo.InsertAsync(new ParkExternCall()
                {
                    MallID = -1,
                    Method = url.Split('?')[0].TrimEnd('?'),
                    Url = url,
                    Request = content,
                    IsSuccess = true,
                    CreateTime = DateTime.Now,
                    InterfaceType = "车场-WXPayPoint日志",
                    Keyword = "WXPayPoint",
                    Response = responseData,
                    StartTime = DateTime.Now.ToString("yyy-MM-dd HH:mm:ss"),
                    EndTime = DateTime.Now.ToString("yyy-MM-dd HH:mm:ss")
                });
            }
            catch (Exception)
            {
            }
        }

        #endregion

        #region 5.0 生成随机字符串
        
        ///<summary>
        ///生成随机字符串 
        ///</summary>
        ///<param name="length">目标字符串的长度</param>
        ///<param name="useNum">是否包含数字，1=包含，默认为包含</param>
        ///<param name="useLow">是否包含小写字母，1=包含，默认为包含</param>
        ///<param name="useUpp">是否包含大写字母，1=包含，默认为包含</param>
        ///<param name="useSpe">是否包含特殊字符，1=包含，默认为不包含</param>
        ///<param name="custom">要包含的自定义字符，直接输入要包含的字符列表</param>
        ///<returns>指定长度的随机字符串</returns>
        public static string GetRandomString(int length, bool useNum, bool useLow, bool useUpp, bool useSpe, string custom)
        {
            byte[] b = new byte[4];
            new System.Security.Cryptography.RNGCryptoServiceProvider().GetBytes(b);
            Random r = new Random(BitConverter.ToInt32(b, 0));
            string s = null, str = custom;
            if (useNum == true) { str += "0123456789"; }
            if (useLow == true) { str += "abcdefghijklmnopqrstuvwxyz"; }
            if (useUpp == true) { str += "ABCDEFGHIJKLMNOPQRSTUVWXYZ"; }
            if (useSpe == true) { str += "!\"#$%&'()*+,-./:;<=>?@[\\]^_`{|}~"; }
            for (int i = 0; i < length; i++)
            {
                s += str.Substring(r.Next(0, str.Length - 1), 1);
            }
            return s;
        }

        #endregion
    }
}
