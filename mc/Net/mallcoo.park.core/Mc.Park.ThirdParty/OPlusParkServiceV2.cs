using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using MongoDB.Driver;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    public class OPlusParkServiceV2 : BaseParkService
    {
        #region 构造函数
        public static ParkFeeOrderTempRepo parkFeeOrderRepo = RepositoryContainer.Resolve<ParkFeeOrderTempRepo>();
        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();
        /// <summary>
        /// 测试mallid 11746   
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        /// <param name="pid"></param>
        public OPlusParkServiceV2(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        public class Test
        {
            public Test() { }

            public string parkingId { get; set; }
            public string fee { get; set; }
            public string plateNo { get; set; }
            public string comeFrom { get; set; }
        }

        private Byte[] convertFrom(string strTemp)
        {
            try
            {
                if (Convert.ToBoolean(strTemp.Length & 1))//数字的二进制码最后1位是1则为奇数 
                {
                    strTemp = "0" + strTemp;//数位为奇数时前面补0 
                }
                Byte[] aryTemp = new Byte[strTemp.Length / 2];
                for (int i = 0; i < (strTemp.Length / 2); i++)
                {
                    aryTemp[i] = (Byte)(((strTemp[i * 2] - '0') << 4) | (strTemp[i * 2 + 1] - '0'));
                }
                return aryTemp;//高位在前 
            }
            catch
            { return null; }
        }

        private string Init(SortedDictionary<string, object> dataDict)
        {
            var config = IsProduct ? Config.ProConfig : Config.PreConfig;
            StringBuilder builder = new StringBuilder();
            foreach (var key in dataDict.Keys)
            {
                //字段定义未传递时，不涉及加密,字段值为空字符串需要加密
                if (dataDict[key] != null)
                {
                    if (key == "freeAmount"&& dataDict[key].ToString().IndexOf(".")==-1)
                    {

                        builder.AppendFormat("{0}={1}&", key, dataDict[key]+".0");
                    }
                    else
                    {
                        builder.AppendFormat("{0}={1}&", key, dataDict[key]);
                    }
                }
            }
            var arrString = builder.ToString().TrimEnd('&');
            var pubilcKey = EncryptHelper.RSAPublicKeyJava2DotNet(config.ParkFeeEncryptKey);
            var arrStringSign = EncryptHelper.RsAEncryptReturnBCD(pubilcKey, arrString);
            arrString = $"data={arrStringSign}&" + arrString;
            return arrString;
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
                //只支持金额优惠,由我方自行计算
                var dataDict = new SortedDictionary<string, object>
                {
                    { "parkingId", parkId},
                    { "plateNo", plateNo }
                };
                var bodyjson = Init(dataDict);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>
                {
                    bodyjson
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJo = JObject.Parse(result.Data.Response);
                    if (contentJo["code"].ToString().ToUpper() == "000")
                    {
                        var dataJo = contentJo["data"];
                        var parkingId = (string)dataJo["parkingId"];
                        if (parkingId != parkId)
                        {
                            err = "当前车场未查询到费用";
                            return res;
                        }
                        string offlineDeduction = string.Empty;
                        if ((double)dataJo["discountMoney"] > 0)
                        {
                            offlineDeduction = $"线下优惠：{(double)dataJo["discountMoney"]}元";
                        }
                        var parkingFeeInfo = new ParkingFeeInfo
                        {
                            FeeId = (string)dataJo["orderID"]+"$"+(string)dataJo["floor"],//停车场交易号      
                            EntryTime = DateTime.Parse((string)dataJo["startDate"]),
                            ParkingMinutes = (int)(DateTime.Parse((string)dataJo["endDate"]) - DateTime.Parse((string)dataJo["startDate"])).TotalMinutes,
                            ParkingTotalFee = (double)dataJo["receivableMoney"] *100,//实付金额                      
                            ParkingFee = (double)dataJo["receivableMoney"] *100,//实付金额
                            FreeAmount = (double)dataJo["discountMoney"] * 100 + freeAmount, // 优惠由我方计算，discountMoney可能存在线下优惠                         
                            OfflineDeduction = offlineDeduction, //线下优惠描述
                            PaidAmount = 0,
                            FeeAttachID=JsonConvert.SerializeObject(new {
                                endDate= (string)dataJo["endDate"],
                                startDate=(string)dataJo["startDate"]
                            })
                            
                        };
                        res.Data = parkingFeeInfo;
                    }
                    else
                    {
                        err = (string)contentJo["describe"];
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
            /*
             */
        }
        #endregion

        #region 支付停车费

        private Tuple<string, string> InitPay(SortedDictionary<string, object> dataDict)
        {
            var config = IsProduct ? Config.ProConfig : Config.PreConfig;
            StringBuilder builder = new StringBuilder();
            foreach (var key in dataDict.Keys)
            {
                //字段定义未传递时，不涉及加密,字段值为空字符串需要加密
                if (dataDict[key] != null)
                {
                    if (key == "freeAmount" && dataDict[key].ToString().IndexOf(".") == -1)
                    {

                        builder.AppendFormat("{0}={1}&", key, dataDict[key] + ".0");
                    }
                    else
                    {
                        builder.AppendFormat("{0}={1}&", key, dataDict[key]);
                    }
                }
            }
            var arrString = builder.ToString().TrimEnd('&');
            var pubilcKey = EncryptHelper.RSAPublicKeyJava2DotNet(config.ParkFeeEncryptKey);
            var arrStringSign = EncryptHelper.RsAEncryptReturnBCD(pubilcKey, config.MerchantId);
            var json = JsonConvert.SerializeObject(dataDict);
            return new Tuple<string, string>($"data={arrStringSign}&{arrString}", json);
        }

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
                int retryCount = methodconfig?.FailRetry ?? 0;
                int retryInterval = methodconfig != null && methodconfig.RetryInterval > 1 ? methodconfig.RetryInterval : 1;
                var header= new Regex(@"(?<=<pro>)(.*?)(?=</pro>)", RegexOptions.IgnoreCase).Matches(methodconfig.Headers)[0];            
                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0) 
                    {
                        var freeAmount = Math.Min(GetFreeAmoutOnOrderDetail(order), order.ParkingFee);
                        var discountMoney = (order.ParkingFee - order.OrderPrice) - freeAmount;
                        JObject getParkFeeReturn = JObject.Parse(order.FeeAttachID);
                         
                        var orderId = order.FeeID.Split('$')[0];                  
                        var dataDict = new SortedDictionary<string, object>
                        {
                            {"orderId", orderId},
                            {"parkingId", order.ThirdParkCode},
                             {"openId", order.OpenId??Guid.NewGuid().ToString().Replace("-","")},
                            { "businessOrderId",order.OrderTradeNo},
                            { "comeFrom","3"},
                            { "plate",order.PlateNo},
                            { "fee",(order.ParkingFee/100).ToString("f2")},
                            { "payStatus","1"},
                            {"discountMoney",(discountMoney/100).ToString("f2")},
                            {"freeAmount",(freeAmount/100).ToString("f2")},
                            { "settleAccount",header.Value.Split(':')[1]},
                            {"payId", order.PaymentPlatformTradeNo??""},
                            {"startDate",(string)getParkFeeReturn["startDate"]},
                            {"endDate", (string)getParkFeeReturn["endDate"]},
                            {"payDate", order.PayTime?.ToString("yyyy-MM-dd HH:mm:ss")??DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}
                        };
                        var postData = InitPay(dataDict);
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            postData.Item1
                        }, 1, IsProduct, pid: PID);
                        Task.Run(()=> {
                            Task.Delay(5000);
                            parkFeeOrderRepo.FindOneAndUpdateAsync(n => n.OrderTradeNo == order.OrderTradeNo, m => m.Set(p => p.FeeID, orderId).Set(p => p.UpdateTime, DateTime.Now)).GetAwaiter().GetResult();
                            
                        });
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"code\":\"000\",\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);
                        if (contentJO["code"].ToString() == "000")
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["describe"];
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
                err = $"接口异常:{ex.Message}";
            }
            finally
            {
                HandleRes(err, res, result);
            }
            return res;
        }
        #endregion

        #region 获取订单优惠

        private double GetFreeAmoutOnOrderDetail(ParkFeeOrder order)
        {
            double freeAmount = 0;
            for (int i = 1; i < 21; i++)
            {
                if (i <= 10)
                {
                    freeAmount += GetModelValue($"StandardFeeAmountOffest{i}", order);
                }
                else
                {
                    freeAmount += GetModelValue($"CustomFeeAmountOffest{i}", order);
                }
            }
            return freeAmount;
        }

        #region 取特定字段的值，设定特定字段的值 利用反射实现
        /// <summary>
        /// 获取类中的属性值
        /// </summary>
        /// <param name="FieldName"></param>
        /// <param name="obj"></param>
        /// <returns></returns>
        internal static double GetModelValue(string FieldName, object obj)
        {
            try
            {
                Type Ts = obj.GetType();
                object o = Ts.GetProperty(FieldName).GetValue(obj, null);
                string Value = Convert.ToString(o);
                if (string.IsNullOrEmpty(Value)) return 0;
                double res = 0;
                double.TryParse(Value, out res);
                return res;
            }
            catch
            {
                return 0;
            }
        }
        
        #endregion

        #endregion
    }
}
