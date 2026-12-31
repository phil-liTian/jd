using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Enum;
using Mc.Mall.Code;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Nest;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 通知接口：优惠明细定制
    /// 查费接口的优惠，需要在支付接口进行传入
    /// </summary>
    public class Plus365ParkServiceV3 : BaseParkService
    {

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        /// <param name="pid"></param>
        public Plus365ParkServiceV3(long mid, bool isProduct = false, long pid = 0)
              : base(mid, isProduct, pid)
        {

        }

        public class CustomizedChargeJML
        {
            public int chargeJMType { get; set; }
            public string chargeJMTime { get; set; }
            public int chargeJMMoney { get; set; }
            public string chargeJMCode { get; set; }
        }

        // 定义实体类
        public class Plus365ParkingChargeInfo
        {
            public string carCode { get; set; }
            public string serial { get; set; }
            public int chargeMoney { get; set; }
            public int paidMoney { get; set; }
            public int JMMoney { get; set; }
            public string payTime { get; set; } 
            public int chargeType { get; set; }
            public string chargeSource { get; set; } 
            public List<CustomizedChargeJML> customizedChargeJMList { get; set; }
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
            string reslutResponse = string.Empty;
            try
            {
                var obj = new
                {
                    carCode = plateNo,
                    serial = barcode
                };
                var jsonobj = JsonConvert.SerializeObject(obj);
                var encryptKey = ParkFeeEncryptKey;
                var postdata = EncryptHelper.AesEncryptFor365Plus(jsonobj, encryptKey);
                //发送请求
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                  postdata
                }, 1, IsProduct, pid: PID, postData: jsonobj);

                if (result.Code == 1)
                {
                    reslutResponse = EncryptHelper.AesDecryptFor365Plus(result.Data.Response, encryptKey);
                    JObject contentJo = JObject.Parse(reslutResponse);
                    if ((int)contentJo["resCode"] == 0)
                    {
                        var exitTime = string.IsNullOrEmpty((string)contentJo["payTime"])
                            ? DateTime.Now
                            : DateTime.Parse((string)contentJo["payTime"]);
                        string FeeAttachIDStr = string.Empty;
                        // 计算总分钟数（包含小数部分）
                        double totalMinutes = (exitTime - DateTime.Parse((string)contentJo["inTime"])).TotalMinutes;
                        // 向上取整，秒数不为0时会进一位
                        int parkingMinutes = (int)Math.Ceiling(totalMinutes);
                        
                        var parkingFeeInfo = new ParkingFeeInfo
                        {
                            FeeId = (string)contentJo["payTime"],//停车场交易号      
                            EntryTime = DateTime.Parse((string)contentJo["inTime"]),
                            ParkingMinutes = parkingMinutes,
                            ParkingTotalFee = ((double)contentJo["chargeMoney"]), // 单位(分)    因为total返回0                      
                            ParkingFee = (double)contentJo["paidMoney"] + (double)contentJo["JMMoney"],
                            FreeAmount = (double)contentJo["JMMoney"] + freeAmount,// 优惠总金额
                            PaidAmount = 0,//已支付金额
                            FeeAttachID = (string)contentJo["JMMoney"] // 查下定制优惠所需信息
                        };
                        res.Data = parkingFeeInfo;
                    }
                    else
                    {
                        err = (string)contentJo["resMsg"];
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
                if (!string.IsNullOrWhiteSpace(reslutResponse))
                {
                    result.Data.Response = reslutResponse;
                }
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
            string reslutResponse = string.Empty;
            try
            {
                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;
                var encryptKey = IsProduct ? Config.ProConfig.ParkFeeEncryptKey : Config.PreConfig.ParkFeeEncryptKey;
                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        string payType = "4";
                        if (order.OrderPrice == 0)
                        {
                             payType = "4";
                        }
                        switch (order.PayType)
                        {
                            case Park.Enum.PayType.AliAppPay:
                            case Park.Enum.PayType.AliWapPay:
                            case Park.Enum.PayType.AliPay:
                            case Park.Enum.PayType.AliPayWap:
                            case Park.Enum.PayType.AliJsPay:
                            case Park.Enum.PayType.AliNoSec:
                            case Park.Enum.PayType.AliMinPay:
                                payType = "2";
                                break;
                            case Park.Enum.PayType.UnionPayAllWay:
                            case Park.Enum.PayType.UnionPay:
                            case Park.Enum.PayType.UnionPayControl:
                            case Park.Enum.PayType.UmsWxPay:
                                payType = "9";
                                break;
                            case Park.Enum.PayType.WeixinPay:
                            case Park.Enum.PayType.WftWx:
                            case Park.Enum.PayType.WxNoSec:
                            case Park.Enum.PayType.WxMin:
                            case Park.Enum.PayType.WxPointNoSec:
                                payType = "3";
                                break;
                            case Park.Enum.PayType.MpPay:
                                payType = "13";
                                break;
                            case Park.Enum.PayType.Cash:
                                payType = "0";
                                break;
                        }
                        double freeAmount = order.FreeAmount > order.ParkingFee ? order.ParkingFee : order.FreeAmount;
                        var obj = new Plus365ParkingChargeInfo
                        {
                            carCode = order.PlateNo,
                            serial = order.Barcode,
                            chargeMoney = (int)order.ParkingFee,
                            paidMoney = (int)order.OrderPrice,
                            JMMoney = (int)freeAmount,
                            payTime = order.FeeID,
                            chargeType = 11,
                            chargeSource = payType
                        };
                        if (order.DeductionDetails?.Count > 0)
                        {
                            List<CustomizedChargeJML> deduction = new List<CustomizedChargeJML>();
                            if (!string.IsNullOrWhiteSpace(order.FeeAttachID))
                            {
                                int.TryParse(order.FeeAttachID, out int JMMoney);
                                if (JMMoney > 0)
                                {
                                    CustomizedChargeJML model = new CustomizedChargeJML();
                                    model.chargeJMType = 600;
                                    model.chargeJMMoney = JMMoney;
                                    model.chargeJMTime = "";
                                    model.chargeJMCode = Guid.NewGuid().ToString();
                                    deduction.Add(model);
                                }
                            }
                            foreach (var item in order.DeductionDetails)
                            {
                                CustomizedChargeJML model = new CustomizedChargeJML();
                                model.chargeJMType = 600;
                                if (item.Type.GetValue() == 3 || item.Type.GetValue() == 9 || item.RightsName.IndexOf("积分") > -1)
                                {
                                    model.chargeJMType = 601;
                                }
                                else if (item.Type.GetValue() == 2 || item.RightsName.IndexOf("券") > -1)
                                {
                                    model.chargeJMType = 602;
                                }
                                model.chargeJMMoney = item.Amount;
                                model.chargeJMTime = item.Minutes.ToString();
                                model.chargeJMCode = Guid.NewGuid().ToString();
                                deduction.Add(model);
                            }
                            obj.customizedChargeJMList = deduction;
                        }
                        var jsonobj = JsonConvert.SerializeObject(obj);
                        var postdata = EncryptHelper.AesEncryptFor365Plus(jsonobj,encryptKey);

                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           postdata,
                        }, 1, IsProduct, pid: PID, postData: jsonobj);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "E72C67CC6AF2D922AE74E5DCB5FFD99E22E12D56FAA267B219CD0FD5DAA7CB61BED16BC37D0B5186EEC2BE2B0812B1A12CF4361C2153ACA929EF395F1BF0AB9E";    //Seq=1&PaymentNr=1&Introduction=猫酷处理0元逻辑
                    }

                    if (result.Code == 1)
                    {
                        reslutResponse = EncryptHelper.AesDecryptFor365Plus(result.Data.Response, encryptKey);
                        JObject contentJO = JObject.Parse(reslutResponse);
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
                if (!string.IsNullOrWhiteSpace(reslutResponse))
                {
                    result.Data.Response = reslutResponse;
                }
                HandleRes(err, res, result);
            }
            return res;
        }
        #endregion
    }
}
