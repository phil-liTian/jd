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
    /// <summary>
    /// 苏州悠方 10479 10478
    /// </summary>
    public class SzYfParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 苏州悠方 10479 10478
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public SzYfParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public async Task<string> GetToken()
        {
            MerchantId = "2E708A84EA074FD1920BDA53048905E8";
            ParkFeeEncryptKey = "FDD3627B511741EB97F8CB2D7EC8FBD2";
            Token = "SZYF";
            string token = string.Empty;
            var time = DateTime.Now.ToString("yyyyMMddHHmmss");
            var data = "{\"mobilePhone\":\"15901996272\",\"appId\":\"" + Token + "\"}";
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
                }
                else
                {
                    throw new Exception("获取token失败");
                }
            }
            return token;
        }

        //string Init(string method, Dictionary<string, string> dataDict)
        //{
        //    ParameterVerifier verifier = new ParameterVerifier
        //    {
        //        SignAnd = "&Key=" + ParkFeeEncryptKey,
        //        IncludeEmptyStr = true,
        //    };
        //    string sign = verifier.GetSign1(dataDict);

        //    dataDict.Add("Key", ParkFeeEncryptKey);
        //    dataDict.Add("Sign", sign.ToLower());
        //    var json = Newtonsoft.Json.JsonConvert.SerializeObject(dataDict);
        //    return json;
        //    //return sign.ToLower();
        //}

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
                //var token = await GetToken();
                //MerchantId = "B9965B56F2C942559CD5EB77E547AE3C";
                //ParkFeeEncryptKey = "F9A32082F8384D278C6DA65430537016";
                //Token = "SZYF";

                var time = DateTime.Now.ToString("yyyyMMddHHmmss");
                //var data = "{\"plateNumber\":\"" + plateNo + "\",\"token\":\"" + token + "\"}";
                var data = "{\"plateNumber\":\"" + plateNo + "\",\"appId\":\"" + Token + "\"}";
                var temp = data + ParkFeeEncryptKey + time;
                var sign = EncryptHelper.StrToMd5All(temp);

                //var result1 = await HttpRequestUtil.SendRequest(MallID, "BindCar", new List<string>() {
                //    data,
                //    time,
                //    sign
                //}, 1, IsProduct, pid: PID);

                //var time2 = DateTime.Now.ToString("yyyyMMddHHmmss");
                //var data2 = "{\"plateNumber\":\"" + plateNo + "\",\"appId\":\"" + Token + "\"}";
                //var temp2 = data2 + ParkFeeEncryptKey + time2;
                //var sign2 = EncryptHelper.StrToMd5All(temp2);
                //var result2 = await HttpRequestUtil.SendRequest(MallID, "Enter", new List<string>() {
                //    data2,
                //    time2,
                //    sign2
                //}, 1, IsProduct, pid: PID);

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

                //var token = await GetToken();

                var time = DateTime.Now.ToString("yyyyMMddHHmmss");
                //var data = "{\"token\":\"" + token + "\",\"orderId\":\"" + order.FeeID + "\",\"externalOrderId\":\"" + order.OrderNo + "\",\"payment\":\"" + ((decimal)order.ParkingFee / 100).ToString() + "\",\"payTime\":\"" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\",\"verificationInfo\":\"" + order.FeeAttachID + "\"}";
                string data = "{\"orderId\":\"" + order.FeeID + "\",\"externalOrderId\":\"" + order.OrderNo + "\",\"payment\":\"" + order.FeeAttachID.Split(',')[1] + "\",\"payTime\":\"" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\",\"verificationInfo\":\"" + order.FeeAttachID.Split(',')[0] + "\",\"appId\":\"" + Token + "\"}";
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
