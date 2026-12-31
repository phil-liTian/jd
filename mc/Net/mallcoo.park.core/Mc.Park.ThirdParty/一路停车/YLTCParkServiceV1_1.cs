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
using static Mc.Park.ThirdParty.YLTCParkService;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 供应商：一路停车
    /// 头部添加HTTPS
    /// 支付通知中，券分类为1, 3, 5, 10。
    /// </summary>
    public class YLTCParkServiceV1_1 : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public YLTCParkServiceV1_1(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();
        public MethodConfig MethodConfig { get; private set; }

        #region 加密

        private async Task InitHeader(string method)
        {
            Config = await interfaceConfigRepo.GetConfig(MallID, pid: PID);
            MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));

            MethodConfig.Accept = "application/json";
            MethodConfig.UseHttpsVersion = true;
        }

        private Tuple<string, string> Init(string dataJsonString, SortedDictionary<string, object> dataParam = null)
        {
            string appid = string.Empty;
            string secret = string.Empty;
            if (IsProduct)
            {
                appid = Config.ProConfig.MerchantId;
                secret = Config.ProConfig.ParkFeeEncryptKey;
            }
            else
            {
                appid = Config.PreConfig.MerchantId;
                secret = Config.PreConfig.ParkFeeEncryptKey;
            }
            var publicParam = new Dictionary<string, object>();
            publicParam.Add("version", "1.0");
            publicParam.Add("osType", "");
            publicParam.Add("deviceId", "");
            publicParam.Add("appId", appid);
            var ts = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now, 10000).ToString();
            publicParam.Add("timestamp", ts);
            publicParam.Add("data", dataParam);

            var publicParamCopy = new Dictionary<string, string>();
            publicParamCopy.Add("version", "1.0");
            publicParamCopy.Add("osType", "");
            publicParamCopy.Add("deviceId", "");
            publicParamCopy.Add("appId", appid);
            publicParamCopy.Add("timestamp", ts);
            publicParamCopy.Add("data", dataJsonString);
            ParameterVerifier verifier = new ParameterVerifier
            {
                SignAnd = secret
            };
            var signModel = verifier.GetSignWithSecretNameAndWithNull(publicParamCopy);

            var signMD5 = signModel.Item2.ToLower();
            publicParam.Add("sign", Convert.ToBase64String(Encoding.UTF8.GetBytes(signMD5)));
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(publicParam);

            return new Tuple<string, string>(signModel.Item1, json);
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
                var data = new SortedDictionary<string, object>();
                data.Add("parkNo", parkId);
                data.Add("licensePlate", plateNo);
                // 车牌颜色，根据车牌位数区分蓝绿
                data.Add("licensePlateColor", plateNo.Length == 8 ? "26" : "02");
                // 只支持时长优惠
                if (freeMinutes > 0)
                {
                    data.Add("voucherType", 501);
                    data.Add("voucherTm", freeMinutes * 60);
                }
                else
                {
                    data.Add("voucherType", 0);
                    data.Add("voucherTm", 0);
                }

                data.Add("parkOrderId", "");
                data.Add("voucherAt", 0);
                data.Add("extend", "");
                
                var signRes = Init(Newtonsoft.Json.JsonConvert.SerializeObject(data), data);
                await InitHeader("GetParkingPaymentInfo");
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                    signRes.Item2
                }, 1, IsProduct, pid: PID, postData: signRes.Item1, methodConfig: MethodConfig); 

                if (result.Code == 1)
                {
                    var resultDataResponse = result.Data.Response.Replace("\\\"", "\"").Trim('"');
                    JObject contentJO = JObject.Parse(resultDataResponse);
                    if ((string)contentJO["code"] == "0")
                    {
                        var dataJO = contentJO["data"];
                        DateTime inTime = DateTime.Now;
                        int parkMimutes = 1;
                        try
                        {
                            string inTimestamp = (string)dataJO["inTimestamp"];
                            var dataIn = TimeHelper.ConvertUnixTimeStampToDateTime(inTimestamp, 10000);
                            parkMimutes = (int)(inTime - dataIn).TotalMinutes;
                            inTime = dataIn;
                        }
                        catch (Exception)
                        {
                        }
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)dataJO["queryTimestamp"],//停车场交易号,无交易号，只能用queryTimestamp，通知接口需要                     
                            EntryTime = inTime,
                            ParkingMinutes = parkMimutes,    // 停车时长（分钟）
                            ParkingTotalFee = (double)dataJO["fee"], // 单位(分)                          
                            ParkingFee = (double)dataJO["receivableAmount"], // 单位(分)
                            FreeAmount = (double)dataJO["receivableAmount"] - (double)dataJO["fee"], // 优惠总金额
                            PaidAmount = 0,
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
                int payType = 0;//修改的是PayTypeDict
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.AliMinPay:
                        payType = 32;
                        break;
                    case Park.Enum.PayType.MpPay:
                        payType = 1;
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                    case Park.Enum.PayType.WxPointNoSec:
                        payType = 33;
                        break;
                }

                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        var data = new SortedDictionary<string, object>();
                        data.Add("parkNo", order.ThirdParkCode);
                        data.Add("licensePlate", order.PlateNo);
                        // 车牌颜色，根据车牌位数区分蓝绿
                        data.Add("licensePlateColor", order.PlateNo.Length == 8 ? "26" : "02");
                        data.Add("thirdOrderNo", order.OrderTradeNo);
                        data.Add("feeTimestamp", order.FeeID);
                        data.Add("payfee", order.OrderPrice);
                        if (order.TotalDiscount > 0)
                        {
                            List<YLTCVoucherList> yLTCVoucherList = new List<YLTCVoucherList>();
                            var totalSeconds = (int)order.FreeMinutes * 60;
                            var hours = totalSeconds / 3600;
                            yLTCVoucherList = GenerateCoupons(hours);
                            data.Add("voucherList", yLTCVoucherList);
                        }
                        else
                        {
                            data.Add("voucherList", new List<YLTCVoucherList>());
                        }
                        data.Add("payType", payType);
                        data.Add("extend", "");

                        var signRes = Init(Newtonsoft.Json.JsonConvert.SerializeObject(data), data);
                        await InitHeader("PayParkingFee");
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           signRes.Item2
                        }, 1, IsProduct, pid: PID, postData: signRes.Item1, methodConfig: MethodConfig);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"msg\":\"猫酷处理0元逻辑\",\"code\":0,\"data\":\"\"}";
                    }

                    if (result.Code == 1)
                    {
                        var resultDataResponse = result.Data.Response.Replace("\\\"", "\"").Trim('"');
                        JObject contentJO = JObject.Parse(resultDataResponse);

                        if ((string)contentJO["code"] == "0")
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
                        await Task.Delay(retryInterval* 1000);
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

        public class YLTCVoucherList
        {
            public string voucherOrderNo { get; set; }
            public int isUseplatformvoucher { get; set; }
            public int voucherType { get; set; }
            public int voucherTm { get; set; }
            public int voucherAt { get; set; }
        }

        private static readonly int[] CouponDurations = { 1, 3, 5, 10 };

        public static List<YLTCVoucherList> GenerateCoupons(int totalDuration)
        {
            List<YLTCVoucherList> coupons = new List<YLTCVoucherList>();
            int remainingDuration = totalDuration;

            // 尽量使用较大的优惠券来填充总时长
            foreach (int duration in CouponDurations.OrderByDescending(d => d))
            {
                while (remainingDuration >= duration)
                {
                    coupons.Add(new YLTCVoucherList
                    {
                        voucherOrderNo = Guid.NewGuid().ToString().Replace("-", ""),
                        isUseplatformvoucher = 1,
                        voucherType = 10,
                        voucherTm = duration * 60 * 60,
                        voucherAt = 0
                    });
                    remainingDuration -= duration;
                }
            }

            // 如果有剩余时长，使用最小的优惠券来填充
            while (remainingDuration > 0)
            {
                coupons.Add(new YLTCVoucherList
                {
                    voucherOrderNo = Guid.NewGuid().ToString().Replace("-", ""),
                    isUseplatformvoucher = 1,
                    voucherType = 10,
                    voucherTm = CouponDurations[0] * 60 * 60,
                    voucherAt = 0
                });
                remainingDuration -= CouponDurations[0];
            }

            return coupons;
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
                var data = new SortedDictionary<string, object>();
                List<string> parkNos = new List<string>()
                {
                    parkId
                };
                data.Add("parkNos", parkNos);
                var signRes = Init(Newtonsoft.Json.JsonConvert.SerializeObject(data), data);
                await InitHeader("GetFreeSpaceNum");

                result = await HttpRequestUtil.SendRequest(MallID, "GetFreeSpaceNum", new List<string>
                {
                    signRes.Item2
                }, 0, IsProduct, pid: PID, postData: signRes.Item1, methodConfig: MethodConfig);
                if (result.Code == 1)
                {
                    var resultDataResponse = result.Data.Response.Replace("\\\"", "\"").Trim('"');
                    JObject contentJO = JObject.Parse(resultDataResponse);
                    if ((string)contentJO["code"] == "0")
                    {
                        JArray parkingList = (JArray)contentJO["parkingList"];
                        if (parkingList != null && parkingList.Count > 0)
                        {
                            JArray itemModel = (JArray)parkingList[0];
                            if (itemModel != null && itemModel.Count > 0)
                            {
                                res.Data = new List<FreeSpaceNumInfo>();
                                res.Data.Add(new FreeSpaceNumInfo()
                                {
                                    ParkCode = parkId,
                                    ParkName = "",
                                    FreeSpaceNum = (int)itemModel[0]["remainParkingCount"]//剩余车位数
                                });
                            }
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
                err = string.Format("接口异常：{0}", ex.Message);
            }
            finally
            {
                HandleRes(err, res, result);
            }
            return res;
        }
        #endregion

        #region 车辆停放位置
        /// <summary>
        /// 车辆停放位置查询接口
        /// </summary>
        /// <param name="parkId"></param>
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
                var data = new SortedDictionary<string, object>();
                data.Add("parkNo", parkId);
                data.Add("licensePlate", plateNo);
                // 车牌颜色，根据车牌位数区分蓝绿
                data.Add("licensePlateColor", plateNo.Length == 8 ? "26" : "02");
                
                var signRes = Init(Newtonsoft.Json.JsonConvert.SerializeObject(data), data);
                await InitHeader("GetCarLocInfoList");
                result = await HttpRequestUtil.SendRequest(MallID, "GetCarLocInfoList", new List<string> {
                    signRes.Item2
                }, 0, IsProduct, pid: PID, postData: signRes.Item1, methodConfig: MethodConfig);

                if (result.Code == 1)
                {
                    var resultDataResponse = result.Data.Response.Replace("\\\"", "\"").Trim('"').Replace("\\\"", "\"").Trim('"');
                    JObject contentJOData = JObject.Parse(resultDataResponse);

                    JObject contentJO = JObject.Parse((string)contentJOData["result"]);

                    if (contentJO["code"].ToString() == "0")
                    {
                        var contentJOD = contentJO["data"];

                        res.Data = new List<CarLocInfo>();
                        string CarImage = (string)contentJOD["stayImageUrl"];
                        string parkSpaceCode = (string)contentJOD["parkSpaceCode"];
                        try
                        {
                            if (!string.IsNullOrWhiteSpace((string)contentJOD["floorName"]))
                            {
                                parkSpaceCode = (string)contentJOD["floorName"] + "-" + parkSpaceCode;
                            }
                            if (!string.IsNullOrWhiteSpace(CarImage))
                            {
                                CarImage = CarImage.Replace("\\\\", "\\").Replace("\\", "/");
                                if (!string.IsNullOrWhiteSpace(ParkEncryptKey))
                                {
                                    CarImage = ParkEncryptKey.Trim() + CarImage;
                                }
                            }
                        }
                        catch (Exception)
                        {
                        }
                        res.Data.Add(new CarLocInfo()
                        {
                            AreaName = (string)contentJOD["areaName"],
                            FloorName = (string)contentJOD["floorName"],
                            SpaceNo = parkSpaceCode,
                            PlateNo = plateNo,
                            CarImage = CarImage
                        });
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
