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
    /// <summary>
    /// 供应商：云停车
    /// OpenCparkingParkService 区别。支付通知，优惠内容是统计，不需要明细
    /// </summary>
    public class OpenCparkingParkServiceV1 : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public OpenCparkingParkServiceV1(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();
        public MethodConfig MethodConfig { get; private set; }

        #region 加密

        private async Task<string> InitHeader(string method, string methodThird, SortedDictionary<string, object> dataParam)
        {
            Config = await interfaceConfigRepo.GetConfig(MallID, pid: PID);
            MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));

            var version = Token;
            var merchant_no = MerchantId;
            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            Dictionary<string, string> pars = new Dictionary<string, string>();

            StringBuilder sbHeader = new StringBuilder();
            sbHeader.Append($"version:{version},");
            sbHeader.Append($"merchant_no:{merchant_no},");
            sbHeader.Append($"timestamp:{timestamp},");
            sbHeader.Append($"method:{methodThird},");

            var dataStr = Newtonsoft.Json.JsonConvert.SerializeObject(dataParam);
            StringBuilder sbData = new StringBuilder();
            sbData.Append($"{dataStr}{version}{merchant_no}{timestamp}{methodThird}{ParkFeeEncryptKey}");
            var sign = EncryptHelper.StrToMd5All(sbData.ToString());
            sbHeader.Append($"sign:{sign},");

            string headsTemp = MethodConfig.Headers.Replace("{a}", sbHeader.ToString().TrimEnd(','));
            MethodConfig.Headers = headsTemp;

            return sbData.ToString() + "|" + sign;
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
                data.Add("out_trade_no", Guid.NewGuid().ToString().Replace("-", ""));
                data.Add("plate_no", plateNo);

                var signRes = await InitHeader("GetParkingPaymentInfo", "oso.query", data);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                    JsonConvert.SerializeObject(data)
                }, 1, IsProduct, pid: PID, postData: signRes, methodConfig: MethodConfig);

                if (result.Code == 1)
                {
                    var resultDataResponse = result.Data.Response;
                    JObject contentJO = JObject.Parse(resultDataResponse);
                    if ((string)contentJO["result_code"] == "SUCCESS")
                    {
                        var dataJO = contentJO;
                        DateTime inTime = DateTime.Now;
                        try
                        {
                            DateTime.TryParse((string)dataJO["entry_time"], out inTime);
                        }
                        catch (Exception)
                        {
                        }
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)dataJO["calc_id"],//停车场交易号,无交易号，只能用queryTimestamp，通知接口需要                     
                            EntryTime = inTime,
                            ParkingMinutes = (int)dataJO["parking_time"],    // 停车时长（分钟）
                            ParkingTotalFee = (double)dataJO["parking_fee"], // 单位(分)                          
                            ParkingFee = (double)dataJO["amount"], // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额
                            PaidAmount = (double)dataJO["parking_fee"]- (double)dataJO["amount"],
                        };
                    }
                    else
                    {
                        err = (string)contentJO["result_msg"];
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
                int payType = 0;//修改的是PayTypeDict
                string pay_type_name = string.Empty;
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.AliMinPay:
                        payType = 10401;
                        pay_type_name = "支付宝";
                        break;
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                    case Park.Enum.PayType.WxPointNoSec:
                        payType = 10301;
                        pay_type_name = "微信";
                        break;
                }

                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        var data = new SortedDictionary<string, object>();
                        data.Add("out_trade_no", Guid.NewGuid().ToString().Replace("-", ""));
                        data.Add("calc_id", order.FeeID);
                        data.Add("plate_no", order.PlateNo);
                        data.Add("pay_time", order.PayTime.HasValue ? order.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        List<pay_item> pay_Items = new List<pay_item>();
                        if (payType != 0)
                        {
                            pay_Items.Add(new pay_item()
                            {
                                pay_sn = order.PaymentPlatformTradeNo,
                                pay_type = payType,
                                pay_type_name = pay_type_name,
                                pay_amount = (int)order.OrderPrice,
                                pay_time = order.PayTime.HasValue ? order.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                            });
                        }

                        if (order.TotalDiscount > 0)
                        {
                            pay_Items.Add(new pay_item()
                            {
                                pay_sn = order.PaymentPlatformTradeNo,
                                pay_type = 10102,
                                pay_type_name = "猫酷线上优惠",
                                pay_amount = order.TotalDiscount,
                                pay_time = order.PayTime.HasValue ? order.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                            });
                        }

                        data.Add("pay_list", JsonConvert.SerializeObject(pay_Items));
                        var signRes = await InitHeader("PayParkingFee", "oso.pay.notice", data);
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           JsonConvert.SerializeObject(data)
                        }, 1, IsProduct, pid: PID, postData: signRes, methodConfig: MethodConfig);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"result_msg\":\"猫酷处理0元逻辑\",\"result_code\":\"SUCCESS\",\"data\":\"\"}";
                    }

                    if (result.Code == 1)
                    {
                        var resultDataResponse = result.Data.Response;
                        JObject contentJO = JObject.Parse(resultDataResponse);

                        if ((string)contentJO["result_code"] == "SUCCESS")
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["result_msg"];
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

        public class pay_item
        {
            public string pay_sn { get; set; }
            public int pay_type { get; set; }
            public string pay_type_name { get; set; }
            public int pay_amount { get; set; }
            public string pay_time { get; set; }
        }

        #endregion

        #region 空余车位数
        /// <summary>
        /// 空余车位数查询接口
        /// </summary>
        /// <param name="parkId"></param>
        /// <param name="floorId"></param>
        /// <param name="areaId"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<List<FreeSpaceNumInfo>>> GetFreeSpaceNum(string parkId = "-1", int floorId = -1, int areaId = -1)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<List<FreeSpaceNumInfo>> res = new ResponseModel<List<FreeSpaceNumInfo>>();

            try
            {
                var data = new SortedDictionary<string, object>();
                data.Add("method", "rps.query");
                var signRes = await InitHeader("GetFreeSpaceNum", "rps.query", data);

                result = await HttpRequestUtil.SendRequest(MallID, "GetFreeSpaceNum", new List<string>
                {
                    JsonConvert.SerializeObject(data)
                }, 0, IsProduct, pid: PID, postData: signRes, methodConfig: MethodConfig);
                if (result.Code == 1)
                {
                    var resultDataResponse = result.Data.Response;
                    JObject contentJO = JObject.Parse(resultDataResponse);
                    if ((string)contentJO["result_code"] == "SUCCESS")
                    {
                        res.Data = new List<FreeSpaceNumInfo>();
                        res.Data.Add(new FreeSpaceNumInfo()
                        {
                            ParkCode = parkId,
                            ParkName = "",
                            FreeSpaceNum = (int)contentJO["parking_space"]//剩余车位数
                        });
                    }
                    else
                    {
                        err = (string)contentJO["result_msg"];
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

        #region 获取订单优惠

        private List<pay_item> GetFreeDetailList(ParkFeeOrder order)
        {
            int payTypeOther = 10102;
            List<pay_item> pay_Items = new List<pay_item>();
            for (int i = 1; i < 21; i++)
            {
                var freeAmount = GetModelValue($"{(i <= 10 ? "StandardFeeAmountOffest" : "CustomFeeAmountOffest")}{i}", order);
                if (freeAmount > 0)
                {
                    var pay_type_name = GetModelName($"{(i <= 10 ? "StandardFeeName" : "CustomFeeName")}{i}", order);
                    pay_Items.Add(new pay_item()
                    {
                        pay_sn = order.PaymentPlatformTradeNo,
                        pay_type = payTypeOther,
                        pay_type_name = pay_type_name,
                        pay_amount = (int)freeAmount,
                        pay_time = order.PayTime.HasValue ? order.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                    });
                }
            }
            return pay_Items;
        }

        #region 取特定字段的值，设定特定字段的值 利用反射实现
        /// <summary>
        /// 获取类中的属性值
        /// </summary>
        /// <param name="FieldName"></param>
        /// <param name="obj"></param>
        /// <returns></returns>
        internal static double GetModelValue(string FieldName, object obj)
        {
            try
            {
                Type Ts = obj.GetType();
                object o = Ts.GetProperty(FieldName).GetValue(obj, null);
                string Value = Convert.ToString(o);
                if (string.IsNullOrEmpty(Value)) return 0;
                double res = 0;
                double.TryParse(Value, out res);
                return res;
            }
            catch
            {
                return 0;
            }
        }

        internal static string GetModelName(string FieldName, object obj)
        {
            try
            {
                Type Ts = obj.GetType();
                object o = Ts.GetProperty(FieldName).GetValue(obj, null);
                string Value = Convert.ToString(o);
                return Value;
            }
            catch
            {
                return "";
            }
        }

        #endregion

        #endregion
    }
}
