using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    public class ETCPParkServiceV2 : BaseParkService
    {
        public static readonly InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();
        #region 构造函数
        /// <summary>
        /// ETCP 2021-04-22版文档 文档中没有标明版本号
        /// 【11569】成都FUN星悦广场
        /// ETCP与原版本不同，新版ETCP增加了token的验证
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public ETCPParkServiceV2(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public async Task<string> GetToken(string mobile)
        {
            if (string.IsNullOrEmpty(mobile))
            {
                return "";
            }
            //一个手机一个token，文档中写明的，有效期5天，但我们只存110小时，防止有问题
            string cacheKey = string.Format("{0}_{1}_{2}", MallID, "ParkToken", mobile);
            var cacheObj = Cache.ParkLoginTokenCache.Instance.Get(cacheKey);
            if (cacheObj != null)
            {
                return cacheObj.Token;
            }

            Config = await interfaceConfigRepo.GetAsync(x => x.MallID == MallID);
            if (IsProduct)
            {
                MerchantId = Config.ProConfig.MerchantId;
                ParkFeeEncryptKey = Config.ProConfig.ParkFeeEncryptKey;
                Token = Config.ProConfig.Token;
            }
            else
            {
                MerchantId = Config.PreConfig.MerchantId;
                ParkFeeEncryptKey = Config.PreConfig.ParkFeeEncryptKey;
                Token = Config.PreConfig.Token;
            }
            string token = string.Empty;
            var time = DateTime.Now.ToString("yyyyMMddHHmmss");
            var data = "{\"mobilePhone\":\"" + mobile + "\",\"appId\":\"" + Token + "\"}";//由于不是所有的车牌都有手机号，所以只传一个手机号
            var temp = data + ParkFeeEncryptKey + time;
            var sign = EncryptHelper.StrToMd5All(temp);
            data = System.Web.HttpUtility.UrlEncode(data);
            var result = await HttpRequestUtil.SendRequest(MallID, "GetToken", new List<string>()
            {
                //System.Web.HttpUtility.UrlEncode(data),
                data,
                time,
                sign
            }, 1, IsProduct, pid: PID);
            if (result.Code == 1)
            {
                JObject contentJO = JObject.Parse(result.Data.Response);
                if ((int)contentJO["code"] == 0)
                {
                    token = (string)contentJO["data"]["token"];
                    cacheObj = new CacheEntity.ParkLoginToken_CE(MallID, cacheKey, token);
                    await Cache.ParkLoginTokenCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddHours(110));
                }
                else
                {
                    throw new Exception("获取token失败");
                }
            }
            return token;
        }
        #region 停车费查询
        /// <summary>
        /// 停车费查询接口
        /// </summary>
        /// <param name="plateNo"></param>
        /// <param name="barcode"></param>
        /// <param name="cardID"></param>
        /// <param name="cardNo"></param>
        /// <param name="mobile"></param>
        /// <param name="freeMinutes"></param>
        /// <param name="freeAmount"></param>
        /// <param name="couponId"></param>
        /// <param name="parkId"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<ParkingFeeInfo>> GetParkingPaymentInfo(string plateNo, string barcode, string cardNo, string memberCardID = "", string memberCardNo = "", string memberMobile = "", int freeMinutes = 0, double freeAmount = 0, string couponId = "", string parkId = "-1")
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                if (string.IsNullOrEmpty(memberMobile))
                {
                    err = string.Format("参数异常：{0}", "用户手机号获取失败");
                }
                string token = await GetToken(memberMobile);
                var time = DateTime.Now.ToString("yyyyMMddHHmmss");
                var data = "{\"token\":\"" + token + "\",\"plateNumber\":\"" + plateNo + "\",\"appId\":\"" + Token + "\"}";
                var temp = data + ParkFeeEncryptKey + time;
                var sign = EncryptHelper.StrToMd5All(temp);

                if (barcode == "mallcootest")
                {
                    //测试环境测试一定要绑定车牌,增加mallcootest时做入场操作
                    var result1 = await HttpRequestUtil.SendRequest(MallID, "BindCar", new List<string>() {
                        data,
                        time,
                        sign
                    }, 1, IsProduct, pid: PID);

                    var time2 = DateTime.Now.ToString("yyyyMMddHHmmss");
                    var data2 = "{\"token\":\"" + token + "\",\"plateNumber\":\"" + plateNo + "\",\"appId\":\"" + Token + "\"}";
                    var temp2 = data2 + ParkFeeEncryptKey + time2;
                    var sign2 = EncryptHelper.StrToMd5All(temp2);
                    var result2 = await HttpRequestUtil.SendRequest(MallID, "Enter", new List<string>() {
                        data2,
                        time2,
                        sign2
                    }, 1, IsProduct, pid: PID);
                }
                data = System.Web.HttpUtility.UrlEncode(data);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>() {
                    data,
                    time,
                    sign,
                    MerchantId
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 0)
                    {
                        JArray array = (JArray)contentJO["data"];
                        if (array?.Count > 0)
                        {
                            JObject contentJOData = (JObject)array[0];
                            res.Data = new ParkingFeeInfo()
                            {
                                FeeId = (string)contentJOData["orderId"],//停车场交易号      
                                EntryTime = DateTime.Parse((string)contentJOData["entranceTime"]),
                                ParkingMinutes = (int)(DateTime.Parse((string)contentJOData["exitTime"]) - DateTime.Parse((string)contentJOData["entranceTime"])).TotalMinutes,    // 停车时长（分钟）
                                ParkingTotalFee = ((double)contentJOData["parkingFee"]) * 100, // 单位(分)                          
                                ParkingFee = (((double)contentJOData["remainingFee"]) + ((double)contentJOData["discountAmount"])) * 100, // 单位(分) 应付金额（优惠前）
                                FreeAmount = ((double)contentJOData["discountAmount"]) * 100 + freeAmount, // 
                                PaidAmount = ((double)contentJOData["paidFee"]) * 100, // 已经支付过的金额 
                                FeeAttachID = (string)contentJOData["verificationInfo"] + "," + ((double)contentJOData["remainingFee"]),
                            };
                        }
                    }
                    else
                    {
                        if ((int)contentJO["code"] == 20101)
                        {
                            string cacheKey = string.Format("{0}_{1}_{2}", MallID, "ParkToken", memberMobile);
                            await Cache.ParkLoginTokenCache.Instance.RemoveAsync(cacheKey);
                        }
                        err = (string)contentJO["message"];
                    }
                }
                else
                {
                    err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                }
            }
            catch (Exception ex)
            {
                err = string.Format("接口异常：{0}", ex.Message);
            }
            finally
            {
                HandleRes(err, res, result);
            }
            return res;
            /*
             {"code":"200","data":{"deductionAmount":10200,"entryTime":"2018-07-12 11:45:57","feeId":"100130,220010525,243514","paidAmount":0,"parkingMinutes":16036,"resCode":0,"resMsg":"ok","totalAmount":53500,"unPayAmount":53500},"msg":"ok"}
                
             */
        }
        #endregion

        #region 支付停车费
        /// <summary>
        /// 停车费支付接口
        /// </summary>
        /// <param name="order">车费订单</param>
        /// <returns></returns>
        public override async Task<ResponseModel<bool>> PayParkingFee(ParkFeeOrder order)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<bool> res = new ResponseModel<bool>();

            try
            {
                var methodconfig = Config?.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;
                string memberMobile = order.MemberInfo != null ? order.MemberInfo.Mobile : "";
                string token = await GetToken(memberMobile);

                var time = DateTime.Now.ToString("yyyyMMddHHmmss");
                string data = "{\"token\":\"" + token + "\",\"orderId\":\"" + order.FeeID + "\",\"externalOrderId\":\"" + order.OrderNo + "\",\"payment\":\"" + order.FeeAttachID.Split(',')[1] + "\",\"payTime\":\"" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\",\"verificationInfo\":\"" + order.FeeAttachID.Split(',')[0] + "\",\"appId\":\"" + Token + "\"}";
                var temp = data + ParkFeeEncryptKey + time;
                var sign = EncryptHelper.StrToMd5All(temp);
                data = System.Web.HttpUtility.UrlEncode(data);
                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            data,
                            time,
                            sign,
                            MerchantId
                        }, 1, IsProduct, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"resCode\":\"0\",\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);
                        if ((int)contentJO["code"] == 0)
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            if ((int)contentJO["code"] == 20101)
                            {
                                string cacheKey = string.Format("{0}_{1}_{2}", MallID, "ParkToken", memberMobile);
                                await Cache.ParkLoginTokenCache.Instance.RemoveAsync(cacheKey);
                            }
                            err = (string)contentJO["message"];
                        }
                    }
                    else
                    {
                        err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                    }
                    //只有获取数据出错时延迟
                    if (!res.Data)
                    {
                        await Task.Delay(retryInterval * 1000);
                    }
                }
            }
            catch (Exception ex)
            {
                err = string.Format("接口异常:{0}", ex.Message);
            }
            finally
            {
                HandleRes(err, res, result);
            }
            return res;
        }
        #endregion 
    }
}
