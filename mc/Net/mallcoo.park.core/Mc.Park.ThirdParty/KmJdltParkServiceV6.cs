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
using System.Web;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 欢乐海岸PLUS 11138 11137 (处理“车场不在场内”)
    /// </summary>
    public class KmJdltParkServiceV6 : BaseParkService
    {
        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        #region 构造函数
        /// <summary>
        /// 测试|10834  正式|10833    
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public KmJdltParkServiceV6(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public MethodConfig MethodConfig { get; private set; }

        private async Task<string> Init(string method, string param)
        {
            // Config = await interfaceConfigRepo.GetAsync(x => x.MallID == MallID);
            MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));

            string appid = string.Empty;
            string secret = string.Empty;
            string privatekey = string.Empty;
            if (IsProduct)
            {
                appid = Config.ProConfig.MerchantId;
                secret = Config.ProConfig.Token;
                privatekey = Config.ProConfig.ParkFeeEncryptKey;
            }
            else
            {
                appid = Config.PreConfig.MerchantId;
                secret = Config.PreConfig.Token;
                privatekey = Config.PreConfig.ParkFeeEncryptKey;
            }
            var timestamp = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now);
            Dictionary<string, string> pars = new Dictionary<string, string>
            {
                {"param", param}, {"secret", secret}, {"timestamp", timestamp.ToString()}
            };

            ParameterVerifier verifier = new KmJdltParameterVerifier
            {
                EncryptType = "SHA1",
                PrivateKey = privatekey,
            };
            string sign = verifier.GetSign1(pars);
            string tempHeader = MethodConfig.Headers.Replace("{a}", appid).Replace("{b}", timestamp.ToString()).Replace("{c}", sign);
            MethodConfig.Headers = tempHeader;
            return sign;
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

                var dataDict = new Dictionary<string, string> { { "ParkingCode", parkId }, { "CarNo", plateNo } };
                var CouponJson = new List<object>();
                if (freeAmount > 0)
                {
                    CouponJson.Add(new
                    {
                        ElecouopnCode = Guid.NewGuid().ToString().Replace("-", ""),
                        SourceType = 4,
                        CouponType = 2,
                        CouponValue = freeAmount / 100.00,
                        CreateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        FavorableType = 2,
                        UseStatus = 1,
                        IsAuto = 2,
                        EndTime = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd HH:mm:ss")
                    });
                }

                if (freeMinutes > 0)
                {
                    CouponJson.Add(new
                    {
                        ElecouopnCode = Guid.NewGuid().ToString().Replace("-", ""),
                        SourceType = 4,
                        CouponType = 3,
                        CouponValue = (freeMinutes / 30) / 2.0,//单位小时，半小时一个单位
                        CreateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        FavorableType = 2,
                        UseStatus = 1,
                        IsAuto = 2,
                        EndTime = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd HH:mm:ss")
                    });
                }

                if (!string.IsNullOrEmpty(plateNo))
                {
                    var obj = new
                    {
                        ParkingCode = parkId,
                        CarNo = plateNo,
                        CouponJson = JsonConvert.SerializeObject(CouponJson)
                    };
                    var param = JsonConvert.SerializeObject(obj);
                    var sign = await Init("GetParkingPaymentInfo", param);
                    result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>() { param }, 1, IsProduct, pid: PID, methodConfig: MethodConfig);
                }
                else
                {
                    var obj = new
                    {
                        ParkingCode = parkId,
                        CardNo = barcode,
                        CouponJson = JsonConvert.SerializeObject(CouponJson)
                    };
                    var param = JsonConvert.SerializeObject(obj);
                    var sign = await Init("GetParkingPaymentInfo1", param);
                    result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo1", new List<string>() { param }, 1, IsProduct, pid: PID, methodConfig: MethodConfig);
                }

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((bool)contentJO["IsSuccess"])
                    {
                        var contentJT = contentJO["Result"];
                        var dataJO = JObject.Parse(contentJT.ToString());
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)dataJO["RecordCode"],//停车场交易号      
                            EntryTime = DateTime.Parse((string)dataJO["BeginTime"]),
                            ParkingMinutes = (int)(DateTime.Parse((string)dataJO["ChargeableTime"]) - DateTime.Parse((string)dataJO["BeginTime"])).TotalMinutes,// 停车时长（分钟）
                            ParkingTotalFee = ((double)dataJO["ParkingFee"]) * 100.0, // 单位(分)                          
                            ParkingFee = (double)dataJO["ParkingFee"] * 100.0, // 单位(分)
                            FreeAmount = ((double)dataJO["ParkingFee"] - (double)dataJO["ActualAmount"]) * 100.0, // 单位(分)
                            PaidAmount = 0,
                        };
                    }
                    else
                    {
                        try
                        {
                            // 处理“车场不在场内”
                            if ((int)contentJO["MessageCode"] == 50001)
                            {
                                err = "车辆不在场，请重新查询";
                            }
                            else
                            {
                                err = (string)contentJO["MessageContent"];
                            }
                        }
                        catch
                        {
                            err = (string)contentJO["MessageContent"];
                        }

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
                var methodconfig = Config?.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                string pt = "现金";
                if (order.OrderPrice == 0)
                {
                    pt = "优惠全免";
                }
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliJsPay:
                        pt = "支付宝";
                        break;
                    case Park.Enum.PayType.UnionPay:
                    case Park.Enum.PayType.UnionPayControl:
                    case Park.Enum.PayType.UnionPayAllWay:
                        pt = "银联";
                        break;
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.WxMin:
                        pt = "微信";
                        break;
                }
                var dealNo = order.OrderTradeNo;//edit by wulefu 20190429 ，由于富士说不能重复，所以改成这个字符串
                string carNo = string.Empty;
                if (!string.IsNullOrEmpty(order.PlateNo))
                {
                    carNo = order.PlateNo;
                }
                else
                {
                    carNo = order.Barcode;
                }
                var dataDict = new Dictionary<string, string>
                {
                    {"Amount", (order.ParkingFee / 100.0).ToString()},
                    {"ActualAmount", (order.OrderPrice / 100.0).ToString()},
                    {"DeductionAmount", (order.FreeAmount / 100.0).ToString()},
                    {"DealNo", dealNo},
                    {"PayStyle", pt},
                    {"CarNo", carNo},
                    {"ParkingCode", order.ThirdParkCode}
                };

                var sign = await Init("PayParkingFee", JsonConvert.SerializeObject(dataDict));

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            (order.ParkingFee/100.0).ToString(),
                           (order.OrderPrice/100.0).ToString(),
                           (order.FreeAmount/100.0).ToString(),
                           dealNo,
                           pt,
                           carNo,
                           order.ThirdParkCode
                        }, 1, IsProduct, pid: PID, methodConfig: MethodConfig);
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
                        if ((bool)contentJO["IsSuccess"])
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["MessageContent"];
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
                result = await HttpRequestUtil.SendRequest(MallID, "GetCarLocInfoList", new List<string>
                {
                    plateNo
                }, 0, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["Code"] == 0)
                    {
                        if (contentJO["Describe"] != null)
                        {
                            JArray array = JArray.Parse((string)contentJO["Describe"]);
                            if (array == null || array.Count == 0)
                                err = "无相关记录";
                            else
                            {
                                res.Data = new List<CarLocInfo>();
                                foreach (var pls in array)
                                {
                                    res.Data.Add(new CarLocInfo()
                                    {
                                        FloorName = (string)pls["Floorname"],//楼层名称
                                        SpaceNo = (string)pls["ReadAddress"],//停车位编号
                                        PlateNo = (string)pls["CardNo"],//车牌号
                                        CarImage = (string)pls["LastImgPath"],//图片
                                        AreaName = (string)pls["LocationName"],//区域
                                    });
                                }
                            }
                        }
                        else
                        {
                            err = "未找到车";
                        }
                    }
                    else
                    {
                        err = "未找到车";//(string)contentJO["message"];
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
