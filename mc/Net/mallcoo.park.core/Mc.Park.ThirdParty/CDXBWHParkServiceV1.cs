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
    /// 成都西部文化产业中心停车场,二次缴费计算
    /// </summary>
    public class CDXBWHParkServiceV1 : BaseParkService
    {
        #region 构造函数 
        /// <summary>
        /// 车场供应商：千帆（新厂商） 停联云平台API
        /// 12058 成都西部文化产业中心停车场 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public CDXBWHParkServiceV1(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        #region init

        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        public MethodConfig MethodConfig { get; private set; }

        private static int ResultTag = 200;
        private static int SuccessTag = 1;

        /// <summary>
        /// 获取签名
        /// </summary>
        /// <param name="ts"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        private string GetSign(string ts, string data)
        {
            //ts = "1588995166";
            //data = "{\"name\":\"张三\",\"id\":\"0001\"}";
            //data + appid + appsecret + time_stamp
            var sign = EncryptHelper.StrToMd5All($"{data}{MerchantId}{ParkFeeEncryptKey}{ts}");
            return sign.Substring(8, 16);
        }

        private async Task Init(string method)
        {
            Config = await interfaceConfigRepo.GetConfig(MallID, pid: PID);
            MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));

            string headsTemp = MethodConfig.Headers.Replace("{a}", MethodConfig.RelativeUrl);
            MethodConfig.Headers = headsTemp;
            MethodConfig.Expect100Continue = false;
            if (method.ToLower() == "PayParkingFee".ToLower())
            {
                if (IsProduct)
                {
                    Config.ProConfig.ParkFeeUrl = "";
                }
                else
                {
                    Config.PreConfig.ParkFeeUrl = "";
                }
            }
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
                int.TryParse(parkId, out int parkID);
                var paramsIn = Token.Split('|');
                var parkName = paramsIn.Length > 0 ? paramsIn[0] : "千帆测试停车场";
                var shopName = paramsIn.Length > 1 ? paramsIn[1] : "测试1";
                var deductionNameCancle = paramsIn.Length > 2 ? paramsIn[2] : "取消抵扣";
                var deductionName = paramsIn.Length > 3 ? paramsIn[3] : "测试5元现金";
                // 在场情况查询
                var isIn = await ParkingGet(parkName, parkID, plateNo);
                if (!isIn.Item1)
                {
                    err = "车辆不在场";
                    result = new ResponseModel<ParkExternCall>()
                    {
                        Code = 1100
                    };
                    return res;
                }
                // 券优惠发放
                string deductionNameParam = deductionNameCancle;
                if (freeAmount > 0 || freeMinutes > 0)
                {
                    if (freeMinutes > 0)
                    {
                        deductionNameParam = string.Format(deductionName, freeMinutes / 60);
                    }
                    else
                    {
                        deductionNameParam = string.Format(deductionName, freeAmount / 100);
                    }
                }
                var isSucDeduct = await ShopDispense(parkName, isIn.Item2.Item2, plateNo, shopName, deductionNameParam);
                if (!isSucDeduct)
                {
                    err = "优惠发放失败";
                    result = new ResponseModel<ParkExternCall>()
                    {
                        Code = 1100
                    };
                    return res;
                }

                var data = new CalcModel()
                {
                    licensetag = plateNo,
                    parkno = isIn.Item2.Item1
                };
                var ts = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now).ToString();
                var sign = GetSign(ts, Newtonsoft.Json.JsonConvert.SerializeObject(data));
                await Init("GetParkingPaymentInfo");
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                    Newtonsoft.Json.JsonConvert.SerializeObject(data),
                    MerchantId,
                    ts,
                    sign
                }, 1, IsProduct, methodConfig: MethodConfig, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if (IsSuccess((int)contentJO["result"], (int)contentJO["success"]))
                    {
                        JObject contentData = (JObject)(contentJO["data"]);
                        JObject parkingevent = (JObject)(contentData["parkingevent"]);
                        JObject parkdeductrecord = (JObject)(contentData["parkdeductrecord"]);
                        JObject parkfeedata = (JObject)(contentData["parkfeedata"]);
                        DateTime EntryTime = DateTime.Now;
                        int ParkingMinutes = 0;
                        int FreeAmount = 0;
                        int LastFreeAmount = 0;
                        #region 字段转换
                        try
                        {
                            EntryTime = TimeHelper.ConvertUnixTimeStampToDateTime((string)parkingevent["dt_in"]);
                        }
                        catch { }

                        try
                        {
                            ParkingMinutes = (int)((new TimeSpan(TimeHelper.ConvertUnixTimeStampToDateTime((string)parkfeedata["dt_calc"]).Ticks - EntryTime.Ticks)).TotalMinutes);
                        }
                        catch { }
                        #endregion

                        #region 优惠
                        try
                        {
                            var ded_type = (double)parkdeductrecord["ded_type"];
                            if (ded_type == 1)
                            {
                                FreeAmount = (int)parkdeductrecord["ded_val"];
                            }
                            // 如果传入的优惠金额为0，该处有值，就是上次缴费使用的优惠值
                            LastFreeAmount = freeAmount == 0 ? (int)parkdeductrecord["deducted"] : 0;
                        }
                        catch { }
                        #endregion

                        var parkFee = (double)parkfeedata["needpay"] + FreeAmount;
                        var fee = (double)parkfeedata["fee"] - (double)parkfeedata["payed"];
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)parkingevent["parkingno"],//停车场交易号                          
                            EntryTime = EntryTime,
                            ParkingMinutes = ParkingMinutes,    // 停车时长（分钟）
                            //ParkingTotalFee = (double)parkfeedata["needpay"] + (double)parkfeedata["payed"] + LastFreeAmount, // 单位(分)                          
                            ParkingTotalFee = Math.Min(parkFee, fee),
                            ParkingFee = Math.Min(parkFee, fee), // 单位(分)
                            FreeAmount = Math.Min(Math.Min(parkFee, fee), FreeAmount), // 优惠总金额
                            //PaidAmount = (double)parkfeedata["payed"] + LastFreeAmount, // 已经支付过的金额
                            PaidAmount = 0,
                            FeeAttachID = (string)parkingevent["parkno"],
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

        #region 查费相关

        /// <summary>
        /// 查看在场情况
        /// </summary>
        /// <param name="parkName"></param>
        /// <param name="parkID"></param>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        private async Task<Tuple<bool, Tuple<int, int>>> ParkingGet(string parkName, int parkID, string plateNo)
        {
            bool parking = false;
            int parkingno = -1;
            int parkno = 0;
            var data = new ParkingGetModel()
            {
                park = parkName,
                licensetag = plateNo,
                parkingno = parkID
            };
            var ts = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now).ToString();
            var sign = GetSign(ts, Newtonsoft.Json.JsonConvert.SerializeObject(data));
            await Init("ParkingGet");
            var result = await HttpRequestUtil.SendRequest(MallID, "ParkingGet", new List<string>()
            {
                Newtonsoft.Json.JsonConvert.SerializeObject(data),
                MerchantId,
                ts,
                sign
            }, 1, IsProduct, methodConfig: MethodConfig, pid: PID);
            if (result.Code == 1)
            {
                JObject contentJO = JObject.Parse(result.Data.Response);
               
                if (IsSuccess((int)contentJO["result"], (int)contentJO["success"]))
                {
                    JObject dataRes = (JObject)contentJO["data"];
                    if (dataRes != null)
                    {
                        parking = (int)dataRes["parking"] == 1;
                        parkingno = (int)dataRes["parkingno"];
                        parkno = (int)dataRes["parkno"];
                    }
                }
            }
            return new Tuple<bool, Tuple<int, int>>(parking, new Tuple<int, int>(parkno, parkingno));
           
        }

        /// <summary>
        /// 商场发券
        /// </summary>
        /// <param name="parkName"></param>
        /// <param name="parkingno"></param>
        /// <param name="plateNo"></param>
        /// <param name="shopName"></param>
        /// <param name="deductionName"></param>
        /// <returns></returns>
        private async Task<bool> ShopDispense(string parkName, int parkingno, string plateNo, string shopName, string deductionName)
        {
            bool parking = false;
            var data = new ShopDispenseModel()
            {
                park = parkName,
                shop = shopName,
                deduct = deductionName,
                parkingno = parkingno
            };
            var ts = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now).ToString();
            var sign = GetSign(ts, Newtonsoft.Json.JsonConvert.SerializeObject(data));
            await Init("ShopDispense");
            var result = await HttpRequestUtil.SendRequest(MallID, "ShopDispense", new List<string>()
            {
                Newtonsoft.Json.JsonConvert.SerializeObject(data),
                MerchantId,
                ts,
                sign
            }, 1, IsProduct, methodConfig: MethodConfig, pid: PID);
            if (result.Code == 1)
            {
                JObject contentJO = JObject.Parse(result.Data.Response);
                parking = IsSuccess((int)contentJO["result"], (int)contentJO["success"]);
            }
            return parking;

        }

        #endregion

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
                // 订单建立
                var IsCreate = await ParkingOrder(int.Parse(order.FeeID), order.PlateNo, int.Parse(order.FeeAttachID), (int)order.OrderPrice);
                if (!IsCreate.Item1)
                {
                    err = string.Format("接口异常:{0}", "订单建立失败");
                    res.Code = 1100;
                    return res;
                }
                // 订单提交
                string payer = (order.OrderPrice > 0 && !string.IsNullOrWhiteSpace(order.FWSIdentity)) ? order.FWSIdentity : (order.UID > 0 ? order.UID.ToString() : (order.UUID));
                var IsCommit = await OrderCommit(IsCreate.Item2, payer, order.PayType);
                if (!IsCommit)
                {
                    err = string.Format("接口异常:{0}", "订单提交失败");
                    res.Code = 1100;
                    return res;
                }

                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    var data = new PayNotifyOrder()
                    {
                        orderid = IsCreate.Item2,
                        payer = payer,
                        paytime = order.PayTime.HasValue ? order.PayTime.Value.ToString("yyyyMMddHHmmss") : DateTime.Now.ToString("yyyyMMddHHmmss"),
                        amount = (int)order.OrderPrice
                    };
                    var ts = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now).ToString();
                    var sign = GetSign(ts, Newtonsoft.Json.JsonConvert.SerializeObject(data));
                    await Init("PayParkingFee");
                    var objData = new
                    {
                        orderid = IsCreate.Item2,
                        payer = payer,
                        paytime = order.PayTime.HasValue ? order.PayTime.Value.ToString("yyyyMMddHHmmss") : DateTime.Now.ToString("yyyyMMddHHmmss"),
                        amount = (int)order.OrderPrice,
                        appid = MerchantId,
                        time_stamp = ts,
                        sign = sign,
                    };
                    //result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                    //{
                    //    Newtonsoft.Json.JsonConvert.SerializeObject(data),
                    //    MerchantId,
                    //    ts,
                    //    sign
                    //}, 1, IsProduct, methodConfig: MethodConfig, config: Config, pid: PID);
                    result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                    {
                        Newtonsoft.Json.JsonConvert.SerializeObject(objData)
                    }, 1, IsProduct, methodConfig: MethodConfig, config: Config, pid: PID);
                    if (result.Code == 1)
                    {
                        if (!string.IsNullOrWhiteSpace(result.Data.Response) && result.Data.Response.ToUpper() == "SUCCESS")
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            JObject contentJO = JObject.Parse(result.Data.Response);
                            err = (string)contentJO["status"];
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

        #region 支付相关

        private async Task<Tuple<bool, string>> ParkingOrder(int parkingno, string plateNo, int parkno, int amount)
        {
            bool parking = false;
            string orderid = string.Empty;
            var data = new CreateOrder()
            {
                parkingno = parkingno,
                parkno = parkno,
                portno = 0,
                licensetag = plateNo,
                item = "停车费：" + ((double)amount / 100.0).ToString("0.##"),
                detail = "猫酷会员",
                amount = amount,
               
            };
            var ts = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now).ToString();
            var sign = GetSign(ts, Newtonsoft.Json.JsonConvert.SerializeObject(data));
            await Init("ParkingOrder");
            var result = await HttpRequestUtil.SendRequest(MallID, "ParkingOrder", new List<string>()
            {
                Newtonsoft.Json.JsonConvert.SerializeObject(data),
                MerchantId,
                ts,
                sign
            }, 1, IsProduct, methodConfig: MethodConfig, pid: PID);
            if (result.Code == 1)
            {
                JObject contentJO = JObject.Parse(result.Data.Response);
                if (IsSuccess((int)contentJO["result"], (int)contentJO["success"]))
                {
                    JObject dataRes = (JObject)contentJO["data"];
                    if (dataRes != null)
                    {
                        parking = true;
                        orderid = (string)dataRes["orderid"];
                    }
                }
            }
            return new Tuple<bool, string>(parking, orderid);

        }


        private async Task<bool> OrderCommit(string orderid, string payer, Park.Enum.PayType payType)
        {
            bool parking = false;
            string paypath = "maoku"; // 传固定值，对方对其他的支付方式会验证
            #region  支付方式

            //switch (payType)
            //{
            //    case Park.Enum.PayType.AliAppPay:
            //    case Park.Enum.PayType.AliWapPay:
            //    case Park.Enum.PayType.AliPay:
            //    case Park.Enum.PayType.AliPayWap:
            //    case Park.Enum.PayType.AliJsPay:
            //    case Park.Enum.PayType.AliNoSec:
            //    case Park.Enum.PayType.AliMinPay:
            //        paypath = "alipay";
            //        break;
            //    case Park.Enum.PayType.WeixinPay:
            //    case Park.Enum.PayType.WftWx:
            //    case Park.Enum.PayType.WxNoSec:
            //    case Park.Enum.PayType.WxMin:
            //    case Park.Enum.PayType.WxPointNoSec:
            //        paypath = "wxpay";
            //        break;
            //}
            #endregion
            var data = new CommitOrderModel()
            {
                paypath = paypath,
                payer = payer,
                orderid = orderid
            };
            var ts = TimeHelper.ConvertDateTimeToUnixTimeStamp(DateTime.Now).ToString();
            var sign = GetSign(ts, Newtonsoft.Json.JsonConvert.SerializeObject(data));
            await Init("OrderCommit");
            var result = await HttpRequestUtil.SendRequest(MallID, "OrderCommit", new List<string>()
            {
                Newtonsoft.Json.JsonConvert.SerializeObject(data),
                MerchantId,
                ts,
                sign
            }, 1, IsProduct, methodConfig: MethodConfig, pid: PID);
            if (result.Code == 1)
            {
                JObject contentJO = JObject.Parse(result.Data.Response);
                parking = IsSuccess((int)contentJO["result"], (int)contentJO["success"]);
            }
            return parking;

        }

        #endregion

        #endregion


        #region 辅助

        #region 实体
        private class ParkingGetModel
        {
            public string park { get; set; }

            public string licensetag { get; set; }

            public long parkingno { get; set; }
        }

        private class ShopDispenseModel
        {
            public int parkingno { get; set; }

            public string park { get; set; }

            public string shop { get; set; }

            public string deduct { get; set; }
        }

        private class CalcModel
        {
            public int parkno { get; set; }
            
            public string licensetag { get; set; }
        }

        private class CreateOrder
        {
            public int parkingno { get; set; }

            public int parkno { get; set; }

            public int portno { get; set; }

            public string licensetag { get; set; }

            public string item { get; set; }

            public string detail { get; set; }

            public int amount { get; set; }
        }


        private class CommitOrderModel
        {
            public string paypath { get; set; }

            public string payer { get; set; }

            public string orderid { get; set; }
        }

        private class PayNotifyOrder
        {
            public string orderid { get; set; }

            public int amount { get; set; }

            public string paytime { get; set; }

            public string payer { get; set; }
        }

        #endregion

        /// <summary>
        /// 结果
        /// </summary>
        /// <param name="reslult"></param>
        /// <param name="suc"></param>
        /// <param name="data"></param>
        /// <param name="needCheckData"></param>
        /// <returns></returns>
        private static bool IsSuccess(int reslult, int suc)
        {
            return reslult == ResultTag && suc == SuccessTag;
        }

        private static int GetParkingMunites(string desc)
        {
            ///已停：33天23小时31分钟
            int res = 0;
            try
            {
                if (!string.IsNullOrWhiteSpace(desc))
                {
                    desc = desc.Replace("已停：", "");
                    res = Date(desc);
                }
            }
            catch (Exception)
            {

                throw;
            }

            return res;
        }

        private static int Date(string total)
        {
            int hour = 0;
            int Minute = 0;


            if (total.Contains("天"))
            {
                string[] time = total.Split(new string[] { "天", "小时", "分钟" }, StringSplitOptions.RemoveEmptyEntries);
                if (time.Length == 3)
                {
                    hour = int.Parse(time[0]) * 24 + int.Parse(time[1]);
                    Minute = hour * 60 + int.Parse(time[2]);
                }
                else if (time.Length == 2)
                {
                    hour = int.Parse(time[0]) * 24;
                    Minute = hour * 60 + int.Parse(time[1]);
                }
            }
            else if (total.Contains("小时"))
            {
                string[] time = total.Split(new string[] { "小时", "分钟" }, StringSplitOptions.RemoveEmptyEntries);
                hour = int.Parse(time[0]);
                Minute = hour * 60;
                if (time.Length > 1)
                {
                    Minute = Minute + int.Parse(time[1]);
                }
            }
            else if (total.Contains("分钟"))
            {
                string[] time = total.Split(new string[] { "分钟" }, StringSplitOptions.RemoveEmptyEntries);
                Minute = int.Parse(time[0]);
            }
            return Minute;
        }

        #endregion
    }
}
