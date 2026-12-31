using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 新华联购物中心 
    /// 艾润停车场
    /// </summary>
    public class YcXhlParkServiceV2 : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 五号停机坪购物广场（对比YcXhlParkService，修改缴费接口,order不能相同）
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public YcXhlParkServiceV2(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        string Init(string method, Dictionary<string, string> dataDict)
        {
            string appid = string.Empty;
            string appsecret = string.Empty;
            if (IsProduct)
            {
                appid = Config.ProConfig.MerchantId;
                appsecret = Config.ProConfig.ParkFeeEncryptKey;
            }
            else
            {
                appid = Config.PreConfig.MerchantId;
                appsecret = Config.PreConfig.ParkFeeEncryptKey;
            }
            dataDict.Add("appid", appid);
            dataDict.Add("timestamp", TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now).ToString());
            ParameterVerifier verifier = new ParameterVerifier
            {
                SignAnd = appsecret
            };
            string sign = verifier.GetSign1(dataDict);

            dataDict.Add("sign", sign.ToLower());
            var postdata = verifier.GetFormContent(dataDict);
            return postdata;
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
                var dataDict = new Dictionary<string, string>();
                dataDict.Add("park_code", parkId);
                dataDict.Add("vpl_number", plateNo);
                var data = Init("", dataDict);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>() {
                    data
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["status"] == 1)
                    {
                        var charge = contentJO["data"]["charge"];
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["data"]["bill_id"],//停车场交易号      
                            EntryTime = DateTime.Parse((string)contentJO["data"]["in"]["time"]),
                            ParkingMinutes = ((int)charge["duration"]) / 60,    // 停车时长（分钟）
                            ParkingTotalFee = ((double)charge["total_fee"]), // 单位(分)                          
                            ParkingFee = ((double)charge["unpaid"]), // 单位(分) 应付金额（优惠前）
                            FreeAmount = freeAmount, // 
                            PaidAmount = ((double)charge["paid"]), // 已经支付过的金额
                        };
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

                var paylist = new List<object>();

                if (order.DeductionDetails?.Count > 0)
                {
                    var amountList = order.DeductionDetails.Where(x => x.Amount > 0).ToList();
                    if (amountList?.Count > 0)
                    {
                        var scoreItemList = amountList.Where(x => x.OrderRecord == "4" || x.OrderRecord == "9").ToList();
                        if (scoreItemList?.Count > 0)
                        {
                            var AmountScore = 0;
                            var payTypeN = 5;
                            foreach (var item in scoreItemList)
                            {
                                AmountScore += item.Amount;
                            }
                            paylist.Add(new
                            {
                                amount = AmountScore,
                                pay_type = payTypeN,
                                order = order.OrderNo + payTypeN.ToString()
                            });
                        }
                        var scoreExceptItemList = amountList.Where(x => x.OrderRecord != "4" && x.OrderRecord != "9").ToList();
                        if (scoreExceptItemList?.Count > 0)
                        {
                            var AmountScore = 0;
                            var payTypeN = 3;
                            foreach (var item in scoreExceptItemList)
                            {
                                AmountScore += item.Amount;
                            }
                            paylist.Add(new
                            {
                                amount = AmountScore,
                                pay_type = payTypeN,
                                order = order.OrderNo + payTypeN.ToString()
                            });
                        }
                    }
                }
                if (order.OrderPrice > 0)
                {
                    var payType = 1;
                    switch (order.PayType)
                    {
                        case Park.Enum.PayType.AliAppPay:
                        case Park.Enum.PayType.AliWapPay:
                        case Park.Enum.PayType.AliPay:
                        case Park.Enum.PayType.AliPayWap:
                        case Park.Enum.PayType.AliMinPay:
                            payType = 2;
                            break;
                    }

                    paylist.Add(new {
                        amount = (int)order.OrderPrice,
                        pay_type = payType,
                        order = order.OrderNo + payType.ToString()
                    });
                }

                var dataDict = new Dictionary<string, string>();
                dataDict.Add("serial_number", order.OrderTradeNo);
                dataDict.Add("bill_id", order.FeeID);
                dataDict.Add("vpl_number", order.PlateNo);
                dataDict.Add("park_code", order.ThirdParkCode);

                dataDict.Add("pay_list", JsonConvert.SerializeObject(paylist));
                var data = Init("", dataDict);

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            data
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
                        if ((int)contentJO["status"] == 1)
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


        #region 车辆停放位置
        /// <summary>
        /// 车辆停放位置查询接口
        /// </summary>
        /// <param name="parkId"></param>
        /// <param name="plateNo"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<List<CarLocInfo>>> GetCarLocInfoList(string parkId, string plateNo, int pageIndex = 1, int pageSize = 4)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<List<CarLocInfo>> res = new ResponseModel<List<CarLocInfo>>();

            try
            {
                var dataDict = new Dictionary<string, string>();
                dataDict.Add("park_code", parkId);
                dataDict.Add("vpl_number", plateNo);
                var data = Init("", dataDict);
                result = await HttpRequestUtil.SendRequest(MallID, "GetCarLocInfoList", new List<string> {
                   data
                }, 0, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["status"] == 1)
                    {
                        var contentJOD = contentJO["data"];
                        res.Data = new List<CarLocInfo>();
                        res.Data.Add(new CarLocInfo()
                        {
                            FloorName = (string)contentJOD["floor"],
                            SpaceNo = (string)contentJOD["position"],
                            EntryTime = TimeHelper.ConvertUnixTimeStampToDateTime((string)contentJOD["in_time"]).ToString("yyyy-MM-dd HH:mm:ss"),
                            PlateNo = plateNo,
                        });
                    }
                    else
                    {
                        err = (string)contentJO["resMsg"];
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
        }
        #endregion
    }
}
