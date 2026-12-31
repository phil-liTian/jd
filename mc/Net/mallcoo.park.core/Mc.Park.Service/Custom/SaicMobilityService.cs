using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;
using Mc.Park.ThirdParty.Util;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using ParkContractModel = Mc.Park.Service.ContractModel;

namespace Mc.Park.Service
{
    /// <summary>
    /// 享道出行
    /// </summary>
    public class SaicMobilityService : BasicParkService
    {
        private DZCommonRightSetRepo dzCommonRightSetRepo = RepositoryContainer.Resolve<DZCommonRightSetRepo>();
        private XDCXDiscountUseInfoRepo xdcxDiscountUseInfoRepo = RepositoryContainer.Resolve<XDCXDiscountUseInfoRepo>();
        private XDCXInterfaceLogRepo interfaceLogRepo = RepositoryContainer.Resolve<XDCXInterfaceLogRepo>();
        private XDCXRightConfigRepo xDCXRightConfigRepo = RepositoryContainer.Resolve<XDCXRightConfigRepo>();
        private XDCXCouponSendInfoRepo xDCXCouponSendInfoRepo = RepositoryContainer.Resolve<XDCXCouponSendInfoRepo>();

        static string apiUrl = ConfigUtil.EnvironmentType == 0 ? "http://api-test.saicmobility.com:10080" : "https://api.saicmobility.com";
        static string apiOpenUrl = ConfigUtil.EnvironmentType == 0 ? "https://open-sit.saicmobility.com" : "https://open.saicmobility.com";

        const int appId = 1040001;//应用id
        const string source = "MaoKu201906";//活动
        const string commercialId = "MaoKu";//商户号
        const string secret = "maoku9999";//秘钥

        static string appIdOpen = ConfigUtil.EnvironmentType == 0 ? "open_app_HyVHzFaETj6SglTg" : "open_app_ENP32hekL4Sz7qE6";
        static string secretOpen = ConfigUtil.EnvironmentType == 0 ? "35K487je" : "kZQ4nOtS";

        const string headerTemplate = "<pre>X-Sign:{0},X-SignAlgorithm:1,X-Timestamp:{1},X-MerchantId:{2}</pre><pro>X-Sign:{0},X-SignAlgorithm:1,X-Timestamp:{1},X-MerchantId:{2}</pro>";


