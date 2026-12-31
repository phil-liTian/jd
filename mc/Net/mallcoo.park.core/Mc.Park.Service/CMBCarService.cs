using Mallcoo.AspNetCore;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.Enum;
using Mc.Park.Enum.Task;
using Mc.Park.Service.ContractModel;
using Mc.Park.Service.Repository;
using Mc.Park.ThirdParty.Util;
using Mc.PayCenter.Protocol.Std;
using MongoDB.Driver;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using McThird = Mc.Park.ThirdParty;
namespace Mc.Park.Service
{
    public class CMBCarService : BasicParkService
    {
        //支付中心 18516078972    mk123456
        string payCenterUrl =Mallcoo.AspNetCore.ConfigurationManager.AppSettings["PayCenterUrl"];
        //string cmbBaseUrl = "https://api.cmburl.cn:8065/cmbwh/scene";
        //string cmbAPPID = "cb7a67c7-6a9d-4647-9b0e-4a006bf95a10";
        //string cmbAPPsecret = "18d054a9-3949-4b26-85ce-b6d54f18ea58";
        string cmbBaseUrl = "https://api.cmbchina.com/cmbwh/scene";
        string cmbAPPID = "4e3b15b0-96d7-4403-9353-3bc2a0c3fb8c";
        string cmbAPPsecret = "684be5dd-9e07-4780-a44a-4048f7a1683d";
        private string cmbverify = "SHA256Verify";

        private static string BranchNo = "";//"0027";//商户分行号，4位数字  0027000205
        private static string MerchantNo = "";//"000205";//商户号，6位数字
        private static string agrNo = "";//客户签约的协议号  CMB+mallid+userid
        private static string privateKey = "";//"Mallcoo123123123";
        private static string queryStateUrl_test = "http://mobiletest.cmburl.cn/CmbBank_B2B/UI/NetPay/DoBusiness.ashx";
        private static string queryStateUrl = "https://b2b.cmbchina.com/CmbBank_B2B/UI/NetPay/DoBusiness.ashx";

        private static string netPaymentUrl_test = "http://121.15.180.66:801/netpayment/BaseHttp.dll?MB_OSNPSign_Json";
        private static string netPaymentUrl = "https://netpay.cmbchina.com/netpayment/BaseHttp.dll?MB_OSNPSign_Json";
        private const string contentType = "application/x-www-form-urlencoded";

        private static string cancelPaymentUrl_test = "http://mobiletest.cmburl.cn/CmbBank_B2B/UI/NetPay/DoBusiness.ashx";
        private static string cancelPaymentUrl = "https://b2b.cmbchina.com/CmbBank_B2B/UI/NetPay/DoBusiness.ashx";

        public async Task GetCMBPayParam(long mallID, long pid)
        {

            PayAccountCommonRequest payRequest = new PayAccountCommonRequest()
            {
                MallId = mallID,
                PayTarget = 3,
                Channel = PayCenter.Enum.Std.PayChannel.CmbPay.GetValue(),
                RouteParam = new Dictionary<string, string>() { }
            };
            payRequest.RouteParam = new Dictionary<string, string>();
            payRequest.RouteParam.Add("ParkID", pid.ToString());
            payRequest.RouteParam.Add("parkingid", pid.ToString());
            var account = await Mc.PayCenter.Client.PayService.Instance.GetPayAccountCommonAsync(payRequest);

            if (account.Code == 1 && account.Data != null && account.Data.CmbPayAccount != null)
            {
                BranchNo = account.Data.CmbPayAccount.BranchNo;
                MerchantNo = account.Data.CmbPayAccount.MerchantNo;
                privateKey = account.Data.CmbPayAccount.PrivateKey;
            }

            if (ConfigUtil.EnvironmentType == 0)
            {
                queryStateUrl = queryStateUrl_test;
                netPaymentUrl = netPaymentUrl_test;
                cancelPaymentUrl = cancelPaymentUrl_test;
            }
        }

