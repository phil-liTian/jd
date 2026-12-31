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

    public class CsxhParkService : BaseParkService
    {
        #region 构造函数 
        /// <summary>
        /// 长沙旭辉MALL
        /// </summary>
        /// <param name="mid"></param>
        public CsxhParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion


        private class DeductionDetail_WS
        {
            /// <summary>
            /// 抵扣金额
            /// </summary>
            public double Amount { get; set; }

            /// <summary>
            /// 抵扣时长
            /// </summary>
            public int Minutes { get; set; }

            /// <summary>
            /// 抵扣类型
            /// </summary>
            public Mc.Park.Enum.DeductionType Type { get; set; }

            /// <summary>
            /// 抵扣标识 （积分为积分数，其他均为ID）
            /// </summary>
            public string Identify { get; set; }
        }



        public override async Task<ResponseModel<ParkingFeeInfo>> GetParkingPaymentInfo(string plateNo, string barcode, string cardNo, string memberCardID = "", string memberCardNo = "", string memberMobile = "", int freeMinutes = 0, double freeAmount = 0, string couponId = "", string parkId = "-1")
        {
            string sign = string.Empty;
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                StringBuilder st = new StringBuilder();
                st.AppendFormat("appKey={0}&", MerchantId);
                st.AppendFormat("freeAmount={0}&", freeAmount);
                st.AppendFormat("freeMinutes={0}&", freeMinutes);
                st.AppendFormat("parkNo={0}&", parkId);
                st.AppendFormat("plate={0}&", plateNo);
                st.AppendFormat("key={0}", ParkEncryptKey);
                sign = EncryptHelper.StrToMd5All(st.ToString());
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   MerchantId,
                   parkId,
                   plateNo,
                   freeMinutes.ToString(),
                   freeAmount.ToString(),
                   sign
                }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 200)
                    {
                        var contentJOD = contentJO["data"];
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJOD["serialNumber"],//停简单交易号                          
                            EntryTime = DateTime.Parse((string)contentJOD["beginDate"]),//入场时间
                            ParkingMinutes = (int)contentJOD["stayMins"],    // 停车时长（分钟）
                            ParkingTotalFee = (double)contentJOD["payCharge"] * 100, // 单位(分)                          
                            ParkingFee = (double)contentJOD["payCharge"] * 100, // 单位(分)
                            FreeAmount = (double)contentJOD["discountCharge"] * 100, // 优惠总金额
                            PaidAmount = 0, //  已经支付过的金额
                        };
                        //判断状态等于2的就是已经支付过的订单
                        if ((int)contentJOD["orderStatus"] == 2)
                        {
                            res.Data.ParkingFee = 0;
                        }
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



        /// <summary>
        /// 停车费支付接口
        /// </summary>
        /// <param name="order">车费订单</param>
        /// <returns></returns>
        public override async Task<ResponseModel<bool>> PayParkingFee(ParkFeeOrder order)
        {
            string sign = string.Empty;
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<bool> res = new ResponseModel<bool>();

            try
            {
                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                string payType = "0";//修改的是PayTypeDict
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                        payType = "1";
                        break;
                    case Park.Enum.PayType.UnionPayAllWay:
                    case Park.Enum.PayType.UnionPay:
                    case Park.Enum.PayType.UnionPayControl:
                        payType = "2";
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.UmsWxPay:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.WxMin:
                        payType = "3";
                        break;
                    case Park.Enum.PayType.Cash:
                        payType = "4";
                        break;
                }
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;



                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        //对象处理
                        var deduction = new List<DeductionDetail_WS>();
                        if (order.DeductionDetails != null && order.DeductionDetails.Count > 0)
                        {
                            foreach (var item in order.DeductionDetails)
                            {
                                DeductionDetail_WS model = new DeductionDetail_WS();
                                model.Identify = item.Identify;
                                model.Type = item.Type;
                                model.Minutes = item.Minutes;
                                model.Amount = item.Amount;
                                deduction.Add(model);
                            }
                        }

                        StringBuilder st = new StringBuilder();
                        st.AppendFormat("appKey={0}&", MerchantId);
                        st.AppendFormat("deductionDetails={0}&", Newtonsoft.Json.JsonConvert.SerializeObject(deduction).ToLower());
                        st.AppendFormat("parkNo={0}&", order.ThirdParkCode);
                        st.AppendFormat("plate={0}&", order.PlateNo);
                        st.AppendFormat("serialNumber={0}&", order.FeeID);
                        st.AppendFormat("key={0}", ParkFeeEncryptKey);
                        sign = EncryptHelper.StrToMd5All(st.ToString());

                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           MerchantId,
                           Newtonsoft.Json.JsonConvert.SerializeObject(deduction).ToLower(),
                           order.ThirdParkCode,
                           order.PlateNo,
                           order.FeeID,
                           sign
                        }, 1, IsProduct, pid: PID);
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





    }
}