        /// <summary>
        /// 发优惠券
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<Park.Service.ContractModel.ResponseModel> SendCoupon(long mallID, long uid)
        {
            Park.Service.ContractModel.ResponseModel result = new Park.Service.ContractModel.ResponseModel();
            result.Code = 1;
            ParkExternCall res = null;
            string mobile = string.Empty;

            try
            {
                var entity = await xdcxDiscountUseInfoRepo.GetAsync(x => x.MallID == mallID && x.UID == uid);
                if (entity != null)
                {
                    result.Code = Mall.Code.CodeEnum.Fail.GetValue();
                    result.Message = "";// Mall.Code.CodeEnum.Fail.GetDesc() + "：权益已存在";//c端约定返回""，c端自己默认展示文案
                    return result;
                }
                var userRes = await Mc.ClientUser.Service.StandardClient.APIClient.GetInstance.GetUserAsync(new UserGetRequest() { MallID = mallID, UID = uid });
                if (userRes.Code != 1 || userRes.Data == null || string.IsNullOrEmpty(userRes.Data.Mobile))
                {
                    result.Code = CodeEnum.UserMobileIsErr.GetValue();
                    result.Message = Mall.Code.CodeEnum.UserMobileIsErr.GetDesc();
                    return result;
                }

                Dictionary<string, object> dataDict = new Dictionary<string, object>();
                dataDict.Add("appId", appId);
                dataDict.Add("mobile", userRes.Data.Mobile);
                dataDict.Add("source", source);
                dataDict.Add("commercialId", commercialId); 

                GeneratePars(dataDict);

                mobile = userRes.Data.Mobile;
                string method = "/auth/v2/activity/gtwtrustsendcoupon";
                res = await ParkServiceProxy.Request(mallID, method, apiUrl + method, JsonConvert.SerializeObject(dataDict), "application/json;charset=utf-8", "POST", "发优惠券");
                if (res.IsSuccess)
                {
                    JObject contentJO = JObject.Parse(res.Response);
                    //rewardType 奖励类型(1 - 注册奖励，2 - 登录奖励，3 - 已领奖励)
                    if ((int)contentJO["errCode"] == 0)
                    {
                        if ((int)contentJO["data"]["rewardType"] == 2 || (int)contentJO["data"]["rewardType"] == 3)
                        {
                            result.Code = Mall.Code.CodeEnum.Fail.GetValue();
                            result.Message = ""; //string.IsNullOrEmpty((string)contentJO["errMsg"]) ? "已领奖励" : (string)contentJO["errMsg"]; //c端约定返回""，c端自己默认展示文案
                            return result;
                        }
                    }
                    else
                    {
                        result.Code = Mall.Code.CodeEnum.Fail.GetValue();
                        result.Message = (string)contentJO["errMsg"];
                        return result;
                    }

                    var config = await dzCommonRightSetRepo.GetAsync(x => x.MallID == mallID);
                    if (config != null && config.XDCXConfigSet.DayTopType == 1 && config.XDCXConfigSet.Amount > 0)
                    {
                        entity = new XDCXDiscountUseInfo();
                        entity.MallID = mallID;
                        entity.UID = uid;
                        entity.Mobile = userRes.Data.Mobile;
                        entity.Amount = config.XDCXConfigSet.Amount;
                        entity.ExpireTime = DateTime.Now.AddDays(config.XDCXConfigSet.ExpireDays - 1).Date;
                        await xdcxDiscountUseInfoRepo.InsertAsync(entity);
                    }
                }
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
            }
            finally
            {
                if (res != null)
                {
                    XDCXInterfaceLog log = new XDCXInterfaceLog();
                    log.MallID = mallID;
                    log.Method = res.Method;
                    log.Url = res.Url;
                    log.Keyword = mobile;
                    log.Request = res.Request;
                    log.Response = res.Response;
                    log.Memo = string.Format("{0}|{1}", result.Code, result.Message);
                    await interfaceLogRepo.InsertAsync(log);
                }
            }
            return result;
        }

        /// <summary>
        /// 获取优惠规则配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<Park.Service.ContractModel.XDCXGetRightSetResponse> GetRightSet(long mallID)
        {
            Park.Service.ContractModel.XDCXGetRightSetResponse result = new Park.Service.ContractModel.XDCXGetRightSetResponse();
            result.Data = new ContractModel.XDCXRightSetModel();

            try
            {
                var entity = await dzCommonRightSetRepo.GetAsync(x => x.MallID == mallID);
                if (entity == null || entity.XDCXConfigSet.DayTopType == 0)
                {
                    result.Code = Mall.Code.CodeEnum.Fail.GetValue();
                    result.Message = Mall.Code.CodeEnum.Fail.GetDesc() + "：优惠规则配置不存在";
                    return result;
                }
                result.Data.Amount = entity.XDCXConfigSet.Amount;
                result.Data.ExpireDays = entity.XDCXConfigSet.ExpireDays;
                result.Data.IsShow = entity.XDCXConfigSet.IsShow;
                result.Data.Photo = entity.XDCXConfigSet.Photo;
                result.Data.Url = entity.XDCXConfigSet.Url;
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
            }

            return result;
        }

        void GeneratePars(Dictionary<string, object> dataDict)
        {
            Dictionary<string, string> commDataDict = new Dictionary<string, string>();
            commDataDict.Add("json", JsonConvert.SerializeObject(dataDict));
            commDataDict.Add("format", "json");
            commDataDict.Add("timestamp", DateTime.Now.ToString("yyyyMMddHHmmss"));
            commDataDict.Add("signAlgorithm", "md5");
            commDataDict.Add("version", "1");

            StringBuilder sb = new StringBuilder();
            foreach (var item in commDataDict)
            {
                sb.AppendFormat("{0}={1}", item.Key, item.Value);
            }
            sb.Append(secret);
            string sign = Mc.Park.ThirdParty.Util.EncryptHelper.StrToMd5All(sb.ToString());
            commDataDict.Add("sign", sign);

            foreach (var item in commDataDict)
            {
                if (item.Key == "json")
                    continue;
                dataDict.Add(item.Key, item.Value);
            }
        }

