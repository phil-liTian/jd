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

    public class WwParkService:BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public WwParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        /// <summary>
        /// 停车费查询接口
        /// </summary>
        /// <param name="plateNo"></param>
        /// <param name="barcode"></param>
        /// <param name="cardNo"></param>
        /// <param name="memberCardID"></param>
        /// <param name="memberCardNo"></param>
        /// <param name="memberMobile"></param>
        /// <param name="freeMinutes"></param>
        /// <param name="freeAmount"></param>
        /// <param name="couponId"></param>
        /// <param name="parkId"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<ParkingFeeInfo>> GetParkingPaymentInfo(string plateNo, string barcode, string cardNo, string memberCardID = "", string memberCardNo = "", string memberMobile = "", int freeMinutes = 0, double freeAmount = 0, string couponId = "", string parkId = "-1")
        {
            string  err=string.Empty;
            ResponseModel <ParkExternCall> result=null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                    parkId.ToString(),
                    DealPlateNo(plateNo)
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject conentJO = JObject.Parse(result.Data.Response);
                    if ((int)conentJO["resCode"] == 0)
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)conentJO["feeId"], //停车场交易号
                            EntryTime = DateTime.Parse((string)conentJO["entryTime"]),//入场时间
                            ParkingMinutes = (int)conentJO["parkingMinutes"],  // 停车时长（分钟）
                            ParkingTotalFee = (double)conentJO["totalAmount"], //总金额 单位(分)
                            ParkingFee = (double)conentJO["totalAmount"],// 单位(分)
                            FreeAmount = (double)conentJO["deductionAmount"] + freeAmount,
                            PaidAmount = (double)conentJO["paidAmount"],  // 已支付的金额
                            OfflineDeduction = (string)conentJO["offlineDeduction"]
                        };

                    }
                    else
                    {
                        err = (string)conentJO["resMsg"];
                    }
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



        public override async Task<ResponseModel<bool>> PayParkingFee(ParkFeeOrder order)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<bool> res = new ResponseModel<bool>();
            try
            {
                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                string payType = "0";//修改的是PayTypeDict
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                        payType = "1";
                        break;
                    case Park.Enum.PayType.UnionPayAllWay:
                    case Park.Enum.PayType.UnionPay:
                    case Park.Enum.PayType.UnionPayControl:
                        payType = "2";
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.UmsWxPay:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.WxMin:
                        payType = "3";
                        break;
                    case Park.Enum.PayType.Cash:
                        payType = "4";
                        break;
                }

                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;
                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        var deduction = new List<DeductionDetail_WS>();
                        if (order.DeductionDetails != null && order.DeductionDetails.Count > 0)
                        {
                            foreach (var item in order.DeductionDetails)
                            {
                                DeductionDetail_WS model = new DeductionDetail_WS();
                                model.Amount = item.Amount;
                                model.Identify = item.Identify;
                                model.Minutes = item.Minutes;
                                model.Type = item.Type;
                                deduction.Add(model);
                            }
                        }
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           order.FeeID,
                           order.OrderTradeNo,
                           order.PaymentPlatformTradeNo,
                           DealPlateNo(order.PlateNo),
                           DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                           order.ParkingFee.ToString(),
                           order.OrderPrice.ToString(),
                           order.FreeAmount.ToString(),
                           Newtonsoft.Json.JsonConvert.SerializeObject(deduction),
                           order.PayChannel.ToString(),
                           payType,
                           order.ThirdParkCode,
                           Newtonsoft.Json.JsonConvert.SerializeObject(order.MemberInfo)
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

                        if ((int)contentJO["resCode"] == 0)
                        {
                            res.Data = true;
                            err = "";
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

    }
}