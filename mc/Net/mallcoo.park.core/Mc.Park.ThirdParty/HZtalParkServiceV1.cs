using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 万联云控-海淀悦界主题街区【11627】
    /// </summary>
    public class HZtalParkServiceV1 : BaseParkService
    {
        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        #region 构造函数
        /// <summary>
        /// 万联云控
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public HZtalParkServiceV1(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        string Init(SortedDictionary<string, object> dataDict, string reqUri)
        {
            dataDict.Add("time", DateTime.Now.ToString("yyyyMMddHHmmss"));
            dataDict.Add("nonce", CommonHelper.getString(32));
            dataDict.Add("appid", MerchantId);
            StringBuilder builder = new StringBuilder();
            foreach (var key in dataDict.Keys)
            {
                if (!string.IsNullOrWhiteSpace(dataDict[key].ToString()))
                {
                    builder.AppendFormat("{0}={1}&", key, dataDict[key]);
                }
            }
            var arrString = builder.AppendFormat("signKey={0}&reqUri={1}", ParkFeeEncryptKey, reqUri).ToString();
            var sign = EncryptHelper.StrToMd5All(arrString).ToUpper();
            dataDict.Add("sign", sign);
            var json = JsonConvert.SerializeObject(dataDict);
            return json;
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
                string reqUri = Config.MethodConfigs.FirstOrDefault(x => x.Method == "GetParkingPaymentInfo").RelativeUrl;
                var requestData = new
                {
                    parkId = parkId,
                    plateNumber = plateNo
                };
                var dataDict = new SortedDictionary<string, object>
                {
                    { "data", JsonConvert.SerializeObject(requestData) }
                };
                var bodyJson = Init(dataDict, reqUri);

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                    bodyJson
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if (contentJO["code"].ToString() == "0")
                    {
                        JObject dataJo = JObject.Parse(contentJO["data"].ToString());
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)dataJo["queryOrderNo"],//查费订单编号
                            EntryTime = DateTime.Parse((string)dataJo["enterTime"]),//入场时间
                            ParkingMinutes = (int)dataJo["parkingTime"],    // 停车时长（分钟）
                            ParkingTotalFee = (double)dataJo["shouldCharge"] * 100, // 总应收(元)               
                            ParkingFee = (double)dataJo["actualCharge"] * 100, // 本次查费需要支付的金额本次实收(元)
                            FreeAmount = freeAmount, // 优惠(元)
                            PaidAmount = (double)dataJo["alreadyPaid"] * 100, // 已收(元)
                        };
                    }
                    else
                    {
                        err = (string)contentJO["msg"];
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

                int payMethod = 8;
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliMinPay:
                        payMethod = 5;
                        break;
                    case Park.Enum.PayType.WxPointNoSec:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                        payMethod = 4;
                        break;
                    case Park.Enum.PayType.UnionPayAllWay:
                    case Park.Enum.PayType.UnionPay:
                    case Park.Enum.PayType.UnionPayControl:
                        payMethod = 8;
                        break;
                }
                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        string reqUri = methodconfig.RelativeUrl;
                        // 券（3），积分（4，9）优惠进行处理
                        List<CouponItemWanLian> list = new List<CouponItemWanLian>();
                        if (order.DeductionDetails?.Count > 0)
                        {
                            for (int j = 0; j < order.DeductionDetails.Count; j++)
                            {
                                var itemD = order.DeductionDetails[j];
                                if (itemD.OrderRecord == "3" && itemD.Amount > 0)
                                {
                                    
                                    list.Add(new CouponItemWanLian()
                                    {
                                        couponNo = Guid.NewGuid().ToString("N").Replace("-", ""),
                                        discountMethod = 0,
                                        discountValue = itemD.Amount,
                                        discountName = $"{((double)itemD.Amount).ConvertUnit('/').ToString("#0.##")}元优惠券"
                                    });
                                }
                                else if ((itemD.OrderRecord == "4" || itemD.OrderRecord == "9") && itemD.Amount > 0)
                                {
                                    list.Add(new CouponItemWanLian()
                                    {
                                        couponNo = Guid.NewGuid().ToString("N").Replace("-", ""),
                                        discountMethod = 0,
                                        discountValue = itemD.Amount,
                                        discountName = $"{itemD.Identify}积分抵扣{((double)itemD.Amount).ConvertUnit('/').ToString("#0.##")}元"
                                    });
                                }
                            }
                        }

                        var postData = new PayModelWanLian
                        {
                            queryOrderNo = order.FeeID,
                            outOrderNo = order.OrderNo,
                            payMethod = payMethod,
                            paySuccessTime = order.PayTime?.ToString("yyyy-MM-dd HH:mm:ss") ?? DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            payAmount = (order.OrderPrice / 100).ToString(CultureInfo.InvariantCulture),
                            parkId = order.ThirdParkCode,
                            plateNumber = order.PlateNo,
                            couponList = list
                        };
                        //if (list?.Count > 0)
                        //{
                        //    postData.couponList = list;
                        //}
                        var dataDict = new SortedDictionary<string, object>
                        {
                            { "data", JsonConvert.SerializeObject(postData) }
                        };
                        var postjoin = Init(dataDict, reqUri);
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            postjoin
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
                        if (contentJO["code"].ToString() == "0")
                        {
                            JObject dataJo = JObject.Parse(contentJO["data"].ToString());
                            if (dataJo["responseCode"].ToString() == "0")
                            {
                                res.Data = true;
                                err = string.Empty;
                            }
                            else
                            {
                                res.Data = false;
                                err = dataJo["responseMsg"].ToString();
                            }
                        }
                        else
                        {
                            err = (string)contentJO["msg"];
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
    public class CouponItemWanLian
    {
        public string couponNo { get; set; }
        public int discountMethod { get; set; }
        public int discountValue { get; set; }
        public string discountName { get; set; }
    }

    public class PayModelWanLian
    {
        public string queryOrderNo { get; set; }
        public string outOrderNo { get; set; }
        public int payMethod { get; set; }
        public string paySuccessTime { get; set; }
        public string payAmount { get; set; }
        public string plateNumber { get; set; }
        public List<CouponItemWanLian> couponList { get; set; }
        public string parkId { get; set; }
    }
}
