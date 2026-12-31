using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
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
    /// </summary>
    public class RuanJieParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public RuanJieParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        #region 加密
        private Tuple<string, Dictionary<string, string>> Init(Dictionary<string, string> data)
        {
            string secret = string.Empty;
            secret =  ParkFeeEncryptKey;

            ParameterVerifier verifier = new ParameterVerifier
            {
                SignAnd = secret
            };
            var signModel = verifier.GetSignWithSecretName(data, "key");

            var signMD5 = signModel.Item2.ToUpper();
            data.Add("sign", signMD5);
            return new Tuple<string, Dictionary<string, string>>(signModel.Item1, data);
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
                var data = new Dictionary<string, string>();
                data.Add("plate_number", plateNo);
                data.Add("parkno", parkId);

                var signRes = Init(data);
                var temp = signRes.Item2;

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
                        try
                        {
                            var fintime = (long)dataJO["fintime"];
                            EntryTime = TimeHelper.ConvertUnixTimeStampToDateTime(fintime.ToString());
                             
                        }
                        catch (Exception ex){
                        }
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)dataJO["fbusorderno"],//停车场交易号                         
                            EntryTime = EntryTime.HasValue ? EntryTime.Value : DateTime.Now,
                            ParkingMinutes = (int)dataJO["ftotalsecs"] / 60,    // 停车时长（分钟）
                            ParkingTotalFee = (double)dataJO["famount"], // 单位(分)                          
                            ParkingFee = (double)dataJO["famount"], // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额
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

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        var data = new Dictionary<string, string>();
                        data.Add("return_code", "SUCCESS");
                        data.Add("return_msg", "成功");
                        data.Add("plate_number", order.PlateNo); 
                        data.Add("parkno", order.ThirdParkCode); 
                        FeeAttachIDOBJ tempFeeAttach = Newtonsoft.Json.JsonConvert.DeserializeObject<FeeAttachIDOBJ>(order.FeeAttachID);
                        data.Add("fbusid", tempFeeAttach.fbusid);
                        data.Add("fintime", tempFeeAttach.fintime);
                        data.Add("fcustid", tempFeeAttach.fcustid);
                        data.Add("fparkid", tempFeeAttach.fparkid);
                        data.Add("ftotalsecs", tempFeeAttach.ftotalsecs);
                        data.Add("fpaytime", tempFeeAttach.fpaytime);
                        data.Add("famount", order.ParkingFee.ConvertUnit('/').ToString());
                        data.Add("payamount", order.OrderPrice.ConvertUnit('/').ToString());
                        data.Add("out_trade_no", order.OrderTradeNo);
                        
                        if(!string.IsNullOrWhiteSpace(order.PaymentPlatformTradeNo))
                        {
                            data.Add("transaction_id", order.PaymentPlatformTradeNo);
                        }
                        else
                        {
                            data.Add("transaction_id", "0");
                        }
                        if (order.TotalDiscount > 0 && order.DeductionDetails?.Count > 0)
                        {
                            var bonusDis = order.DeductionDetails.Where(x => x.OrderRecord == "4" || x.OrderRecord == "9");
                            if (bonusDis != null)
                            {
                                var bonusDisM = bonusDis.Sum(x => x.Amount);
                                data.Add("dedamtbyscore", ((double)bonusDisM).ConvertUnit('/').ToString());
                            }
                            else
                            {
                                data.Add("dedamtbyscore", "0");
                            }
                            var couponDis = order.DeductionDetails.Where(x => x.OrderRecord == "3");
                            if (couponDis != null)
                            {
                                var couponDisM = couponDis.Sum(x => x.Amount);
                                data.Add("dedamtbycard", ((double)couponDisM).ConvertUnit('/').ToString());
                            }
                            else
                            {
                                data.Add("dedamtbyscore", "0");
                            }
                        }
                        else
                        {
                            data.Add("dedamtbyscore", "0");
                            data.Add("dedamtbycard", "0");
                        }

                        var signRes = Init(data);
                        var temp = signRes.Item2;
                        temp.Add("fextdata", tempFeeAttach.fextdata);
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            Newtonsoft.Json.JsonConvert.SerializeObject(temp)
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
                        await Task.Delay(retryInterval* 1000);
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
        protected class FeeAttachIDOBJ
        {
            public string fbusid { get; set; }
            public string fintime { get; set; }
            public string fcustid { get; set; }
            public string fparkid { get; set; }
            public string ftotalsecs { get; set; }
            public string fpaytime { get; set; }
            public string fextdata { get; set; }
        }
        #endregion

    }
}
