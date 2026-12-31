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
    /// 阿拉城
    /// </summary>
    public class AlcParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 阿拉城 测试|10671  正式|10670
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public AlcParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        //InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        //public virtual string partner { get { return "afcf45f37d204885b73e3a2395dfcaf6"; } }
        //public virtual string secret { get { return "90444ebc05d741d5a58dbecf321ccee1"; } }

        string Init(string method, Dictionary<string, string> dataDict)
        {
            //Task.Run(async ()=> Config = await interfaceConfigRepo.GetAsync(x => x.MallID == MallID));

            string partner = string.Empty;
            string secret = string.Empty;
            if (IsProduct)
            {
                partner = Config.ProConfig.ParkEncryptKey;
                secret = Config.ProConfig.ParkFeeEncryptKey;
            }
            else
            {
                partner = Config.PreConfig.ParkEncryptKey;
                secret = Config.PreConfig.ParkFeeEncryptKey;
            }
            var pars = new Dictionary<string, string>();
            pars.Add("version", "1.0");
            pars.Add("partner", partner);
            pars.Add("timestamp", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
            pars.Add("charset", "utf-8");
            pars.Add("service", method);

            if (dataDict != null)
            {
                foreach (var d in dataDict)
                {
                    pars.Add(d.Key, d.Value);
                }
            }

            ParameterVerifier verifier = new ParameterVerifier
            {
                SignAnd = secret
            };
            string sign = verifier.GetSign(pars);

            pars.Add("sign", sign);
            pars.Add("signType", "md5");
            var json = Newtonsoft.Json.JsonConvert.SerializeObject(pars);
            return json;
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
        public async Task<ResponseModel<ParkingFeeInfo>> test(string json)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                result = await HttpRequestUtil.SendRequest(MallID, "test", new List<string>() { json }, 1, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["isSuccess"] == 0 && contentJO["returnCode"].ToString().Equals("T", StringComparison.OrdinalIgnoreCase))
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            //FeeId = (string)contentJO["tradeId"],//停车场交易号      
                            //FeeAttachID = (string)contentJO["accountId"],//订单核算id
                            //EntryTime = DateTime.ParseExact((string)contentJO["inDt"], "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                            //ParkingMinutes = ((int)contentJO["parkTime"]).ConvertUnit('/'),    // 停车时长（分钟）
                            //ParkingTotalFee = ((double)contentJO["totalAmount"]).ConvertUnit(), // 单位(分)                          
                            //ParkingFee = ((double)contentJO["unPayAmount"]).ConvertUnit(), // 单位(分)
                            //FreeAmount = ((double)contentJO["freeMinsAmount"]).ConvertUnit() + freeAmount, // 优惠总金额
                            //PaidAmount = ((double)contentJO["paidAmount"]).ConvertUnit(), // 已经支付过的金额
                        };
                    }
                    else
                    {
                        err = (string)contentJO["errorMSG"];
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
                //dataDict.Add("service", "parkhub.order.infoForFreeMins");
                dataDict.Add("carNum", plateNo);
                dataDict.Add("freeMins", freeMinutes.ToString());
                //var pars = GeneratePars(dataDict);
                var pars = Init("parkhub.order.infoForFreeMins", dataDict);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>() { pars }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["isSuccess"] == 0 && contentJO["returnCode"].ToString().Equals("T", StringComparison.OrdinalIgnoreCase))
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["tradeId"],//停车场交易号      
                            FeeAttachID = (string)contentJO["accountId"],//订单核算id
                            EntryTime = DateTime.ParseExact((string)contentJO["inDt"], "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture),
                            ParkingMinutes = ((int)contentJO["parkTime"]).ConvertUnit('/'),    // 停车时长（分钟）
                            ParkingTotalFee = ((double)contentJO["totalAmount"]).ConvertUnit(), // 单位(分)                          
                            ParkingFee = ((double)contentJO["unPayAmount"]).ConvertUnit(), // 单位(分)
                            FreeAmount = ((double)contentJO["freeMinsAmount"]).ConvertUnit() + freeAmount, // 优惠总金额
                            PaidAmount = ((double)contentJO["paidAmount"]).ConvertUnit(), // 已经支付过的金额
                        };
                    }
                    else
                    {
                        err = (string)contentJO["errorMSG"];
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
                var methodconfig = Config?.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        var dataDict = new Dictionary<string, string>();
                        //dataDict.Add("service", "parkhub.order.deductionNotSettle");
                        dataDict.Add("tradeId", order.FeeID);
                        dataDict.Add("deductionAmount", order.ParkingFee.ConvertUnit('/').ToString("f2"));
                        //dataDict.Add("outTradeNo", DateTime.Now.ToString("yyyyMMddHHmmssfff"));
                        //改成我们自己的outTradeNo
                        dataDict.Add("outTradeNo", order.OrderTradeNo);
                        dataDict.Add("accountId", order.FeeAttachID);
                        //var pars = GeneratePars(dataDict);
                        var pars = Init("parkhub.order.deductionNotSettle", dataDict);
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>() { pars }, 1, IsProduct, pid: PID);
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
                        if ((int)contentJO["isSuccess"] == 0 && contentJO["returnCode"].ToString().Equals("T", StringComparison.OrdinalIgnoreCase))
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["errorMSG"];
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
