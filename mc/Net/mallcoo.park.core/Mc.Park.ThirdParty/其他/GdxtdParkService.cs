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
    /// 张家口光大新天地 11678
    /// 这种方式如果改参数名称不需要改代码，加参数需要
    /// </summary>
    public class GdxtdParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 一代/二代车场云平台
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public GdxtdParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        private string Init(string pid, Dictionary<string, string> dataDict)
        {
            string encodePostData = UrlEncode(JsonConvert.SerializeObject(dataDict), Encoding.UTF8);
            //dataDict.Add("appKey", MerchantId);
            ParameterVerifier verifier = new ParameterVerifier
            {
                SignAnd = $"&key={ParkFeeEncryptKey}"
            };
            if (dataDict.ContainsKey("sign"))
                dataDict.Remove("sign");
            string sign = verifier.GetSign1(dataDict);
            //dataDict.Add("sign", sign.ToLower());
            //var content = verifier.GetFormContent(pars);
            //pars.Add("urldata", content);
            //pars.Add("formdata", encodePostData);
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
                var data = methodconfig.PostData.FormatJsonData(MerchantId, parkId, plateNo, "");
                var dataDict = JsonConvert.DeserializeObject<Dictionary<string, string>>(data);
                var sign = Init("", dataDict);

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo",
                    new List<string>() { MerchantId, parkId, plateNo, sign }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 200)
                    {
                        var dataJO = contentJO["data"];
                        if ((int)dataJO["orderStatus"] == 2)
                        {
                            err = "已支付，请尽快离场";
                        }
                        else
                        {
                            var parkingFeeInfo = new ParkingFeeInfo()
                            {
                                FeeId = (string)dataJO["serialNumber"],//停车场交易号      
                                EntryTime = DateTime.Parse((string)dataJO["beginDate"]),
                                ParkingMinutes = (int)dataJO["stayMins"],
                                ParkingTotalFee = ((double)dataJO["payCharge"]) * 100.0, // 单位(分)    因为total返回0                      
                                ParkingFee = ((double)dataJO["payCharge"]) * 100.0, // 单位(分)
                                FreeAmount = freeAmount, // 优惠总金额
                                PaidAmount = 0
                            };
                            res.Data = parkingFeeInfo;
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

                var data = methodconfig.PostData.FormatJsonData(MerchantId, order.ThirdParkCode, order.PlateNo, order.FeeID, "");
                var dataDict = JsonConvert.DeserializeObject<Dictionary<string, string>>(data);
                var sign = Init("", dataDict);

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            MerchantId,order.ThirdParkCode,order.PlateNo,order.FeeID,sign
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
        #endregion
    }
}


