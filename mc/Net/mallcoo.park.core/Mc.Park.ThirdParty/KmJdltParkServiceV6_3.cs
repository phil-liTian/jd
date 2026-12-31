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

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 与 KmJdltParkServiceV6_2 去掉token获取验证
    /// </summary>
    public class KmJdltParkServiceV6_3 : BaseParkService
    {
        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        #region 构造函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public KmJdltParkServiceV6_3(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public MethodConfig MethodConfig { get; private set; }

        private async Task SetHeader(string method, string token)
        {
            Config = await interfaceConfigRepo.GetConfig(MallID, pid: PID);
            MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));
            string header = string.Format(MethodConfig.Headers, token);
            MethodConfig.Headers = header;
        }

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
                await SetHeader("GetParkingPaymentInfo", "");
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

                await SetHeader("PayParkingFee", "");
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
                await SetHeader("GetPlateNoInfo", "");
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
    }
}