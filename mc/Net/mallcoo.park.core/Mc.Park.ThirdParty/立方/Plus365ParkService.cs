using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Mc.Park.ThirdParty
{
    public class Plus365ParkService:BaseParkService
    {

        /// <summary>
        /// 华润PLUS365购物中心 11759
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        /// <param name="pid"></param>
        public Plus365ParkService(long mid, bool isProduct = false, long pid = 0)
              : base(mid, isProduct, pid)
        {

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
                var obj = new
                {
                    carCode = plateNo,
                    serial = barcode
                };
                var jsonobj = JsonConvert.SerializeObject(obj);
                var encryptKey = IsProduct?Config.ProConfig.ParkFeeEncryptKey:Config.PreConfig.ParkFeeEncryptKey;
                var postdata =EncryptHelper.AesEncryptFor365Plus(jsonobj, encryptKey);
                //发送请求
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                  postdata
                }, 1, IsProduct, pid: PID,postData: jsonobj);

                if (result.Code == 1)
                {
                    JObject contentJo = JObject.Parse(EncryptHelper.AesDecryptFor365Plus(result.Data.Response,encryptKey));
                    if ((int)contentJo["resCode"] == 0)
                    {

                        var exitTime = string.IsNullOrEmpty((string)contentJo["payTime"])
                            ? DateTime.Now
                            : DateTime.Parse((string)contentJo["payTime"]);
                        var parkingFeeInfo = new ParkingFeeInfo
                        {
                            FeeId = (string)contentJo["payTime"],//停车场交易号      
                            EntryTime = DateTime.Parse((string)contentJo["inTime"]),
                            ParkingMinutes = (int)(exitTime - DateTime.Parse((string)contentJo["inTime"])).TotalMinutes,
                            ParkingTotalFee = ((double)contentJo["chargeMoney"]), // 单位(分)    因为total返回0                      
                            ParkingFee = (double)contentJo["paidMoney"] + (double)contentJo["JMMoney"],
                            FreeAmount = (double)contentJo["JMMoney"]+freeAmount ,// 优惠总金额
                            PaidAmount =0//已支付金额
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
                        var obj = new
                        {
                            carCode = order.PlateNo,
                            serial = order.Barcode,
                            payTime=order.FeeID,
                            chargeType=11,
                            JMMoney=(int)freeAmount,
                            paidMoney=(int)order.OrderPrice,
                            chargeMoney=(int)order.ParkingFee,
                            chargeSource = payType
                        };
                        var jsonobj = JsonConvert.SerializeObject(obj);
                        var postdata = EncryptHelper.AesEncryptFor365Plus(jsonobj,encryptKey);

                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           postdata,
                        }, 1, IsProduct, pid: PID,postData:jsonobj);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "E72C67CC6AF2D922AE74E5DCB5FFD99E22E12D56FAA267B219CD0FD5DAA7CB61BED16BC37D0B5186EEC2BE2B0812B1A12CF4361C2153ACA929EF395F1BF0AB9E";    //Seq=1&PaymentNr=1&Introduction=猫酷处理0元逻辑
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(EncryptHelper.AesDecryptFor365Plus(result.Data.Response, encryptKey));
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
                var obj = new
                {
                    stationNo = parkId,
                };
                var jsonobj = JsonConvert.SerializeObject(obj);
                var encryptKey = IsProduct ? Config.ProConfig.ParkFeeEncryptKey : Config.PreConfig.ParkFeeEncryptKey;
                var postdata = EncryptHelper.AesEncryptFor365Plus(jsonobj, encryptKey);

                result = await HttpRequestUtil.SendRequest(MallID, "GetFreeSpaceNum", new List<string> { postdata }, 0, IsProduct, pid: PID, postData: jsonobj);
                if (result.Code == 1)
                {
                    JObject contentJo = JObject.Parse(EncryptHelper.AesDecryptFor365Plus(result.Data.Response, encryptKey));
                    if ((int)contentJo["resCode"] == 0)
                    {
                        res.Data = new List<FreeSpaceNumInfo>();
                        res.Data.Add(new FreeSpaceNumInfo()
                        {
                            ParkCode = parkId,
                            ParkName = (string)contentJo["parkName"],
                            FreeSpaceNum = (int)contentJo["totalRemainNum"]//剩余车位数
                        });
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
                HandleRes(err, res, result);
            }
            return res;
        }
        #endregion
    }
}
