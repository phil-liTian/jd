using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 富士行云。开放平台
    /// https://fsopen.fujica.com.cn/#/developerDocument/index
    /// 域名：https://fsopenapi.fujica.com.cn/
    /// </summary>
    public class fujicaParkService : BaseParkService
    {
        #region 构造函数

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="isProduct">是否生产环境</param>
        /// <param name="pid">车场ID</param>
        public fujicaParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        #region 加密
        private Tuple<string, string> Init(SortedDictionary<string, object> dataDict)
        {
            // AppID,用户ID,shopid,shopname
            //if (!string.IsNullOrWhiteSpace(MerchantId))
            //{
            //    var info = MerchantId.Split(',');
            //    if (info.Length >= 2)
            //    {
            //        dataDict.Add("mchId", info[1]);
            //        dataDict.Add("appId", info[0]); 
            //        dataDict.Add("appSecret", info[2]);
            //    }
            //}
           
            //var ts = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now).ToString();
            //dataDict.Add("timestamp", ts);
            var sign = SignCreateUtils.CreateEncryptSign(dataDict, ParkFeeEncryptKey);
            //dataDict.Add("Sign", sign);
            //var json = JsonConvert.SerializeObject(dataDict);
            return sign;
        }
        #endregion

        public MethodConfig MethodConfig { get; private set; }
        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        private async Task InitHeahder(string method)
        {
            Config = await interfaceConfigRepo.GetConfig(MallID, pid: PID);
            MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));
            string headsTemp = MethodConfig.Headers.Replace("{0}", Token);
            MethodConfig.Headers = headsTemp;
            MethodConfig.UseHttpsVersion = true;
        }



        #region 停车费查询 Old


        #region 分配优惠

        private static int source = 1;
        private static int getMethod = 1;
        private static int num = 1;

        public class FujicaCoupon
        {
            public string licenseNumber { get; set; }
            public int source { get; set; }
            public int getMethod { get; set; }
            public int num { get; set; }
            public string shopCouponId { get; set; }
            public string parkId { get; set; }
            public string parkName { get; set; }
            public int shopId { get; set; }
        }


        private async Task<ResponseModel<bool>> SendCoupon(string parkid, string plateNo)
        {
            //getMethod：商户
            //shopCouponId - 优惠券id（商户分配必填）：猫酷自定义
            //shopId商户id和shopName商户名称：后续车场提供
            string parkName = string.Empty;
            int shopId = 0;
            string shopName = string.Empty;
            string shopCouponId = Guid.NewGuid().ToString().Replace("-", "");
            List<FujicaCoupon> couponList = new List<FujicaCoupon>();
            if (!string.IsNullOrWhiteSpace(MerchantId))
            {
                var info = MerchantId.Split(',');
                if (info.Length >= 5)
                {
                    parkName = info[3];
                    int.TryParse(info[4], out shopId);
                    shopName = info[5];
                }
            }
            couponList.Add(new FujicaCoupon()
            {
                licenseNumber = plateNo,
                source = source,
                getMethod = getMethod,
                num = num,
                shopCouponId = shopCouponId,
                parkId = parkid,
                parkName = parkName,
                shopId = shopId
            });
            string err = string.Empty;
            ResponseModel<bool> res = new ResponseModel<bool>();
            res.Data = false;

            var dataDict = new SortedDictionary<string, object>
            {
                { "parkid", parkid }
            };
            var sign = Init(dataDict);
            var paramStr = JsonConvert.SerializeObject(new
            {
                parkid = parkid,
                list = couponList,
                sign = sign.Item1
            });
            await InitHeahder("SendCoupon");

            var result = await HttpRequestUtil.SendRequest(MallID, "SendCoupon", new List<string> {
                paramStr
            }, 1, IsProduct, pid: PID, methodConfig: MethodConfig, postData: sign.Item2);
            if (result.Code == 1)
            {
                JObject contentJO = JObject.Parse(result.Data.Response);

                if ((int)contentJO["code"] == 1000000 && (bool)contentJO["success"])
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
            res.Message = err;
            return res;
        }


        #endregion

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
        public async Task<ResponseModel<ParkingFeeInfo>> GetParkingPaymentInfoOld(string plateNo, string barcode, string cardNo, string memberCardID = "", string memberCardNo = "", string memberMobile = "", int freeMinutes = 0, double freeAmount = 0, string couponId = "", string parkId = "-1")
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                List<string> couponList = new List<string>();
                if (freeAmount > 0 || freeMinutes > 0)
                {
                    // 如果券发放失败怎么处理
                    var coupon = await SendCoupon(parkId, plateNo);
                }
                var dataDict = new SortedDictionary<string, object>
                {
                    { "licenseNumber", plateNo },
                    { "parkId", parkId }
                };
                //if (couponList.Count > 0)
                //{
                //    dataDict = new SortedDictionary<string, object>
                //    {
                //        { "licenseNumber", plateNo },
                //        { "parkId", parkId },
                //        { "couponIds", couponList }
                //    };
                //}
                var sign = Init(dataDict);
                //dataDict.Add("sign", sign);
                var paramStr = JsonConvert.SerializeObject(new
                {
                    licenseNumber = plateNo,
                    parkId = parkId,
                    sign = sign.Item1
                });
                if (couponList.Count > 0)
                {
                    paramStr = JsonConvert.SerializeObject(new
                    {
                        licenseNumber = plateNo,
                        parkId = parkId,
                        couponIds = couponList,
                        sign = sign.Item1
                    });
                }
                await InitHeahder("GetParkingPaymentInfo");
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>
                {
                    paramStr
                }, 1, IsProduct, pid: PID, methodConfig: MethodConfig, postData: sign.Item2);

                if (result.Code == 1)
                {
                    JObject contentJo = JObject.Parse(result.Data.Response);
                    if ((int)contentJo["code"] == 1000000)
                    {
                        var dataJo = contentJo["data"];
                        if ((int)dataJo["flag"] == 0)
                        {
                            var parkingFeeInfo = new ParkingFeeInfo
                            {
                                FeeId = (string)dataJo["orderId"],//停车场交易号      
                                EntryTime = DateTime.Parse((string)dataJo["enterTime"]),
                                ParkingMinutes = (int)dataJo["stayTimeMinute"],
                                ParkingTotalFee = ((double)dataJo["totalPay"]), // 单位(分)    因为total返回0                      
                                ParkingFee = (double)dataJo["shouldPay"],
                                FreeAmount = (double)dataJo["couponAmount"], // 优惠总金额
                                PaidAmount = (double)dataJo["paidMoney"]//已支付金额
                            };
                            res.Data = parkingFeeInfo;
                        }
                        else
                        {
                            err = "无需缴费";
                        }
                    }
                    else
                    {
                        err = (string)contentJo["msg"];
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
              
                var dataDict = new SortedDictionary<string, object>
                {
                    { "licenseNumber", plateNo },
                    { "parkId", parkId }
                };
                var sign = Init(dataDict);
                var paramStr = JsonConvert.SerializeObject(new
                {
                    licenseNumber = plateNo,
                    parkId = parkId,
                    sign = sign.Item1
                });
                
                await InitHeahder("GetParkingPaymentInfo");
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>
                {
                    paramStr
                }, 1, IsProduct, pid: PID, methodConfig: MethodConfig, postData: sign.Item2);

                if (result.Code == 1)
                {
                    JObject contentJo = JObject.Parse(result.Data.Response);
                    if ((int)contentJo["code"] == 1000000)
                    {
                        var dataJoArray = (JArray)contentJo["data"];
                        var dataJo = dataJoArray[0];
                        if ((int)dataJo["orderStatus"] == 0)
                        {
                            var parkingFeeInfo = new ParkingFeeInfo
                            {
                                FeeId = Guid.NewGuid().ToString(),//停车场交易号      
                                EntryTime = DateTime.Parse((string)dataJo["enterTime"]),
                                ParkingMinutes = (int)dataJo["minute"],
                                ParkingTotalFee = ((double)dataJo["realTotalAmount"]), // 单位(分)    因为total返回0                      
                                ParkingFee = (double)dataJo["realTotalAmount"],
                                FreeAmount = freeAmount, // 优惠总金额
                                PaidAmount = (double)dataJo["paidMoney"]//已支付金额
                            };
                            res.Data = parkingFeeInfo;
                        }
                        else
                        {
                            err = "订单状态异常";
                        }
                    }
                    else
                    {
                        err = (string)contentJo["msg"];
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
                int retryCount = methodconfig?.FailRetry ?? 0;
                int retryInterval = methodconfig != null && methodconfig.RetryInterval > 1 ? methodconfig.RetryInterval : 1;

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        var dataDict = new SortedDictionary<string, object>
                        {
                            {"parkId", order.ThirdParkCode },
                            {"orderId", order.FeeID},
                            {"payStatus", "1"},
                            {"payWay", 3},
                           // {"pay_type", payType},
                          //  {"pay_time", order.PayTime?.ToString("yyyy-MM-dd HH:mm:ss")??DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")},
                           // {"pay_money", order.ParkingFee.ToString(CultureInfo.InvariantCulture)},
                        };

                        var sign = Init(dataDict);
                        var paramStr = JsonConvert.SerializeObject(new
                        {
                            parkId = order.ThirdParkCode,
                            orderId = order.FeeID,
                            payStatus = "1",
                            payWay = 3,
                            successTime = order.PayTime?.ToString("yyyy-MM-dd HH:mm:ss") ?? DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            sign = sign.Item1
                        });
                        await InitHeahder("PayParkingFee");

                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            paramStr
                        }, 1, IsProduct, pid: PID, methodConfig: MethodConfig, postData: sign.Item2);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"code\":\"1000000\",\"success\": true,\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);
                        if ((int)contentJO["code"] == 1000000 && (bool)contentJO["success"])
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
                err = $"接口异常:{ex.Message}";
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