        /// <summary>
        /// 获取银联车主平台绑定信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CMBBindInfoResponse> GetCMBBindStatus(CMBBindInfoRequest request)
        {
            CMBBindInfoResponse res = new CMBBindInfoResponse();
            var model = await cmbBindRepo.GetAsync(x => x.UID == request.UID && x.MallID == request.MallID && x.PlateNo == request.PlateNo && x.Status == CUPBindStatus.Normal);
            if (model != null)
            {
                res.Data = new CUPBindInfoModel();
                res.Data.MallID = model.MallID;
                //res.Data.OrderId = model.OrderId;
                //res.Data.SignId = model.SignId;
                res.Data.Status = model.Status;
                res.Data.UID = model.UID;
                res.Data.PlateNo = model.PlateNo;
            }
            return res;
        }

        /// <summary>
        /// 新增授权关系
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel> PostCMBBind(PostCMBBindRequest request)
        {
            ContractModel.ResponseModel res = new ContractModel.ResponseModel();
            var model = await cmbBindRepo.GetAsync(x => x.UID == request.UID && x.MallID == request.MallID && x.PlateNo == request.PlateNo && x.Status == CUPBindStatus.Normal);
            if (model != null)
            {
                return res;
            }

            model = new CMBBind();
            model.MallID = request.MallID;
            //model.OrderId = request.OrderId;
            //model.SignId = request.SignId;
            model.Status = CUPBindStatus.Normal;
            model.PlateNo = request.PlateNo;
            if (!string.IsNullOrWhiteSpace(request.Mobile))
            {
                model.Mobile = request.Mobile;
            }
            else
            {
                // 查询对应的手机号
                string Mobile = string.Empty;
                #region 用户信息
                UserGetResponse user = new UserGetResponse();
                MallCardGetResponse mallCard = new MallCardGetResponse();
                //获取用户
                user = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = request.MallID, UID = request.UID });
                if (user.Data != null && !string.IsNullOrWhiteSpace(user.Data.Mobile))
                {
                    Mobile = user.Data.Mobile;
                }
                else
                {
                    //获取会员卡
                    mallCard = await ClientUser.Service.StandardClient.APIClient.GetInstance.GetMallCardAsync(new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID, ISRealBonus = false });
                    if (mallCard.Code == 1 && mallCard.Data != null && mallCard.Data.SyncState == ClientUser.Enum.SyncState.Success)
                    {
                        var mallCardRes = mallCard.Data;
                        if (!string.IsNullOrWhiteSpace(mallCardRes.Mobile))
                        {
                            Mobile = mallCardRes.Mobile;
                        }
                    }
                }

