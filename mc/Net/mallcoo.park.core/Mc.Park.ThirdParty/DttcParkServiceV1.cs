using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 孝感吾悦 -  优惠只支持金额，我方计算
    /// </summary>
    public class DttcParkServiceV1 : BaseParkService
    {
        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        #region 构造函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public DttcParkServiceV1(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        //static readonly string key = "w5mfcw";
        //static readonly string secret = "xbsrui0plb3nwpod3n8yxlt1k6hqe1gt";

        public string Sign { get; private set; }
        public MethodConfig MethodConfig { get; private set; }

        private async Task SetHeader(string method, string token)
        {
            Config = await interfaceConfigRepo.GetAsync(x => x.MallID == MallID);
            MethodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));

            string appKey = string.Empty;
            string appSecret = string.Empty;
            //string url = string.Empty;
            //if (IsProduct)
            //{
            //appKey = Config.ProConfig.MerchantId;
            //    appSecret = Config.ProConfig.ParkFeeEncryptKey;
            //    url =  MethodConfig.RelativeUrl;
            //}
            //else
            //{
            //    appKey = Config.PreConfig.MerchantId;
          /*  appSecret = Config.PreConfig.ParkFeeEncryptKey*/;
            //    url = MethodConfig.RelativeUrl;
            //}
            //var httpMethod = "POST";
            //var accept = "*/*";//"text/html, application/xhtml+xml, */*";
            //var contentType = "application/json";
            //string datetime = DateTime.Now.ToString("r");

            //var contentMd5 = Convert.ToBase64String(Encoding.UTF8.GetBytes(EncryptHelper.StrToMd5All(postData)));
            //var contentMd51 = Convert.ToBase64String(Encoding.UTF8.GetBytes(StrToMd5ToUpper(postData)));
            //var httpHeaders = httpMethod + "\n"
            //+ accept + "\n"
            ////+ contentMd5 + "\n"
            //+ contentType + "\n";
            ////+ datetime + "\n";
            //var customHeaders = "x-ca-key" + ":" + appKey + "\n";
            //var signature = Convert.ToBase64String(Encoding.UTF8.GetBytes(GetHash256Sign(httpHeaders + customHeaders + url, appSecret)));

            string header = string.Format(MethodConfig.Headers, token);
            MethodConfig.Headers = header;
        }

        private async Task<ResponseModel<string>> LoginForToken()
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<string> res = new ResponseModel<string>();

            try
            {
                result = await HttpRequestUtil.SendRequest(MallID, "LoginForToken", new List<string> {
                    MerchantId,
                    ParkFeeEncryptKey
                }, 1, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    res.Data = (string)contentJO["access_token"];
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

        //public static string StrToMd5ToUpper(string s)
        //{
        //    System.Security.Cryptography.MD5 md5 = new System.Security.Cryptography.MD5CryptoServiceProvider();
        //    byte[] data = System.Text.Encoding.UTF8.GetBytes(s);//将字符编码为一个字节序列 
        //    byte[] md5data = md5.ComputeHash(data);//计算data字节数组的哈希值 
        //    md5.Clear();
        //    string str = "";
        //    for (int i = 0; i < md5data.Length; i++)
        //    {
        //        str += md5data[i].ToString("x").PadLeft(2, '0');
        //    }
        //    return str;
        //}

        ///// <summary>
        ///// HMAC-SHA256生成签名
        ///// </summary>
        ///// <param name="data"></param>
        ///// <returns></returns>
        //public string GetHash256Sign(string data, string secret)
        //{
        //    secret = secret ?? "";
        //    byte[] keyByte = Encoding.UTF8.GetBytes(secret);
        //    byte[] messageBytes = Encoding.UTF8.GetBytes(data);

        //    using (var hmacsha256 = new HMACSHA256(keyByte))
        //    {
        //        byte[] hashmessage = hmacsha256.ComputeHash(messageBytes);

        //        StringBuilder pwd = new StringBuilder();
        //        foreach (byte btStr in hashmessage) { pwd.AppendFormat("{0:X2}", btStr); }
        //        return pwd.ToString();
        //    }
        //}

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
                var token = await LoginForToken();
                await SetHeader("GetParkingPaymentInfo", token.Data);

                var pars = new Dictionary<string, string>();
                pars.Add("parkSyscode", parkId);
                pars.Add("plateNo", plateNo);
                pars.Add("freeAmount", freeAmount.ToString());
                pars.Add("freeMinutes", freeMinutes.ToString());
                var postdata = JsonConvert.SerializeObject(pars);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   postdata
                }, 1, IsProduct, Config, MethodConfig, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((string)contentJO["code"] == "0")
                    {
                        var dataJO = contentJO["data"];
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)dataJO["billSyscode"],//停车场交易号                          
                            EntryTime = DateTime.Parse((string)dataJO["enterTime"]),
                            ParkingMinutes = (int)dataJO["parkTime"],    // 停车时长（分钟）
                            ParkingTotalFee = ((double)dataJO["totalCost"]).ConvertUnit(), // 单位(分)                          
                            ParkingFee = ((double)dataJO["supposeCost"] + ((double)dataJO["deduceCost"])).ConvertUnit(), // 单位(分)
                            //FreeAmount = ((double)dataJO["deduceCost"]).ConvertUnit(), // 优惠总金额
                            FreeAmount = freeAmount, // 优惠总金额
                            PaidAmount = ((double)dataJO["paidCost"]).ConvertUnit(), // 已经支付过的金额
                        };
                    }
                    else
                    {
                        err = (string)contentJO["msg"];
                        if ((string)contentJO["code"] == "0x00072202")
                        {
                            err = $"车辆[{plateNo}]尚未入场，若确认已进场，可通知车场补录进场信息";
                        }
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
            //Init("PayParkingFee");
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<bool> res = new ResponseModel<bool>();

            try
            {
                var methodconfig = Config?.MethodConfigs.FirstOrDefault(x => x.Method == "PayParkingFee");
                int retryCount = methodconfig != null ? methodconfig.FailRetry : 0;
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        var token = await LoginForToken();
                        await SetHeader("PayParkingFee", token.Data);

                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           order.FeeID,
                           (order.OrderPrice/100.0).ToString()
                        }, 1, IsProduct, Config, MethodConfig, pid: PID);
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

                        if ((string)contentJO["code"] == "0")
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


        #region 车辆停放位置
        /// <summary>
        /// 车辆停放位置查询接口
        /// </summary>
        /// <param name="parkId"></param>
        /// <param name="plateNo"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public override async Task<ResponseModel<List<CarLocInfo>>> GetCarLocInfoList(string parkId, string plateNo, int pageIndex = 1, int pageSize = 15)
        {
            string err = string.Empty;
            
            plateNo = plateNo.Substring(1);
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<List<CarLocInfo>> res = new ResponseModel<List<CarLocInfo>>();
            try
            {
                var token = await LoginForToken();
                result=  await HttpRequestUtil.SendRequest(MallID, "GetCarLocInfoList", new List<string>{
                    token.Data,
                    "1",
                    "",
                    plateNo,
                    null,
                    null,
                    null,
                    pageIndex.ToString(),
                    pageSize.ToString()
                }, 0, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 0)
                    {
                        JArray array = (JArray)contentJO["data"]["list"];
                        if (array == null || array.Count == 0)
                            err = "无相关记录";
                        else
                        {
                            res.Data = new List<CarLocInfo>();
                            foreach (var pls in array)
                            {
                                res.Data.Add(new CarLocInfo()
                                {
                                    PlateNo = (string)pls["plateNo"],
                                    ParkID = int.Parse(parkId),
                                    ParkName = (string)pls["parkName"],
                                    SpaceNo = ((string)pls["spaceNo"]).Replace("#", "-"),//停车位编号
                                    FloorName = (string)pls["floorName"],//楼层名称
                                    CarImage = (string)pls["spacePicUri"],//车辆图片
                                    ParkingMinutes = (string)pls["parkingTime"],//已停放时长
                                });
                            }
                        }
                    }
                    else
                    {
                        err = (string)contentJO["errorMessage"];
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
    }
}
