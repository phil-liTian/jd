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
    /// 宁波华侨城欢乐海岸 11624
    /// </summary>
    public class KmJdltParkServiceV5 : BaseParkService
    {
        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        #region 构造函数
        /// <summary>
        /// 宁波华侨城欢乐海岸11624 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public KmJdltParkServiceV5(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public MethodConfig MethodConfig { get; private set; }

        private async Task<string> Init(string method, Dictionary<string, string> dataDict)
        {
            //Config = await interfaceConfigRepo.GetAsync(x => x.MallID == MallID);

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
            var param = JsonConvert.SerializeObject(dataDict);
            var timestamp = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now);
            Dictionary<string, string> pars = new Dictionary<string, string>();
            pars.Add("param", param);
            pars.Add("secret", secret);
            pars.Add("timestamp", timestamp.ToString());

            //if (dataDict != null)
            //{
            //    foreach (var d in dataDict)
            //    {
            //        pars.Add(d.Key, d.Value);
            //    }
            //}

            ParameterVerifier verifier = new KmJdltParameterVerifier
            {
                EncryptType = "SHA1",
                PrivateKey = privatekey,
            };
            string sign = verifier.GetSign1(pars);
            string tempHeader = MethodConfig.Headers.Replace("{a}", appid).Replace("{b}", timestamp.ToString()).Replace("{c}", sign);
            MethodConfig.Headers = tempHeader;
            //pars.Add("sign", sign);
            //pars.Add("signType", "md5");
            //var json = Newtonsoft.Json.JsonConvert.SerializeObject(pars);
            //return json;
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
                var dataDict = new Dictionary<string, string>();
                dataDict.Add("ParkingCode", parkId);
                if (!string.IsNullOrEmpty(plateNo))
                {
                    dataDict.Add("CarNo", plateNo);
                    var sign = await Init("GetParkingPaymentInfo", dataDict);

                    result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>() { parkId, plateNo }, 1, IsProduct, pid: PID, methodConfig: MethodConfig);

                }
                else {
                    dataDict.Add("CardNo", barcode);
                    var sign = await Init("GetParkingPaymentInfo1", dataDict);

                    result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo1", new List<string>() { parkId, barcode }, 1, IsProduct, pid: PID, methodConfig: MethodConfig);

                }

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((bool)contentJO["IsSuccess"])
                    {
                        if ((int)contentJO["DataType"] == 3)
                        {
                            var contentJT = contentJO["JsonParam"];
                            var dataJO = JObject.Parse(contentJT.ToString());
                            res.Data = new ParkingFeeInfo()
                            {
                                FeeId = (string)dataJO["RecordCode"],//停车场交易号      
                                EntryTime = DateTime.Parse((string)dataJO["BeginTime"]),
                                ParkingMinutes = (int)(DateTime.Parse((string)dataJO["ChargeableTime"]) - DateTime.Parse((string)dataJO["BeginTime"])).TotalMinutes,// 停车时长（分钟）
                                ParkingTotalFee = ((double)dataJO["ParkingFee"]) * 100.0, // 单位(分)                          
                                ParkingFee = ((double)dataJO["ActualAmount"]) * 100.0, // 单位(分)
                                FreeAmount = freeAmount, // 优惠总金额
                                //PaidAmount = ((double)contentJT["paidAmount"]), // 已经支付过的金额
                            };
                        }
                        else
                        {
                            err = "月卡/储值车，无需线上缴费。";
                        }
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
             {"code":"200","data":{"deductionAmount":10200,"entryTime":"2018-07-12 11:45:57","feeId":"100130,220010525,243514","paidAmount":0,"parkingMinutes":16036,"resCode":0,"resMsg":"ok","totalAmount":53500,"unPayAmount":53500},"msg":"ok"}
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

                string pt = "现金";
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.AliMinPay:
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
                //var dealNo = DateTime.Now.ToString("yyyyMMddHHmmss");
                var dealNo = order.OrderTradeNo;//edit by wulefu 20190429 ，由于富士说不能重复，所以改成这个字符串
                var dataDict = new Dictionary<string, string>();
                dataDict.Add("Amount", (order.ParkingFee / 100.0).ToString());
                dataDict.Add("ActualAmount", (order.OrderPrice / 100.0).ToString());
                dataDict.Add("DeductionAmount", (order.FreeAmount / 100.0).ToString());
                dataDict.Add("DealNo", dealNo);
                dataDict.Add("PayStyle", pt);
                string carNo = string.Empty;
                if (!string.IsNullOrEmpty(order.PlateNo))
                {
                    carNo = order.PlateNo;
                }
                else
                {
                    carNo = order.Barcode;
                }
                dataDict.Add("CarNo", carNo);
                dataDict.Add("ParkingCode", order.ThirdParkCode);
                var sign = await Init("PayParkingFee", dataDict);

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