        public async Task<ParkContractModel.ResponseModel> GetRegister(long mallID, string mobile)
        {
            ParkContractModel.ResponseModel result = new ParkContractModel.ResponseModel();
            result.Code = 1;
            ParkExternCall res = null;
            StringBuilder snLog = new StringBuilder();
            try
            {
                Dictionary<string, string> dataDict = new Dictionary<string, string>();
                dataDict.Add("mobile", mobile);
                var now = DateTime.Now;
                var nowStr = now.ToString("yyyyMMddHHmmss");
                var timestamp = ConvertDateTimeToUnixTimeStamp(now);
                dataDict.Add("timestamp", timestamp.ToString());

                var paramNeed = await GenerateSign(dataDict, nowStr);
                snLog.Append(paramNeed.Item2.Item1);
                snLog.Append("|" + paramNeed.Item2.Item2);
                string method = "/merchant/v1/auth/user/status/register";
                string headerStr = await InitHeader(paramNeed.Item2.Item1, paramNeed.Item1);
                snLog.Append("|" + headerStr);
                res = await ParkServiceProxy.Request(mallID, method, apiOpenUrl + method, JsonConvert.SerializeObject(dataDict), "application/json;charset=utf-8", "POST", "用户注册状态查询", Headers: headerStr);
                if (res.IsSuccess)
                {
                    JObject contentJO = JObject.Parse(res.Response);
                    if ((int)contentJO["errCode"] == 10000)
                    {
                        if ((int)contentJO["content"]["status"] == 200)
                        {

                            return result;
                        }
                    }
                    else
                    {
                        result.Code = Mall.Code.CodeEnum.Fail.GetValue();
                        result.Message = (string)contentJO["errMsg"];
                        return result;
                    }
                }
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
            }
            finally
            {
                if (res != null)
                {
                    XDCXInterfaceLog log = new XDCXInterfaceLog();
                    log.MallID = mallID;
                    log.Method = res.Method;
                    log.Url = res.Url;
                    log.Keyword = mobile;
                    log.Request = res.Request;
                    log.Response = res.Response;
                    log.Memo = string.Format("{0}|{1}|{2}", result.Code, result.Message, snLog.ToString());
                    await interfaceLogRepo.InsertAsync(log);
                }
            }

            return result;
        }

        public async Task<ParkContractModel.XDCXCouponResponse> GetFirstOrder(long mallID, string mobile)
        {
            ParkContractModel.XDCXCouponResponse result = new ParkContractModel.XDCXCouponResponse() { Data = new ParkContractModel.XDCXCouponModel() };
            result.Code = 1;
            ParkExternCall res = null;
            StringBuilder snLog = new StringBuilder();
            try
            {
                Dictionary<string, string> dataDict = new Dictionary<string, string>();
                dataDict.Add("mobile", mobile);

                var now = DateTime.Now;
                var nowStr = now.ToString("yyyyMMddHHmmss");
                var timestamp = ConvertDateTimeToUnixTimeStamp(now);
                dataDict.Add("timestamp", timestamp.ToString());

                var paramNeed = await GenerateSign(dataDict, nowStr);
                snLog.Append(paramNeed.Item2.Item1);
                snLog.Append("|" + paramNeed.Item2.Item2);
                string method = "/merchant/v1/auth/user/status/firstOrder";
                string headerStr = await InitHeader(paramNeed.Item2.Item1, paramNeed.Item1);
                snLog.Append("|" + headerStr);
                res = await ParkServiceProxy.Request(mallID, method, apiOpenUrl + method, JsonConvert.SerializeObject(dataDict), "application/json;charset=utf-8", "POST", "用户注册状态查询", Headers: headerStr);
                if (res.IsSuccess)
                {
                    JObject contentJO = JObject.Parse(res.Response);
                    if ((int)contentJO["errCode"] == 10000)
                    {
                        if ((int)contentJO["content"]["status"] == 100)
                        {
                            result.Data.userType = 1;
                        }
                        else if ((int)contentJO["content"]["status"] == 210 || (int)contentJO["content"]["status"] == 220)
                        {
                            result.Data.userType = 2;
                        }
                    }
                    else
                    {
                        result.Code = Mall.Code.CodeEnum.Fail.GetValue();
                        result.Message = (string)contentJO["errMsg"];
                        return result;
                    }
                }
                else
                {
                    result.Code = Mall.Code.CodeEnum.Fail.GetValue();
                    result.Message = "获取信息失败，重新再试";
                    return result;
                }
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
                return result;
            }
            finally
            {
                if (res != null)
                {
                    XDCXInterfaceLog log = new XDCXInterfaceLog();
                    log.MallID = mallID;
                    log.Method = res.Method;
                    log.Url = res.Url;
                    log.Keyword = mobile;
                    log.Request = res.Request;
                    log.Response = res.Response;
                    log.Memo = string.Format("{0}|{1}|{2}", result.Code, result.Message, snLog.ToString());
                    await interfaceLogRepo.InsertAsync(log);
                }
            }

            return result;
        }


