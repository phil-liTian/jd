using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{

    public class QZDHParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 【11854】【泉州东海泰禾广场】
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public QZDHParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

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
                var obj = new

                {
                    TokenNo = plateNo,
                    Gid = Token,
                };
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>() { JsonConvert.SerializeObject(obj) }, 1, IsProduct, Config, pid: PID);

                if (result.Code == 1)
                {
                    JObject dataJO = JObject.Parse(result.Data.Response);
                    if (dataJO != null && (bool)dataJO["Result"])
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            //FeeAttachID = (string)dataJO["Rid"],
                            //FeeId = (string)dataJO["ID"],//停车场交易号      
                            EntryTime = DateTime.Now.AddSeconds(-1 * (int)dataJO["StayTime"]),
                            ParkingMinutes = Convert.ToInt32(Math.Ceiling((decimal)((int)dataJO["StayTime"]/60))),
                            ParkingTotalFee = ((decimal)dataJO["TranAmount"]).ConvertUnit('*') , // 单位(分)                          
                            ParkingFee = ((decimal)dataJO["TranAmount"]).ConvertUnit('*'),
                            FreeAmount = freeAmount+((double)dataJO["DeductedHoursAmount"]).ConvertUnit('*'), // 优惠总金额
                        };
                    }
                    else
                    {
                        err = (string)dataJO["ErrMessage"];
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
                string payType = "未知";
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliMinPay:
                        payType = "ali";
                        break;
                    case Park.Enum.PayType.UnionPayAllWay:
                    case Park.Enum.PayType.UnionPay:
                    case Park.Enum.PayType.UnionPayControl:
                        payType = "union";
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.UmsWxPay:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.WxMin:
                        payType = "weixin";
                        break;
                    case Park.Enum.PayType.Cash:
                        payType = "cash";
                        break;
                }
                var obj = new
                {
                    appi_orderinfo = new
                    {
                        cardNo = order.PlateNo,
                        plate = order.PlateNo,

                        Gid = Token
                    },
                    appi_payfeeinfo = new
                    {
                        Gid = Token,
                        cardNo = order.PlateNo,
                        plate = order.PlateNo,
                        payMoney = order.OrderPrice / 100.0,
                        payDate = (order.PayTime ?? DateTime.Now).ToString("yyyy-MM-dd HH:mm:ss"),
                        freeMoney = order.FreeAmount / 100.0,
                        payType = payType,
                        createTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        rsve2 = order.OrderNo,
                    },
                    Gid = Token,
                    Remark = (order.FreeAmount / 100.0).ToString(),
                    CarType = "2C",
                    ID = 0,
                    Rid = Guid.NewGuid().ToString(),
                    IsLegal = true

                };
                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>() {JsonConvert.SerializeObject(obj) }, 1, IsProduct, Config, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"Result\":false,\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject dataContent = JObject.Parse(result.Data.Response);
                        var dataJO = JObject.Parse(dataContent["Model"].ToString());
                        if (dataJO != null&&(bool)dataJO["Result"]  )
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)dataJO["ErrMessage"];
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
