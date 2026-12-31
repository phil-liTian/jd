using Mc.Mall.Code;
using Mc.Park.Entity;
using Mc.Park.Enum;
using Mc.Park.Service.ContractModel;
using Mc.Park.Service.Repository;
using Mc.Park.ThirdParty.Util;
using Mc.PayCenter.Protocol;
using Mc.PayCenter.Protocol.Std;
using MongoDB.Driver;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service
{
    /// <summary>
    /// 京东白条
    /// </summary>
    public class JDPayCarService: BasicParkService
    {
        #region params
        /*******************测试使用，对接生产系统需要和网银申请相关生产证书，替换相应的值和文件*******************/

        public const String passWord_o = "123123";//秘钥文件密码
        public static String pri = "cert.pfx";//秘钥文件名（该文件包含公钥和私钥）
        public static String pub = "npp_11_API2_pro.cer";//代付证书文件名

        public static String passWord = "123123";//秘钥文件密码
        //public static String pri_Str = string.Empty;//秘钥
        //public static String pub_Str = string.Empty;//代付秘钥

        public static String pri_Str = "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";
        public static String pub_Str = "MIID9jCCAt6gAwIBAgIUBXY7rmjSUMHmPB0rzjrZUKjzJskwDQYJKoZIhvcNAQEFBQAwXjEYMBYGA1UEAwwPV2FuZ1lpbiBVc2VyIENBMR8wHQYDVQQLDBZXYW5nWWluIFNlY3VyaXR5Q2VudGVyMRQwEgYDVQQKDAtXYW5nWWluLmNvbTELMAkGA1UEBhMCQ04wHhcNMTUwNzIwMDg1NDAwWhcNMTYwNzE5MDg1NDAwWjBWMQ0wCwYDVQQLDAR0ZXN0MRcwFQYDVQQKDA53YW5neWluemFpeGlhbjEaMBgGCSqGSIb3DQEJARYLdGVzdEBqZC5jb20xEDAOBgNVBAMMB05QUEFQSTIwgZ0wDQYJKoZIhvcNAQEBBQADgYsAMIGHAoGBAJ/UKBHxYQx/W5qxY0FaN4q38CprRdHBeY4aEiN5B2QwE0za1hl6ssGdR5R8vg/hMHmqJHnITR1RkNc3A1TL3r4mNw+BeYqQy1qrab2XLf9ZCRNRFLqYPn8ax7oWXhuOY0V3yU7g34Uc/lQpPMkJqGUvf5jc90Sw0Kl7JMOS2NFdAgEDo4IBODCCATQwCQYDVR0TBAIwADALBgNVHQ8EBAMCBPAwbAYDVR0uBGUwYzBhoF+gXYZbaHR0cDovL3RvcGNhLmQuY2hpbmFiYW5rLmNvbS5jbi9wdWJsaWMvaXRydXNjcmw/Q0E9MUVFNDVCNzE2RDA5QTQ5MjgyQjEzNDZBMkNDM0M2MjczMTEzODBFQjBsBgNVHR8EZTBjMGGgX6BdhltodHRwOi8vdG9wY2EuZC5jaGluYWJhbmsuY29tLmNuL3B1YmxpYy9pdHJ1c2NybD9DQT0xRUU0NUI3MTZEMDlBNDkyODJCMTM0NkEyQ0MzQzYyNzMxMTM4MEVCMB8GA1UdIwQYMBaAFAisbwHuu77DlFc6adXcf69+HLTgMB0GA1UdDgQWBBSNQUP4dB00vbaKD6+XTAnbWeM9TjANBgkqhkiG9w0BAQUFAAOCAQEAAs7baBeFTd0H4zOzuZtQCYiVmxviExWxQ3EbLKb28UqVK1jBMVQqpm66YbdNjd0WoyzZUJMDg0cwiJpIMjxr//lGYhlOGvgP94VJQsmXt7ecAWNNV6L2e4rNTPqJzpE3gOoM3sJ7FoTKah+lgOUfpqOOU+bAMWYsTLluY8eixeznEvmKLLKUQWTL6kPtq1L0ZvpIUFb/KcZuQ8V1uMEZybRxJZmjFf2Ll3vwt8R3ab0ZfJrIyhX4u4H+laploA6/wddfH1wzCl9I9DW7cbheVBqu89PWMVU1P8hLPqaSQ6dzZRGA8N0D4R2+FTPNwon22S1Xm9noVniVfUkyoSyyjw==";

        public static String filePath = "D:/dev/";//存放证书文件的文件夹地址

        public static String accountUrl = "https://wapi.jd.com/interc/agreementSignAV";//请求url 前缀
        public static String signRequestUrl = "https://wapi.jd.com/interc/agreementSignV";//签约请求url
        public static String signComfireUrl = "https://wapi.jd.com/interc/agreementSignConfirmV";//签约请求url
        public static String payUrl = "https://wapi.jd.com/interc/agreementPayV";//交易扣款请求url
        public static String refundUrl = "https://wapi.jd.com/interB/agreementPayService/refundMe";//退款请求url
        public static String queryUrl = "https://wapi.jd.com/interc/tradeQueryV";//查询请求url
        public static String agreementQueryUrl = "https://wapi.jd.com/interc/agreementQueryV";//协议查询请求url
        public static String agreementCancelUrl = "https://wapi.jd.com/interc/agreementCancelV";//协议解约请求url

        public static String customerNo = "360080004001119323";//会员号
        public static String MerchantNo = "110081855010";//商户号
        public static String sha256Key = "PNyWlDedpWfbsGUGJOXQag4qo6io7Lgw";//验签密钥 签名key，测试环境测试的都是test，生产上一个会员对应一个key
        public static String templateNo = "360080004012963446"; //模板号360080004001119323_1
        public static String MD5KEY = "test123";// 密钥

        /*******************签名和加密方式*******************/
        public static string[] IGNORE = { "sign_type", "sign_data", "encrypt_type", "encrypt_data", "salt" };
        public const string encryptType_RSA = "RSA";//加密类型
        public const string encryptType_DES = "3DES";//加密类型
        public const string signType = "SHA-256";//签名类型

        /**************************** 新api接口通用参数 start ************************************/
        /** 会员号 key  **/
        public const string PARAM_MER_ID = "merId";
        /** 会员类型 key  **/
        public const string PARAM_MER_TYPE = "merType";
        /** 请求唯一标识 key  **/
        public const string PARAM_REQ_ID = "reqId";
        /** 请求时间 key  **/
        public const string PARAM_REQ_TIME = "reqTime";
        /** 字符集 key  **/
        public const string PARAM_CHARSET = "charset";
        /** 数据类型 key  **/
        public const string PARAM_FORMAT_TYPE = "formatType";
        /** 签名类型 key  **/
        public const string PARAM_SIGN_TYPE = "signType";
        /** 签名数据 key  **/
        public const string PARAM_SIGN = "sign";
        /** 加密类型 key  **/
        public const string PARAM_ENC_TYPE = "encType";
        /** 加密数据 key  **/
        public const string PARAM_ENC_DATA = "encData";

        /****************************通用信息 start ************************************/
        /** 字符集 **/
        public const string CHARSET_UTF8 = "UTF-8";
        /** 数据格式 **/
        public const string DATA_FORMAT_TYPE_JSON = "JSON";
        /** 签名类型 **/
        public const string SING_TYPE = "SHA-256";
        /** 加密类型-新api接口     证书加密  **/
        public const string ENCRYPT_TYPE_AP7 = "AP7";
        /** 会员类型（固定值）  **/
        public const string MER_TYPE_CCC = "CCC";
        
        /** POST数据类型  **/
        public const string ContentType = "application/x-www-form-urlencoded";
        #endregion


        /// <summary>
        /// 从支付中心获取账号信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="pid"></param>
        /// <returns></returns>
        public async Task GetJDPayParam(long mallID, long pid)
        {
            try
            {
                PayAccountCommonRequest payRequest = new PayAccountCommonRequest()
                {
                    MallId = mallID,
                    PayTarget = 3,
                    Channel = PayCenter.Enum.Std.PayChannel.JdNoSecPay.GetValue(),
                    RouteParam = new Dictionary<string, string>() { }
                };
                payRequest.RouteParam = new Dictionary<string, string>();
                payRequest.RouteParam.Add("ParkID", pid.ToString());
                payRequest.RouteParam.Add("parkingid", pid.ToString());
                var account = await Mc.PayCenter.Client.PayService.Instance.GetPayAccountCommonAsync(payRequest);

                if (account.Code == 1 && account.Data != null && account.Data.JdNoSecPayAccount != null)
                {
                    customerNo = account.Data.JdNoSecPayAccount.MerId;
                    MerchantNo = account.Data.JdNoSecPayAccount.MchId;
                    templateNo = account.Data.JdNoSecPayAccount.TemplateNo?? "";
                    passWord = account.Data.JdNoSecPayAccount.CertificatePwd;
                    pri_Str = account.Data.JdNoSecPayAccount.CertificateString;
                    pub_Str = account.Data.JdNoSecPayAccount.AgreementCertString;
                    MD5KEY = "test123"; //account.Data.JdNoSecPayAccount.PayKey;
                    sha256Key = account.Data.JdNoSecPayAccount.PayKey;
                }

                if (ConfigUtil.EnvironmentType == 0)
                {
                    //passWord = "123123";
                    //pri_Str = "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";
                    //pub_Str = "MIID9jCCAt6gAwIBAgIUBXY7rmjSUMHmPB0rzjrZUKjzJskwDQYJKoZIhvcNAQEFBQAwXjEYMBYGA1UEAwwPV2FuZ1lpbiBVc2VyIENBMR8wHQYDVQQLDBZXYW5nWWluIFNlY3VyaXR5Q2VudGVyMRQwEgYDVQQKDAtXYW5nWWluLmNvbTELMAkGA1UEBhMCQ04wHhcNMTUwNzIwMDg1NDAwWhcNMTYwNzE5MDg1NDAwWjBWMQ0wCwYDVQQLDAR0ZXN0MRcwFQYDVQQKDA53YW5neWluemFpeGlhbjEaMBgGCSqGSIb3DQEJARYLdGVzdEBqZC5jb20xEDAOBgNVBAMMB05QUEFQSTIwgZ0wDQYJKoZIhvcNAQEBBQADgYsAMIGHAoGBAJ/UKBHxYQx/W5qxY0FaN4q38CprRdHBeY4aEiN5B2QwE0za1hl6ssGdR5R8vg/hMHmqJHnITR1RkNc3A1TL3r4mNw+BeYqQy1qrab2XLf9ZCRNRFLqYPn8ax7oWXhuOY0V3yU7g34Uc/lQpPMkJqGUvf5jc90Sw0Kl7JMOS2NFdAgEDo4IBODCCATQwCQYDVR0TBAIwADALBgNVHQ8EBAMCBPAwbAYDVR0uBGUwYzBhoF+gXYZbaHR0cDovL3RvcGNhLmQuY2hpbmFiYW5rLmNvbS5jbi9wdWJsaWMvaXRydXNjcmw/Q0E9MUVFNDVCNzE2RDA5QTQ5MjgyQjEzNDZBMkNDM0M2MjczMTEzODBFQjBsBgNVHR8EZTBjMGGgX6BdhltodHRwOi8vdG9wY2EuZC5jaGluYWJhbmsuY29tLmNuL3B1YmxpYy9pdHJ1c2NybD9DQT0xRUU0NUI3MTZEMDlBNDkyODJCMTM0NkEyQ0MzQzYyNzMxMTM4MEVCMB8GA1UdIwQYMBaAFAisbwHuu77DlFc6adXcf69+HLTgMB0GA1UdDgQWBBSNQUP4dB00vbaKD6+XTAnbWeM9TjANBgkqhkiG9w0BAQUFAAOCAQEAAs7baBeFTd0H4zOzuZtQCYiVmxviExWxQ3EbLKb28UqVK1jBMVQqpm66YbdNjd0WoyzZUJMDg0cwiJpIMjxr//lGYhlOGvgP94VJQsmXt7ecAWNNV6L2e4rNTPqJzpE3gOoM3sJ7FoTKah+lgOUfpqOOU+bAMWYsTLluY8eixeznEvmKLLKUQWTL6kPtq1L0ZvpIUFb/KcZuQ8V1uMEZybRxJZmjFf2Ll3vwt8R3ab0ZfJrIyhX4u4H+laploA6/wddfH1wzCl9I9DW7cbheVBqu89PWMVU1P8hLPqaSQ6dzZRGA8N0D4R2+FTPNwon22S1Xm9noVniVfUkyoSyyjw==";
                    //MD5KEY = "test123";
                    //sha256Key = "PNyWlDedpWfbsGUGJOXQag4qo6io7Lgw";
                }
            }
            catch (Exception ex)
            {
                
            }
        }

        /// <summary>
        /// 获取车主平台绑定信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<JDPayBindInfoResponse> GetCUPBindStatus(JDPayBindInfoRequest request)
        {
            JDPayBindInfoResponse res = new JDPayBindInfoResponse();
            var model = await jdPayBindRepo.GetAsync(x => x.UID == request.UID && x.MallID == request.MallID && x.Status == CUPBindStatus.Normal);
            if (model != null)
            {
                res.Data = new JDPayBindInfoModel();
                res.Data.MallID = model.MallID;
                res.Data.OrderId = model.OrderId;
                res.Data.SignId = model.SignId;
                res.Data.Status = model.Status;
                res.Data.UID = model.UID;
            }
            return res;
        }

        /// <summary>
        /// 新增授权关系
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel> PostJDPayBind(PostJDPayBindRequest request)
        {
            ContractModel.ResponseModel res = new ContractModel.ResponseModel();

            var model = await jdPayBindRepo.GetAsync(x => x.UID == request.UID && x.MallID == request.MallID && x.Status == CUPBindStatus.Normal);
            if (model != null)
            {
                return res;
            }

            model = new JDPayBind();
            model.MallID = request.MallID;
            model.OrderId = request.OrderId;
            model.SignId = request.SignId;
            model.Status = CUPBindStatus.Normal;
            model.UID = request.UID;

            await jdPayBindRepo.InsertAsync(model);

            return res;
        }

        /// <summary>
        /// 删除绑定关系
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel> DelJDPayBind(JDPayBindInfoRequest request)
        {
            ContractModel.ResponseModel res = new ContractModel.ResponseModel();
            await jdPayBindRepo.FindOneAndUpdateAsync(x => x.UID == request.UID && x.MallID == request.MallID && x.Status == CUPBindStatus.Normal, x => x.Set(m => m.Status, CUPBindStatus.Delete));

            return res;
        }

        public async Task GetTokenCallback(string signNo, string cardNo, string bankCardType, string orderId)
        {
            string desc = string.Format("getToken回调：{0}，{1}，{2}，{3}", signNo, cardNo, bankCardType, orderId);
            ParkFeeOrderLog log = new ParkFeeOrderLog(new ParkFeeOrder { MallID = 10008, ParkID = 1 }, desc);
            await RepositoryContainer.Resolve<ParkFeeOrderLogRepo>().InsertAsync(log);
        }

        #region 京东支付无感支付


        /// <summary>
        /// 获取客户签约的协议号
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public string GetAgrNo(long uid)
        {
            return $"JDMC{uid}{DateTime.Now.ToString("yyyyMMddHHmmssffffff")}";
        }

        /// <summary>
        /// 查询支付协议
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<string>> QueryState(long mid, long uid,string outTradeNo = "")
        {
            string method = "QueryState";
            ContractModel.ResponseModel<string> res = new ContractModel.ResponseModel<string>();
            //协议号
            var model = await jdPayBindRepo.GetAsync(x => x.MallID == mid && x.UID == uid && x.Status == CUPBindStatus.Normal);
            string agreementNo = "";
            if (model != null)
            {
                outTradeNo = model.OrderId;
                agreementNo = model.SignId;
            }

            if (string.IsNullOrWhiteSpace(outTradeNo) && string.IsNullOrWhiteSpace(agreementNo))
            {
                res.Code = 0;
                res.Data = "N";
                res.Message = "暂无该用户车主平台记录";
                return res;
            }

            // 参数放入map
            SortedDictionary<String, String> mapStr = new SortedDictionary<String, String>();
            mapStr.AddOrPeplace("inCustomerNo", customerNo);
            mapStr.AddOrPeplace("outTradeNo", outTradeNo);
            mapStr.AddOrPeplace("agreementNo", agreementNo);
            mapStr.AddOrPeplace("inMerchantNo", MerchantNo);

            string responseText = await EncryptUtil.tradeRequestSSL(mid, method, TesBase.init(), mapStr, agreementQueryUrl);
            string resStr = string.Empty;
            try
            {
                // BUID:协议创建，WPAR：协议待审核，CLOS：协议关闭，FAIL：协议失败，FINI：协议生效
                resStr = EncryptUtil.verifySignAndReturn(responseText);
                JObject jobj = JObject.Parse(resStr);
                if ((string)jobj["code"] == "0000")
                {
                    res.Message = (string)jobj["desc"];
                    res.Data = (string)jobj["agreementStatus"] == "FINI" ? "Y" : "N";
                }
                else
                {
                    res.Code = 0;
                    res.Message = (string)jobj["rspMsg"];
                }
            }
            catch (Exception)
            {
                res.Code = 0;
                res.Message = responseText;
            }
            finally
            {
                await parkExternCallRepo.InsertAsync(new ParkExternCall()
                {
                    MallID = mid,
                    Method = "LogQueryState",
                    Request = "QueryState",
                    IsSuccess = true,
                    CreateTime = DateTime.Now,
                    InterfaceType = "车场-京东免密接口",
                    Keyword = $"{uid.ToString()}_{agreementNo}_{outTradeNo}",
                    Response = resStr,
                    StartTime = DateTime.Now.ToString("yyy-MM-dd HH:mm:ss"),
                    EndTime = DateTime.Now.ToString("yyy-MM-dd HH:mm:ss")
                });
            }

            return res;
        }

        public static BaseRepository.ParkExternCallRepo parkExternCallRepo =RepositoryContainer.Resolve<BaseRepository.ParkExternCallRepo>();

        /// <summary>
        /// 签订支付协议
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <param name="returnUrl">商户接收成功签约结果通知的地址</param>
        /// <param name="noticeUrl">返回商户地址，签约成功页面上返回商户按钮跳转地址，默认值：http://CMBNPRM，采用默认值的需要商户app拦截该请求，自行决定跳转交互</param>
        /// <returns></returns>
        public async Task<GetJDPayNetPaymentResponse> NetPayment(long mid, long uid, string returnUrl, string noticeUrl, string returnParams)
        {
            string method = "NetPayment";
            GetJDPayNetPaymentResponse res = new GetJDPayNetPaymentResponse();
            res.Data = new GetJDPayNetPaymentModel();
            //协议号
            var outTradeNo = GetAgrNo(uid);
            // 参数放入map
            SortedDictionary<String, String> mapStr = new SortedDictionary<String, String>();
            mapStr.AddOrPeplace("inMerchantNo", JDPayCarService.MerchantNo);
            mapStr.AddOrPeplace("inCustomerNo", JDPayCarService.customerNo);
            mapStr.AddOrPeplace("templateNo", JDPayCarService.templateNo);
            mapStr.AddOrPeplace("outTradeNo", outTradeNo);
            mapStr.AddOrPeplace("payTool", "COLL");
            mapStr.AddOrPeplace("customerType", "MOBLIE_NO"); //15510562515
            mapStr.AddOrPeplace("customerCode", ""); 
            mapStr.AddOrPeplace("pageType", "H5");
            mapStr.AddOrPeplace("returnUrl", returnUrl);
            mapStr.AddOrPeplace("notifyUrl", noticeUrl);
            mapStr.AddOrPeplace("tradeSubject", "账户签约");
            mapStr.AddOrPeplace("returnParams", returnParams);

            try
            {
                 
                    await parkExternCallRepo.InsertAsync(new ParkExternCall() {
                        MallID = mid,
                        Method = "LogNetPayment",
                        Request = "NetPayment",
                        IsSuccess = true,
                        CreateTime = DateTime.Now,
                        InterfaceType = "车场-京东免密接口",
                        Keyword = uid.ToString(),
                        Response = JsonConvert.SerializeObject(mapStr),
                        StartTime = DateTime.Now.ToString("yyy-MM-dd HH:mm:ss"),
                        EndTime = DateTime.Now.ToString("yyy-MM-dd HH:mm:ss")
                    });
            }
            catch (Exception)
            {
            }

            string responseText = await EncryptUtil.tradeRequestSSL(mid, method, TesBase.init(), mapStr, accountUrl);
            string resStr = string.Empty;
            try
            {
                resStr = EncryptUtil.verifySignAndReturn(responseText);
                JObject jobj = JObject.Parse(resStr);
                if ((string)jobj["code"] == "0000")
                {
                    res.Message = (string)jobj["desc"];
                    res.Data.url = (string)jobj["requestUrl"];
                    res.Data.jsondata = resStr;
                }
                else
                {
                    res.Code = 0;
                    res.Message = (string)jobj["rspMsg"];
                }
            }
            catch (Exception ex)
            {
                res.Code = 2;
                res.Message = responseText;
                //res.Message = string.IsNullOrWhiteSpace(responseText) ? ex.Message : responseText;
                return res;
            }
            finally
            {
                await parkExternCallRepo.InsertAsync(new ParkExternCall()
                {
                    MallID = mid,
                    Method = "LogNetPayment",
                    Request = "NetPayment",
                    IsSuccess = true,
                    CreateTime = DateTime.Now,
                    InterfaceType = "车场-京东免密接口",
                    Keyword = uid.ToString(),
                    Response = resStr,
                    StartTime = DateTime.Now.ToString("yyy-MM-dd HH:mm:ss"),
                    EndTime = DateTime.Now.ToString("yyy-MM-dd HH:mm:ss")
                });
            }
            return res;
        }


        /// <summary>
        /// 取消签订支付协议
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <param name="returnUrl">商户接收成功签约结果通知的地址</param>
        /// <param name="noticeUrl">返回商户地址，签约成功页面上返回商户按钮跳转地址，默认值：http://CMBNPRM，采用默认值的需要商户app拦截该请求，自行决定跳转交互</param>
        /// <returns></returns>
        public async Task<GetJDPayCancelPaymentResponse> CancelPayment(long mid, long uid)
        {
            string method = "CancelPayment";
            GetJDPayCancelPaymentResponse res = new GetJDPayCancelPaymentResponse() { Data = new GetJDPayCancelPaymentModel() };
            //通过uid换取对应的签约协议号agreementNo
            string agreementNo = string.Empty;
            var model = await jdPayBindRepo.GetAsync(x => x.UID == uid && x.MallID == mid && x.Status == CUPBindStatus.Normal);
            if(model != null)
            {
                agreementNo = model.SignId;
            }
            else
            {
                res.Code = 0;
                res.Data.Msg = "N";
                res.Message = "暂无该用户车主平台记录";
            }

            SortedDictionary<String, String> mapStr = new SortedDictionary<String, String>();
            mapStr.AddOrPeplace("inCustomerNo", customerNo);
            mapStr.AddOrPeplace("agreementNo", agreementNo);

            string responseText = await EncryptUtil.tradeRequestSSL(mid, method, TesBase.init(), mapStr, agreementCancelUrl);
            res.Code = 1;
            string resStr = string.Empty;
            try
            {
                resStr = EncryptUtil.verifySignAndReturn(responseText);
                JObject jobj = JObject.Parse(resStr);
                if ((string)jobj["code"] == "0000")
                {
                    res.Message = (string)jobj["desc"];
                    res.Data.Msg = (string)jobj["agreementStatus"] == "CLOS" ? "Y" : "N";
                    
                }
                else
                {
                    res.Code = 0;
                    res.Message = (string)jobj["desc"];
                }
            }
            catch (Exception)
            {
                res.Code = 0;
                res.Data.Msg = responseText;
            }
            finally
            {
                await parkExternCallRepo.InsertAsync(new ParkExternCall()
                {
                    MallID = mid,
                    Method = "LogCancelPayment",
                    Request = "CancelPayment",
                    IsSuccess = true,
                    CreateTime = DateTime.Now,
                    InterfaceType = "车场-京东免密接口",
                    Keyword = uid.ToString(),
                    Response = resStr,
                    StartTime = DateTime.Now.ToString("yyy-MM-dd HH:mm:ss"),
                    EndTime = DateTime.Now.ToString("yyy-MM-dd HH:mm:ss")
                });
            }

            return res;
        }

        /// <summary>
        /// 签约回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task JDPaymentCallBack(JDNetPaymentCallBackRequest request)
        {
            string data = string.Empty;
            if (!string.IsNullOrWhiteSpace(request.data))
            {
                try
                {
                    data = DateUtil.DecodeBase64("UTF-8", request.data);
                    JObject jobj = JObject.Parse(data);
                    if ((string)jobj["code"] == "0000")
                    {
                        var agreementNo = (string)jobj["agreementNo"];
                        var outTradeNo = (string)jobj["outTradeNo"];
                        var returnParams = (string)jobj["returnParams"];
                        if (!string.IsNullOrWhiteSpace(returnParams) && returnParams.Split('|').Length == 3)
                        {
                            PostJDPayBindRequest postRequest = new PostJDPayBindRequest();
                            long.TryParse(returnParams.Split('|')[0], out long mallid);
                            long.TryParse(returnParams.Split('|')[1], out long uid);
                            var model = await jdPayBindRepo.GetAsync(x => x.UID == uid && x.MallID == mallid);
                            if (model == null)
                            {
                                postRequest.MallID = mallid;
                                postRequest.UID = uid;
                                postRequest.OrderId = outTradeNo;
                                postRequest.SignId = agreementNo;
                                await PostJDPayBind(postRequest);
                            }
                            else
                            {
                                await jdPayBindRepo.FindOneAndUpdateAsync(x => x.UID == uid && x.MallID == mallid
                                , x => x.Set(m => m.Status, CUPBindStatus.Normal).Set(m => m.SignId, agreementNo).Set(m => m.UpdateTime, DateTime.Now));
                            }
                        }
                        else
                        {
                            //没有返回值，存下协议号
                            PostJDPayBindRequest postRequest = new PostJDPayBindRequest();
                            postRequest.MallID = 0;
                            postRequest.UID = 0;
                            postRequest.OrderId = outTradeNo;
                            postRequest.SignId = agreementNo;
                            await PostJDPayBind(postRequest);
                        }
                    }
                }
                catch
                {
                }
                finally
                {
                    await parkExternCallRepo.InsertAsync(new ParkExternCall()
                    {
                        MallID = 0,
                        Method = "LogJDPaymentCallBack",
                        Request = "JDPaymentCallBack",
                        IsSuccess = true,
                        CreateTime = DateTime.Now,
                        InterfaceType = "车场-京东免密接口",
                        Keyword = "",
                        Response = data,
                        StartTime = DateTime.Now.ToString("yyy-MM-dd HH:mm:ss"),
                        EndTime = DateTime.Now.ToString("yyy-MM-dd HH:mm:ss")
                    });
                }
            }
        }

        #endregion
    }

    public static class DictionnaryExtensionMethodClass
    {
        /// <summary>
        /// SortedDictionary的扩展方法，将键和值添加或替换到字典中：如果不存在，则添加；存在，则替换
        /// </summary>
        public static SortedDictionary<TKey, TValue> AddOrPeplace<TKey, TValue>(this SortedDictionary<TKey, TValue> dict, TKey key, TValue value)
        {
            dict[key] = value;
            return dict;
        }

        /// <summary>
        /// SortedDictionary的扩展方法，根据key获取对应的值，如果不存在，返回null
        /// </summary>
        public static TValue getVaule<TKey, TValue>(this SortedDictionary<TKey, TValue> dict, TKey key)
        {
            if (dict.ContainsKey(key))
            {
                return dict[key];
            }
            return default(TValue);
        }

        /// <summary>
        /// Dictionary的扩展方法，将键和值添加或替换到字典中：如果不存在，则添加；存在，则替换
        /// </summary>
        public static Dictionary<TKey, TValue> AddOrPeplace<TKey, TValue>(this Dictionary<TKey, TValue> dict, TKey key, TValue value)
        {
            dict[key] = value;
            return dict;
        }
    }

    public static class SignUtil
    {
        /// <summary>
        /// RSA加密
        /// </summary>
        /// <param name="dic">数据</param>
        /// <param name="priPath">用户秘钥文件地址，pfx格式文件</param>
        /// <param name="pubPath">代付证书文件地址，cer格式文件</param>
        /// <param name="password">用户秘钥文件（pfx）的密码</param>
        /// <returns>加密后数据字符串</returns>
        public static string EncryptDataRSA(SortedDictionary<String, String> dic, string priPath, string pubPath, string password)
        {
            string strSerializeJSON = JsonConvert.SerializeObject(dic);
            byte[] data = Encoding.UTF8.GetBytes(strSerializeJSON);
            try
            {
                //string strPfxBase64 = JDSecurity.GetFileBase64(priPath);
                //string strPubCertBase64 = JDSecurity.GetFileBase64(pubPath);

                string strPfxBase64 = priPath;
                string strPubCertBase64 = pubPath;

                //strPfxBase64 = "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";
                //strPubCertBase64 = "MIID9jCCAt6gAwIBAgIUBXY7rmjSUMHmPB0rzjrZUKjzJskwDQYJKoZIhvcNAQEFBQAwXjEYMBYGA1UEAwwPV2FuZ1lpbiBVc2VyIENBMR8wHQYDVQQLDBZXYW5nWWluIFNlY3VyaXR5Q2VudGVyMRQwEgYDVQQKDAtXYW5nWWluLmNvbTELMAkGA1UEBhMCQ04wHhcNMTUwNzIwMDg1NDAwWhcNMTYwNzE5MDg1NDAwWjBWMQ0wCwYDVQQLDAR0ZXN0MRcwFQYDVQQKDA53YW5neWluemFpeGlhbjEaMBgGCSqGSIb3DQEJARYLdGVzdEBqZC5jb20xEDAOBgNVBAMMB05QUEFQSTIwgZ0wDQYJKoZIhvcNAQEBBQADgYsAMIGHAoGBAJ/UKBHxYQx/W5qxY0FaN4q38CprRdHBeY4aEiN5B2QwE0za1hl6ssGdR5R8vg/hMHmqJHnITR1RkNc3A1TL3r4mNw+BeYqQy1qrab2XLf9ZCRNRFLqYPn8ax7oWXhuOY0V3yU7g34Uc/lQpPMkJqGUvf5jc90Sw0Kl7JMOS2NFdAgEDo4IBODCCATQwCQYDVR0TBAIwADALBgNVHQ8EBAMCBPAwbAYDVR0uBGUwYzBhoF+gXYZbaHR0cDovL3RvcGNhLmQuY2hpbmFiYW5rLmNvbS5jbi9wdWJsaWMvaXRydXNjcmw/Q0E9MUVFNDVCNzE2RDA5QTQ5MjgyQjEzNDZBMkNDM0M2MjczMTEzODBFQjBsBgNVHR8EZTBjMGGgX6BdhltodHRwOi8vdG9wY2EuZC5jaGluYWJhbmsuY29tLmNuL3B1YmxpYy9pdHJ1c2NybD9DQT0xRUU0NUI3MTZEMDlBNDkyODJCMTM0NkEyQ0MzQzYyNzMxMTM4MEVCMB8GA1UdIwQYMBaAFAisbwHuu77DlFc6adXcf69+HLTgMB0GA1UdDgQWBBSNQUP4dB00vbaKD6+XTAnbWeM9TjANBgkqhkiG9w0BAQUFAAOCAQEAAs7baBeFTd0H4zOzuZtQCYiVmxviExWxQ3EbLKb28UqVK1jBMVQqpm66YbdNjd0WoyzZUJMDg0cwiJpIMjxr//lGYhlOGvgP94VJQsmXt7ecAWNNV6L2e4rNTPqJzpE3gOoM3sJ7FoTKah+lgOUfpqOOU+bAMWYsTLluY8eixeznEvmKLLKUQWTL6kPtq1L0ZvpIUFb/KcZuQ8V1uMEZybRxJZmjFf2Ll3vwt8R3ab0ZfJrIyhX4u4H+laploA6/wddfH1wzCl9I9DW7cbheVBqu89PWMVU1P8hLPqaSQ6dzZRGA8N0D4R2+FTPNwon22S1Xm9noVniVfUkyoSyyjw==";

                String res = JDSecurity.SignEnvelop(strPfxBase64, password, strPubCertBase64, data);
                return res;


            }
            catch (Exception e)
            {
                throw e;
            }

        }

        /// <summary>
        /// 数据签名
        /// </summary>
        /// <param name="dic">请求数据</param>
        /// <param name="algorithm">签名方式 SHA，SHA-256</param>
        /// <param name="salt">签名秘钥</param>
        /// <returns>签名后数据</returns>
        public static string sign(SortedDictionary<String, String> dic, String algorithm, String salt)
        {
            string linkString = map2LinkString(dic);
            string data = linkString + salt;
            return digestData(data, algorithm);
        }



        private static string digestData(string data, string algorithm)
        {
            byte[] cryByte = null;
            byte[] sourceByte = Encoding.UTF8.GetBytes(data);
            if ("".Equals(algorithm) || null == algorithm)
            {
                return "";
            }
            if ("SHA".Equals(algorithm))
            {
                cryByte = digestSHA(sourceByte);
            }
            else if ("SHA-256".Equals(algorithm) || "SHA256".Equals(algorithm))
            {
                cryByte = digestSHA256(sourceByte);
            }
            return byteToHexStr(cryByte);
        }

        //SHA签名加密
        private static byte[] digestSHA(byte[] sourceByte)
        {
            SHA1 sha = new SHA1CryptoServiceProvider();
            byte[] cryByte = sha.ComputeHash(sourceByte);
            return cryByte;
        }

        //SHA-256签名加密
        private static byte[] digestSHA256(byte[] sourceByte)
        {
            SHA256 sha256 = new SHA256CryptoServiceProvider();
            byte[] cryByte = sha256.ComputeHash(sourceByte);
            return cryByte;
        }

        //将数组转换成16进制字符串
        private static string byteToHexStr(byte[] bytes)
        {
            string returnStr = "";
            if (bytes != null)
            {
                for (int i = 0; i < bytes.Length; i++)
                {
                    returnStr += bytes[i].ToString("X2");
                }
            }
            return returnStr;
        }
        /// <summary>
        /// 拼装需要签名数据的字符串
        /// 签名数据要求根据属性升序排序组合字符串如a=xx&b=xx&c=xx,SortedDictionary默认是根据key进行升序排序的数据集合,直接遍历取数据拼装
        /// </summary>
        /// <param name="dic">请求数据</param>
        /// <returns>拼装后的字符串</returns>
        public static string map2LinkString(SortedDictionary<String, String> dic)
        {
            bool isFirst = true;
            string link = "";
            foreach (KeyValuePair<string, string> kv in dic)
            {
                bool falg = false;
                for (int i = 0; i < JDPayCarService.IGNORE.Length; i++)
                {
                    if (JDPayCarService.IGNORE[i].Equals(kv.Key))
                    {
                        falg = true;
                        break;
                    }
                }
                if (falg || null == kv.Value || "" == kv.Value)
                {
                    continue;
                }
                if (!isFirst)
                {
                    link += "&";
                }
                link += kv.Key + "=" + kv.Value;
                if (isFirst)
                {
                    isFirst = false;
                }
            }
            return link;
        }
        /// <summary>
        /// 验证签名
        /// </summary>
        /// <param name="signStr">原签名</param>
        /// <param name="dic">返回数据</param>
        /// <param name="algorithm">签名类型 SHA SHA-256</param>
        /// <param name="salt">签名秘钥</param>
        /// <returns>true 验证成功，false 验证失败</returns>
        public static bool verify(String signStr, SortedDictionary<String, String> dic, String algorithm, String salt)
        {
            if ("".Equals(signStr) || null == signStr || null == dic || dic.Count == 0)
            {
                return false;
            }
            string newsign = sign(dic, algorithm, salt);
            return signStr.Equals(newsign);
        }
    }

    public class EncryptUtil
    {
        public async static Task<string> tradeRequestSSL(long mid, string method, SortedDictionary<string, string> baseParams, SortedDictionary<string, string> mapStr, string url)
        {
            string responseText = "";
            try
            {
                string signType = JDPayCarService.SING_TYPE;//签名类型
                string encryptionType = JDPayCarService.ENCRYPT_TYPE_AP7;

                //string rootPath = JDPayCarService.filePath;//证书文件存放路径
                //string priCert = rootPath + JDPayCarService.pri;
                //string pubCert = rootPath + JDPayCarService.pub;
                //string res = SignUtil.EncryptDataRSA(mapStr, priCert, pubCert, JDPayCarService.passWord);
                string res = SignUtil.EncryptDataRSA(mapStr, JDPayCarService.pri_Str, JDPayCarService.pub_Str, JDPayCarService.passWord);

                baseParams.AddOrPeplace(JDPayCarService.PARAM_ENC_DATA, res);
                baseParams.AddOrPeplace(JDPayCarService.PARAM_ENC_TYPE, encryptionType);
                string sign = SignUtil.sign(baseParams, signType, JDPayCarService.sha256Key);
                baseParams.AddOrPeplace(JDPayCarService.PARAM_SIGN, sign);
                baseParams.AddOrPeplace(JDPayCarService.PARAM_SIGN_TYPE, signType);

                StringBuilder buffer = new StringBuilder();
                try
                {
                    //如果需要POST数据 
                    if (!(baseParams == null || baseParams.Count == 0))
                    {
                        int i = 0;
                        foreach (string key in baseParams.Keys)
                        {
                            String ss = System.Web.HttpUtility.UrlEncode(baseParams[key]);//用UrlEncode进行编码
                            if (i > 0)
                            {
                                buffer.AppendFormat("&{0}={1}", key, ss);
                            }
                            else
                            {
                                buffer.AppendFormat("{0}={1}", key, ss);
                            }
                            i++;
                        }

                    }
                }
                catch (Exception)
                {
                    responseText = "2";
                }

                try
                {
                    var result = await HttpRequestUtil.SendRequestNuget(mid, method, url, buffer.ToString(), JDPayCarService.ContentType, "POST", 6000);
                    if (result.Code == 1)
                    {
                        responseText = result.Data.Response;
                    }
                    else
                    {
                        responseText = "返回数据失败";
                    }
                }
                catch (Exception ex)
                {
                    responseText = "返回数据失败";
                }
            }
            catch(Exception ex)
            {
                responseText = "返回数据失败123";
            }
            return responseText;
        }
        public static string verifySignAndReturn(string responseText)
        {
            SortedDictionary<String, String> dic = new SortedDictionary<String, String>();
            if (null == responseText || "".Equals(responseText))
            {
                dic.AddOrPeplace("response_code", "RETURN_PARAM_NULL");
                dic.AddOrPeplace("response_message", "返回数据为空");
                return dic.ToString();
            }

            dic = JsonConvert.DeserializeObject<SortedDictionary<String, String>>(responseText);

            string algorithm = dic.getVaule("signType");
            string sign = dic.getVaule("sign");
            dic.Remove("sign");
            string data = dic.getVaule("data");
            data = DateUtil.DecodeBase64("UTF-8", data);
            bool falg = SignUtil.verify(sign, dic, algorithm, JDPayCarService.sha256Key);
            if (falg)
            {
                return data;
            }
            else
            {
                return null;
            }
        }
    }

    public class DateUtil
    {
        /**
         * 获取现在时间
         *
         * @return返回字符串格式 yyyyMMddTHHmmss
         */
        public static String getStringDate()
        {
            DateTime date = DateTime.Now;
            String formatter1 = date.ToString("yyyyMMdd", DateTimeFormatInfo.InvariantInfo);
            String formatter2 = date.ToString("HHmmss", DateTimeFormatInfo.InvariantInfo);
            String dateString = formatter1 + "T" + formatter2;
            return dateString;
        }
        ///编码
        public static string EncodeBase64(string code_type, string code)
        {
            string encode = "";
            byte[] bytes = Encoding.GetEncoding(code_type).GetBytes(code);
            try
            {
                encode = Convert.ToBase64String(bytes);
            }
            catch
            {
                encode = code;
            }
            return encode;
        }
        ///解码
        public static string DecodeBase64(string code_type, string code)
        {
            string decode = "";
            byte[] bytes = Convert.FromBase64String(code);
            try
            {
                decode = Encoding.GetEncoding(code_type).GetString(bytes);
            }
            catch
            {
                decode = code;
            }
            return decode;
        }
    }

    public class TesBase
    {
        public static SortedDictionary<string, string> baseParams = new SortedDictionary<string, string>();

        public static SortedDictionary<string, string> init()
        {
            baseParams = new SortedDictionary<string, string>();
            baseParams.AddOrPeplace(JDPayCarService.PARAM_MER_ID, JDPayCarService.customerNo);
            baseParams.AddOrPeplace(JDPayCarService.PARAM_MER_TYPE, JDPayCarService.MER_TYPE_CCC);
            baseParams.AddOrPeplace(JDPayCarService.PARAM_REQ_ID, CreateRandomCode(20));
            baseParams.AddOrPeplace(JDPayCarService.PARAM_REQ_TIME, DateUtil.getStringDate());
            baseParams.AddOrPeplace(JDPayCarService.PARAM_CHARSET, JDPayCarService.CHARSET_UTF8);
            baseParams.AddOrPeplace(JDPayCarService.PARAM_FORMAT_TYPE, JDPayCarService.DATA_FORMAT_TYPE_JSON);
            baseParams.AddOrPeplace(JDPayCarService.PARAM_ENC_TYPE, JDPayCarService.ENCRYPT_TYPE_AP7);
            baseParams.AddOrPeplace(JDPayCarService.PARAM_SIGN_TYPE, JDPayCarService.SING_TYPE);
            return baseParams;
        }
        public static string CreateRandomCode(int codeCount)
        {
            string allChar = "0,1,2,3,4,5,6,7,8,9,A,B,C,D,E,F,G,H,I,J,K,L,M,N,O,P,Q,R,S,T,U,W,X,Y,Z";
            //里面的字符你可以自己加啦
            string[] allCharArray = allChar.Split(',');
            string randomCode = "";
            int temp = -1;
            Random random = new Random();
            for (int i = 0; i < codeCount; i++)
            {
                if (temp != -1)
                {
                    random = new Random(i * temp * (int)DateTime.Now.Ticks);
                }
                int t = random.Next(35);
                if (temp == t)
                {
                    return CreateRandomCode(codeCount);
                }
                temp = t;
                randomCode += allCharArray[temp];
            }
            return randomCode;
        }
    }
}
