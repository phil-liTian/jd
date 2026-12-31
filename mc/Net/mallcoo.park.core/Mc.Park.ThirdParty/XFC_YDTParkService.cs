using Mc.Park.Enum;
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
    /// 雄峰城-一点停(测试|10356)
    /// </summary>
    public class XFC_YDTParkService : BaseParkService
    {
        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        #region 构造函数
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="mid"></param>
        public XFC_YDTParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {
        }
        #endregion

        #region 签名参数

        private static string key = "ofqbtz";
        private static string secret = "u54jt161zcb70txzzg0vqqq9erbhcny5";

        #endregion

        public string Sign { get; private set; }
        public MethodConfig MethodConfig { get; private set; }

        private async Task Init(string method)
        {
            Config = await interfaceConfigRepo.GetAsync(x => x.MallID == MallID);
            MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));

            key = !string.IsNullOrWhiteSpace(MerchantId) ? MerchantId : key;
            secret = !string.IsNullOrWhiteSpace(ParkEncryptKey) ? ParkEncryptKey : secret;

            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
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
            //parkId = "2KPH1J5M";
            //plateNo = "渝ASP888";
            if (freeAmount < 0)
            {
                freeAmount = 0;
            }
            await Init("GetParkingPaymentInfo");
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   Sign,
                   parkId.ToString(),
                   plateNo
                }, 1, IsProduct, Config, MethodConfig, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resultCode"] == 0)
                    {
                        var dataJO = contentJO["data"];
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)dataJO["parkingCode"],//停车场交易号                          
                            EntryTime = DateTime.ParseExact((string)dataJO["enterDate"], "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                            ParkingMinutes = (int)dataJO["parkingTime"],    // 停车时长（分钟）
                            ParkingTotalFee = ((double)dataJO["parkingFee"]).ConvertUnit(), // 单位(分)                          
                            ParkingFee = ((double)dataJO["shouldPayValue"] - (double)dataJO["discountedValue"]).ConvertUnit(), // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额
                            PaidAmount = ((double)dataJO["paidValue"]).ConvertUnit(), // 已经支付过的金额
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
                           order.ParkingFee.ConvertUnit('/').ToString("f2"),
                           DateTime.Now.ToString("yyyyMMddHHmmss"),//流水号
                           DateTime.Now.ToString("yyyyMMddHHmmss"),//优惠编码
                           order.FreeAmount.ConvertUnit('/').ToString("f2")//抵扣金额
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
