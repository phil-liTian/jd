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
    /// <summary>
    /// 九方停车缴费
    /// </summary>
    public class JiuFangParkService : BaseParkService
    {
        #region 构造函数 
        /// <summary>
        /// 九方停车 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public JiuFangParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        private readonly string JIUFANG_TOKEN = "JIUFANG_TOKEN";

        #region 查费 
        public override async Task<ResponseModel<ParkingFeeInfo>> GetParkingPaymentInfo(string plateNo, string barcode, string cardNo, string memberCardID = "", string memberCardNo = "", string memberMobile = "", int freeMinutes = 0, double freeAmount = 0, string couponId = "", string parkId = "-1")
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                StringBuilder st = new StringBuilder();
                st.AppendFormat("carnumber={0}", System.Web.HttpUtility.UrlEncode(plateNo));
                byte[] postBuf = Encoding.UTF8.GetBytes(st.ToString());
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string> { System.Web.HttpUtility.UrlEncode(plateNo) }, 1, IsProduct, postBuf: postBuf, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);

                    if (contentJO["code"].ToString() == "0")
                    {
                        var contentJOD = contentJO["data"];
                        res.Data = new ParkingFeeInfo()
                        {
                            EntryTime = DateTime.Parse((string)contentJOD["intime"]),//入场时间
                            ParkingMinutes = (int)((double)contentJOD["time"]),    // 停车时长（分钟）
                            ParkingTotalFee = (double)contentJOD["cost"], // 单位(分)                          
                            ParkingFee = (double)contentJOD["cost"], // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额
                        };


                    }
                    else
                    {
                        err = (string)contentJO["msg"];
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

        #region 获取token
        private async Task<ResponseModel<string>> GetToken(string name, string password, bool retry = false)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<string> res = new ResponseModel<string>();

            try
            {
                if (!retry)
                {
                    var cacheObj = await Cache.ParkLoginTokenCache.Instance.GetAsync(JIUFANG_TOKEN);
                    if (cacheObj != null)
                    {
                        res.Data = cacheObj.Token;
                        return res;
                    }
                }
                StringBuilder st = new StringBuilder();
                st.AppendFormat("name={0}", System.Web.HttpUtility.UrlEncode(name));
                st.AppendFormat("&password={0}", System.Web.HttpUtility.UrlEncode(password));
                byte[] postBuf = Encoding.UTF8.GetBytes(st.ToString());
                result = await HttpRequestUtil.SendRequest(MallID, "GetToken", new List<string>(), 1, IsProduct, postBuf: postBuf, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);

                    if (contentJO["code"].ToString() == "0")
                    {
                        string token = (string)contentJO["data"];
                        var cacheObj = new CacheEntity.ParkLoginToken_CE(MallID, JIUFANG_TOKEN, token);
                        await Cache.ParkLoginTokenCache.Instance.SetAsync(cacheObj, DateTimeOffset.Now.AddMinutes(30));
                        res.Data = token;
                    }
                    else
                    {
                        err = (string)contentJO["msg"];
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
            string sign = string.Empty;
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<bool> res = new ResponseModel<bool>();
            try
            {
                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;
                StringBuilder st = new StringBuilder();
                var token = await GetToken("jfmember", "jfmember");
                if (token.Code != 1)
                {
                    err = "获取token失败！";
                }
                else
                {
                    st.AppendFormat("token={0}", System.Web.HttpUtility.UrlEncode(token.Data));
                    st.AppendFormat("&carnumber={0}", System.Web.HttpUtility.UrlEncode(order.PlateNo));
                    st.AppendFormat("&fee={0}", order.ParkingFee);
                    st.AppendFormat("&member={0}", "mallcoo");
                    st.AppendFormat("&pointpay={0}", order.FreeAmount);
                    byte[] postBuf = Encoding.UTF8.GetBytes(st.ToString());

                    for (int i = -1; (i < retryCount) && !res.Data; i++)
                    {

                        if (order.ParkingFee > 0)
                        {
                            result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>(), 1, IsProduct, postBuf: postBuf, pid: PID);

                        }
                        else
                        {
                            result = new ResponseModel<ParkExternCall>();
                            result.Data = new ParkExternCall();
                            result.Data.Response = "{\"code\":\"0\",\"Introduction\":\"猫酷处理0元逻辑\"}";
                        }

                        if (result.Code == 1)
                        {
                            JObject contentJO = JObject.Parse(result.Data.Response);
                            if (contentJO["code"].ToString() == "0")
                            {
                                res.Data = true;
                                err = "";
                            }
                            else
                            {
                                err = (string)contentJO["msg"];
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
