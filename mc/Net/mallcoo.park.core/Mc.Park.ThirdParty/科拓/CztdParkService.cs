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
    /// <summary>
    /// 创智天地 (慧通车场系统)
    /// </summary>
    public class CztdParkService : BaseParkService//已废弃
    {
        #region 构造函数  
        /// <summary>
        /// 10777|测试，10776|正式
        /// </summary>
        /// <param name="mid"></param>
        public CztdParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();
        public static ParkRepo parkRepo = RepositoryContainer.Resolve<ParkRepo>();

        public MethodConfig MethodConfig { get; private set; }

        #region Header中添加验证信息
        private async Task Init(string method, int index/*, out string key*/)
        {
            Config = await interfaceConfigRepo.GetAsync(x => x.MallID == MallID);
            //MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));

            //BaseConfig baseConfig = null;
            //if (IsProduct)
            //{
            //    baseConfig = Config.ProConfig;
            //}
            //else
            //{
            //    baseConfig = Config.PreConfig;
            //}
            //string token = "";
            //string[] tokenlist = baseConfig.Token.Split(';');
            //if (tokenlist.Length > index)
            //{
            //    token = tokenlist[index];
            //}

            //string headsTemp = MethodConfig.Headers.Replace("{a}", token);
            //MethodConfig.Headers = headsTemp;

            //去掉其他两个停车场的配置
            string temp = "";
            if (IsProduct)
            {
                //付费基地址
                temp = Config.ProConfig.ParkFeeUrl;
                if (temp.Split(';').Length > index)
                {
                    Config.ProConfig.ParkFeeUrl = temp.Split(';')[index];
                }
                ////付费密钥
                //temp = Config.ProConfig.ParkFeeEncryptKey;
                //if (temp.Split(';').Length > index)
                //{
                //    Config.ProConfig.ParkFeeEncryptKey = temp.Split(';')[index];
                //}
                ////Token
                //temp = Config.ProConfig.Token;
                //if (temp.Split(';').Length > index)
                //{
                //    Config.ProConfig.Token = temp.Split(';')[index];
                //}

                ////停车基地址
                //temp = Config.ProConfig.ParkUrl;
                //if (temp.Split(';').Length > index)
                //{
                //    Config.ProConfig.ParkUrl = temp.Split(';')[index];
                //}
            }
            else
            {
                //停车基地址
                temp = Config.PreConfig.ParkFeeUrl;
                if (temp.Split(';').Length > index)
                {
                    Config.PreConfig.ParkFeeUrl = temp.Split(';')[index];
                }
                ////付费密钥
                //temp = Config.PreConfig.ParkFeeEncryptKey;
                //if (temp.Split(';').Length > index)
                //{
                //    Config.PreConfig.ParkFeeEncryptKey = temp.Split(';')[index];
                //}
                ////Token
                //temp = Config.PreConfig.Token;
                //if (temp.Split(';').Length > index)
                //{
                //    Config.PreConfig.Token = temp.Split(';')[index];
                //}

                ////停车基地址
                //temp = Config.PreConfig.ParkUrl;
                //if (temp.Split(';').Length > index)
                //{
                //    Config.PreConfig.ParkUrl = temp.Split(';')[index];
                //}
            }


            //if (IsProduct)
            //{
            //    key = Config.ProConfig.ParkFeeEncryptKey;
            //}
            //else
            //{
            //    key = Config.PreConfig.ParkFeeEncryptKey;
            //}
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
                //根据ParkID来区分账号和密码
                //所以一定不能修改当前ParkID
                string key = "";
                int index = 0;
                switch (parkId)
                {
                    case "100313":
                        index = 0;
                        break;
                    case "100360":
                        index = 1;
                        break;
                    case "100707":
                        index = 2;
                        break;
                    case "100706":
                        index = 3;
                        break;
                }

                await Init("GetParkingPaymentInfo", index/*, out key*/);
                //发送请求
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>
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
                string key = "";
                int index = 0;
                //var park = await parkRepo.GetAsync(x => x.ID == order.ParkID);
                //string parkcode = park != null ? park.ParkCode : "";
                switch (order.ThirdParkCode)
                {
                    case "100313":
                        index = 0;
                        break;
                    case "100360":
                        index = 1;
                        break;
                    case "100707":
                        index = 2;
                        break;
                    case "100706":
                        index = 3;
                        break;
                }

                await Init("PayParkingFee", index/*, out key*/);

                //if (order.MemberInfo == null) order.MemberInfo = new ParkMemberInfo("", "", "", "", "", 0);
                ////对象处理
                //var deduction = new List<DeductionDetail_WS>();
                //if (order.DeductionDetails != null && order.DeductionDetails.Count > 0)
                //{
                //    foreach (var item in order.DeductionDetails)
                //    {
                //        DeductionDetail_WS model = new DeductionDetail_WS();
                //        model.Amount = item.Amount;
                //        model.Identify = item.Identify;
                //        model.Minutes = item.Minutes;
                //        model.Type = item.Type;
                //        deduction.Add(model);
                //    }
                //}

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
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
