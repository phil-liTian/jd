using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using StackExchange.Redis;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 供应商：上海软杰智能设备有限公司
    /// 18 号地 定制
    /// </summary>
    public class RuanJie18ParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public RuanJie18ParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        #region 加密
        //private Tuple<string, Dictionary<string, string>> Init(Dictionary<string, string> data)
        private Tuple<string, string> Init(Dictionary<string, string> data)
        {
            string secret = string.Empty;
            secret = ParkFeeEncryptKey;

            ParameterVerifier verifier = new ParameterVerifier
            {
                SignAnd = secret
            };
            var signModel = verifier.GetSignWithSecretName(data, "key");

            var signMD5 = signModel.Item2.ToUpper();
            //data.Add("sign", signMD5);
            //return new Tuple<string, Dictionary<string, string>>(signModel.Item1, data);
            return new Tuple<string, string>(signModel.Item1, signMD5);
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
                var dataParam = new Dictionary<string, object>();
                var data = new Dictionary<string, string>();
                data.Add("plate_number", plateNo);
                data.Add("parkno", parkId);
                dataParam.Add("plate_number", plateNo);
                dataParam.Add("parkno", parkId);
                List<fCouponList> couponList = new List<fCouponList>();
                if (freeAmount > 0 || freeMinutes > 0)
                {
                    if (freeAmount > 0)
                    {
                        couponList.Add(new fCouponList()
                        {
                            fBatchID = "21000",
                            fCouponType = "1",
                            fPayAmount = freeAmount.ConvertUnit('/').ToString(),
                            fPaySecs = "0",
                            fCouponValue = freeAmount.ConvertUnit('/').ToString(),
                            fCouponCode = Guid.NewGuid().ToString().Replace("-", ""),
                        });
                    }
                    if (freeMinutes > 0)
                    {
                        couponList.Add(new fCouponList()
                        {
                            fBatchID = "21000",
                            fCouponType = "2",
                            fPayAmount = "0",
                            fPaySecs = freeMinutes.ConvertUnit().ToString(),
                            fCouponValue = freeMinutes.ToString(),
                            fCouponCode = Guid.NewGuid().ToString().Replace("-", ""),
                        });
                    }
                    data.Add("fCouponList", JsonConvert.SerializeObject(couponList));
                    dataParam.Add("fCouponList", couponList);
                }

                var signRes = Init(data);
                dataParam.Add("sign", signRes.Item2);
                var temp = dataParam; //signRes.Item2;

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   Newtonsoft.Json.JsonConvert.SerializeObject(temp)
                }, 1, IsProduct, pid: PID, postData: signRes.Item1);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((string)contentJO["fstatus"] == "1")
                    {
                        var dataJO = contentJO;
                        DateTime? EntryTime = null;
                        double freeAmountVal = 0;
                        double totalAmountVal = 0;
                        try
                        {
                            var fintime = (long)dataJO["fintime"];
                            EntryTime = TimeHelper.ConvertUnixTimeStampToDateTime(fintime.ToString());

                            // "fextcoudata": "[{\"fBusOrderNo\":\"\",\"IsOnline\":false,\"fCouponCode\":\"b5d551e2a6874eaeb0c3c1dfe86cc830\",\"fBatchID\":\"21000\",\"fCouponValue\":\"60\",\"fCouponType\":\"2\",\"fPayAmount\":\"0\",\"fPaySecs\":\"3600\"}]"
                            // "fextcouparm": "{\"fOutTime\":\"0\",\"fDedSecs\":\"120\",\"fDedAmt\":\"2\",\"fTotalAmt\":\"4\",\"fTotalSecs\":\"11072\",\"nChnlID\":\"0\",\"nHasOne\":0}"
                            var fextcoudataStr = (string)dataJO["fextcouparm"];
                            if (!string.IsNullOrWhiteSpace(fextcoudataStr))
                            {
                                fCouparmCouponList itemDis = JsonConvert.DeserializeObject<fCouparmCouponList>(fextcoudataStr);
                                if (itemDis != null)
                                {
                                    //double fPayAmount = 0;
                                    double totalAmount = 0;
                                    //double.TryParse(itemDis.fDedAmt, out fPayAmount);
                                    double.TryParse(itemDis.fTotalAmt, out totalAmount);
                                    //freeAmountVal += fPayAmount.ConvertUnit('*');
                                    totalAmountVal += totalAmount.ConvertUnit('*');
                                }
                                //List<fCouparmCouponList> listDiscount = JsonConvert.DeserializeObject<List<fCouparmCouponList>>(fextcoudataStr);
                                //if (listDiscount?.Count > 0)
                                //{
                                //    for (int i = 0; i < listDiscount.Count; i++)
                                //    {
                                //        double fPayAmount = 0;
                                //        double totalAmount = 0;
                                //        var itemDis = listDiscount[i];
                                //        double.TryParse(itemDis.fDedAmt, out fPayAmount); 
                                //        double.TryParse(itemDis.fTotalAmt, out totalAmount);
                                //        freeAmountVal += fPayAmount.ConvertUnit('*');
                                //        totalAmountVal += totalAmount.ConvertUnit('*');
                                //    }
                                //}
                            }

                        }
                        catch (Exception ex)
                        {
                        }
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)dataJO["fbusorderno"],//停车场交易号                         
                            EntryTime = EntryTime.HasValue ? EntryTime.Value : DateTime.Now,
                            ParkingMinutes = (int)dataJO["ftotalsecs"] / 60,    // 停车时长（分钟）
                            ParkingTotalFee = totalAmountVal, // 单位(分)                          
                            ParkingFee = totalAmountVal, // 单位(分)
                            FreeAmount = totalAmountVal - (double)dataJO["famount"], // 优惠总金额
                            PaidAmount = 0,
                            FeeAttachID = Newtonsoft.Json.JsonConvert.SerializeObject(new
                            {
                                fbusid = (string)dataJO["fbusid"],
                                fintime = (string)dataJO["fintime"],
                                fpaytime = (string)dataJO["fpaytime"],
                                fcustid = (string)dataJO["fcustid"],
                                fparkid = (string)dataJO["fparkid"],
                                ftotalsecs = (string)dataJO["ftotalsecs"],
                                fextdata = (string)dataJO["fextdata"],
                                fextcouparm = (string)dataJO["fextcouparm"]
                            })
                        };
                    }
                    else if ((string)contentJO["fstatus"] == "-1")
                    {
                        err = "车辆无费用";
                    }
                    else
                    {
                        err = (string)contentJO["fresponsemessage"];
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
                string fpaytypeid = "0";
                string fpaytypename = "免费离场";
                #region 支付方式
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.AliMinPay:
                        fpaytypeid = "99520";
                        fpaytypename = "支付宝支付";
                        break;
                    case Park.Enum.PayType.UnionPayAllWay:
                    case Park.Enum.PayType.UnionPay:
                    case Park.Enum.PayType.UnionPayControl:
                        fpaytypeid = "99530";
                        fpaytypename = "银联支付";
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.UmsWxPay:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                    case Park.Enum.PayType.WxPointNoSec:
                        fpaytypeid = "99510";
                        fpaytypename = "微信服务商支付";
                        break;
                }
                #endregion
                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        var dataParam = new Dictionary<string, object>();
                        var data = new Dictionary<string, string>();
                        data.Add("return_code", "SUCCESS");
                        data.Add("return_msg", "成功");
                        data.Add("parkno", order.ThirdParkCode);
                        data.Add("plate_number", order.PlateNo);
                        FeeAttachIDOBJ tempFeeAttach = Newtonsoft.Json.JsonConvert.DeserializeObject<FeeAttachIDOBJ>(order.FeeAttachID);
                        data.Add("fbusid", tempFeeAttach.fbusid);
                        data.Add("fintime", tempFeeAttach.fintime);
                        data.Add("fcustid", tempFeeAttach.fcustid);
                        data.Add("fparkid", tempFeeAttach.fparkid);
                        data.Add("ftotalsecs", tempFeeAttach.ftotalsecs);
                        data.Add("fpaytime", tempFeeAttach.fpaytime);
                        data.Add("famount", order.ParkingFee.ConvertUnit('/').ToString());
                        data.Add("fdedtotamt", ((double)order.TotalDiscount).ConvertUnit('/').ToString());
                        data.Add("fpaytypeid", fpaytypeid);
                        data.Add("fpaytypename", fpaytypename);
                        data.Add("payamount", order.OrderPrice.ConvertUnit('/').ToString());
                        data.Add("fbusorderno", order.OrderTradeNo);

                        if (!string.IsNullOrWhiteSpace(order.PaymentPlatformTradeNo))
                        {
                            data.Add("transaction_id", order.PaymentPlatformTradeNo);
                        }
                        else
                        {
                            data.Add("transaction_id", "0");
                        }

                        #region dataParam
                        dataParam.Add("return_code", "SUCCESS");
                        dataParam.Add("return_msg", "成功");
                        dataParam.Add("parkno", order.ThirdParkCode);
                        dataParam.Add("plate_number", order.PlateNo);
                        dataParam.Add("fbusid", tempFeeAttach.fbusid);
                        dataParam.Add("fintime", tempFeeAttach.fintime);
                        dataParam.Add("fcustid", tempFeeAttach.fcustid);
                        dataParam.Add("fparkid", tempFeeAttach.fparkid);
                        dataParam.Add("ftotalsecs", tempFeeAttach.ftotalsecs);
                        dataParam.Add("fpaytime", tempFeeAttach.fpaytime);
                        dataParam.Add("famount", order.ParkingFee.ConvertUnit('/').ToString());
                        dataParam.Add("fdedtotamt", ((double)order.TotalDiscount).ConvertUnit('/').ToString());
                        dataParam.Add("fpaytypeid", fpaytypeid);
                        dataParam.Add("fpaytypename", fpaytypename);
                        dataParam.Add("payamount", order.OrderPrice.ConvertUnit('/').ToString());
                        dataParam.Add("fbusorderno", order.OrderTradeNo);

                        if (!string.IsNullOrWhiteSpace(order.PaymentPlatformTradeNo))
                        {
                            dataParam.Add("transaction_id", order.PaymentPlatformTradeNo);
                        }
                        else
                        {
                            dataParam.Add("transaction_id", "0");
                        }

                        #endregion

                        var signRes = Init(data);
                        var temp = signRes.Item2;
                        dataParam.Add("fextcouparm", tempFeeAttach.fextcouparm);
                        dataParam.Add("fextdata", tempFeeAttach.fextdata);
                        // 优惠券明细
                        var list = GetCommonDetails(order);
                        //if (list?.Count > 0)
                        {
                            dataParam.Add("fextcoudata", Newtonsoft.Json.JsonConvert.SerializeObject(list));
                        }
                        dataParam.Add("sign", temp);

                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            Newtonsoft.Json.JsonConvert.SerializeObject(dataParam)
                        }, 1, IsProduct, pid: PID, postData: signRes.Item1);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"return_code\":\"SUCCESS\",\"return_msg\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);

                        if ((string)contentJO["return_code"] == "SUCCESS")
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["return_msg"];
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

        #region

        private string prefix = "MC-";

        private List<fCouponList> GetCommonDetails(ParkFeeOrder order)
        {
            List<fCouponList> couponList = new List<fCouponList>();

            if (order.DeductionDetails?.Count > 0)
            {
                // 积分 3，9
                var listBonus = order.DeductionDetails.Where(x => x.OrderRecord == "3" || x.OrderRecord == "9").ToList();
                if (listBonus?.Count > 0)
                {
                    var listBonus_Amount = listBonus.Where(x => x.Amount > 0).ToList();
                    if (listBonus_Amount?.Count > 0)
                    {
                        couponList.Add(new fCouponList()
                        {
                            fBatchID = "23000",
                            fCouponType = "1",
                            fPayAmount = ((double)listBonus_Amount.Sum(x => x.Amount)).ConvertUnit('/').ToString(),
                            fPaySecs = "0",
                            fCouponValue = ((double)listBonus_Amount.Sum(x => x.Amount)).ConvertUnit('/').ToString(),
                            fCouponCode = prefix + Guid.NewGuid().ToString().Replace("-", ""),
                        });
                    }
                    var listBonus_Munite = listBonus.Where(x => x.Minutes > 0).ToList();
                    if (listBonus_Munite?.Count > 0)
                    {
                        couponList.Add(new fCouponList()
                        {
                            fBatchID = "23000",
                            fCouponType = "2",
                            fPayAmount = "0",
                            fPaySecs = listBonus_Munite.Sum(x => x.Minutes).ConvertUnit().ToString(),
                            fCouponValue = listBonus_Munite.Sum(x => x.Minutes).ToString(),
                            fCouponCode = prefix + Guid.NewGuid().ToString().Replace("-", ""),
                        });
                    }
                }

                // 券 4
                var listCoupon = order.DeductionDetails.Where(x => x.OrderRecord == "4").ToList();
                if (listCoupon?.Count > 0)
                {
                    var listCoupon_Amount = listCoupon.Where(x => x.Amount > 0).ToList();
                    if (listCoupon_Amount?.Count > 0)
                    {
                        couponList.Add(new fCouponList()
                        {
                            fBatchID = "21000",
                            fCouponType = "1",
                            fPayAmount = ((double)listCoupon_Amount.Sum(x => x.Amount)).ConvertUnit('/').ToString(),
                            fPaySecs = "0",
                            fCouponValue = ((double)listCoupon_Amount.Sum(x => x.Amount)).ConvertUnit('/').ToString(),
                            fCouponCode = prefix + Guid.NewGuid().ToString().Replace("-", ""),
                        });
                    }
                    var listCoupon_Munite = listCoupon.Where(x => x.Minutes > 0).ToList();
                    if (listCoupon_Munite?.Count > 0)
                    {
                        couponList.Add(new fCouponList()
                        {
                            fBatchID = "21000",
                            fCouponType = "2",
                            fPayAmount = "0",
                            fPaySecs = listCoupon_Munite.Sum(x => x.Minutes).ConvertUnit().ToString(),
                            fCouponValue = listCoupon_Munite.Sum(x => x.Minutes).ToString(),
                            fCouponCode = prefix + Guid.NewGuid().ToString().Replace("-", ""),
                        });
                    }
                }

                // 其他 都算  会员权益
                var listOther = order.DeductionDetails.Where(x => !(x.OrderRecord == "3" || x.OrderRecord == "9" || x.OrderRecord == "4")).ToList();
                if (listOther?.Count > 0)
                {
                    var listOther_Amount = listOther.Where(x => x.Amount > 0).ToList();
                    if (listOther_Amount?.Count > 0)
                    {
                        couponList.Add(new fCouponList()
                        {
                            fBatchID = "22000",
                            fCouponType = "1",
                            fPayAmount = ((double)listOther_Amount.Sum(x => x.Amount)).ConvertUnit('/').ToString(),
                            fPaySecs = "0",
                            fCouponValue = ((double)listOther_Amount.Sum(x => x.Amount)).ConvertUnit('/').ToString(),
                            fCouponCode = prefix + Guid.NewGuid().ToString().Replace("-", ""),
                        });
                    }
                    var listOther_Munite = listOther.Where(x => x.Minutes > 0).ToList();
                    if (listOther_Munite?.Count > 0)
                    {
                        couponList.Add(new fCouponList()
                        {
                            fBatchID = "22000",
                            fCouponType = "2",
                            fPayAmount = "0",
                            fPaySecs = listOther_Munite.Sum(x => x.Minutes).ConvertUnit().ToString(),
                            fCouponValue = listOther_Munite.Sum(x => x.Minutes).ToString(),
                            fCouponCode = prefix + Guid.NewGuid().ToString().Replace("-", ""),
                        });
                    }
                }
            }
            return couponList;
        }

        #region 取特定字段的值，设定特定字段的值 利用反射实现
        /// <summary>
        /// 获取类中的属性值
        /// </summary>
        /// <param name="FieldName"></param>
        /// <param name="obj"></param>
        /// <returns></returns>
        internal static string GetModelValue(string FieldName, object obj)
        {
            try
            {
                Type Ts = obj.GetType();
                object o = Ts.GetProperty(FieldName).GetValue(obj, null);
                string Value = Convert.ToString(o);
                if (string.IsNullOrEmpty(Value)) return null;
                return Value;
            }
            catch
            {
                return null;
            }
        }

        #endregion

        protected class FeeAttachIDOBJ
        {
            public string fbusid { get; set; }
            public string fintime { get; set; }
            public string fcustid { get; set; }
            public string fparkid { get; set; }
            public string ftotalsecs { get; set; }
            public string fpaytime { get; set; }
            public string fextdata { get; set; }
            public string fextcouparm { get; set; }
        }

        protected class fCouponList
        {
            public string fBatchID { get; set; }
            public string fCouponType { get; set; }
            public string fPayAmount { get; set; }
            public string fPaySecs { get; set; }
            public string fCouponValue { get; set; }
            public string fCouponCode { get; set; }
        }

        protected class fCouparmCouponList
        {
            public string fOutTime { get; set; }
            public string fDedSecs { get; set; }
            public string fDedAmt { get; set; }
            public string fTotalAmt { get; set; }
            public string fTotalSecs { get; set; }
        }


        #endregion

    }
}