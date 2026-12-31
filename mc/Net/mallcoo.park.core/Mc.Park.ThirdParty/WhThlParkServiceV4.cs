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
    /// 金额优惠 和 时长优惠，只能用其中一个。如果都传，优先使用金额
    ///  车场供应商：艾科一点停
    /// </summary>
    public class WhThlParkServiceV4 : BaseParkService
    {
        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        #region 构造函数
        /// <summary>
        ///  
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public WhThlParkServiceV4(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public string Sign { get; private set; }
        public MethodConfig MethodConfig { get; private set; }

        private async Task Init(string method)
        {
            Config = await interfaceConfigRepo.GetConfig(MallID, pid: PID);
            MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));

            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            string key = string.Empty;
            string secret = string.Empty;
            if (IsProduct)
            {
                key = Config.ProConfig.MerchantId;
                secret = Config.ProConfig.ParkFeeEncryptKey;
            }
            else
            {
                key = Config.PreConfig.MerchantId;
                secret = Config.PreConfig.ParkFeeEncryptKey;
            }
            var authUnEncrypted = $"{key}:{timestamp}";
            string headsTemp = MethodConfig.Headers.Replace("{a}", Convert.ToBase64String(Encoding.UTF8.GetBytes(authUnEncrypted)));
            MethodConfig.Headers = headsTemp;

            var signUnEncrypted = $"{key}:{timestamp}:{secret}";
            Sign = EncryptHelper.StrToMd5All(signUnEncrypted).ToLower();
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
            if (freeAmount < 0)
            {
                freeAmount = 0;
            }
            if (freeMinutes < 0)
            {
                freeMinutes = 0;
            }
            await Init("GetParkingPaymentInfo");
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                string freeNum = "0";
                string freeType = "1";
                string freeTypeName = "优惠金额";
                if (freeAmount > 0)
                {
                    freeNum = freeAmount.ConvertUnit('/').ToString();
                    freeType = "1";
                    freeTypeName = "优惠金额";
                }
                else if (freeMinutes > 0)
                {
                    freeNum = freeMinutes.ToString();
                    freeType = "4";
                    freeTypeName = "优惠时长";
                }
                var onlyCode = Guid.NewGuid().ToString("N");
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   Sign,
                   parkId.ToString(),
                   plateNo,
                   onlyCode,
                   freeTypeName,
                   freeNum,
                   freeType
                }, 1, IsProduct, Config, MethodConfig, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resultCode"] == 0)
                    {
                        var dataJO = contentJO["data"];
                        double freeAmountTemp = 0;
                        try
                        {
                            if (freeMinutes > 0 || freeAmount > 0)
                            {
                                JArray couponList = (JArray)contentJO["data"]["couponList"];
                                if (couponList?.Count > 0)
                                {
                                    var tempModel = couponList[0];
                                    freeAmountTemp = ((double)tempModel["couponValue"]).ConvertUnit();
                                }
                            }
                        }
                        catch{}
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)dataJO["parkingCode"],//停车场交易号                          
                            EntryTime = DateTime.ParseExact((string)dataJO["enterDate"], "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                            ParkingMinutes = (int)dataJO["parkingTime"],    // 停车时长（分钟）
                            ParkingTotalFee = ((double)dataJO["parkingFee"]).ConvertUnit(), // 单位(分)                          
                            ParkingFee = ((double)dataJO["shouldPayValue"] - (double)dataJO["discountedValue"]).ConvertUnit(), // 单位(分)
                            FreeAmount = freeAmountTemp, // 优惠总金额
                            PaidAmount = ((double)dataJO["paidValue"]).ConvertUnit(), // 已经支付过的金额
                            FeeAttachID = onlyCode
                        };
                    }
                    else
                    {
                        err = (string)contentJO["message"];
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
            await Init("PayParkingFee");
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<bool> res = new ResponseModel<bool>();

            try
            {
                int retryCount = MethodConfig != null ? MethodConfig.FailRetry : 0;
                int retryInterval = (MethodConfig != null) && (MethodConfig.RetryInterval > 1) ? MethodConfig.RetryInterval : 1;
                string payType = "0";
                string payTypeDesc = "";
                if (order.OrderPrice > 0)
                {
                    payType = Dict.Get_PayTypeDict_WhThl(order.PayType);
                    switch (payType)
                    {
                        case "4":
                            payTypeDesc = "微信";
                            break;
                        case "5":
                            payTypeDesc = "支付宝";
                            break;
                    }
                }

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           Sign,
                           order.ThirdParkCode,
                           order.FeeID,
                           DateTime.Now.ToString("yyyyMMddHHmmss"),//计费时间
                           DateTime.Now.ToString("yyyyMMddHHmmss"),//支付时间
                           order.OrderPrice.ConvertUnit('/').ToString("f2"),
                           order.OrderTradeNo,//流水号 //DateTime.Now.ToString("yyyyMMddHHmmss"),由于流水号用时间会重复，导致缴费出不了场，所以改成订单编号，edit by wulefu 20190613
                           order.FeeID,//优惠编码
                           ((double)order.TotalDiscount).ConvertUnit('/').ToString("f2"),//抵扣金额
                           payType,
                           payTypeDesc,
                           (!string.IsNullOrWhiteSpace(order.PlateNo) ? order.PlateNo : order.Barcode),
                           order.FeeAttachID
                        }, 1, IsProduct, Config, MethodConfig, pid: PID);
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

                        if ((int)contentJO["resultCode"] == 0)
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["message"];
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

    }
}
