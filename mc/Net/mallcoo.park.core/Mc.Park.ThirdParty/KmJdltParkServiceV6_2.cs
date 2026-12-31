using Mc.Mall.Code;
using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Security;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Security.Policy;
using System.Buffers.Text;
using Nest;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// KmJdltParkServiceV6 富士车场的基础上，支持时长优惠
    /// </summary>
    public class KmJdltParkServiceV6_2 : BaseParkService
    {
        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        private string cacheKeyPre = "access_token_fushi";

        #region 构造函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public KmJdltParkServiceV6_2(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public MethodConfig MethodConfig { get; private set; }

        private async Task<string> Init(string method, string param)
        {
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

        #region 鉴权认证

        private async Task<ResponseModel<string>> GetToken()
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<string> res = new ResponseModel<string>();

            try
            {
                string cacheKey = string.Format("{0}_{1}", MallID, cacheKeyPre);
                var config = await interfaceConfigRepo.GetConfig(MallID, pid: PID);
                var needUseCache = IsProduct ? config.PreConfig.Token : config.ProConfig.Token;
                if (!string.IsNullOrWhiteSpace(needUseCache))
                {
                    var cacheObj = Cache.ParkLoginTokenCache.Instance.Get(cacheKey);
                    if (cacheObj != null)
                    {
                        res.Data = cacheObj.Token;
                        return res;
                    }
                }

                //var obj = new Dictionary<string, string>
                //{
                //    { "client_id", MerchantId },
                //    { "client_secret", ParkFeeEncryptKey },
                //    { "grant_type", "client_credentials" }
                //};
                //var param = JsonConvert.SerializeObject(obj);
                var param = $"client_id={MerchantId}&client_secret={ParkFeeEncryptKey}&grant_type=client_credentials";
                result = await HttpRequestUtil.SendRequest(MallID, "GetToken", new List<string> {
                    param
                }, 1, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    res.Data = (string)contentJO["access_token"];

                    if (!string.IsNullOrWhiteSpace(needUseCache))
                    {
                        var expires_in = 7000;
                        try
                        {
                            int.TryParse((string)contentJO["expires_in"], out expires_in);
                            expires_in = expires_in - 120;
                        }
                        catch { }
                        var cacheObj = new CacheEntity.ParkLoginToken_CE(MallID, cacheKey, res.Data);
                        await Cache.ParkLoginTokenCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddSeconds(expires_in));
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

        private async Task SetHeader(string method, string token)
        {
            Config = await interfaceConfigRepo.GetConfig(MallID, pid: PID);
            MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));
            string header = string.Format(MethodConfig.Headers, token);
            MethodConfig.Headers = header;
        }

        #region 停车场基础信息

        private class CarInfo
        {
            public string ParkingId { get; set; }
            public string InTime { get; set; }
            // 计算
            public int ParkMunites { get; set; }
        }

        private async Task<ResponseModel<CarInfo>> GetPlateNoInfo(string plateNo)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<CarInfo> res = new ResponseModel<CarInfo>();

            try
            {
                var tokenRes = await GetToken();
                if (tokenRes.Code != 1 || string.IsNullOrWhiteSpace(tokenRes.Data))
                {
                    err = $"接口异常：token检查";
                    return res;
                }
                await SetHeader("GetPlateNoInfo", tokenRes.Data);
                var dataDict = new Dictionary<string, string> {
                    { "where", $"TokenNo='{plateNo}'" }
                };

                var param = JsonConvert.SerializeObject(dataDict);
                result = await HttpRequestUtil.SendRequest(MallID, "GetPlateNoInfo", new List<string> {
                 param
                }, 1, IsProduct, pid: PID, methodConfig: MethodConfig, postData: Newtonsoft.Json.JsonConvert.SerializeObject(MethodConfig.Headers));
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((bool)contentJO["State"]["IsSucess"])
                    {
                        var contentJT = contentJO["Records"];
                        if (contentJT != null)
                        {
                            var inTime = (string)contentJT[0]["InTime"];
                            var ParkMunites = (int)(DateTime.Now - DateTime.Parse(inTime)).TotalMinutes;
                            res.Data = new CarInfo();
                            res.Data.ParkMunites = ParkMunites;
                            res.Data.InTime = inTime;
                            res.Data.ParkingId = (string)contentJT[0]["ParkingId"];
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

        #region 车场信息对象OneCardSystem.Model.Park

        //字段	类型	是否必填	字段说明
        //Id	Int	否	车场编号
        //Name	varchar(50)	是	车场名称
        //LotCount	int	是	总车位数
        //LotFree	int	是	剩余车位
        //ParentNo	Varchar(36)	是	上级车场
        //Remark	varchar(20)	否	备注
        //Rid	guid	是	标识号
        //Gid	guid	是	集团标识号
        //ParkingCode	Varchar(50)	是	线上停车场编号
        #endregion

        #endregion

        #region 停车费查询

        private class NewCouponView
        {
            /// <summary>
            /// 优惠值 小时或金额
            /// </summary>
            public decimal couponValue { get; set; }
            /// <summary>
            /// 优惠券类型 1全免2减免金额3减免时长
            /// </summary>
            public int couponType { get; set; }
        }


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
                var tokenRes = await GetToken();
                if (tokenRes.Code != 1 || string.IsNullOrWhiteSpace(tokenRes.Data))
                {
                    err = $"接口异常：token检查";
                    return res;
                }
                await SetHeader("GetParkingPaymentInfo", tokenRes.Data);
                var dataDict = new Dictionary<string, object> { 
                    { "tokenId", plateNo }, 
                    { "Gid", Token}, 
                };
                if (freeMinutes > 0)
                {
                    List<NewCouponView> paperCoupons = new List<NewCouponView>();
                    paperCoupons.Add(new NewCouponView
                    {
                        couponType = 3,
                        couponValue = freeMinutes.ConvertUnit('/')
                    });
                    dataDict = new Dictionary<string, object> {
                        { "tokenId", plateNo },
                        { "Gid", Token},
                        { "paperCoupons", paperCoupons},
                    };
                }
                var param = JsonConvert.SerializeObject(dataDict);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>() {
                    param
                }, 1, IsProduct, pid: PID, methodConfig: MethodConfig, config: Config, postData: Newtonsoft.Json.JsonConvert.SerializeObject(MethodConfig.Headers));

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((bool)contentJO["State"]["IsSucess"] && ((int)contentJO["State"]["Code"] == 0 || (int)contentJO["State"]["Code"] == 1))
                    {

                        DateTime EntryTime = DateTime.Now;
                        string FeeId = string.Empty;
                        int ParkingMinutes = 0;
                        var contentJT = contentJO["Model"];
                        var dataJO = JObject.Parse(contentJT.ToString());
                        try
                        {
                            // 先看入场时间等信息是否存在
                            var inTime = (string)dataJO["InTime"];
                            if (string.IsNullOrWhiteSpace(inTime))
                            {
                                // 可能需要查询停车时长
                                var resultInfo = await GetPlateNoInfo(plateNo);
                                if (resultInfo != null && resultInfo.Code == 1 && resultInfo.Data != null)
                                {
                                    EntryTime = !string.IsNullOrWhiteSpace(resultInfo.Data.InTime) ? DateTime.Parse(resultInfo.Data.InTime) : EntryTime;
                                    ParkingMinutes = resultInfo.Data.ParkMunites;
                                    FeeId = resultInfo.Data.ParkingId;
                                }
                            }
                            else
                            {
                                EntryTime = DateTime.Parse(inTime);
                                ParkingMinutes = (int)(DateTime.Now - DateTime.Parse(inTime)).TotalMinutes;
                                FeeId = (string)dataJO["Rid"];
                            }
                        }
                        catch
                        {
                        }
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = FeeId,//停车场交易号      
                            EntryTime = EntryTime,//DateTime.Parse((string)dataJO["InTime"]),
                            ParkingMinutes = ParkingMinutes,// 停车时长（分钟）
                            ParkingTotalFee = ((double)dataJO["TranAmount"]) * 100.0, // 单位(分)                          
                            ParkingFee = ((double)dataJO["CashAmount"] + (double)dataJO["DeductedHoursAmount"]) * 100.0, // 单位(分)
                            FreeAmount = freeAmount + (double)dataJO["DeductedHoursAmount"] * 100.0, // 单位(分)
                            PaidAmount = 0,
                        };
                    }
                    else
                    {
                        err = (string)contentJO["Model"]["ErrMessage"];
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

                var tokenRes = await GetToken();
                if (tokenRes.Code != 1 || string.IsNullOrWhiteSpace(tokenRes.Data))
                {
                    err = $"接口异常：token检查";
                    return res;
                }
                await SetHeader("PayParkingFee", tokenRes.Data);
                //var dataDict = new Dictionary<string, string>
                //{
                //    {"Token", order.PlateNo},
                //    {"Plate", order.PlateNo},
                //    //{"CardNo", order.PlateNo},
                //    {"Redate", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")},
                //    {"CarType", "2C"},
                //    {"PayMoney", (order.ParkingFee / 100.0).ToString()},
                //    {"FreeMoney", ((double)order.TotalDiscount / 100.0).ToString()},
                //    {"PayType", pt},
                //    {"Rid", order.FeeID},
                //    {"Gid", Token},
                //};

                var dataDict = new
                {
                    appi_orderinfo = new
                    {
                        ID = 0,
                        parkNo = order.ThirdParkCode,
                        CardNo = order.PlateNo,
                        plate = order.PlateNo,
                        orderId = order.OrderTradeNo,
                        // OrderState = 1,
                        rid = order.FeeID,
                        Gid = Token
                    },
                    appi_payfeeinfo = new
                    {
                        Gid = Token,
                        cardNo = order.PlateNo,
                        plate = order.PlateNo,
                        payMoney = order.OrderPrice / 100.0,
                        payDate = (order.PayTime ?? DateTime.Now).ToString("yyyy-MM-dd HH:mm:ss"),
                        freeMoney = (double)order.TotalDiscount / 100.0,
                        payType = pt,
                        createTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        rsve2 = order.OrderNo,
                    },
                    Gid = Token,
                    Remark = (order.FreeAmount / 100.0).ToString(),
                    CarType = "2C",
                    ID = 0,
                    Rid = order.FeeID,
                };

                var param = JsonConvert.SerializeObject(dataDict);

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           param
                        }, 1, IsProduct, pid: PID, methodConfig: MethodConfig);
                        if (result.Code == 1)
                        {
                            JObject contentJO = JObject.Parse(result.Data.Response);
                            if ((bool)contentJO["Model"]["Result"])
                            {
                                res.Data = true;
                                err = "";
                            }
                            else
                            {
                                err = (string)contentJO["Model"]["ErrMessage"];
                            }
                        }
                        else
                        {
                            err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                        }
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        res.Data = true;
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
                try
                {
                    var tokenRes = await GetToken();
                    if (tokenRes.Code != 1 || string.IsNullOrWhiteSpace(tokenRes.Data))
                    {
                        err = $"接口异常：token检查";
                        return res;
                    }
                    await SetHeader("GetFreeSpaceNum", tokenRes.Data);

                    result = await HttpRequestUtil.SendRequest(MallID, "GetFreeSpaceNum", new List<string>
                    {

                    }, 1, IsProduct, pid: PID, methodConfig: MethodConfig, postData: Newtonsoft.Json.JsonConvert.SerializeObject(MethodConfig.Headers));
                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);
                        if ((bool)contentJO["State"]["IsSucess"])
                        {
                            res.Data = new List<FreeSpaceNumInfo>();
                            res.Data.Add(new FreeSpaceNumInfo()
                            {
                                ParkCode = (string)contentJO["Records"][0]["Gid"],
                                ParkName = (string)contentJO["Records"][0]["Name"],
                                FreeSpaceNum = (int)contentJO["Records"][0]["LotFree"],
                            });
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

        #region
        //状态对象OneCardSystem.Model.Common.StateModel
        //字段  类型 是否必填    字段说明
        //IsSucess    boolean 是否成功
        //IsError boolean     是否失败
        //Code    int 业务码（0=成功 1=执行成功但没有数据 2=失败）
        //RecordAffected int 受影响行数
        //Describe string 描述信息

        //状态对象OneCardSystem.Model.Common.StateModel
        //字段  类型 是否必填    字段说明
        //Result  boolean 返回状态
        //Data Object      返回数据
        //ErrCode integer 错误状态
        //ErrMessage string 错误信息
        //Gid string 项目编号
        //ID integer         操作编号
        //Rid string 标识号
        //IsLegal boolean         是否合法




        #endregion

        #region 海康



        private async Task<ResponseModel<string>> LoginForToken()
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<string> res = new ResponseModel<string>();

            try
            {
                var loginParam = ParkEncryptKey;
                string Ak = string.Empty;
                string Sk = string.Empty;
                if (!string.IsNullOrWhiteSpace(loginParam) && loginParam.Split(",").Length > 1)
                {
                    Ak = loginParam.Split(",")[0];
                    Sk = loginParam.Split(",")[1];
                }
                else
                {
                    err = "配置异常";
                    return res;
                }
                await SetHeader("LoginForToken", "");
                result = await HttpRequestUtil.SendRequest(MallID, "LoginForToken", new List<string> {
                    Ak,
                    Sk
                }, 0, IsProduct, pid: PID, methodConfig: MethodConfig);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    res.Data = (string)contentJO["access_token"];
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

        #region 车辆停放位置
        /// <summary>
        /// 车辆停放位置查询接口
        /// </summary>
        /// <param name="parkId"></param>
        /// <param name="plateNo"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<ResponseModel<List<CarLocInfo>>> GetCarLocInfoList1(string parkId, string plateNo, int pageIndex = 1, int pageSize = 15)
        {
            string err = string.Empty;

            ResponseModel<ParkExternCall> result = null;
            ResponseModel<List<CarLocInfo>> res = new ResponseModel<List<CarLocInfo>>();
            try
            {
                //await GetSpaceInfo();
                plateNo = plateNo.Substring(1);
                var token = await LoginForToken();
                if (token == null || string.IsNullOrWhiteSpace(token.Data))
                {
                    err = string.Format("Token接口异常");
                    return res;
                }
                await SetHeader("GetCarLocInfoList", token.Data);
                result = await HttpRequestUtil.SendRequest(MallID, "GetCarLocInfoList", new List<string>{
                    token.Data,
                    "1",
                    "",
                    plateNo,
                    null,
                    null,
                    null,
                    pageIndex.ToString(),
                    pageSize.ToString()
                }, 0, IsProduct, pid: PID, methodConfig: MethodConfig);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 0)
                    {
                        JArray array = (JArray)contentJO["data"]["list"];
                        if (array == null || array.Count == 0)
                            err = "无相关记录";
                        else
                        {
                            res.Data = new List<CarLocInfo>();
                            foreach (var pls in array)
                            {
                                res.Data.Add(new CarLocInfo()
                                {
                                    PlateNo = (string)pls["plateNo"],
                                    ParkID = int.Parse(parkId),
                                    ParkName = (string)pls["parkName"],
                                    SpaceNo = ((string)pls["spaceNo"]).Replace("#", "-"),//停车位编号
                                    FloorName = (string)pls["floorName"],//楼层名称
                                    CarImage = (string)pls["spacePicUri"],//车辆图片
                                    ParkingMinutes = (string)pls["parkingTime"],//已停放时长
                                });
                            }
                        }
                    }
                    else
                    {
                        err = (string)contentJO["errorMessage"];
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

        #region 获取空余车位 ->> 用来获取车库信息
        /// <summary>
        /// 获取空余车位
        /// </summary>
        /// <param name="floorId">楼层ID ( >0: 查询指定楼层的空余车位数0：查询所有楼层的空余车位数(分组)-1：不使用楼层作为条件来分组显示；)</param>
        /// <param name="areaId">分区ID ( >0：查询指定区域的空余车位数0：查询所有区域的空余车位数(分组)-1：不使用区域作为条件来分组显示；)</param>
        /// <param name="err"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<List<ParkingSpaceStatus>>> GetSpaceInfo(int parkId = 1, string floorId = "-1")
        {
            string err = string.Empty; ;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<List<ParkingSpaceStatus>> res = new ResponseModel<List<ParkingSpaceStatus>>();

            try
            {
                var token = await LoginForToken();
                await SetHeader("GetSpaceInfo", token.Data);

                result = await HttpRequestUtil.SendRequest(MallID, "GetSpaceInfo", new List<string>()
                {

                }, 0, IsProduct, Config, MethodConfig, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((string)contentJO["code"] == "0")
                    {
                        JArray array = (JArray)contentJO["data"];
                        res.Data = new List<ParkingSpaceStatus>();
                        res.Data.Add(new ParkingSpaceStatus()
                        {
                            ParkID = parkId,
                            SpaceNo = (string)array[0]["parkIndexCode"],
                            Status = 0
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

        #endregion


        #region 海康2

        #region InitHeaders
        private async Task<ResponseModel<ParkExternCall>> Request(string method, string body)
        {
            ResponseModel<ParkExternCall> res = new ResponseModel<ParkExternCall>();

            try
            {
                Config = await interfaceConfigRepo.GetConfig(MallID, pid: PID);

                string url = string.Empty;
                string appKey = string.Empty;
                string secret = string.Empty;
                var methodConfig = Config.MethodConfigs.FirstOrDefault(it => it.Method == method);
                string route = methodConfig.RelativeUrl;
                bool isPost = methodConfig.InterfaceType == Enum.InterfaceType.HttpPost;
                string contentType = methodConfig.ContentType;

                if (IsProduct)
                {
                    var loginParam = Config.ProConfig.ParkEncryptKey;
                    if (!string.IsNullOrWhiteSpace(loginParam) && loginParam.Split(",").Length > 1)
                    {
                        appKey = loginParam.Split(",")[0];
                        secret = loginParam.Split(",")[1];
                    }
                    url = string.Concat(Config.ProConfig.ParkUrl, route);
                }
                else
                {
                    var loginParam = Config.PreConfig.ParkEncryptKey;
                    if (!string.IsNullOrWhiteSpace(loginParam) && loginParam.Split(",").Length > 1)
                    {
                        appKey = loginParam.Split(",")[0];
                        secret = loginParam.Split(",")[1];
                    }
                    url = string.Concat(Config.PreConfig.ParkUrl, route);
                }
                var isHttps = url.Contains("https");
                var headers = await Init(method, body, route, appKey, secret, isPost, contentType, isHttps);

                res.Data = await ParkServiceProxy.RequestWithHeaders(MallID, method, url, body, contentType, isPost ? "POST" : "GET", "", header: headers, TimeOut: 10000, postData: body, accept: "application/json", logHeader: true);
            }
            catch (Exception e)
            {
                res.Message = e.Message;
                res.Data = new ParkExternCall();
                res.Data.Exceptions = Newtonsoft.Json.JsonConvert.SerializeObject(e);
                res.Data.ExCode = Code.CodeEnum.HttpExcuteError.GetValue();
                res.Data.ExMessage = e.Message;
                res.Data.IsSuccess = false;
            }
            finally
            {
                res.Code = res.Data.ExCode == 0 ? 1 : res.Data.ExCode;
            }
            return res;
        }

        private async Task<Dictionary<string, string>> Init(string method, string body, string url, string appKey, string secret, bool isPost, string contentType, bool isHttps = false)
        {
            Dictionary<string, string> header = new Dictionary<string, string>();
            Dictionary<string, string> result = new Dictionary<string, string>();
            // Accept                
            string accept = "application/json"; // "*/*";"application/json"
            header.Add("Accept", accept);

            // ContentType  
            header.Add("Content-Type", contentType);

            if (isPost)
            {
                // content-md5，be careful it must be lower case.
                string contentMd5 = computeContentMd5(body);
                header.Add("content-md5", contentMd5);
            }

            // x-ca-timestamp "17181865887394";//
            string timestamp = ((DateTime.Now.Ticks - TimeZone.CurrentTimeZone.ToLocalTime(new System.DateTime(1970, 1, 1, 0, 0, 0, 0)).Ticks) / 1000).ToString();
            header.Add("x-ca-timestamp", timestamp);

            // x-ca-nonce "de070c66-1dbc-4277-accf-0f52e7362afc";//
            string nonce = Guid.NewGuid().ToString();
            header.Add("x-ca-nonce", nonce);

            // x-ca-key
            header.Add("x-ca-key", appKey);

            // build string to sign
            string strToSign = buildSignString(isPost ? "POST" : "GET", url, header);
            string signedStr = computeForHMACSHA256(strToSign, secret);

            // x-ca-signature
            header.Add("x-ca-signature", signedStr);

            foreach (string headerKey in header.Keys)
            {
                if (headerKey.Contains("x-ca-"))
                {
                    result.Add(headerKey, header[headerKey]);
                }
            }
            if (isHttps)
            {
                // set remote certificate Validation auto pass
                ServicePointManager.ServerCertificateValidationCallback = new System.Net.Security.RemoteCertificateValidationCallback(remoteCertificateValidate);
                // FIX：修复不同.Net版对一些SecurityProtocolType枚举支持情况不一致导致编译失败等问题，这里统一使用数值
                //ServicePointManager.SecurityProtocol = (SecurityProtocolType)48 | (SecurityProtocolType)3072 | (SecurityProtocolType)768 | (SecurityProtocolType)192;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls13 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            }
            return result;
        }

        /// <summary>
        /// 计算content-md5
        /// </summary>
        /// <param name="body"></param>
        /// <returns>base64后的content-md5</returns>
        private static string computeContentMd5(string body)
        {
            MD5 md5 = new MD5CryptoServiceProvider();
            byte[] result = md5.ComputeHash(System.Text.Encoding.UTF8.GetBytes(body));
            return Convert.ToBase64String(result);
        }

        /// <summary>
        /// 远程证书验证
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="cert"></param>
        /// <param name="chain"></param>
        /// <param name="error"></param>
        /// <returns>验证是否通过，始终通过</returns>
        private static bool remoteCertificateValidate(object sender, X509Certificate cert, X509Chain chain, SslPolicyErrors error)
        {
            return true;
        }

        /// <summary>
        /// 计算HMACSHA265
        /// </summary>
        /// <param name="str">待计算字符串</param>
        /// <param name="secret">平台APPSecet</param>
        /// <returns>HMAXH265计算结果字符串</returns>
        private static string computeForHMACSHA256(string str, string secret)
        {
            string b = string.Empty;
            secret = secret ?? "";
            //string a = string.Empty;
            //var encoding = new System.Text.ASCIIEncoding();
            //byte[] keyByte = encoding.GetBytes(secret);
            //byte[] messageBytes = encoding.GetBytes(str);
            //using (var hmacsha256 = new HMACSHA256(keyByte))
            //{
            //    byte[] hashmessage = hmacsha256.ComputeHash(messageBytes);
            //    a  = Convert.ToBase64String(hashmessage);
            //}

            var encoder = new System.Text.UTF8Encoding();
            byte[] secretBytes = encoder.GetBytes(secret);
            byte[] strBytes = encoder.GetBytes(str);
            var opertor = new HMACSHA256(secretBytes);
            byte[] hashbytes = opertor.ComputeHash(strBytes);
            b = Convert.ToBase64String(hashbytes);
            return b;
        }

        /// <summary>
        /// 计算签名字符串
        /// </summary>
        /// <param name="method">HTTP请求方法，如“POST”</param>
        /// <param name="url">接口Url，如/artemis/api/resource/v1/org/advance/orgList</param>
        /// <param name="header">请求头</param>
        /// <returns>签名字符串</returns>
        private static string buildSignString(string method, string url, Dictionary<string, string> header)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(method.ToUpper()).Append("\n");
            if (null != header)
            {
                if (null != header["Accept"])
                {
                    sb.Append((string)header["Accept"]);
                    sb.Append("\n");
                }

                if (header.Keys.Contains("Content-MD5") && null != header["Content-MD5"])
                {
                    sb.Append((string)header["Content-MD5"]);
                    sb.Append("\n");
                }

                if (null != header["Content-Type"])
                {
                    sb.Append((string)header["Content-Type"]);
                    sb.Append("\n");
                }

                if (header.Keys.Contains("Date") && null != header["Date"])
                {
                    sb.Append((string)header["Date"]);
                    sb.Append("\n");
                }
            }

            // build and add header to sign
            string signHeader = buildSignHeader(header);
            sb.Append(signHeader);
            sb.Append(url);
            return sb.ToString();
        }

        /// <summary>
        /// 计算签名头
        /// </summary>
        /// <param name="header">请求头</param>
        /// <returns>签名头</returns>
        private static string buildSignHeader(Dictionary<string, string> header)
        {
            Dictionary<string, string> sortedDicHeader = new Dictionary<string, string>();
            sortedDicHeader = header;
            var dic = from objDic in sortedDicHeader orderby objDic.Key ascending select objDic;

            StringBuilder sbSignHeader = new StringBuilder();
            StringBuilder sb = new StringBuilder();
            foreach (KeyValuePair<string, string> kvp in dic)
            {
                if (kvp.Key.Replace(" ", "").Contains("x-ca-"))
                {
                    sb.Append(kvp.Key + ":");
                    if (!string.IsNullOrWhiteSpace(kvp.Value))
                    {
                        sb.Append(kvp.Value);
                    }
                    sb.Append("\n");
                    if (sbSignHeader.Length > 0)
                    {
                        sbSignHeader.Append(",");
                    }
                    sbSignHeader.Append(kvp.Key);
                }
            }

            header.Add("x-ca-signature-headers", sbSignHeader.ToString());

            return sb.ToString();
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
        public override async Task<ResponseModel<List<CarLocInfo>>> GetCarLocInfoList(string parkId, string plateNo, int pageIndex = 1, int pageSize = 15)
        {
            string err = string.Empty;

            ResponseModel<ParkExternCall> result = null;
            ResponseModel<List<CarLocInfo>> res = new ResponseModel<List<CarLocInfo>>();
            try
            {

                var dataDict = new Dictionary<string, object>();
                dataDict.Add("queryType", "1");
                dataDict.Add("plateNo", plateNo);
                dataDict.Add("pageNo", "1");
                dataDict.Add("pageSize", "15");
                var data = JsonConvert.SerializeObject(dataDict);

                result = await Request("GetCarLocInfoList", data);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 0)
                    {
                        JArray array = (JArray)contentJO["data"]["list"];
                        if (array == null || array.Count == 0)
                            err = "无相关记录";
                        else
                        {
                            res.Data = new List<CarLocInfo>();
                            foreach (var pls in array)
                            {
                                var carImage = (string)pls["spacePicUrl"];
                                try
                                {
                                    // 使用问号 ? 分割字符串
                                    string[] parts = carImage.Split('?');

                                    // 获取分割后的数组的第二个元素（即问号后面的部分）
                                    string queryString = parts[1];

                                    // 使用 ampersand & 分割查询字符串
                                    string[] queryParams = queryString.Split('&');

                                    // 遍历查询参数，找到 i= 后面的参数值
                                    string iValue = "";
                                    foreach (var param in queryParams)
                                    {
                                        if (param.StartsWith("i="))
                                        {
                                            iValue = param.Substring(2); // 获取等号后面的值
                                            break;
                                        }
                                    }
                                    // 解码Base64字符串
                                    byte[] dataV = Convert.FromBase64String(iValue);

                                    // 将字节数组转换为字符串（假设是UTF-8编码）
                                    carImage = Encoding.UTF8.GetString(dataV);
                                }
                                catch
                                {
                                    carImage = (string)pls["spacePicUrl"];
                                }
                                res.Data.Add(new CarLocInfo()
                                {
                                    PlateNo = (string)pls["plateNo"],
                                    //ParkID = int.Parse(parkId),
                                    ParkName = (string)pls["parkName"],
                                    SpaceNo = ((string)pls["spaceNo"]).Replace("#", "-"),//停车位编号
                                    FloorName = (string)pls["floorName"],//楼层名称
                                    CarImage = carImage,//车辆图片
                                    ParkingMinutes = (string)pls["parkingTime"],//已停放时长
                                });
                            }
                        }
                    }
                    else
                    {
                        err = (string)contentJO["errorMessage"];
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

        #region 查询场内车停车信息(获取停车code)
        private async Task<ResponseModel<string>> GetInRecordSyscode(string parkSyscode, string plateNo, string cardNo = "")
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<string> res = new ResponseModel<string>();
            try
            {

                var dataDict = new Dictionary<string, string>();
                dataDict.Add("parkIndexCodes", "e8629893ef8e4734b7771cc03dad4283,e10ead8c9cc74eb3b05e3c249264836e,21971dd5fe1d4d958ffcdfc182bcaede\"");
                //dataDict.Add("parkSyscode", "");

                //dataDict.Add("pageNo", "1");
                //dataDict.Add("pageSize", "15");
                //if (!string.IsNullOrEmpty(plateNo))
                //    dataDict.Add("plateNo", plateNo);
                //else
                //    dataDict.Add("cardNo", cardNo);
                var data = JsonConvert.SerializeObject(dataDict);

                result = await Request("GetSpaceInfo", data);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);

                    if (contentJO["code"].ToString() == "0")
                    {
                        JObject contentJOD = (JObject)contentJO["data"];
                        if (contentJOD != null)
                        {
                            var list = (JArray)contentJOD["list"];
                            if (list != null && list.Count > 0)
                            {
                                res.Data = (string)list[0]["inRecordSyscode"];
                            }
                        }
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

        #endregion
    }
}