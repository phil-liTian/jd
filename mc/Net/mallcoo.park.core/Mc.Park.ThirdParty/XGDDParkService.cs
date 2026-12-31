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
    public class XGDDParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 商场ID    
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public XGDDParkService(long mid, bool isProduct = false, long pid = 0)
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
                var parkRegion = parkId == "1" ? "A" : "B";//停车区域
                var source = "WX";//调用方
                var userCode = "MK001";//用户
                var id = parkRegion + source + DateTime.Now.ToString("yyyymmddhhmmss");//id

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   parkRegion,//停车区域
                   source,//调用方
                   userCode,//用户
                   "HQS",//收款机
                   "01",//收款机编号
                   id,//id
                   EncryptHelper.StrToMd5All(parkRegion+source+userCode+id+ParkFeeEncryptKey),//md5
                   parkId.ToString(),
                   plateNo,
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["header"]["code"] == 0)
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["data"]["orderNo"],//停车场交易号                          
                            EntryTime = DateTime.Parse((string)contentJO["data"]["entryTime"]),
                            ParkingMinutes = (int)contentJO["data"]["elapsedTime"],    // 停车时长（分钟）
                            ParkingTotalFee = (double)contentJO["data"]["totalAmount"], // 单位(分)                          
                            ParkingFee = (double)contentJO["data"]["payable"], // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额
                            PaidAmount = 0, // 已经支付过的金额
                            OfflineDeduction = (string)contentJO["data"]["discountDesc"]//线下优惠描述
                        };
                    }
                    else
                    {
                        err = (string)contentJO["header"]["message"];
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
                string payType = order.OrderPrice == 0 ? "其它" : (Dict.Get_PayTypeDict_XG(order.PayType));
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;
                var parkRegion = order.ThirdParkCode == "1" ? "A" : "B";//停车区域
                var source = "WX";//调用方
                var userCode = "MK001";//用户
                var id = parkRegion + source + DateTime.Now.ToString("yyyymmddhhmmss");//id
                object payment = new { payType = payType, payAmount = (int)order.OrderPrice, excessAmount = 0, changeAmount = 0, extendParam = "" };

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    //add by wulefu 2018-01-26
                    double freeAmout = order.FreeAmount;
                    if (freeAmout > order.ParkingFee)
                    {
                        freeAmout = order.ParkingFee;
                    }

                    result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                    {
                        parkRegion,//停车区域
                        source,//调用方
                        userCode,//用户
                        "HQS",//收款机
                        "01",//收款机编号
                        id,//id
                        EncryptHelper.StrToMd5All(parkRegion+source+userCode+id+ParkFeeEncryptKey),//md5
                        order.ThirdParkCode.ToString(),
                        order.PlateNo,
                        order.FeeID,
                        order.PayTime.HasValue?order.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss"):DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        //order.FreeAmount.ToString(),
                        freeAmout.ToString(),
                        "000001",//闸口编号
                        Newtonsoft.Json.JsonConvert.SerializeObject(payment),
                    }, 1, IsProduct, pid: PID);

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);

                        if ((int)contentJO["header"]["code"] == 0)
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["header"]["message"];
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
