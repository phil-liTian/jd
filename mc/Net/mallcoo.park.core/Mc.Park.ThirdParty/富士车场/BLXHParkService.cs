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

    public class BLXHParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 宝龙旭辉广场 11891
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public BLXHParkService(long mid, bool isProduct = false, long pid = 0)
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
                    tokenId = plateNo,
                    Gid = Token,
                };
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>() { JsonConvert.SerializeObject(obj) }, 1, IsProduct, Config, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    var dataJO = contentJO["Model"];
                    if (dataJO != null && (bool)dataJO["Result"])
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeAttachID = (string)dataJO["Rid"],
                            FeeId = (string)dataJO["ID"],//停车场交易号      
                            EntryTime = DateTime.Now.AddMinutes(-1 * (int)dataJO["ToPayMinutes"]),
                            ParkingMinutes = (int)dataJO["ToPayMinutes"],
                            ParkingTotalFee = ((decimal)dataJO["TranAmount"]).ConvertUnit('*') + freeAmount, // 单位(分)                          
                            ParkingFee = ((decimal)dataJO["TranAmount"]).ConvertUnit('*') + freeAmount,
                            FreeAmount = freeAmount, // 优惠总金额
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

                var obj = new
                {
                    order.PlateNo,
                    order.EntryTime,
                    appi_orderinfo = new
                    {
                        ID=1,
                        orderId=order.OrderNo,
                        parkNo=order.ThirdParkCode,
                        cardNo= order.PlateNo,
                        plate=order.PlateNo,
                        rid=0,
                        Gid=Token
                    },
                    appi_payfeeinfo=new 
                    {
                        ID = 1,
                        orderID = order.OrderNo,
                        parkNo = order.ThirdParkCode,
                        cardNo=order.PlateNo,
                        payType ="未知",
                        plate = order.PlateNo,
                        rid = 0,
                        Gid = Token,
                        payDate=(order.PayTime??DateTime.Now).ToString("yyyy-MM-dd HH:mm:ss"),
                        payMoney=order.OrderPrice/100.0,
                        freeMoney=order.FreeAmount/100.0,
                        recordNo=Guid.NewGuid().ToString(),
                        CreateTime=order.CreateTime.ToString("yyyy-MM-dd HH:mm:ss")
                    },
                    CarType="2C",
                    Gid =Token,
                    Rid=""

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
                        JObject contentJO = JObject.Parse(result.Data.Response);
                        var dataJO = contentJO["Model"];
                        if ((bool)dataJO["Result"] && dataJO != null)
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
