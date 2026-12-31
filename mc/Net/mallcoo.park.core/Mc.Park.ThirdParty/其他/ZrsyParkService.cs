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
using System.Web;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 莆田正荣商业 11450
    /// 这种方式如果改参数名称不需要改代码，加参数需要
    /// </summary>
    public class ZrsyParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 车场系统供应商名称：福建照付通物联网科技有限责任公司
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public ZrsyParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        private string Init(string pid, Dictionary<string, string> dataDict)
        {
            //string encodePostData = UrlEncode(JsonConvert.SerializeObject(dataDict), Encoding.UTF8);
            ParameterVerifier verifier = new ParameterVerifier
            {
                SignAnd = $"&key={ParkFeeEncryptKey}"
            };
            if (dataDict.ContainsKey("sign"))
                dataDict.Remove("sign");
            string sign = verifier.GetSign1(dataDict);
            return sign.ToLower();
        }

        private string UrlEncode(string temp, Encoding encoding)
        {
            StringBuilder stringBuilder = new StringBuilder();
            for (int i = 0; i < temp.Length; i++)
            {
                string t = temp[i].ToString();
                string k = HttpUtility.UrlEncode(t, encoding);
                if (t == k)
                {
                    stringBuilder.Append(t);
                }
                else
                {
                    stringBuilder.Append(k.ToUpper());
                }
            }
            return stringBuilder.ToString();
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
                var methodconfig = Config.MethodConfigs.FirstOrDefault(x => x.Method == "GetParkingPaymentInfo");
                var data = string.Format(methodconfig.PostData.Substring(0, methodconfig.PostData.IndexOf("&sign=")), parkId, plateNo, "");
                var sign = EncryptHelper.StrToMd5All($"{data}&key={ParkFeeEncryptKey}");

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo",
                    new List<string>() { parkId, plateNo, sign }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["return_code"] == 0)
                    {
                        var parkingFeeInfo = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["bill_no"],//停车场交易号      
                            EntryTime = DateTime.Parse((string)contentJO["start_time"]),
                            ParkingMinutes = (int)(DateTime.Now - DateTime.Parse((string)contentJO["start_time"])).TotalMinutes,
                            ParkingTotalFee = ((double)contentJO["bill_at"]), // 单位(分)    因为total返回0                      
                            ParkingFee = ((double)contentJO["bill_at"]), // 单位(分)
                            FreeAmount = freeAmount, // 优惠总金额
                            PaidAmount = 0
                        };
                        res.Data = parkingFeeInfo;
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
            /*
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
                var methodconfig = Config?.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                var now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                var data = string.Format(methodconfig.PostData.Substring(0, methodconfig.PostData.IndexOf("&sign=")), order.FeeID, order.FreeAmount.ToString(), now, order.ParkingFee.ToString(), "");//按字母顺序
                var sign = EncryptHelper.StrToMd5All($"{data}&key={ParkFeeEncryptKey}");

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            order.FeeID,order.FreeAmount.ToString(),now,order.ParkingFee.ToString(),sign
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
                        if ((int)contentJO["return_code"] == 0)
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