        public async Task<ParkContractModel.ResponseModel> GetActive(long mallID, string mobile)
        {
            ParkContractModel.ResponseModel result = new ParkContractModel.ResponseModel();
            result.Code = 1;
            ParkExternCall res = null;
            StringBuilder snLog = new StringBuilder();
            try
            {
                Dictionary<string, string> dataDict = new Dictionary<string, string>();
                dataDict.Add("mobile", mobile);

                var now = DateTime.Now;
                var nowStr = now.ToString("yyyyMMddHHmmss");
                var timestamp = ConvertDateTimeToUnixTimeStamp(now);
                dataDict.Add("timestamp", timestamp.ToString());

                var paramNeed = await GenerateSign(dataDict, nowStr);
                snLog.Append(paramNeed.Item2.Item1);
                snLog.Append("|" + paramNeed.Item2.Item2);
                string method = "/merchant/v1/auth/user/status/active";
                string headerStr = await InitHeader(paramNeed.Item2.Item1, paramNeed.Item1);
                snLog.Append("|" + headerStr);
                res = await ParkServiceProxy.Request(mallID, method, apiOpenUrl + method, JsonConvert.SerializeObject(dataDict), "application/json;charset=utf-8", "POST", "用户注册状态查询", Headers: headerStr);
                if (res.IsSuccess)
                {
                    JObject contentJO = JObject.Parse(res.Response);
                    if ((int)contentJO["errCode"] == 10000)
                    {
                        if ((int)contentJO["content"]["status"] == 200)
                        {
                            return result;
                        }
                    }
                    else
                    {
                        result.Code = Mall.Code.CodeEnum.Fail.GetValue();
                        result.Message = (string)contentJO["errMsg"];
                        return result;
                    }
                }
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
            }
            finally
            {
                if (res != null)
                {
                    XDCXInterfaceLog log = new XDCXInterfaceLog();
                    log.MallID = mallID;
                    log.Method = res.Method;
                    log.Url = res.Url;
                    log.Keyword = mobile;
                    log.Request = res.Request;
                    log.Response = res.Response;
                    log.Memo = string.Format("{0}|{1}|{2}", result.Code, result.Message, snLog.ToString());
                    await interfaceLogRepo.InsertAsync(log);
                }
            }

            return result;
        }

