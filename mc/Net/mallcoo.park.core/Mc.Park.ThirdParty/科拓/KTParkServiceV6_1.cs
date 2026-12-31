using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// KTParkServiceV6 基础上修改支付通知的订单编号字段
    /// </summary>
    public class KTParkServiceV6_1 : BaseParkService
    {
        #region 构造函数
        /// <summary>
        ///  
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public KTParkServiceV6_1(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        private string Init(string method, Dictionary<string, string> dataDict)
        {
            var ts = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000).ToString();
            dataDict.Add("serviceCode", method);
            dataDict.Add("ts", ts);
            dataDict.Add("reqId", ts);
            ParameterVerifier verifier = new ParameterVerifier
            {
                SignAnd = "&" + ParkFeeEncryptKey
            };
            string sign = verifier.GetSign(dataDict);

            dataDict.Add("appId", MerchantId);
            dataDict.Add("key", sign);
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(dataDict);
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
                var dataDict = new Dictionary<string, string>();
                dataDict.Add("parkId", parkId);
                if (!string.IsNullOrEmpty(plateNo))
                    dataDict.Add("plateNo", plateNo);
                else
                    dataDict.Add("cardNo", barcode);
                dataDict.Add("freeTime", (freeMinutes * 60).ToString());
                dataDict.Add("freeMoney", freeAmount.ToString());
                var data = Init("getParkingPaymentInfo", dataDict);

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>() {
                    data
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resCode"] == 0)
                    {
                        var dataJO = JObject.Parse(contentJO["data"].ToString());
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)dataJO["orderNo"],//停车场交易号      
                            EntryTime = DateTime.Parse((string)dataJO["entryTime"]),
                            ParkingMinutes = (int)dataJO["elapsedTime"],    // 停车时长（分钟）
                            ParkingTotalFee = ((double)dataJO["totalAmount"]), // 单位(分)                          
                            ParkingFee = ((double)dataJO["payable"]) + ((double)dataJO["deductionAmount"]), // 单位(分) 应付金额（优惠前）
                            FreeAmount = ((double)dataJO["deductionAmount"]), // shouldPay|实付金额（优惠后）
                            PaidAmount = ((double)dataJO["paidAmount"]), // 已经支付过的金额
                        };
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
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                string payType = "4";//修改的是PayTypeDict
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.AliMinPay:
                        payType = "5";
                        break;
                    case Park.Enum.PayType.UnionPayAllWay:
                    case Park.Enum.PayType.UnionPay:
                    case Park.Enum.PayType.UnionPayControl:
                        payType = "2";
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                        payType = "4";
                        break;
                    case Park.Enum.PayType.CustomerPayment:
                        payType = "客服台缴费";
                        break;
                }

                var dataDict = new Dictionary<string, string>();
                dataDict.Add("parkId", order.ThirdParkCode);
                dataDict.Add("orderNo", order.FeeID);
                dataDict.Add("payableAmount", order.ParkingFee.ToString());
                dataDict.Add("payTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                dataDict.Add("amount", (order.OrderPrice - order.ChargeAmount).ToString());
                dataDict.Add("payType", "1010");//线上支付
                dataDict.Add("payMethod", payType);
                //dataDict.Add("freeMoney", order.FreeAmount.ToString());
                dataDict.Add("freeTime", (order.FreeMinutes * 60).ToString());
                dataDict.Add("outOrderNo", (string.IsNullOrWhiteSpace(order.PayOrderID) ? "" : order.PayOrderID));
                var deduction = new List<object>();
                if (order.DeductionDetails != null && order.DeductionDetails.Count > 0)
                {
                    foreach (var item in order.DeductionDetails)
                    {
                        // 默认是3，属于会员减免
                        //抵扣来源：0:积分抵扣（对应支付方式1013） 1:抵扣券(对应支付方式1010)2:购物小票(对应支付方式1014),3:会员减免(对应支付方式1012)等
                        int type = 3;
                        if (item.OrderRecord == "4" || item.OrderRecord == "9")
                        {
                            type = 0;
                        }
                        else if (item.OrderRecord == "3")
                        {
                            type = 1;
                        }
                        var model = new
                        {
                            money = item.Amount,
                            code = item.Identify,
                            time = item.Minutes * 60,
                            type = type,
                            freeName = item.RightsName
                        };
                        deduction.Add(model);
                    }
                    dataDict.Add("freeDetail", JsonConvert.SerializeObject(deduction));
                    dataDict.Add("freeMoney", order.DeductionDetails.Sum(x => x.Amount).ToString());
                }
                else
                {
                    dataDict.Add("freeMoney", "0");
                }
                var data = Init("payParkingFee", dataDict);

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            data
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
        #endregion

        #region 找车
        /// <summary>
        /// 找车
        /// </summary>
        /// <param name="plateNo"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<List<CarLocInfo>>> GetCarLocInfoList(string parkId, string plateNo, int pageIndex = 1, int pageSize = 4)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<List<CarLocInfo>> res = new ResponseModel<List<CarLocInfo>>();

            try
            {
                #region 替换车牌号中的中文
                string pattern = @"[\u4e00-\u9fbb]";
                var plateNo1 = Regex.Replace(plateNo, pattern, "");
                #endregion

                var dataDict = new Dictionary<string, string>();
                dataDict.Add("parkId", parkId);
                var ts = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000).ToString();
                dataDict.Add("serviceCode", "getCarLocInfo");
                dataDict.Add("ts", ts);
                dataDict.Add("reqId", ts);
                dataDict.Add("plateNo", plateNo1);
                ParameterVerifier verifier = new ParameterVerifier
                {
                    SignAnd = "&" + ParkEncryptKey
                };
                string sign = verifier.GetSign(dataDict);

                dataDict.Add("appId", Token);
                dataDict.Add("key", sign);
                var json = JsonConvert.SerializeObject(dataDict);
                result = await HttpRequestUtil.SendRequest(MallID, "GetCarLocInfoList", new List<string>()
                {
                    json
                }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resCode"] == 0)
                    {
                        var dataJO = JObject.Parse(contentJO["data"].ToString());
                        res.Data = new List<CarLocInfo>();
                        if (dataJO.Count > 0)
                        {
                            res.Data.Add(new CarLocInfo()
                            {
                                ParkID = int.Parse(parkId),
                                FloorName = (string)dataJO["floorName"],//楼层名称
                                AreaName = (string)dataJO["area"],//区域
                                SpaceNo = (string)dataJO["spaceNo"],//停车位编号
                                PlateNo = plateNo,//车牌号
                                CarImage = (string)dataJO["carImage"],//车辆图片
                                EntryTime = (string)dataJO["inTime"],//进场时间
                                ParkingMinutes = (string)dataJO["parkTime"],//已停放时长
                            });
                        }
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

        #region 获取空余车位数
        /// <summary>
        /// 获取空余车位数
        /// </summary>
        /// <returns></returns>
        public  async Task<ResponseModel<List<FreeSpaceNumInfo>>> GetAreaFreeSpaceNum(string parkId = "-1", int floorId = -1, int areaId = -1)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<List<FreeSpaceNumInfo>> res = new ResponseModel<List<FreeSpaceNumInfo>>();

            try
            {
                var dataDict = new Dictionary<string, string>();
                dataDict.Add("parkId", parkId);
                var ts = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000).ToString();
                dataDict.Add("serviceCode", "getFreeSpaceNum");
                dataDict.Add("ts", ts);
                dataDict.Add("reqId", ts);
                ParameterVerifier verifier = new ParameterVerifier
                {
                    SignAnd = "&" + ParkEncryptKey
                };
                string sign = verifier.GetSign(dataDict);

                dataDict.Add("appId", Token);
                dataDict.Add("key", sign);
                var json = JsonConvert.SerializeObject(dataDict);
                result = await HttpRequestUtil.SendRequest(MallID, "GetFreeSpaceNum", new List<string>
                {
                    json
                }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resCode"] == 0)
                    {
                        var dataJO = JObject.Parse(contentJO["data"].ToString());
                        res.Data = new List<FreeSpaceNumInfo>();
                        res.Data.Add(new FreeSpaceNumInfo()
                        { 
                            ParkCode = parkId,
                            ParkName = (string)dataJO["parkName"],
                            FreeSpaceNum = (int)dataJO["freeSpaceNum"]//剩余车位数

                        });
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

        #region 获取分区剩余车位
        /// <summary>
        /// 获取空余车位数
        /// </summary>
        /// <returns></returns>
        public override async Task<ResponseModel<List<FreeSpaceNumInfo>>> GetFreeSpaceNum(string parkId = "-1", int floorId = -1, int areaId = -1)
        {
            string err = string.Empty; ;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<List<FreeSpaceNumInfo>> res = new ResponseModel<List<FreeSpaceNumInfo>>();

            try
            {
                var parkEncryptKey = ParkEncryptKey;
                string isFindCarSys = "0";
                if (ParkEncryptKey.Contains(":"))
                {
                    parkEncryptKey = ParkEncryptKey.Split(':')[0];
                    isFindCarSys = ParkEncryptKey.Split(':')[1];
                }
                var dataDict = new Dictionary<string, string>();
                dataDict.Add("parkId", parkId);
                dataDict.Add("isFindCarSys", isFindCarSys);
                var ts = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000).ToString();
                dataDict.Add("serviceCode", "getAreaFreeSpaceNum");
                dataDict.Add("ts", ts);
                dataDict.Add("reqId", ts);
                ParameterVerifier verifier = new ParameterVerifier
                {
                    SignAnd = "&" + parkEncryptKey
                };
                string sign = verifier.GetSign(dataDict);

                dataDict.Add("appId", Token);
                dataDict.Add("key", sign);
                var json = JsonConvert.SerializeObject(dataDict);
                result = await HttpRequestUtil.SendRequest(MallID, "GetFreeSpaceNum", new List<string>
                {
                    json
                }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resCode"] == 0)
                    {
                        var dataJO = JObject.Parse(contentJO["data"].ToString());
                        JArray array = (JArray)dataJO["areaInfo"];
                        res.Data = new List<FreeSpaceNumInfo>();
                        res.Data.Add(new FreeSpaceNumInfo()
                        {
                            ParkID = 0,
                            ParkCode = parkId,
                            ParkName = (string)dataJO["parkName"],
                            FreeSpaceNum = (int)dataJO["freeSpaceNum"]//剩余车位数

                        });
                        int PIDTry = 0;
                        int.TryParse(PID.ToString(), out PIDTry);
                        if (array != null && array.Count > 0)
                        {
                            for (int i = 0; i < array.Count; i++)
                            {
                                res.Data.Add(new FreeSpaceNumInfo()
                                {
                                    ParkID = PIDTry,
                                    ParkCode = (string)array[i]["areaCode"] + ":" + (string)array[i]["placeCount"],
                                    ParkName =  (string)array[i]["areaName"],
                                    FreeSpaceNum = (int)array[i]["freeSpaceNum"]
                                });
                            }
                        }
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

