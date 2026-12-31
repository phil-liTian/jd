using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;
using Mc.Park.ThirdParty.Util;

using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
namespace Mc.Park.ThirdParty
{
    public class CztdParkServiceV3 : BaseParkService//待废弃
    {
        #region 构造函数  
        /// <summary>
        /// 10777|测试，10776|正式
        /// 创智天地换供应商P2 311小办公停车场 对接停简单开放平台正式环境信息：
        /// </summary>
        /// <param name="mid"></param>
        public CztdParkServiceV3(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();
        public static ParkRepo parkRepo = RepositoryContainer.Resolve<ParkRepo>();

        public MethodConfig MethodConfig { get; private set; }

        #region Header中添加验证信息
        private async Task Init(string method, int index)
        {
            Config = await interfaceConfigRepo.GetAsync(x => x.MallID == MallID);

            //去掉其他两个停车场的配置
            string temp = "";
            if (IsProduct)
            {
                //付费基地址
                temp = Config.ProConfig.ParkFeeUrl;
                if (temp.Split(';').Length > index)
                {
                    Config.ProConfig.ParkFeeUrl = temp.Split(';')[index];//P4;P3;P2;P1;新P4;新P3
                }
                if (index == 2 || index == 3)
                {
                    string merId = Config.ProConfig.MerchantId;
                    if (merId.Split(';').Length == 2)
                    {
                        Config.ProConfig.MerchantId = merId.Split(';')[index - 2];
                    }
                }
                else if (index == 4 || index == 5)
                {
                }
                else
                {
                    Config.ProConfig.ParkFeeEncryptKey = "";
                    Config.ProConfig.ParkEncryptKey = "";
                    Config.ProConfig.MerchantId = "";
                }
            }
            else
            {
                //停车基地址
                temp = Config.PreConfig.ParkFeeUrl;
                if (temp.Split(';').Length > index)
                {
                    Config.PreConfig.ParkFeeUrl = temp.Split(';')[index];
                }
                if (index == 2 || index == 3)
                {
                    string merId = Config.PreConfig.MerchantId;
                    if (merId.Split(';').Length == 2)
                    {
                        Config.PreConfig.MerchantId = merId.Split(';')[index - 2];
                    }
                }
                else if (index == 4 || index == 5)
                {
                }
                else
                {
                    Config.PreConfig.ParkFeeEncryptKey = "";
                    Config.PreConfig.ParkEncryptKey = "";
                    Config.PreConfig.MerchantId = "";
                }
            }
        }


        #region P2 311小办公停车场 对接停简单开放平台正式环境信息：
        public string GetPara(string method, Dictionary<string, string> dataDict)
        {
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
        #endregion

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
                //根据ParkID来区分账号和密码
                //所以一定不能修改当前ParkID
                int index = 0;
                string method = "GetParkingPaymentInfo";
                switch (parkId)
                {
                    //case "100313"://P4 Lot5停车场 待废弃
                    //    index = 0;
                    //    method = "GetParkingPaymentInfo";
                    //    break;
                    //case "100360"://P3创智天地广场地下车库 待废弃
                    //    index = 1;
                    //    method = "GetParkingPaymentInfo";
                    //    break;
                    case "409"://P2 311小办公停车场
                        index = 2;
                        method = "GetParkingPaymentInfo2";
                        break;
                    case "408"://P1 311大办公停车场
                        index = 3;
                        method = "GetParkingPaymentInfo2";
                        break;
                    case "411"://P4 Lot5停车场
                        index = 4;
                        method = "GetParkingPaymentInfo3";
                        break;
                    case "410"://P3创智天地广场地下车库
                        index = 5;
                        method = "GetParkingPaymentInfo3";
                        break;
                }

                await Init(method, index);

                if (index == 2 || index == 3)
                {
                    # region P2 311小办公停车场 \ 上海市杨浦区创智天地311大办公  对接停简单开放平台正式环境信息：  
                    var dataDict = new Dictionary<string, string>();
                    dataDict.Add("carNum", plateNo);
                    dataDict.Add("freeMins", freeMinutes.ToString());
                    dataDict.Add("pmParkId", IsProduct ? Config.ProConfig.MerchantId : Config.PreConfig.MerchantId);
                    var pars = GetPara("parkhub.order.infoForFreeMins", dataDict);
                    result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo2", new List<string>() { pars }, 1, IsProduct, Config, pid: PID);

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
                    #endregion
                }
                else if (index == 4 || index == 5)
                {
                    // P4 Lot5 科拓 key 放到token字段
                    result = await HttpRequestUtil.SendRequest(MallID, (IsProduct ? Config.ProConfig.Token : Config.PreConfig.Token), "yyyyMMdd", "GetParkingPaymentInfo3", new
                    {
                        parkId = "1",
                        plateNo = plateNo,
                        freeMinutes = freeMinutes,
                        freeAmount = freeAmount,
                        barcode = barcode
                    }, 1, IsProduct, Config, pid: PID);

                    if (result.Code == 1)
                    {
                        //响应结果
                        JObject contentJO = JObject.Parse(result.Data.Response);
                        if ((int)contentJO["resCode"] == 0)
                        {
                            res.Data = new ParkingFeeInfo()
                            {
                                FeeId = (string)contentJO["feeId"],//停车场交易号                          
                                EntryTime = DateTime.ParseExact((string)contentJO["entryTime"], "yyyy-MM-dd HH:mm:ss", null),//入场时间
                                ParkingMinutes = (int)contentJO["parkingMinutes"],    // 停车时长（分钟）
                                ParkingTotalFee = (double)contentJO["totalAmount"], // 单位(分)                          
                                ParkingFee = (double)contentJO["unPayAmount"], // 单位(分)
                                FreeAmount = (double)contentJO["deductionAmount"], // 优惠总金额
                                PaidAmount = (double)contentJO["paidAmount"], // 已经支付过的金额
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
                else
                {
                    //发送请求
                    result = await HttpRequestUtil.SendRequest(MallID, method, new List<string>
                    {
                        parkId,
                        plateNo,
                        freeMinutes.ToString(),
                        freeAmount.ToString(),
                        barcode
                    }, 1, IsProduct, Config, pid: PID);
                    if (result.Code == 1)
                    {
                        XmlDocument docRoot = new XmlDocument();
                        docRoot.XmlResolver = null;
                        docRoot.LoadXml(result.Data.Response);
                        JObject contentJO = JObject.Parse(docRoot.InnerText);
                        if ((int)contentJO["resCode"] == 0)
                        {
                            res.Data = new ParkingFeeInfo()
                            {
                                FeeId = (string)contentJO["feeId"],//停车场交易号                          
                                EntryTime = DateTime.Parse((string)contentJO["entryTime"]),//入场时间
                                ParkingMinutes = (int)contentJO["parkingMinutes"],    // 停车时长（分钟）
                                ParkingTotalFee = (double)contentJO["totalAmount"], // 单位(分)                          
                                ParkingFee = (double)contentJO["unPayAmount"], // 单位(分)
                                FreeAmount = (double)contentJO["deductionAmount"], // 优惠总金额
                                PaidAmount = (double)contentJO["paidAmount"], // 已经支付过的金额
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
             <?xml version="1.0" encoding="utf-8"?><soap:Envelope xmlns:soap="http://www.w3.org/2003/05/soap-envelope" xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance" xmlns:xsd="http://www.w3.org/2001/XMLSchema"><soap:Body><ParkOtherCmdResponse xmlns="http://tempuri.org/"><ParkOtherCmdResult>{"resCode":0,"resMsg":null,"feeId":"20180925142730101","entryTime":"2018-09-25 14:27:30","parkingMinutes":136,"totalAmount":3010,"unPayAmount":3000,"deductionAmount":0,"paidAmount":10,"offlineDeduction":"0"}</ParkOtherCmdResult></ParkOtherCmdResponse></soap:Body></soap:Envelope>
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
                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                string payType = "0";//2--微信，1-----支付宝
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliMinPay:
                        payType = "1";
                        break;
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                        payType = "3";
                        break;
                    case Park.Enum.PayType.UnionPayAllWay:
                    case Park.Enum.PayType.UnionPay:
                    case Park.Enum.PayType.UnionPayControl:
                        payType = "2";
                        break;
                }
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                //根据ParkID来区分账号和密码
                //所以一定不能修改当前ParkID
                string pmParkId = "";
                int index = 0;
                string method = "PayParkingFee";
                switch (order.ThirdParkCode)
                {
                    //case "100313"://P4 Lot5停车场
                    //    index = 0;
                    //    method = "PayParkingFee";
                    //    break;
                    //case "100360"://P3创智天地广场地下车库
                    //    index = 1;
                    //    method = "PayParkingFee";
                    //    break;
                    case "409"://P2 311小办公停车场
                        index = 2;
                        method = "PayParkingFee2";
                        break;
                    case "408"://P1 311大办公停车场
                        index = 3;
                        method = "PayParkingFee2";
                        break;
                    case "411"://P4 Lot5停车场
                        index = 4;
                        method = "PayParkingFee3";
                        break;
                    case "410"://P3创智天地广场地下车库
                        index = 5;
                        method = "GetParkingPaymentInfo3";
                        break;
                }

                await Init(method, index);

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (index == 2 || index == 3)
                    {
                        #region 2车场
                        if (order.ParkingFee > 0)
                        {
                            var dataDict = new Dictionary<string, string>();
                            dataDict.Add("tradeId", order.FeeID);
                            dataDict.Add("deductionAmount", order.ParkingFee.ConvertUnit('/').ToString("f2"));
                            dataDict.Add("outTradeNo", order.OrderTradeNo);
                            dataDict.Add("accountId", order.FeeAttachID);
                            var pars = GetPara("parkhub.order.deductionNotSettle", dataDict);
                            result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee2", new List<string>() { pars }, 1, IsProduct, Config, pid: PID);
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
                        #endregion
                    }
                    else if (index == 4 || index == 5)
                    {
                        #region P4 Lot5 科拓
                        if (order.ParkingFee > 0)
                        {
                            result = await HttpRequestUtil.SendRequest(MallID, (IsProduct ? Config.ProConfig.Token : Config.PreConfig.Token), "yyyyMMdd", "PayParkingFee3", new
                            {
                                parkId = "1",//order.ThirdParkCode,
                                feeId = order.FeeID,
                                plateNo = order.PlateNo,
                                payTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                                unPayAmount = order.ParkingFee,//本次结算金额
                                amount = order.OrderPrice,//支付金额
                                deductionAmount = order.FreeAmount,//优惠总金额
                                payType = payType
                            }, 1, IsProduct, Config, pid: PID);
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
                        #endregion
                    }
                    else
                    {
                        #region 0/1/车场
                        if (order.ParkingFee > 0)
                        {
                            result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>
                        {
                            order.ThirdParkCode,
                            order.Barcode??"",
                            order.FeeID,
                            order.OrderNo??DateTime.Now.ToString("yyyyMMddHHmmss"),
                            !string.IsNullOrEmpty(order.PaymentPlatformTradeNo)?order.PaymentPlatformTradeNo:DateTime.Now.ToString("yyyyMMddHHmmss"),
                            order.PlateNo,
                            order.PayTime.HasValue ? order.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss") :DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            order.ParkingFee.ToString(),//本次结算金额
                            order.OrderPrice.ToString(),//支付金额
                            order.FreeAmount.ToString(),//优惠总金额
                            "null",//deduction.Count >0 ?Newtonsoft.Json.JsonConvert.SerializeObject(deduction):"null",
                            payType,
                            "null",//Newtonsoft.Json.JsonConvert.SerializeObject(order.MemberInfo),
                            order.EntryTime
                        }, 1, IsProduct, Config, pid: PID);
                        }
                        else
                        {
                            result = new ResponseModel<ParkExternCall>();
                            result.Data = new ParkExternCall();
                            result.Data.Response = "{\"resCode\":\"0\",\"Introduction\":\"猫酷处理0元逻辑\"}";
                        }

                        if (result.Code == 1)
                        {
                            XmlDocument docRoot = new XmlDocument();
                            docRoot.XmlResolver = null;
                            docRoot.LoadXml(result.Data.Response);
                            JObject contentJO = JObject.Parse(docRoot.InnerText);

                            if ((int)contentJO["Code"] == 0)
                            {
                                res.Data = true;
                                err = "";
                            }
                            else
                            {
                                err = (string)contentJO["Message"];
                            }
                        }
                        else
                        {
                            err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                        }

                        #endregion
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