        /// <summary>
        /// 获取基本配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<ParkContractModel.XDCXConfigResponse> GetConfigInfo(long mallID)
        {
            ParkContractModel.XDCXConfigResponse result = new ParkContractModel.XDCXConfigResponse() { Data = new ParkContractModel.XDCXCofingInfoModel() };
            var config = await xDCXRightConfigRepo.GetAsync(x => x.MallID == mallID);
            if (config != null)
            {
                string mallName = string.Empty;
                string mallLogo = string.Empty;
                var mall = await Mc.Common.Service.Client.CommonServiceClient.GetInstance.GetMallInfoAsync(new Common.Service.ContractModel.GetMallInfoRequest()
                {
                    MallID = mallID
                });
                if (mall.Code == 1 && mall.Data != null)
                {
                    mallName = mall.Data.Name;
                    mallLogo = mall.Data.Logo;
                }
                result.Data = new ParkContractModel.XDCXCofingInfoModel()
                {
                    MallID = config.MallID,
                    NewUserName = config.NewUserName,
                    NewUserDesc = config.NewUserDesc,
                    OldUserName = config.OldUserName,
                    OldUserDesc = config.OldUserDesc,
                    AppId = config.AppId,
                    Path = config.Path,
                    MallName = mallName,
                    MallLogo = mallLogo
                };
            }
            else
            {
                result.Code = CodeEnum.ConfigIsError.GetValue();
                result.Message = CodeEnum.ConfigIsError.GetDesc();
            }
            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>
        public async Task<ParkContractModel.ResponseModel> GetCoupon(long mallID, string mobile)
        {
            ParkContractModel.ResponseModel result = new ParkContractModel.ResponseModel();

            try
            {
                // 获取享道配置，商品码
                var config = await xDCXRightConfigRepo.GetAsync(x => x.MallID == mallID);
                if (config == null)
                {
                    result.Code = CodeEnum.ConfigIsError.GetValue();
                    result.Message = CodeEnum.ConfigIsError.GetDesc();
                    return result;
                }
                var firstOrder = await GetFirstOrder(mallID, mobile);
                if (firstOrder.Code == 1)
                {
                    var sendCouponRes = await SendCouponByType(mallID, mobile, firstOrder.Data.userType, config);
                    if (sendCouponRes.Code == 1)
                    {
                        StringBuilder memoSb = new StringBuilder();
                        if (sendCouponRes.Data != null && sendCouponRes.Data.list != null && sendCouponRes.Data.list.Count > 0)
                        {
                            memoSb.Append(JsonConvert.SerializeObject(sendCouponRes.Data.list));
                        }
                        //记录发送信息
                        await xDCXCouponSendInfoRepo.InsertAsync(new XDCXCouponSendInfo()
                        {
                            MallID = mallID,
                            Mobile = mobile,
                            UserType = firstOrder.Data.userType,
                            RightInfo = GetCouponPackageNo(firstOrder.Data.userType, config),
                            Memo = memoSb.ToString(),
                            CreateTime = DateTime.Now
                        });
                        result.Code = 1;
                    }
                    else
                    {
                        result.Code = sendCouponRes.Code;
                        result.Message = sendCouponRes.Message;
                    }
                }
                else
                {
                    result.Code = firstOrder.Code;
                    result.Message = firstOrder.Message;
                }
            }
            catch (Exception ex)
            {
                result.Code = CodeEnum.Error.GetValue();
                result.Message = ex.Message;
            }

            return result;
        }

        private string GetCouponPackageNo(int type, XDCXRightConfig config)
        {
            string packageNoTemp = string.Empty;
            if (type == 1)
            {
                packageNoTemp = config.NewUserRightsID;
            }
            else if (type == 2)
            {
                packageNoTemp = config.OldUserRightsID;
            }
            return packageNoTemp;
        }

        public async Task<ParkContractModel.XDCXTrustmarketCouponshipResponse> SendCouponByType(long mallID, string mobile, int type, XDCXRightConfig config)
        {
            ParkContractModel.XDCXTrustmarketCouponshipResponse result = new ParkContractModel.XDCXTrustmarketCouponshipResponse();
            result.Code = 1;
            ParkExternCall res = null;
            StringBuilder snLog = new StringBuilder();
            try
            {
                Dictionary<string, string> dataDict = new Dictionary<string, string>();
                dataDict.Add("mobile", mobile);
                string packageNoTemp = GetCouponPackageNo(type, config);
                string sourceTemp = "合作营销-";
                dataDict.Add("packageNo", packageNoTemp);
                dataDict.Add("source", sourceTemp + packageNoTemp);
                dataDict.Add("uniqueNo", Guid.NewGuid().ToString().Replace("-", ""));

                var now = DateTime.Now;
                var nowStr = now.ToString("yyyyMMddHHmmss");
                var timestamp = ConvertDateTimeToUnixTimeStamp(now);
                dataDict.Add("timestamp", timestamp.ToString());

                var paramNeed = await GenerateSign(dataDict, nowStr);
                snLog.Append(paramNeed.Item2.Item1);
                snLog.Append("|" + paramNeed.Item2.Item2);
                string method = "/merchant/v1/openapi/coupon/trustmarketcouponship";
                string headerStr = await InitHeader(paramNeed.Item2.Item1, paramNeed.Item1);
                snLog.Append("|" + headerStr);
                res = await ParkServiceProxy.Request(mallID, method, apiOpenUrl + method, JsonConvert.SerializeObject(dataDict), "application/json;charset=utf-8", "POST", "用户注册状态查询", Headers: headerStr);
                if (res.IsSuccess)
                {
                    JObject contentJO = JObject.Parse(res.Response);
                    if ((int)contentJO["errCode"] == 10000)
                    {
                        try
                        {
                            JArray array = (JArray)contentJO["content"]["list"];
                            result.Data = new ParkContractModel.XTrustmarketCouponshipModel();
                            result.Data.list = new List<ParkContractModel.XTrustmarketCouponModel>();
                            foreach (var pls in array)
                            {
                                result.Data.list.Add(new ParkContractModel.XTrustmarketCouponModel()
                                {
                                    CouponName = (string)pls["couponName"],
                                    CouponId = (string)pls["couponId"],
                                    CouponBatchId = (string)pls["couponBatchId"],
                                });
                            }
                        }
                        catch
                        {
                        }
                        return result;
                    }
                    else
                    {
                        result.Code = Mall.Code.CodeEnum.Fail.GetValue();
                        result.Message = (string)contentJO["errMsg"];
                        return result;
                    }
                }
            }
            catch (Exception ex)
            {
                result.Code = Mall.Code.CodeEnum.Error.GetValue();
                result.Message = ex.Message;
            }
            finally
            {
                if (res != null)
                {
                    XDCXInterfaceLog log = new XDCXInterfaceLog();
                    log.MallID = mallID;
                    log.Method = res.Method;
                    log.Url = res.Url;
                    log.Keyword = mobile;
                    log.Request = res.Request;
                    log.Response = res.Response;
                    log.Memo = string.Format("{0}|{1}", result.Code, result.Message);
                    await interfaceLogRepo.InsertAsync(log);
                }
            }

            return result;
        }

        private async Task<string> InitHeader(string sn = "", string timestamp = "")
        {
            string headsTemp = headerTemplate.Replace("{0}", sn).Replace("{1}", timestamp).Replace("{2}", appIdOpen).Replace("{3}", "application/json");
            return headsTemp;
        }


        private async Task<Tuple<string, Tuple<string, string>>> GenerateSign(Dictionary<string, string> dataDict, string nowStr = "")
        {
            Dictionary<string, string> commDataDict = new Dictionary<string, string>();
            if (string.IsNullOrWhiteSpace(nowStr))
            {
                var now = DateTime.Now;
                nowStr = now.ToString("yyyyMMddHHmmss");
                var timestamp = ConvertDateTimeToUnixTimeStamp(now);
                commDataDict.Add("timestamp", timestamp.ToString());
            }
            foreach (var item in dataDict)
            {
                commDataDict.Add(item.Key, item.Value);
            }
            StringBuilder sb = new StringBuilder();
            sb.Append(Newtonsoft.Json.JsonConvert.SerializeObject(commDataDict));
            sb.Append(nowStr);
            sb.Append(secretOpen);
            string sign = await SHA1Encrypt(sb.ToString());

            return new Tuple<string, Tuple<string, string>>(nowStr, new Tuple<string, string>(sign, sb.ToString()));
        }

        /// <summary>
        /// 将时间转换为unix时间戳（数字)
        /// </summary>
        /// <param name="time">要转换的时间</param>
        /// <param name="unit">默认秒级</param>
        /// <returns></returns>
        private static long ConvertDateTimeToUnixTimeStamp(DateTime time, long unit = 10000)
        {
            return (time.ToUniversalTime().Ticks - 621355968000000000) / unit;
        }

        private async Task<string> SHA1Encrypt(string str)
        {
            StringBuilder sb = new StringBuilder();
            byte[] bytes = Encoding.UTF8.GetBytes(str);
            using (SHA1 sha1 = SHA1.Create())
            {
                byte[] hashBytes = sha1.ComputeHash(bytes);


                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2")); // 将每个字节转换为两位的十六进制字符串
                }
            }
            return sb.ToString();
        }
    }
}
