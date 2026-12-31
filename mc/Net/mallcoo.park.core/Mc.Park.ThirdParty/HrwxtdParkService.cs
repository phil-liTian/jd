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

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 华润万象天地 测试|10571  正式|10570
    /// </summary>
    public class HrwxtdParkService : BaseParkService
    {
        static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        #region 构造函数
        /// <summary>
        /// 商场ID
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public HrwxtdParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public string Key { get { return IsProduct ? "053CF9CB01F48C6239C7593EC3DC93FE" : "053cf9cb01f48c6239c7593ec3dc93fe"; } }

        public MethodConfig MethodConfig { get; private set; }
        
        private async Task Init(string method, Dictionary<string, string> dataDict)
        {
            Config = await interfaceConfigRepo.GetAsync(x => x.MallID == MallID);
            MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));

            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            ParameterVerifier verifier = new ParameterVerifier
            {
                SignAnd = $"&key={Key}&timestamp={timestamp}"
            };
            string sign = verifier.GetSign(dataDict);

            string headsTemp = MethodConfig.Headers.Replace("{a}", timestamp).Replace("{b}", sign);
            MethodConfig.Headers = headsTemp;
        }

        /// <summary>
        /// 时间戳转日期
        /// </summary>
        /// <param name="timestamp"></param>
        /// <param name="format">seconds|秒，</param>
        /// <returns></returns>
        DateTime TimestampToDateTime(string timestamp, string format = "seconds")
        {
            long unixTimeStamp;
            long.TryParse(timestamp, out unixTimeStamp);
            DateTime startTime = TimeZone.CurrentTimeZone.ToLocalTime(new DateTime(1970, 1, 1)); // 当地时区
            if (format.Equals("seconds"))
            {
                return startTime.AddSeconds(unixTimeStamp);
            }
            return startTime.AddMilliseconds(unixTimeStamp);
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
                dataDict.Add("parkcode", parkId);
                dataDict.Add("platenum", plateNo);
                //dataDict.Add("cardid", memberCardID);
                //dataDict.Add("ticketno", barcode);
                //var pars = GeneratePars(dataDict);

                await Init("GetParkingPaymentInfo", dataDict);

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo",
                   new List<string>() { JsonConvert.SerializeObject(dataDict) }, 1, IsProduct, Config, MethodConfig, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 200)
                    {
                        var dataJO = contentJO["data"];
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)dataJO["billid"],//停车场交易号      
                            EntryTime = TimestampToDateTime((string)dataJO["entertime"]),
                            ParkingMinutes = ((int)dataJO["parkingtime"]),    // 停车时长（分钟）
                            ParkingTotalFee = ((double)dataJO["total_price"]).ConvertUnit(), // 单位(分)                          
                            ParkingFee = ((double)dataJO["unpay_price"]).ConvertUnit(), // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额
                            PaidAmount = ((double)dataJO["payed_price"]).ConvertUnit(), // 已经支付过的金额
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
                var dataDict = new Dictionary<string, string>();
                dataDict.Add("parkcode", order.ThirdParkCode);
                dataDict.Add("billid", order.FeeID);
                dataDict.Add("paytype", "2");//1:现金支付 2:微信支付 3:支付宝支付 4:银联支付
                dataDict.Add("payed_price", order.ParkingFee.ConvertUnit('/').ToString("f2"));
                dataDict.Add("discount_price", order.FreeAmount.ConvertUnit('/').ToString("f2"));
                //var pars = GeneratePars(dataDict);

                await Init("PayParkingFee", dataDict);

                var methodconfig = Config?.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee",
                            new List<string>() { JsonConvert.SerializeObject(dataDict) }, 1, IsProduct, Config, MethodConfig, pid: PID);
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
                        if ((int)contentJO["code"] == 200)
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
                var dataDict = new Dictionary<string, string>();
                dataDict.Add("parkcode", parkId);
                dataDict.Add("platenum", plateNo);
               
                await Init("GetCarLocInfoList", dataDict);

                result = await HttpRequestUtil.SendRequest(MallID, "GetCarLocInfoList", new List<string> {
                   JsonConvert.SerializeObject(dataDict)
                }, 0, IsProduct, Config, MethodConfig, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 200)
                    {
                        var dataJO = contentJO["data"];
                        if (dataJO == null)
                            err = "无相关记录";
                        else
                        {

                            res.Data = new List<CarLocInfo>();
                            //foreach (var pls in array)
                            //{
                                res.Data.Add(new CarLocInfo()
                                {
                                    //ParkID = int.Parse(parkId),
                                    //ParkName = (string)contentJO[""],
                                    AreaName = (string)dataJO["areanum"],//区域
                                    SpaceNo = (string)dataJO["spacenum"],//停车位编号
                                    PlateNo = (string)dataJO["platenum"],
                                    FloorName = (string)dataJO["floornum"],//楼层名称
                                    //CarImage = (string)contentJO["imageurl"],//车辆图片
                                    //EntryTime = (string)contentJO[""],//进场时间
                                    //ParkingMinutes = (string)contentJO["entertime"],//已停放时长
                                });
                            }
                        //}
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
