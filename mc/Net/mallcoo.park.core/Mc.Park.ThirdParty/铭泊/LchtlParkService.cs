using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    public class LchtlParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 11709  隆成花田里 11716  隆成花田里（测试）
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public LchtlParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        #region 分配优惠

        private async Task SendCoupon(int couponType, int couponNumber,string licence)
        {

            string err = string.Empty;
            ResponseModel<bool> res = new ResponseModel<bool>();
            var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
            int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
            int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;
            for (int i = -1; (i < retryCount) && !res.Data; i++)
            {
                var postobj = new
                {
                    couponType,
                    licence,
                    couponNumber
                };
                var result = await HttpRequestUtil.SendRequest(MallID, "SendCoupon", new List<string> {
                Newtonsoft.Json.JsonConvert.SerializeObject(postobj)
            }, 1, IsProduct, pid: PID);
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
            if (!string.IsNullOrEmpty(err))
                throw new Exception(err);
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
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>
                {
                    plateNo
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 0)
                    {
                        var dataJo = contentJO["data"];
                        var staytime = (int) dataJo["stayTime"];//秒
                        res.Data = new ParkingFeeInfo
                        {
                            FeeId = (string)dataJo["orderId"],//停车场交易号                          
                            EntryTime =DateTime.Now.AddSeconds(-1* staytime),
                            ParkingMinutes = (int)Math.Ceiling(staytime / 60.0),    // 停车时长（分钟）
                            ParkingTotalFee = (double)dataJo["handleMoney"], // 单位(分)                          
                            ParkingFee = (double)dataJo["handleMoney"], // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额
                            PaidAmount = 0, // 已经支付过的金额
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
                err = $"接口异常：{ex.Message}";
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
                if (order.FreeAmount > 0)
                {
                    //先分配优惠，再调用缴费放行
                    await SendCoupon(0, (int)order.FreeAmount, order.PlateNo);
                }

                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;
                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        var postobj = new
                        {
                            licence= order.PlateNo,
                            appKey=  ParkFeeEncryptKey,
                            orderNumber=order.OrderNo
                        };
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>
                        {
                            Newtonsoft.Json.JsonConvert.SerializeObject(postobj)
                        }, 1, IsProduct, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"code\":\"0\",\"Introduction\":\"猫酷处理0元逻辑\"}";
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
}
