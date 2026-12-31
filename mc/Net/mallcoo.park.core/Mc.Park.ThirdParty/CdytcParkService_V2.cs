using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.Service.Repository;
using Mc.Park.ThirdParty.Util;

using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    public class CdytcParkService_V2 : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 成都银泰城
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public CdytcParkService_V2(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();
        public static ParkRepo parkRepo = RepositoryContainer.Resolve<ParkRepo>();

        public MethodConfig MethodConfig { get; private set; }

        #region 初始化配置信息
        private async Task<string> Init(string method, int index, Dictionary<string, string> dataDict, string parkId/*, out string WorkID, out string WorkSign*/)
        {
            Config = await interfaceConfigRepo.GetAsync(x => x.MallID == MallID);
            MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));
            int len = 2;
            string WorkSign = string.Empty;

            //BaseConfig baseConfig = null;
            //if (IsProduct)
            //{
            //    baseConfig = Config.ProConfig;
            //}
            //else
            //{
            //    baseConfig = Config.PreConfig;
            //}
            //string WorkIDTemp = "";
            //string[] tokenlist = baseConfig.Token.Split(';');
            //if (tokenlist.Length == len)
            //{
            //    WorkIDTemp = tokenlist[index];
            //}
            //去掉其他两个停车场的配置
            string temp = "";
            if (IsProduct)
            {
                string[] tokenlist = Config.ProConfig.Token.Split(';');
                if (tokenlist.Length == len)
                {
                    Config.ProConfig.Token = tokenlist[index];
                }
                //付费基地址
                temp = Config.ProConfig.ParkFeeUrl;
                if (temp.Split(';').Length == len)
                {
                    Config.ProConfig.ParkFeeUrl = temp.Split(';')[index];
                }
                //付费密钥
                temp = Config.ProConfig.ParkFeeEncryptKey;
                if (temp.Split(';').Length == len)
                {
                    Config.ProConfig.ParkFeeEncryptKey = temp.Split(';')[index];
                    WorkSign = Config.ProConfig.ParkFeeEncryptKey;
                }
                //Token
                //Config.ProConfig.Token = "";

                //停车基地址
                temp = Config.ProConfig.ParkUrl;
                if (temp.Split(';').Length == len)
                {
                    Config.ProConfig.ParkUrl = temp.Split(';')[index];
                }
            }
            else
            {
                string[] tokenlist = Config.PreConfig.Token.Split(';');
                if (tokenlist.Length == len)
                {
                    Config.PreConfig.Token = tokenlist[index];
                }
                //停车基地址
                temp = Config.PreConfig.ParkFeeUrl;
                if (temp.Split(';').Length == len)
                {
                    Config.PreConfig.ParkFeeUrl = temp.Split(';')[index];
                }
                //付费密钥
                temp = Config.PreConfig.ParkFeeEncryptKey;
                if (temp.Split(';').Length == len)
                {
                    Config.PreConfig.ParkFeeEncryptKey = temp.Split(';')[index];
                    WorkSign = Config.PreConfig.ParkFeeEncryptKey;
                }
                //Token
                //Config.PreConfig.Token = "";

                //停车基地址
                temp = Config.PreConfig.ParkUrl;
                if (temp.Split(';').Length == len)
                {
                    Config.PreConfig.ParkUrl = temp.Split(';')[index];
                }
            }

            //if (IsProduct)
            //{
            //    WorkID = WorkIDTemp;
            //    WorkSign = Config.ProConfig.ParkFeeEncryptKey;
            //}
            //else
            //{
            //    WorkID = WorkIDTemp;
            //    WorkSign = Config.PreConfig.ParkFeeEncryptKey;
            //}

            string sign = string.Empty;
            if (parkId == parkIdDef)
            {
                StringBuilder sb = new StringBuilder();
                foreach (var item in dataDict)
                {
                    sb.AppendFormat("{0}={1}&", item.Key, item.Value);
                }
                string tempData = string.Format("{0}{1}", sb.ToString(), "workSign=" + WorkSign);
                sign = Mc.Park.ThirdParty.Util.EncryptHelper.StrToMd5All(tempData);
            }
            else
            {
                string tempData = string.Format("{0}{1}", Newtonsoft.Json.JsonConvert.SerializeObject(dataDict), WorkSign);
                sign = Mc.Park.ThirdParty.Util.EncryptHelper.StrToMd5All(tempData);

            }

            return sign;
        }

        #endregion

        private const string parkIdDef = "0";
        /// <summary>
        /// 宜泊非会员统一卡号
        /// </summary>
        private const string YB_CardNO = "null";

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
                //根据ParkID来区分账号和密码 parkId为0时为不需要parkcode的场子
                //所以一定不能修改当前ParkID
                //string WorkSign = string.Empty;
                //string WorkID = string.Empty;
                string sign = string.Empty;

                Dictionary<string, string> dic = new Dictionary<string, string>();
                int index = (parkId == parkIdDef ? 0 : 1);
                string method = (parkId == parkIdDef ? "GetParkingPaymentInfo" : "GetParkingPaymentInfo_1");
                List<string> list = new List<string>();
                if (parkId == parkIdDef)
                {
                    dic.Add("plateNo", plateNo);
                    dic.Add("mallCardNo", cardNo);
                }
                else
                {
                    cardNo = string.IsNullOrWhiteSpace(cardNo) ? YB_CardNO : cardNo;
                    dic.Add("carno", plateNo);
                    dic.Add("extre", cardNo);
                }

                sign = await Init(method, index, dic, parkId/*, out WorkID, out WorkSign*/);

                if (parkId == parkIdDef)
                {
                    list = new List<string>
                    {
                        IsProduct ? Config.ProConfig.Token : Config.PreConfig.Token,//WorkID,
                        plateNo,
                        cardNo,
                        sign.ToLower()
                    };
                    //发送请求
                    result = await HttpRequestUtil.SendRequest(MallID, method, list, 1, IsProduct, Config, MethodConfig);
                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);
                        if ((int)contentJO["code"] == 200)
                        {
                            dynamic temp = new ExpandoObject();
                            temp.isLicenseNo = contentJO["isLicenseNo"];
                            temp.discountInfo = contentJO["DiscountListInfo"];
                            temp.mallCardNo = cardNo;
                            res.Data = new ParkingFeeInfo()
                            {
                                FeeId = (string)contentJO["ID"],//停车场交易号      
                                EntryTime = DateTime.Parse((string)contentJO["parkStartTime"]),
                                ParkingMinutes = ((int)contentJO["parkMinuteTotal"]),    // 停车时长（分钟）
                                ParkingTotalFee = ((double)contentJO["totalAmount"]).ConvertUnit(), // 单位(分)                          
                                ParkingFee = ((double)contentJO["totalAmount"]).ConvertUnit(), // 单位(分)
                                FreeAmount = ((double)contentJO["deductionAmount"]).ConvertUnit() + freeAmount, // 优惠总金额
                                FeeAttachID = Newtonsoft.Json.JsonConvert.SerializeObject(temp)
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
                else
                {
                    list = new List<string>
                    {
                        IsProduct ? Config.ProConfig.Token : Config.PreConfig.Token,//WorkID,
                        sign,
                        plateNo,
                        cardNo
                    };
                    //发送请求
                    result = await HttpRequestUtil.SendRequest(MallID, method, list, 1, IsProduct, Config, MethodConfig, pid: PID);
                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);
                        if ((int)contentJO["state"] == 0)
                        {
                            var resO = contentJO["result"];

                            dynamic temp = new ExpandoObject();
                            temp.result = resO;
                            temp.mallCardNo = cardNo;
                            res.Data = new ParkingFeeInfo()
                            {
                                FeeId = (string)resO["tradeId"],//停车场交易号      
                                EntryTime = DateTime.Parse((string)resO["entertime"]),
                                ParkingMinutes = ((int)resO["alltime"]),    // 停车时长（分钟）
                                ParkingTotalFee = ((double)resO["conamount"]).ConvertUnit(), // 单位(分)                          
                                ParkingFee = ((double)resO["conamount"]).ConvertUnit(), // 单位(分)
                                FreeAmount = freeAmount, // 优惠总金额
                                FeeAttachID = Newtonsoft.Json.JsonConvert.SerializeObject(temp)
                                //FreeAmount = ((double)resO["freeMinsAmount"]).ConvertUnit(), // 优惠总金额
                            };
                        }
                        else
                        {
                            err = (string)contentJO["desc"];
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
                //根据ParkID来区分账号和密码
                //所以一定不能修改当前ParkID
                //string WorkSign = string.Empty;
                //string WorkID = string.Empty;
                string sign = string.Empty;
                Dictionary<string, string> dic = new Dictionary<string, string>();

                List<string> rightList = new List<string>()
                {
                    "2","3","5"
                };
                string useIntegral = "0";
                int isEquity = 0;

                BackInfo tempO = new BackInfo();

                dynamic tempExtre = new ExpandoObject();
                var listDiscount = new List<DiscountInfo_yb>();

                var park = await parkRepo.GetAsync(x => x.ID == order.ParkID);
                string parkId = park != null ? park.ParkCode : "";
                int index = (parkId == parkIdDef ? 0 : 1);
                string method = (parkId == parkIdDef ? "PayParkingFee" : "PayParkingFee_1");

                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == method);
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;

                string payType = "4";//4其他支付方式
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.AliNoSec:
                        payType = "2";
                        break;
                    case Park.Enum.PayType.UnionPayAllWay:
                    case Park.Enum.PayType.UnionPay:
                    case Park.Enum.PayType.UnionPayControl:
                        payType = "3";
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.UmsWxPay:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                        payType = "1";
                        break;
                    case Park.Enum.PayType.Cash:
                        payType = "4";
                        break;
                }

                var timeUnix = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now);
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;
                if (parkId == parkIdDef)
                {
                    tempO = Newtonsoft.Json.JsonConvert.DeserializeObject<BackInfo>(order.FeeAttachID);
                    if (tempO.discountInfo == null)
                    {
                        tempO.discountInfo = new List<DiscountInfo>();
                    }
                    //对象处理
                    if (order.DeductionDetails != null && order.DeductionDetails.Count > 0)
                    {
                        foreach (var item in order.DeductionDetails)
                        {
                            tempO.discountInfo.Add(new DiscountInfo()
                            {
                                discounttype = item.RightsName,
                                discountmoney = ((double)item.Amount).ConvertUnit('/')
                            });
                            if (item.OrderRecord == "4")//1商场补贴；2会员权益3商场停车券4商场积分5付费会员
                            {
                                useIntegral = item.Identify;
                            }
                            if (rightList.Contains(item.OrderRecord))
                            {
                                isEquity = 1;
                            }
                        }
                    }

                    dic.Add("ID", order.FeeID);
                    dic.Add("settlementTime", timeUnix.ToString());
                    dic.Add("paymentType", payType);
                    dic.Add("totalAmount", order.ParkingTotalFee.ConvertUnit('/').ToString("f2"));
                    dic.Add("deductionAmount", order.FreeAmount.ConvertUnit('/').ToString("f2"));
                    dic.Add("unPayAmount", (order.ParkingFee - order.FreeAmount).ConvertUnit('/').ToString("f2"));
                    dic.Add("DiscountListInfo", Newtonsoft.Json.JsonConvert.SerializeObject(tempO.discountInfo));
                    dic.Add("useIntegral", useIntegral);
                    dic.Add("isLicenseNo", tempO.isLicenseNo.ToString());
                    dic.Add("isEquity", isEquity.ToString());
                    dic.Add("mallCardNo", tempO.mallCardNo);
                }
                else
                {
                    tempO = Newtonsoft.Json.JsonConvert.DeserializeObject<BackInfo>(order.FeeAttachID);
                    Remark remark = new Remark();
                    if (string.IsNullOrWhiteSpace(tempO.result.remark))
                    {
                        remark.paydetails = new List<DiscountInfo_yb>();
                    }
                    else
                    {
                        remark = Newtonsoft.Json.JsonConvert.DeserializeObject<Remark>(tempO.result.remark);
                        if (remark.paydetails == null)
                        {
                            remark.paydetails = new List<DiscountInfo_yb>();
                        }
                    }

                    //对象处理
                    if (order.DeductionDetails != null && order.DeductionDetails.Count > 0)
                    {
                        foreach (var item in order.DeductionDetails)
                        {
                            PayType_yb paytype = PayType_yb.other;
                            switch (item.OrderRecord)
                            {
                                case "1":
                                    paytype = PayType_yb.integration_1;
                                    break;
                                case "2":
                                    paytype = PayType_yb.Rights;
                                    break;
                                case "3":
                                    paytype = PayType_yb.Coupon;
                                    break;
                                case "4":
                                    paytype = PayType_yb.integration;
                                    break;
                                case "5":
                                    paytype = PayType_yb.payedRight;
                                    break;
                            }

                            remark.paydetails.Add(new DiscountInfo_yb()
                            {
                                paytypeName = item.RightsName,
                                paytype = paytype,
                                money = ((double)item.Amount).ConvertUnit('/').ToString()
                            });
                        }
                    }
                    remark.paymentMoney = order.OrderPrice.ConvertUnit('/');
                    remark.mallCardNo = tempO.mallCardNo;
                    tempExtre = remark;

                    dic.Add("parkcode", tempO.result.parkcode);
                    dic.Add("carno", tempO.result.carno);
                    dic.Add("paytype", payType);
                    dic.Add("conamount", tempO.result.conamount.ToString());
                    dic.Add("entertime", tempO.result.entertime);
                    dic.Add("exittime", tempO.result.exittime);
                    dic.Add("Qn", order.OrderTradeNo);
                    dic.Add("extre", Newtonsoft.Json.JsonConvert.SerializeObject(tempExtre).Replace("\"", "'"));
                    dic.Add("mallCardNo", tempO.mallCardNo);
                }
                sign = await Init(method, index, dic, parkId/*, out WorkID, out WorkSign*/);

                #region
                List<string> list = new List<string>();
                if (parkId == parkIdDef)
                {
                    for (int i = -1; (i < retryCount) && !res.Data; i++)
                    {
                        if (order.ParkingFee > 0)
                        {
                            list = new List<string>
                            {
                                IsProduct ? Config.ProConfig.Token : Config.PreConfig.Token,//WorkID,
                                order.FeeID,
                                timeUnix.ToString(),
                                payType,
                                order.ParkingTotalFee.ConvertUnit('/').ToString(),
                                order.FreeAmount.ConvertUnit('/').ToString(),
                                (order.ParkingFee - order.FreeAmount).ConvertUnit('/').ToString("f2"),
                                Newtonsoft.Json.JsonConvert.SerializeObject(tempO.discountInfo),
                                useIntegral,
                                tempO.isLicenseNo.ToString(),
                                isEquity.ToString(),
                                tempO.mallCardNo,
                                sign.ToLower()
                            };
                            //发送请求
                            result = await HttpRequestUtil.SendRequest(MallID, method, list, 1, IsProduct, Config, MethodConfig, pid: PID);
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
                else
                {
                    for (int i = -1; (i < retryCount) && !res.Data; i++)
                    {
                        if (order.ParkingFee > 0)
                        {
                            list = new List<string>
                            {
                                IsProduct ? Config.ProConfig.Token : Config.PreConfig.Token,//WorkID,
                                sign,
                                tempO.result.parkcode,
                                tempO.result.carno,
                                payType,
                                tempO.result.conamount.ToString(),
                                tempO.result.entertime,
                                tempO.result.exittime,
                                order.OrderTradeNo,
                                Newtonsoft.Json.JsonConvert.SerializeObject(tempExtre).Replace("\"","'"),
                                tempO.mallCardNo,
                            };
                            //发送请求
                            result = await HttpRequestUtil.SendRequest(MallID, method, list, 1, IsProduct, Config, MethodConfig, pid: PID);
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

                            if ((int)contentJO["state"] == 0)
                            {
                                res.Data = true;
                                err = "";
                            }
                            else
                            {
                                err = (string)contentJO["desc"];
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
                #endregion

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

/// <summary>
/// 宜泊优惠明细类型枚举
/// </summary>
enum PayType_yb
{
    /// <summary>
    /// 会员停车券
    /// </summary>
    Coupon = 0,
    /// <summary>
    /// 会员时段优惠
    /// </summary>
    FreeTimeSpan = 1,
    /// <summary>
    /// 会员权益优惠
    /// </summary>
    Rights = 2,
    /// <summary>
    /// 车牌规则优惠
    /// </summary>
    CarDiscount = 3,
    /// <summary>
    /// 会员积分
    /// </summary>
    integration = 4,
    /// <summary>
    /// 商场补贴优惠
    /// </summary>
    integration_1 = 5,
    /// <summary>
    /// 付费会员优惠
    /// </summary>
    payedRight = 6,
    /// <summary>
    /// 其他
    /// </summary>
    other = 7,
}

class BackInfo
{
    /// <summary>
    /// 会员卡号
    /// </summary>
    public string mallCardNo { get; set; }

    /// <summary>
    /// 是否车牌优惠
    /// </summary>
    public int isLicenseNo { get; set; }

    /// <summary>
    /// 抵扣明细
    /// </summary>
    public List<DiscountInfo> discountInfo { get; set; }

    #region 宜泊

    // <summary>
    /// 结果信息
    /// </summary>
    public ResultInfo result { get; set; }

    #endregion
}

class DiscountInfo
{
    /// <summary>
    /// 抵扣名称
    /// </summary>
    public string discounttype { get; set; }
    /// <summary>
    /// 抵扣金额（元）
    /// </summary>
    public double discountmoney { get; set; }
}


class DiscountInfo_yb
{
    /// <summary>
    /// 抵扣类型
    /// </summary>
    public PayType_yb paytype { get; set; }
    /// <summary>
    /// 抵扣金额（元）
    /// </summary>
    public string money { get; set; }
    /// <summary>
    /// 抵扣名称
    /// </summary>
    public string paytypeName { get; set; }
}


class ResultInfo
{
    public string parkcode { get; set; }

    public string parkname { get; set; }

    public string carno { get; set; }

    public double conamount { get; set; }

    public string entertime { get; set; }

    public string exittime { get; set; }

    public string remark { get; set; }

}


class Remark
{
    /// <summary>
    /// 宜泊抵扣明细
    /// </summary>
    public List<DiscountInfo_yb> paydetails { get; set; }
    /// <summary>
    /// 总优惠
    /// </summary>
    public double freeAmountMoney { get; set; }

    /// <summary>
    /// 实付金额
    /// </summary>
    public double paymentMoney { get; set; }
    /// <summary>
    /// 会员编号
    /// </summary>
    public string mallCardNo { get; set; }

}