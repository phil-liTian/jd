using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 供应商：爱停车， 支持二次缴费，费用字段更改
    /// 招商琴湖溪里(11996)
    /// </summary>
    public class AIParkServiceV1 : CommonParkServiceV3
    {
        #region 构造函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public AIParkServiceV1(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        #region 加密
        private string Init(SortedDictionary<string, object> dataDict)
        {
            dataDict.Add("Appkey", MerchantId);
            StringBuilder builder = new StringBuilder();
            foreach (var key in dataDict.Keys)
            {
                builder.AppendFormat("{0}{1}", key, dataDict[key]);
            }
            var paramStr = builder.ToString();
            var sign = EncryptHelper.StrToMd5All(paramStr + "." + ParkFeeEncryptKey).ToLower();
            dataDict.Add("Sign", sign);
            var json = JsonConvert.SerializeObject(dataDict);
            return json;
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
                var data = new SortedDictionary<string, object>();
                data.Add("ParkingLotId", parkId);
                data.Add("PlateNo", HttpUtility.UrlEncode(plateNo));
                data.Add("PlateColor", 1);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   Init(data)
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["Code"] == 1000 || (int)contentJO["Code"] == 1001)
                    {
                        var dataJO = contentJO["Data"];
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)dataJO["OrderNo"],//停车场交易号                        
                            EntryTime = DateTime.Parse((string)dataJO["InDate"]),
                            ParkingMinutes = (int)dataJO["ParkingTime"],    // 停车时长（分钟）
                            ParkingTotalFee = ((double)dataJO["OrderAmount"]).ConvertUnit(), // 单位(分)                          
                            ParkingFee = ((double)dataJO["PayableAmount"]).ConvertUnit(), // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额
                            FeeAttachID = (string)dataJO["TimeStamp"],
                            PaidAmount = ((double)dataJO["PaidAmount"] + (double)dataJO["DiscountAmount"]).ConvertUnit()
                        };
                    }
                    else
                    {
                        err = (string)contentJO["Msg"];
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
                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        var payDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        if (order.PayTime.HasValue && order.PayTime.Value != DateTime.Parse("0001-01-01 00:00:00"))
                        {
                            payDate = order.PayTime.Value.ToString("yyyy-MM-dd HH:mm:ss");
                        }
                        var data = new SortedDictionary<string, object>();
                        data.Add("OrderNo", order.FeeID);
                        data.Add("ThirdOrderNo", order.OrderNo);
                        data.Add("PaidAmount", order.OrderPrice.ConvertUnit('/'));
                        data.Add("DiscountAmount", ((double)order.TotalDiscount).ConvertUnit('/'));
                        data.Add("PayDate", payDate);
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           Init(data)
                        }, 1, IsProduct, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"Code\":\"1000\",\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);

                        if ((int)contentJO["Code"] == 1000)
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["Msg"];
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
