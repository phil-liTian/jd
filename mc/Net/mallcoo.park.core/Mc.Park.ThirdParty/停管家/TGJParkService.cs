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
    /// 南昌王府井
    /// </summary>
    public class TGJParkService : BaseParkService
    {

        #region 构造函数
        /// <summary>
        ///  测试 12270
        ///   https://opentest.bx.com.cn Cg3L7IJ8NMDgATvX 180311
        ///   https://api.bx.com.cn
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public TGJParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion


        #region 加密

        private Tuple<string, string> Init(SortedDictionary<string, object> dataDict)
        {
            // base64Str = base64Encode(A)
            // TempStr = base64Str + md5Key
            // Sign = MD5(TempStr).ToUpper()
            var base64Str = Convert.ToBase64String(Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(dataDict)));
            var tempStr = $"{base64Str}{ParkFeeEncryptKey}";
            var sign = EncryptHelper.StrToMd5All(tempStr).ToUpper();
            return new Tuple<string, string>(base64Str, sign);
        }

        #endregion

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
                var data = new SortedDictionary<string, object>();
                data.Add("dealer_id", parkId);
                data.Add("car_plate", plateNo);
                //data.Add("reduce_minutes", freeMinutes.ToString());
                //data.Add("reduce_fee_fen", freeAmount.ToString());
                data.Add("reduce_minutes", "0");
                data.Add("reduce_fee_fen", "0");
                var dataRes = Init(data);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   MerchantId,
                   dataRes.Item1,
                   dataRes.Item2
                }, 1, IsProduct, pid: PID, postData: Newtonsoft.Json.JsonConvert.SerializeObject(data));

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((string)contentJO["return_code"] == "SUCCESS")
                    {
                        JObject contentData = (JObject)(contentJO["data"]);
                        var EntryTime = DateTime.ParseExact((string)contentData["enter_time"], "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture);
                        long interval = DateTime.Now.Ticks - EntryTime.Ticks;
                        interval /= 600000000;
                        double.TryParse(CommonHelper.GetResult(contentData, "park_fee"), out double park_fee);
                        double.TryParse(CommonHelper.GetResult(contentData, "fee_fen"), out double fee_fen);
                        double.TryParse(CommonHelper.GetResult(contentData, "prepay_minutes _fen"), out double prepay_minutes);
                        double.TryParse(CommonHelper.GetResult(contentData, "prepay_feefen"), out double prepay_feefen);
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentData["enter_id"],//停车场交易号
                            EntryTime = DateTime.ParseExact((string)contentData["enter_time"], "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                            ParkingMinutes = (int)interval,    // 停车时长（分钟）
                            ParkingTotalFee = park_fee, // 单位(分)                         
                            ParkingFee = fee_fen, // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额
                            PaidAmount = prepay_feefen, // 已经支付过的金额
                            FeeAttachID = (string)contentData["dealerid"] + "$" + (string)contentData["enter_id"]
                        };
                    }
                    else
                    {
                        err = (string)contentJO["return_msg"];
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
                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                var data = new SortedDictionary<string, object>();
                data.Add("dealer_id", order.FeeAttachID.Split('$')[0]);
                data.Add("enter_id", order.FeeAttachID.Split('$')[1]);
                data.Add("notice_type", "2");
                //data.Add("pay_fee_fen", order.OrderPrice.ToString());

                data.Add("pay_time", order.PayTime.HasValue ? order.PayTime.Value.ToString("yyyyMMddHHmmss") : DateTime.Now.ToString("yyyyMMddHHmmss"));
                #region

                //对象处理
                var deduction = new List<TGJPayinfo>();
                if (order.OrderPrice > 0)
                {
                    TGJPayinfo model = new TGJPayinfo();
                    model.discount_type = 1;
                    model.pay_type = 1;
                    model.total_value = (int)order.OrderPrice;
                    deduction.Add(model);
                }
                if (order.DeductionDetails != null && order.DeductionDetails.Count > 0)
                {
                    foreach (var item in order.DeductionDetails)
                    {
                        if (string.IsNullOrWhiteSpace(item.RightsName))
                        {
                            continue;
                        }
                        var channel = 1;
                        switch (item.OrderRecord)
                        {
                            case "1":
                            case "2":
                                channel = 1;
                                break;//会员权益
                            case "3":
                                channel = 3;
                                break;//券
                            case "4":
                            case "6":
                                channel = 2;
                                break;//积分
                        }
                        if (item.RightsName.IndexOf("积分") > -1)
                        {
                            channel = 2;
                        }
                        else if (item.RightsName.IndexOf("券") > -1)
                        {
                            channel = 3;
                        }
                        TGJPayinfo model = new TGJPayinfo();
                        model.discount_type = item.Amount > 0 ? 1 : 2;
                        model.pay_type = channel;
                        model.total_value = item.Amount > 0 ? item.Amount : item.Minutes;
                        deduction.Add(model);
                    }
                }

                #endregion

                data.Add("pay_infos", deduction);
                var dataRes = Init(data);

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           MerchantId,
                           dataRes.Item1,
                           dataRes.Item2
                        }, 1, IsProduct, pid: PID, postData: Newtonsoft.Json.JsonConvert.SerializeObject(data));
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"return_code\":\"SUCCESS\",\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);

                        if ((string)contentJO["return_code"] == "SUCCESS")
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["return_msg"];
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

    class TGJPayinfo
    {
        /// <summary>
        /// 抵扣类型 (1：金额 2：时长 3：全免)
        /// </summary>
        public int discount_type { get; set; }

        /// <summary>
        /// 支付类型 支付类型枚举1 权益 2 积分 3 优惠券
        /// </summary>
        public int pay_type { get; set; }

        /// <summary>
        /// 当discount_type=1 时为抵扣的时长；当discount_type=2 时为抵扣的金额
        /// </summary>
        public int total_value { get; set; }
    }
}