                #endregion
                model.Mobile = Mobile;
            }
            model.UID = request.UID;

            await cmbBindRepo.InsertAsync(model);

            return res;
        }

        /// <summary>
        /// 删除绑定关系
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel> DelCMBBind(CMBBindInfoRequest request)
        {
            ContractModel.ResponseModel res = new ContractModel.ResponseModel();
            await cmbBindRepo.FindOneAndDeleteAsync(x => x.UID == request.UID && x.MallID == request.MallID && x.Status == CUPBindStatus.Normal);

            return res;
        }

        public async Task GetTokenCallback(string signNo, string cardNo, string bankCardType, string orderId)
        {
            string desc = string.Format("getToken回调：{0}，{1}，{2}，{3}", signNo, cardNo, bankCardType, orderId);
            ParkFeeOrderLog log = new ParkFeeOrderLog(new ParkFeeOrder { MallID = 10008, ParkID = 1 }, desc);
            await RepositoryContainer.Resolve<ParkFeeOrderLogRepo>().InsertAsync(log);
        }

        #region 招商银行无感支付
        /// <summary>
        /// 获取客户签约的协议号
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public string GetAgrNo(long mid,long uid)
        {
            string res = string.Format("CMB{0}{1}", mid, uid);
            return res;
        }

        /// <summary>
        /// 查询支付协议 免密标识，Y表示开通免密支付 N表示不开通免密支付。协议存在，才返回此字段
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<string>> QueryState(long mid,long uid)
        {
            string method = "QueryState";
            ContractModel.ResponseModel<string> res = new ContractModel.ResponseModel<string>();
            try
            {
                var reqData = new
                {
                    dateTime = DateTime.Now.ToString("yyyyMMddHHmmss"),
                    txCode = "CMCX",
                    branchNo = BranchNo,
                    merchantNo = MerchantNo,
                    agrNo = GetAgrNo(mid, uid),
                    merchantSerialNo = DateTime.Now.ToString("yyyyMMddHHmmssffffff")
                };
                var parms = new
                {
                    charset = "UTF-8",
                    jsonRequestData = new
                    {
                        version = "1.0",
                        sign = GetQuerySign(reqData.dateTime, reqData.txCode, reqData.branchNo, reqData.merchantNo, reqData.agrNo, reqData.merchantSerialNo),
                        signType = "SHA-256",
                        reqData = reqData
                    }
                };
                string body = string.Format("jsonRequestData={0}&charset=utf-8", JsonConvert.SerializeObject(parms.jsonRequestData));

                string url = queryStateUrl;

                var result = await HttpRequestUtil.SendRequestNuget(mid, method, url, body, contentType, "POST", 6000);
                if (result.Code == 1)
                {
                    JObject jobj = JObject.Parse(result.Data.Response);

                    JObject rspData = JObject.Parse(jobj["rspData"].ToString());


                    if ((string)rspData["rspCode"] == "SUC0000")
                    {
                        Dictionary<string, string> resParms = new Dictionary<string, string>();
                        resParms.Add("rspCode", (string)rspData["rspCode"]);
                        resParms.Add("rspMsg", (string)rspData["rspMsg"]);
                        resParms.Add("dateTime", (string)rspData["dateTime"]);
                        resParms.Add("merchantSerialNo", (string)rspData["merchantSerialNo"]);
                        resParms.Add("agrNo", (string)rspData["agrNo"]);
                        resParms.Add("userSignDateTime", (string)rspData["userSignDateTime"]);
                        resParms.Add("userPidType", (string)rspData["userPidType"]);
                        resParms.Add("userPidHash", (string)rspData["userPidHash"]);
                        resParms.Add("noPwdPay", (string)rspData["noPwdPay"]);
                        string resSignContent = GetSignContent(resParms);
                        resSignContent += "&" + privateKey;
                        var resShadata = Sha256(resSignContent).ToUpper();
                        string resSign = (string)jobj["sign"];
                        if (resShadata != resSign)
                        {
                            res.Code = 0;
                            res.Message = "数据来源不正确";
                            return res;
                        }
                        string noPwdPay = (string)rspData["noPwdPay"];
                        res.Data = noPwdPay;
                    }
                    else
                    {
                        res.Code = 0;
                        res.Message = (string)rspData["rspMsg"];
                    }
                }
            }
            catch(Exception ex)
            {
                //招行接口偶尔不返回数据
                res.Code = 0;
                res.Message = "招行接口没有正常返回数据";
                return res;
            }
            return res;
        }
        
        /// <summary>
        /// 生成签名
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public string GetQuerySign(string dateTime,string txCode, string branchNo
            , string merchantNo, string agrNo, string merchantSerialNo)
        {
            Dictionary<string, string> parms = new Dictionary<string, string>();
            parms.Add("dateTime", dateTime);
            parms.Add("txCode", txCode);
            parms.Add("branchNo", branchNo);
            parms.Add("merchantNo", merchantNo);
            parms.Add("agrNo", agrNo);
            parms.Add("merchantSerialNo", merchantSerialNo);

            /*以下为招行文档上的文字
             * 将商户签名密钥增加“&”附加到待签名字符串后，按指定签名算法进行运算。
             * 假设待签名字符串为strToSign，商户密钥为merkey,算法为sha256，对strToSign&merkey进行sha256签名运算获得签名结果byte数组，将byte数组转换为16进制即为最终的签名结果。
             */
            string signContent = GetSignContent(parms);
            signContent += "&"+ privateKey;

            var shadata = Sha256(signContent).ToUpper();
            

            return shadata;
        }

        public string GetNetPaymentSign(string dateTime, string merchantSerialNo, string agrNo
            , string branchNo, string merchantNo, string returnUrl, string noticeUrl,string noticePara)
        {
            Dictionary<string, string> parms = new Dictionary<string, string>();
            parms.Add("dateTime", dateTime);
            parms.Add("merchantSerialNo", merchantSerialNo);
            parms.Add("agrNo", agrNo);
            parms.Add("branchNo", branchNo);
            parms.Add("merchantNo", merchantNo);
            parms.Add("returnUrl", returnUrl);
            parms.Add("noticeUrl", noticeUrl);
            parms.Add("noticePara", noticePara);

            /*以下为招行文档上的文字
             * 将商户签名密钥增加“&”附加到待签名字符串后，按指定签名算法进行运算。
             * 假设待签名字符串为strToSign，商户密钥为merkey,算法为sha256，对strToSign&merkey进行sha256签名运算获得签名结果byte数组，将byte数组转换为16进制即为最终的签名结果。
             */
            string signContent = GetSignContent(parms);
            signContent += "&" + privateKey;

            var shadata = Sha256(signContent).ToUpper();


            return shadata;
        }
        
        public string GetCancelPaymentSign(string dateTime, string merchantSerialNo, string agrNo
            , string branchNo, string merchantNo, string txCode)
        {
            Dictionary<string, string> parms = new Dictionary<string, string>();
            parms.Add("dateTime", dateTime);
            parms.Add("merchantSerialNo", merchantSerialNo);
            parms.Add("agrNo", agrNo);
            parms.Add("branchNo", branchNo);
            parms.Add("merchantNo", merchantNo);
            parms.Add("txCode", txCode);

            /*以下为招行文档上的文字
             * 将商户签名密钥增加“&”附加到待签名字符串后，按指定签名算法进行运算。
             * 假设待签名字符串为strToSign，商户密钥为merkey,算法为sha256，对strToSign&merkey进行sha256签名运算获得签名结果byte数组，将byte数组转换为16进制即为最终的签名结果。
             */
            string signContent = GetSignContent(parms);
            signContent += "&" + privateKey;

            var shadata = Sha256(signContent).ToUpper();


            return shadata;
        }
        /// <summary>
        /// 签订支付协议（未安装招商银行APP）
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <param name="returnUrl">商户接收成功签约结果通知的地址</param>
        /// <param name="noticeUrl">返回商户地址，签约成功页面上返回商户按钮跳转地址，默认值：http://CMBNPRM，采用默认值的需要商户app拦截该请求，自行决定跳转交互</param>
        /// <returns></returns>
        public async Task<GetCMBNetPaymentResponse> NetPayment(long mid,long uid,string returnUrl,string noticeUrl,string noticePara)
        {
            string method = "NetPayment";
            GetCMBNetPaymentResponse res = new GetCMBNetPaymentResponse();
            var reqData = new
            {
                agrNo = GetAgrNo(mid, uid),
                branchNo = BranchNo,
                dateTime = DateTime.Now.ToString("yyyyMMddHHmmss"),
                merchantNo = MerchantNo,
                merchantSerialNo = DateTime.Now.ToString("yyyyMMddHHmmssffffff"),
                noticeUrl = noticeUrl,
                noticePara = noticePara,
                returnUrl = returnUrl,
            };
            var parms = new
            {
                charset = "UTF-8",
                jsonRequestData = new
                {
                    version = "1.0",
                    sign = GetNetPaymentSign(reqData.dateTime, reqData.merchantSerialNo, reqData.agrNo, reqData.branchNo, reqData.merchantNo, reqData.returnUrl, reqData.noticeUrl,reqData.noticePara),
                    signType = "SHA-256",
                    reqData = reqData
                }
            };
            string body = JsonConvert.SerializeObject(parms.jsonRequestData);

            string url = netPaymentUrl;
            res.Data = new GetCMBNetPaymentModel();
            res.Data.url = url;
            res.Data.jsondata = body;
            return res;
        }


        /// <summary>
        /// 取消签订支付协议（未安装招商银行APP）
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <param name="returnUrl">商户接收成功签约结果通知的地址</param>
        /// <param name="noticeUrl">返回商户地址，签约成功页面上返回商户按钮跳转地址，默认值：http://CMBNPRM，采用默认值的需要商户app拦截该请求，自行决定跳转交互</param>
        /// <returns></returns>
        public async Task<GetCMBCancelPaymentResponse> CancelPayment(long mid, long uid)
        {
            string method = "CancelPayment";
            GetCMBCancelPaymentResponse res = new GetCMBCancelPaymentResponse();
            var reqData = new
            {
                agrNo = GetAgrNo(mid, uid),
                branchNo = BranchNo,
                dateTime = DateTime.Now.ToString("yyyyMMddHHmmss"),
                merchantNo = MerchantNo,
                merchantSerialNo = DateTime.Now.ToString("yyyyMMddHHmmssffffff"),
                txCode= "CMQX"
            };
            var parms = new
            {
                charset = "UTF-8",
                jsonRequestData = new
                {
                    version = "1.0",
                    sign = GetCancelPaymentSign(reqData.dateTime, reqData.merchantSerialNo, reqData.agrNo, reqData.branchNo, reqData.merchantNo, reqData.txCode),
                    signType = "SHA-256",
                    reqData = reqData
                }
            };

            string body = string.Format("jsonRequestData={0}&charset=utf-8", JsonConvert.SerializeObject(parms.jsonRequestData));

            string url = cancelPaymentUrl;

            var result = await HttpRequestUtil.SendRequestNuget(mid, method, url, body, contentType, "POST", 6000);
            if (result.Code == 1)
            {
                JObject jobj = JObject.Parse(result.Data.Response);

                JObject rspData = JObject.Parse(jobj["rspData"].ToString());


                if ((string)rspData["rspCode"] == "SUC0000")
                {
                    //Dictionary<string, string> resParms = new Dictionary<string, string>();
                    //resParms.Add("rspCode", (string)rspData["rspCode"]);
                    //resParms.Add("rspMsg", (string)rspData["rspMsg"]);
                    //resParms.Add("dateTime", (string)rspData["dateTime"]);
                    //resParms.Add("merchantSerialNo", (string)rspData["merchantSerialNo"]);
                    //resParms.Add("agrNo", (string)rspData["agrNo"]);
                    //resParms.Add("userSignDateTime", (string)rspData["userSignDateTime"]);
                    //resParms.Add("userPidType", (string)rspData["userPidType"]);
                    //resParms.Add("userPidHash", (string)rspData["userPidHash"]);
                    //resParms.Add("noPwdPay", (string)rspData["noPwdPay"]);
                    //string resSignContent = GetSignContent(resParms);
                    //resSignContent += "&" + privateKey;
                    //var resShadata = SHA256(resSignContent).ToUpper();
                    //string resSign = (string)jobj["sign"];
                    //if (resShadata != resSign)
                    //{
                    //    res.Code = 0;
                    //    res.Message = "数据来源不正确";
                    //    return res;
                    //}

                    string rspMsg = (string)rspData["rspMsg"];
                    res.Message = rspMsg;
                }
                else
                {
                    res.Code = 0;
                    res.Message = (string)rspData["rspMsg"];
                }
            }
            return res;
        }

        #region 签名与验签
        public string GetSignContent(IDictionary<string, string> parameters)
        {
            // 第一步：把字典按Key的字母顺序排序
            IDictionary<string, string> sortedParams = new SortedDictionary<string, string>(parameters);
            Array.Sort(sortedParams.Keys.ToArray(), string.CompareOrdinal);//ASCII码从小到大排序
            IEnumerator<KeyValuePair<string, string>> dem = sortedParams.GetEnumerator();

            // 第二步：把所有参数名和参数值串在一起
            StringBuilder query = new StringBuilder();
            while (dem.MoveNext())
            {
                string key = dem.Current.Key;
                string value = dem.Current.Value;
                //if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(value))
                //{
                query.Append(key).Append("=").Append(value).Append("&");
                //}
            }
            string content = query.ToString().Substring(0, query.Length - 1);
            return content;
        }

        public static string Sha256(string data)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(data);
  

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hash = sha256.ComputeHash(bytes);
                // 使用哈希值进行其他操作...
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < hash.Length; i++)
                {
                    builder.Append(hash[i].ToString("X2"));
                }

                return builder.ToString();
            }




        }

        #endregion


        #endregion

        public static BaseRepository.ParkExternCallRepo parkExternCallRepo =RepositoryContainer.Resolve<BaseRepository.ParkExternCallRepo>();

        /// <summary>
        /// 添加回调日志
        /// </summary>
        /// <param name="content"></param>
        /// <returns></returns>
        public async Task AddCMBLogInfo(string content)
        {
            try
            {
                await parkExternCallRepo.InsertAsync(new ParkExternCall()
                {
                    MallID = 0,
                    Method = "CMBCallBack",
                    Request = "CMBCallBack",
                    IsSuccess = true,
                    CreateTime = DateTime.Now,
                    InterfaceType = "车场-CMB日志",
                    Keyword = "CMBCallBack",
                    Response = content,
                    StartTime = DateTime.Now.ToString("yyy-MM-dd HH:mm:ss"),
                    EndTime = DateTime.Now.ToString("yyy-MM-dd HH:mm:ss")
                });
            }
            catch (Exception)
            {
            }
        }


        /// <summary>
        /// 入场任务表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="parkID"></param>
        /// <param name="tradeID"></param>
        /// <param name="uid"></param>
        /// <param name="plateNo"></param>
        /// <param name="InTime"></param>
        /// <returns></returns>
        public async Task _AddEnterNotifyTask(long mallID, long parkID, string tradeID, long uid
            , string plateNo, DateTime InTime, string mallName, string mobile)
        {
            try
            {
                tradeID = !string.IsNullOrWhiteSpace(tradeID) ? tradeID : Guid.NewGuid().ToString();
                await cmbEnterNotifyTaskRepo.InsertAsync(new CMBEnterNotifyTask
                {
                    Mobile = mobile,
                    MallID = mallID,
                    ParkID = parkID,
                    UID = uid,
                    OrderTradeNo = tradeID,
                    PlateNo = plateNo,
                    InTime = InTime,
                    MallName = mallName
                }, writeConcern: WriteConcern.Acknowledged);
            }
            catch (Exception ex)
            {
            }
        }

        /// <summary>
        /// 执行任务 通知车辆入场
        /// </summary>
        /// <returns></returns>
        public async Task EnterNotifyJob()
        {
            List<ProcessState> list = new List<ProcessState>()
            {
                ProcessState.Wait,
                ProcessState.NeedRetry
            };
            var taskList = await cmbEnterNotifyTaskRepo.GetOrderList(DateTime.Now.AddDays(-2), list);
            foreach (var item in taskList)
            {
                try
                {
                    if (item.NextRunTime > DateTime.Now)
                        continue;
                    if (item.UID == 0)
                    {
                        await cmbEnterNotifyTaskRepo.DeleteOneAsync(item.ID);
                        continue;
                    }
                    var entity = await cmbEnterNotifyTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID && x.Version == item.Version && list.Contains(x.ProcessState)
                    , x => x.Inc(u => u.Version, 1)
                    , writeConcern: WriteConcern.Acknowledged);
                    if (entity == null)
                    {
                        continue;
                    }
                    //查询当前商场是否支持招行无感
                    var AuthConfig = await parkAuthConfigRepo.GetAsync(x => x.MallID == item.MallID && x.ParkID == item.ParkID && x.IsSupportNoPwdPay);
                    if (AuthConfig == null || (AuthConfig != null && !AuthConfig.AuthChannels.Contains(AuthChannel.CMB)))
                    {
                        await cmbEnterNotifyTaskRepo.DeleteOneAsync(item.ID);
                        continue;
                    }
                    // 查看车牌是否开通招行无感
                    var cmbModel = await cmbBindRepo.GetAsync(x => x.MallID == item.MallID && x.PlateNo == item.PlateNo && x.UID == item.UID);
                    if (cmbModel == null)
                    {
                        await cmbEnterNotifyTaskRepo.DeleteOneAsync(item.ID);
                        continue;
                    }
                    // 对接接口
                    var isSuc = await CMBNotify(entity.MallName, entity.Mobile, entity.MallID);
                    if (isSuc)
                    {
                        //执行完删除
                        await cmbEnterNotifyTaskRepo.DeleteOneAsync(item.ID);
                    }
                    else
                    {
                        entity = await cmbEnterNotifyTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, 
                            x => x.Set(u => u.ProcessState, ProcessState.NeedRetry)
                            .Inc(u => u.RunCount, 1)
                            .Set(u => u.NextRunTime, item.NextRunTime.AddSeconds(10))
                            .Set(u => u.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);

                        if (entity.RunCount > 10)
                        {
                            await cmbEnterNotifyTaskRepo.DeleteOneAsync(item.ID);
                        }
                    }
                }
                catch (Exception ex)
                {
                    var entityT = await cmbEnterNotifyTaskRepo.FindOneAndUpdateAsync(x => x.ID == item.ID,
                            x => x.Set(u => u.ProcessState, ProcessState.NeedRetry)
                            .Inc(u => u.RunCount, 1)
                            .Set(u => u.Error, ex.Message)
                            .Set(u => u.NextRunTime, item.NextRunTime.AddSeconds(10))
                            .Set(u => u.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);

                    if (entityT.RunCount > 5)
                    {
                        await cmbEnterNotifyTaskRepo.DeleteOneAsync(item.ID);
                    }
                }
            }
        }

        /// <summary>
        /// 通知
        /// </summary>
        /// <param name="mallName"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>
        private async Task<bool> CMBNotify(string mallName, string mobile, long mallID)
        {
            Dictionary<string, string> parms = new Dictionary<string, string>();
            parms.Add("marketName", mallName);
            parms.Add("mobile", mobile);
            string method = "/parking";
            var res = await DoPost(mallID, method, parms, Newtonsoft.Json.JsonConvert.SerializeObject(parms), "招行入场通知");
            if (DataNotNull(res))
            {
                var jObject = JObject.Parse(res.Data);
                return (int)jObject["code"] == 0;
            }
            return false;
        }

        /// <summary>
        /// 统计每日开通
        /// </summary>
        /// <returns></returns>
        public async Task StaticBindTask()
        {
            // 以创建时间升序，获取前一天开通记录。组合后进行推送
            var list = await cmbBindRepo.getListByTime(DateTime.Now.AddDays(-1));
            if (list?.Count > 0)
            {
                List<Contracts> contracts = new List<Contracts>();
                List<string> ids = new List<string>();
                for (int i = 0; i < list.Count; i++)
                {
                    var item = list[i];
                    ids.Add(item.ID);
                    contracts.Add(new Contracts()
                    {
                        carNumber = item.PlateNo,
                        mobile = item.Mobile,
                        contractNumber = GetAgrNo(item.MallID, item.UID),
                        createDate = item.CreateTime.ToString("yyyy-MM-dd")
                    });
                }
                var isSuc = await CMBContracts(contracts, 0);
                if (isSuc)
                {
                    await cmbBindRepo.UpdateManyAsync(x => ids.Contains(x.ID), x => x.Set(m => m.isSend, true));
                }
            }
        }

        private class Contracts 
        {
            /// <summary>
            /// 车牌号
            /// </summary>
            public string carNumber { get; set; }
            /// <summary>
            /// 手机号
            /// </summary>
            public string mobile { get; set; }
            /// <summary>
            /// 协议号
            /// </summary>
            public string contractNumber { get; set; }
            /// <summary>
            /// 协议签订日期（格式为：YYYY-MM-DD）
            /// </summary>
            public string createDate { get; set; }
        }

        /// <summary>
        /// 停车免密支付协议数据
        /// </summary>
        /// <param name="contracts"></param>
        /// <returns></returns>
        private async Task<bool> CMBContracts(List<Contracts> contracts, long mallID)
        {
            Dictionary<string, List<Contracts>> parms = new Dictionary<string, List<Contracts>>();
            parms.Add("contracts", contracts);
            string method = "/contracts";
            Dictionary<string, string> parmsT = new Dictionary<string, string>();
            parmsT.Add("contracts", Newtonsoft.Json.JsonConvert.SerializeObject(contracts));
            var res = await DoPost(mallID, method, parmsT, Newtonsoft.Json.JsonConvert.SerializeObject(parms), "招行停车免密支付协议数据");
            if (DataNotNull(res))
            {
                var jObject = JObject.Parse(res.Data);
                return (int)jObject["code"] == 0;
            }
            return false;
        }

        #region

        private bool DataNotNull(McThird.ResponseModel<string> res)
        {
            return res.Code == 1 && res.Data != null && res.Data != "";
        }

        private async Task<McThird.ResponseModel<string>> DoPost(long mallID, string method, IDictionary<string, string> parameters, string bodyContent = "", string memo = "", string httpMothod = "POST")
        {
            McThird.ResponseModel<string> result = new McThird.ResponseModel<string>();
            //try
            //{
            string url = cmbBaseUrl + method;
            var timeStamp = (GetUnixDateTimeBeijing(DateTime.Now) / 1000).ToString();
            string body = httpMothod.Equals("POST") ? bodyContent : "";
            string signStr = GetSignContent(parameters);
            var sign = Sha256(signStr).ToLower();

            // apisign
            Dictionary<string, string> apisign_dic = new Dictionary<string, string>();
            apisign_dic.Add("appid", cmbAPPID);
            apisign_dic.Add("secret", cmbAPPsecret);
            apisign_dic.Add("sign", sign);
            apisign_dic.Add("timestamp", timeStamp);
            var apisignStr = GetSignContent(apisign_dic);
            string apisign = Sha256(apisignStr).ToLower();

            string headers = GetHeader($"appid:{cmbAPPID},timestamp:{timeStamp},sign:{sign},apisign:{apisign},verify:{cmbverify}");
            if (url.Contains("https"))
            {
                // set remote certificate Validation auto pass
                ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback(remoteCertificateValidate);
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls13 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            }
            var call = await ParkServiceProxy.Request(mallID, method, url, body, "application/json", httpMothod, memo, Headers: headers, TimeOut: 10000, postData: $"headers-{headers}");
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

        /// <summary>
        /// 获取DateTime（UNIX时间戳）(毫秒)
        /// </summary>
        /// <param name="dateTime">时间</param>
        /// <returns></returns>
        private static long GetUnixDateTimeBeijing(DateTime dateTime)
        {
            DateTime BaseTime = new DateTime(1970, 1, 1);//Unix起始时间
            return (dateTime.Ticks - BaseTime.Ticks) / 10000 - 8 * 60 * 60 * 1000;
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

        private string GetHeader(string header)
        {
            return $"<pre>{header}</pre>";
        }

        #endregion


        #region 

        public async Task _DelEnterNotifyTask(long mallID)
        {
            try
            {
                await cmbEnterNotifyTaskRepo.DeleteManyAsync(x => x.MallID != mallID);
            }
            catch (Exception ex)
            {
            }
        }


        public async Task _DelEnterNotifyTaskByMallID(long mallID)
        {
            try
            {
                await cmbEnterNotifyTaskRepo.DeleteManyAsync(x => x.MallID == mallID);
            }
            catch (Exception ex)
            {
            }
        }

        public async Task _EditCMBBind(long mallID, long uid, string plateNo, string mobile)
        {
            try
            {
                await cmbBindRepo.FindOneAndUpdateAsync(x => x.MallID == mallID && x.UID == uid && x.PlateNo == plateNo,
                    x => x.Set(m => m.Mobile, mobile));
            }
            catch (Exception ex)
            {
            }
        }

        #endregion
    }
}
