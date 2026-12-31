using Mc.Mall.Enum;
using Mc.Park.BaseRepository;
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
    /// <summary>
    /// CityParkParkService如有修改需同步CityParkParkService（C1，C2...）相关Service, 支持分车场
    /// </summary>
    public class CityParkPIDParkService : BaseParkService
    {
        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        #region 构造函数
        /// <summary>
        /// 商场ID    商场ID 测试|10066
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public CityParkPIDParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        #region 签名参数

        private static string appid = "cp1523520634979";
        private static string key = "1523520634979";
        private static string secret = "1523520634979";
        private static string parkID = "2000004";

        #endregion

        #region 测试数据

        static readonly string parkIDTest = "2000004";
        static readonly string plateNoTest = "沪A00001";

        #endregion

        #region 加密
        /// <summary>
        /// 加密
        /// </summary>
        /// <returns></returns>
        public static string Encrypt(string str)
        {
            System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create();
            byte[] bytes = md5.ComputeHash(Encoding.UTF8.GetBytes(str));
            string hexDigitsString = "0123456789ABCDEF";

            int j = bytes.Length;
            char[] chars = new char[j * 2];
            int k = 0;
            for (int i = 0; i < bytes.Length; i++)
            {
                byte b = bytes[i];
                chars[k++] = hexDigitsString.ElementAt(b >> 4 & 0xf);
                chars[k++] = hexDigitsString.ElementAt(b & 0xf);
            }

            return new String(chars);
        }

        public string SignString(string appid, string secret, string key, string timestamp, string dataJSON)
        {
            string tmp = Encrypt(appid + secret + timestamp);
            return Encrypt(tmp + dataJSON + key + timestamp);
        }

        #endregion

        #region Header中添加验证信息
        private async Task<Tuple<InterfaceConfig, string>> Init(string method, string json)
        {
            InterfaceConfig interfaceConfig = await interfaceConfigRepo.GetConfig(MallID, pid: PID);
            MethodConfig MethodConfig = interfaceConfig.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));

            #region 获取配置字段 appid => MerchantId(商户编号)   key => ParkEncryptKey(停车密钥) secret => ParkFeeEncryptKey(付费密钥)
            BaseConfig baseConfig = null;
            if (IsProduct)
            {
                baseConfig = interfaceConfig.ProConfig;
            }
            else
            {
                baseConfig = interfaceConfig.PreConfig;
            }
            if (baseConfig != null)
            {
                appid = !string.IsNullOrWhiteSpace(baseConfig.MerchantId) ? baseConfig.MerchantId : appid;
                key = !string.IsNullOrWhiteSpace(baseConfig.ParkEncryptKey) ? baseConfig.ParkEncryptKey : key;
                secret = !string.IsNullOrWhiteSpace(baseConfig.ParkFeeEncryptKey) ? baseConfig.ParkFeeEncryptKey : secret;
            }
            #endregion

            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            var authAppid = $"{appid}";
            string authsign = SignString(appid, secret, key, timestamp, json);
            string headsTemp = MethodConfig.Headers.Replace("{a}", authAppid);
            headsTemp = headsTemp.Replace("{s}", authsign);
            headsTemp = headsTemp.Replace("{t}", timestamp);
            MethodConfig.Headers = headsTemp;
            return new Tuple<InterfaceConfig, string>(interfaceConfig, $"{appid}|{secret}|{key}|{timestamp}|{json}|{authsign}");
        }

        #endregion

        #region 停车费查询 （该函数不支持优惠时间）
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
        /// <param name="parkId">车场ID parkCode</param>
        /// <returns></returns>
        public override async Task<ResponseModel<ParkingFeeInfo>> GetParkingPaymentInfo(string plateNo, string barcode, string cardNo, string memberCardID = "", string memberCardNo = "", string memberMobile = "", int freeMinutes = 0, double freeAmount = 0, string couponId = "", string parkId = "-1")
        {
            #region 测试数据

            //plateNo = plateNoTest;
            //parkId = parkIDTest;
            #endregion

            var obj = Newtonsoft.Json.JsonConvert.SerializeObject(new
            {
                plateNo = plateNo,
                parkID = parkId,//int.Parse(parkId)
                onlineFreeMinute = freeMinutes,
                onlineFreeMoney = (freeAmount / (double)100.0).ToString("f2")
            });
            var config = await Init("GetParkingPaymentInfo", obj);

            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                  obj
                }, 1, IsProduct, config.Item1, pid: PID, postData: $"{config.Item2}");

                if (result.Code == 1)
                {
                    freeAmount = freeAmount < 0 ? 0 : freeAmount;
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resCode"] == 0 && contentJO.Property("data") != null)
                    {
                        JObject contentData = JObject.Parse(contentJO["data"].ToString());
                        double Fee = ((double)contentData["payable"] + (double)contentData["freeMoney"]);//freeMoney为优惠时间和优惠金额得到的总优惠值。
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentData["orderNo"],//停车场交易号                          
                            EntryTime = DateTime.Parse((string)contentData["entryTime"]),
                            ParkingMinutes = (int)contentData["elapsedTime"],    // 停车时长（分钟）
                            ParkingTotalFee = Fee, // 单位(分) 总费用                          
                            ParkingFee = Fee, // 单位(分) 还需支付费用  ，支付的时候会减去优惠总金额
                            FreeAmount = (double)contentData["freeMoney"], // 优惠总金额
                            PaidAmount = 0 // 已经支付过的金额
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
        }
        #endregion

        #region 支付方式 对应

        public static Dictionary<PayType, int> PayTypeDict = new Dictionary<PayType, int>()
        {
            {PayType.AliAppPay,1},
            {PayType.AliWapPay,1},
            {PayType.AliPay,1},
            {PayType.AliPayWap,1},
            {PayType.AliNoSec,1},
            {PayType.AliJsPay,1},
            {PayType.WeixinPay,2},
            {PayType.MpPay,2},
            {PayType.WftWx,2},
            {PayType.WxNoSec,2},
            {PayType.Cash,3}
        };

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
                string payType = "1";//2--微信，1-----支付宝
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                        payType = "1";
                        break;
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                        payType = "2";
                        break;
                    case Park.Enum.PayType.Cash:
                        payType = "3";
                        break;
                }

                var obj = Newtonsoft.Json.JsonConvert.SerializeObject(new
                {
                    order = order.FeeID,
                    //amount = order.ParkingTotalFee.ToString(),
                    amount = order.OrderPrice.ToString(),//对方还是要传查费时的payable，所以需要改成orderprice，实际付的钱
                    discount = 0,
                    payType = payType,
                    parkingTime = order.ParkingMinutes.ToString(),
                    onlineFreeMinute = 0,
                    onlineFreeMoney = (order.FreeAmount / (double)100.0).ToString("f2"),
                    checkKey = order.ID
                });
                var config = await Init("PayParkingFee", obj);

                var methodconfig = config.Item1.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                #region 测试数据

                //order = new ParkFeeOrder()
                //{
                //    FeeID = "20180412154545746238",
                //    ParkingTotalFee = 26,
                //    PayType = PayType.AliAppPay,
                //    ParkingMinutes = 127
                //};

                #endregion

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (i != -1)
                    {
                        config = await Init("PayParkingFee", obj);
                    }
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           obj
                        }, 1, IsProduct, config.Item1, pid: PID, postData: config.Item2);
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

                var obj = Newtonsoft.Json.JsonConvert.SerializeObject(new
                {
                    plate = plateNo,
                    parkID = parkId
                });

                var config = await Init("GetCarLocInfoList", obj);

                pageIndex = pageIndex > 1 ? pageIndex - 1 : 0;//从零开始
                result = await HttpRequestUtil.SendRequest(MallID, "GetCarLocInfoList", new List<string>()
                        {
                           obj
                        }, 1, IsProduct, config.Item1, pid: PID);


                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((bool)contentJO["success"] == true)
                    {
                        JArray array = (JArray)contentJO["data"]["list"];
                        if (array == null || array.Count == 0)
                            err = "无相关记录";
                        else
                        {

                            res.Data = new List<CarLocInfo>();
                            foreach (var pls in array)
                            {
                                string stopID = (string)pls["stopid"];
                                res.Data.Add(new CarLocInfo()
                                {
                                    ParkID = (int)contentJO["data"]["parkID"],
                                    ParkName = "",
                                    AreaName = "",//区域
                                    SpaceNo = ((string)pls["spacecode"]),//停车位编号
                                    PlateNo = string.IsNullOrWhiteSpace((string)pls["plate"]) ? "" : (string)pls["plate"],
                                    FloorName = ((string)pls["floor"]),//楼层名称
                                    CarImage = $"https://openapi.citypark.com.cn/api/reversecarimage.htm?parkID={parkId}&stopID={stopID}",//车辆图片
                                    EntryTime = "",//进场时间
                                    ParkingMinutes = (string)pls["stoptime"],//已停放时长
                                });
                            }
                        }
                    }
                    else
                    {
                        err = "未查到停车信息";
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
