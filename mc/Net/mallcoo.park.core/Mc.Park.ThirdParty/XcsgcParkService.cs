using Mc.Park.Enum;
using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 南京新城市广场 测试|10579  正式|10580
    /// </summary>
    public class XcsgcParkService : BaseParkService
    {
        static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        #region 构造函数
        /// <summary>
        /// 南京新城市广场
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public XcsgcParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {
        }
        #endregion

        //private static long MallID_V1 = 195;
        public long MallID_V1 { get { return IsProduct ? 10580 : 195; } }//195;

        private static string Session = "";

        public void LoadSession()
        {
            if (string.IsNullOrWhiteSpace(Session))
            {
                GetParkSession();
            }
        }

        /// <summary>
        /// 握手接口
        /// </summary>
        /// <returns></returns>
        public void GetParkSession()
        {
            try
            {
                var result = MallID_V1.Request("GetParkSession", new List<string>()
                {
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                });
                if (result.IsSuccess)
                {
                    JObject jinfo = JObject.Parse(result.Response);
                    if (jinfo["SessionID"] != null)
                    {
                        Session = jinfo["SessionID"].ToString();
                    }
                }
                else
                {
                    throw new Exception(result.Response.GetXmlString("Description"));
                }
            }
            catch (Exception ex)
            {
                throw new Exception("系统异常");
            }
        }

        //支付方式
        public static Dictionary<PayType, int> PaytypeDict = new Dictionary<PayType, int>() {
            {PayType.MemberPointFst,1},
            {PayType.PreCardFst,2},
            {PayType.WeixinPay,3},
            {PayType.AliPay,1},
            {PayType.AliPayWap,1},
            {PayType.MpPay,3}
        };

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
                //var dataDict = new Dictionary<string, string>();
                //dataDict.Add("parkcode", parkId);
                //dataDict.Add("platenum", plateNo);
                ////dataDict.Add("cardid", memberCardID);
                ////dataDict.Add("ticketno", barcode);
                ////var pars = GeneratePars(dataDict);

                //Init("GetParkingPaymentInfo", dataDict);
                LoadSession();
                var ret = Retry_GetFee(MallID_V1.Request("GetParkingFee", new List<string>()
                {
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    plateNo,
                    memberCardID,
                    "",//偏好支付类型(1:积分优先，2：储值优先，3：第三方支付，4：会员默认偏好)
                    DateTime.Now.ToString(),
                    Session
                }));

                if (!string.IsNullOrEmpty(ret.Response))
                {
                    JObject contentJO = JObject.Parse(ret.Response);
                    if ((string)contentJO["RespCode"] == "0000")
                    {
                        var dataJO = contentJO["data"];
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["feeId"],//停车场交易号      
                            EntryTime = DateTime.Parse((string)contentJO["entryTime"]),
                            ParkingMinutes = ((int)contentJO["elapsedTime"]),    // 停车时长（分钟）
                            ParkingTotalFee = ((double)contentJO["totalAmount"]), // 单位(分)                          
                            ParkingFee = ((double)contentJO["threePayAmt"]), // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额
                                                     //PaidAmount = ((double)contentJO[""]), // 已经支付过的金额
                            NeedUsedBonus = ((double)contentJO["bonus"])
                        };
                    }
                    else
                    {
                        err = (string)contentJO["RespDesc"];
                    }
                }
                else
                {
                    err = string.IsNullOrWhiteSpace(ret.ExceptionMessage) ? "系统异常" : ret.ExceptionMessage;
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

                string pt = "3";
                if (PaytypeDict.ContainsKey(order.PayType))
                {
                    pt = PaytypeDict[order.PayType].ToString();
                    //积分或者储值优先支付 需要先扣积分或者储值卡余额
                    if (order.PayType.Equals("MemberPointFst") || order.PayType.Equals("PreCardFst"))
                    {
                        //GetParkPayConfirm(order, vipcode, out err);

                        //扣除积分或储值卡接口调用失败直接终止缴费
                        if (!string.IsNullOrWhiteSpace(err))
                        {
                            throw new Exception(err);
                        }

                        pt = "2";
                    }
                }
                //add by wulefu 2018-08-09 当实付金额为0元时，pt="0"
                if (order != null && order.OrderPrice == 0)
                {
                    pt = "0";
                }

                LoadSession();

                //对象处理
                var deduction = new List<DeductionDetail_WS>();
                if (order.DeductionDetails != null && order.DeductionDetails.Count > 0)
                {
                    foreach (var item in order.DeductionDetails)
                    {
                        DeductionDetail_WS model = new DeductionDetail_WS();
                        model.Amount = item.Amount;
                        model.Identify = item.Identify;
                        model.Minutes = item.Minutes;
                        model.Type = item.Type;
                        deduction.Add(model);
                    }
                }

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    HttpReturn ret = null;

                    if (order.ParkingFee > 0)
                    {
                        ret = Retry(MallID_V1.Request("ParkPay", new List<string>()
                        {
                            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            order.PlateNo,
                            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            (order.ParkingFee-order.FreeAmount<0?0:order.ParkingFee-order.FreeAmount).ToString(),
                            (order.FreeAmount).ToString(),
                            //order.Bonus.ToString(), 
                            order.FeeID,
                            pt,
                            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),//DateTime.Now.AddMinutes(order.DelayTime).ToString("yyyy-MM-dd HH:mm:ss"),
                            Session,
                            Newtonsoft.Json.JsonConvert.SerializeObject(deduction)
                        }));
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"resCode\":\"0\",\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (!string.IsNullOrEmpty(ret.Response))
                    {
                        JObject contentJO = JObject.Parse(ret.Response);
                        if ((string)contentJO["RespCode"] == "0000")
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["RespDesc"];
                        }
                    }
                    else
                    {
                        err = string.IsNullOrWhiteSpace(ret.ExceptionMessage) ? "系统异常" : ret.ExceptionMessage;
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

        bool IsTimeout(HttpReturn ret)
        {
            if (ret.StatusCode == 406)
            {
                return true;
            }
            return false;
        }

        HttpReturn Retry(HttpReturn ret)
        {
            if (IsTimeout(ret))
            {
                GetParkSession();
                ret.RequestObjs[ret.RequestObjs.Count - 2] = Session;
                ret = MallID_V1.Request(ret.Method, ret.RequestObjs);
            }
            return ret;
        }


        HttpReturn Retry_GetFee(HttpReturn ret)
        {
            if (IsTimeout(ret))
            {
                GetParkSession();
                ret.RequestObjs[ret.RequestObjs.Count - 1] = Session;
                ret = MallID_V1.Request(ret.Method, ret.RequestObjs);
            }
            return ret;
        }
    }
}
