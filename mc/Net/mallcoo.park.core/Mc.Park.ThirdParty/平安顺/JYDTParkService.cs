using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 泾阳大唐车场对接服务
    /// </summary>
    public class JYDTParkService : BaseParkService
    {
        #region 构造函数

        /// <summary>
        /// 【12193】 泾阳大唐购物中心
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="isProduct">是否生产环境</param>
        /// <param name="pid">车场ID</param>
        public JYDTParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion
        /// <summary>
        /// 签名认证
        /// </summary>
        /// <param name="dataDict"></param>
        /// <returns></returns>
        private string Init(SortedDictionary<string, object> dataDict)
        {
            StringBuilder builder = new StringBuilder();
            foreach (var key in dataDict.Keys)
            {
                //字段值非空才加密
                if (!string.IsNullOrWhiteSpace(dataDict[key].ToString()))
                {
                    builder.AppendFormat("{0}={1}&", key, dataDict[key]);
                }
            }
            var arrString = builder.AppendFormat("key={0}",ParkFeeEncryptKey).ToString();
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
                var dataDict = new SortedDictionary<string, object>
                {
                    { "service_name", "query_price" },
                    { "park_id", parkId},
                    { "plateNumber", plateNo },
                    { "pay_scene", 0 }
                };
                var bodyjson = Init(dataDict);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>
                {
                    bodyjson
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJo = JObject.Parse(result.Data.Response);
                    if ((int)contentJo["code"] == 1)
                    {
                        var dataJo = contentJo["data"];
                        var parkingFeeInfo = new ParkingFeeInfo
                        {
                            FeeId = (string)dataJo["parkInOutOrder"],//停车场交易号      
                            EntryTime = DateTime.Parse((string)dataJo["inParkTime"]),
                            ParkingMinutes = (int)dataJo["parkHourMinutes"],
                            ParkingTotalFee = ((double)dataJo["receiveMoney"]), // 单位(分)    因为total返回0                      
                            ParkingFee = (double)dataJo["nowPayMoney"],
                            FreeAmount = freeAmount, // 优惠总金额
                            PaidAmount = (double)dataJo["prePayMoney"]//已支付金额
                        };
                        res.Data = parkingFeeInfo;
                    }
                    else
                    {
                        err = (string)contentJo["Message"];
                    }
                }
                else
                {
                    err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                }
            }
            catch (Exception ex)
            {
                err = $"接口异常：{ex.Message}";
            }
            finally
            {
                HandleRes(err, res, result);
            }
            return res;
            /*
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
                int retryCount = methodconfig?.FailRetry ?? 0;
                int retryInterval = methodconfig != null && methodconfig.RetryInterval > 1 ? methodconfig.RetryInterval : 1;
                //第三方定义公众号、小程序、APP支付为6
                int payType = 6;
                int payChannel = 99;
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.AliMinPay:
                        payChannel = 2;
                        break;
                    case Park.Enum.PayType.UnionPayAllWay:
                    case Park.Enum.PayType.UnionPay:
                    case Park.Enum.PayType.UnionPayControl:
                        payChannel = 6;
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxPointNoSec:
                    case Park.Enum.PayType.WxMin:
                        payChannel = 1;
                        break;
                }
                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        var dataDict = new SortedDictionary<string, object>
                        {
                            {"service_name", "prepay_order" },
                            {"park_id", order.ThirdParkCode},
                            {"pay_scene", 0},
                            {"plateNumber", order.PlateNo},
                            {"isUnlicensed", 0},
                            {"trade_no", order.OrderTradeNo},
                            {"pay_channel", payChannel},
                            {"pay_type", payType},
                            {"pay_time", order.PayTime?.ToString("yyyy-MM-dd HH:mm:ss")??DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")},
                            {"pay_money", order.ParkingFee.ToString(CultureInfo.InvariantCulture)},
                        };
                        var postjoin = Init(dataDict);
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            postjoin
                        }, 1, IsProduct, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"code\":\"1\",\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);
                        if ((int)contentJO["code"] == 1)
                        {
                            res.Data = true;
                            err = "";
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
                err = $"接口异常:{ex.Message}";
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
