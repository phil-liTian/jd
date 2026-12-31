using Mc.ClientUser.Service.ContractModel;
using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    public class BjZdParkService : BaseParkService
    {

        #region 构造函数
        /// <summary>
        /// 北京正大中心 11963
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public BjZdParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        private async Task<Tuple<string, MethodConfig>> Init(string method, Dictionary<string, string> dataDict)
        {
            var methodConfig = Config.MethodConfigs.Find(x => x.Method.Equals(method, StringComparison.CurrentCultureIgnoreCase));
            string secret = ParkFeeEncryptKey;
            string iv = Token;
            var json = JsonConvert.SerializeObject(dataDict);
            var body = AESEncrypt(json, secret, iv);
            string sign = EncryptHelper.StrToMd5All(string.Format("{0}&{1}", body, secret));

            string headsTemp = methodConfig.Headers.Replace("{a}", sign.ToLower());
            methodConfig.Headers = headsTemp;

            return new Tuple<string, MethodConfig>(body, methodConfig);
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

                var dataDict = new Dictionary<string, string>();
                dataDict.Add("parkId", parkId);
                dataDict.Add("plateNo", plateNo);
                dataDict.Add("barcode", barcode ?? "");
                dataDict.Add("freeMinutes", freeMinutes.ToString());
                dataDict.Add("freeAmount", freeAmount.ToString());

                var data = await Init("GetParkingPaymentInfo", dataDict);
                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                   data.Item1
                }, 1, IsProduct, pid: PID, methodConfig: data.Item2, postData: JsonConvert.SerializeObject(dataDict));

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resCode"] == 0)
                    {
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)contentJO["feeId"],//停车场交易号                          
                            EntryTime = DateTime.Parse((string)contentJO["entryTime"]),
                            ParkingMinutes = (int)contentJO["parkingMinutes"],    // 停车时长（分钟）
                            ParkingTotalFee = (double)contentJO["totalAmount"], // 单位(分)                          
                            ParkingFee = (double)contentJO["unPayAmount"], // 单位(分)
                            FreeAmount = (double)contentJO["deductionAmount"], // 优惠总金额
                            PaidAmount = (double)contentJO["paidAmount"], // 已经支付过的金额
                            FeeAttachID = (string)contentJO["dzfpid"],//用于电子发票id
                        };
                    }
                    else
                    {
                        err = (string)contentJO["resMsg"];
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
                string payType = "0";//修改的是PayTypeDict
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.AliNoSec:
                        payType = "1";
                        break;
                    case Park.Enum.PayType.UnionPayAllWay:
                    case Park.Enum.PayType.UnionPay:
                    case Park.Enum.PayType.UnionPayControl:
                    case Park.Enum.PayType.UmsWxPay:
                        payType = "2";
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                        payType = "3";
                        break;
                    case Park.Enum.PayType.Cash:
                        payType = "4";
                        break;
                }
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                var dataDict = new Dictionary<string, string>();
                dataDict.Add("parkId", order.ThirdParkCode);
                dataDict.Add("feeId", order.FeeID);
                dataDict.Add("orderNo", order.OrderTradeNo);
                dataDict.Add("thirdTradeNo", order.PaymentPlatformTradeNo ?? "");
                dataDict.Add("plateNo", order.PlateNo);
                dataDict.Add("barcode", order.Barcode ?? "");
                dataDict.Add("payTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                dataDict.Add("unPayAmount", order.ParkingFee.ToString());
                dataDict.Add("amount", order.OrderPrice.ToString());
                dataDict.Add("deductionAmount", order.FreeAmount.ToString());
                dataDict.Add("payChannel", order.PayChannel.ToString());
                dataDict.Add("payType", payType);
                var _freejifen = 0;
                var _freeHuiyuan = 0;
                if ((!string.IsNullOrEmpty(order.StandardFeeTimeOffset3) && !"0".Equals(order.StandardFeeTimeOffset3)) ||
                    (!string.IsNullOrEmpty(order.CustomFeeTimeOffset12) && !"0".Equals(order.CustomFeeTimeOffset12.Trim('.'))))//时长
                {
                    var feeTimeOffset3 = !string.IsNullOrEmpty(order.StandardFeeTimeOffset3) ? order.StandardFeeTimeOffset3 : "0";//停车券
                    var feeTimeOffset12 = !string.IsNullOrEmpty(order.CustomFeeTimeOffset12) ? order.CustomFeeTimeOffset12.Trim('.') : "0";//定制积分
                    dataDict.Add("jifenMerch", (int.Parse(feeTimeOffset3) + int.Parse(feeTimeOffset12)).ToString());
                }
                else//金额
                {
                    var amountOffset3 = !string.IsNullOrEmpty(order.StandardFeeAmountOffest3) ? order.StandardFeeAmountOffest3 : "0";//停车券
                    var amountOffset12 = !string.IsNullOrEmpty(order.CustomFeeAmountOffest12) ? order.CustomFeeAmountOffest12.Trim('.') : "0";//定制积分
                    _freejifen = (int.Parse(amountOffset3) + int.Parse(amountOffset12)) > order.ParkingFee ? (int)order.ParkingFee : (int.Parse(amountOffset3) + int.Parse(amountOffset12));
                    dataDict.Add("jifenMerch", _freejifen.ToString());
                }
                if ((!string.IsNullOrEmpty(order.StandardFeeTimeOffset2) && !"0".Equals(order.StandardFeeTimeOffset2)) ||
                    (!string.IsNullOrEmpty(order.CustomFeeTimeOffset11) && !"0".Equals(order.CustomFeeTimeOffset11.Trim('.'))))//时长
                {
                    var feeTimeOffset2 = !string.IsNullOrEmpty(order.StandardFeeTimeOffset2) ? order.StandardFeeTimeOffset2 : "0";//会员权益
                    var feeTimeOffset11 = !string.IsNullOrEmpty(order.CustomFeeTimeOffset11) ? order.CustomFeeTimeOffset11.Trim('.') : "0";//定制会员权益(黑钻卡)
                    dataDict.Add("huiyuanMerch", (int.Parse(feeTimeOffset2) + int.Parse(feeTimeOffset11)).ToString());
                }
                else//金额
                {
                    var amountOffset2 = !string.IsNullOrEmpty(order.StandardFeeAmountOffest2) ? order.StandardFeeAmountOffest2 : "0";//会员权益
                    var amountOffset11 = !string.IsNullOrEmpty(order.CustomFeeAmountOffest11) ? order.CustomFeeAmountOffest11.Trim('.') : "0";//定制会员权益(黑钻卡)
                    if (_freejifen == 0)
                    {
                        _freeHuiyuan = (int.Parse(amountOffset2) + int.Parse(amountOffset11)) > order.ParkingFee ? (int)order.ParkingFee : (int.Parse(amountOffset2) + int.Parse(amountOffset11));
                    }
                    else if (_freejifen > 0 && _freejifen < order.ParkingFee)
                    {
                        var remain = (int)order.ParkingFee - _freejifen;
                        _freeHuiyuan = (int.Parse(amountOffset2) + int.Parse(amountOffset11)) > remain ? remain : (int.Parse(amountOffset2) + int.Parse(amountOffset11));
                    }
                    dataDict.Add("huiyuanMerch", _freeHuiyuan.ToString());
                }
                var data = await Init("PayParkingFee", dataDict);
                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {

                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                           data.Item1
                        }, 1, IsProduct, pid: PID, methodConfig: data.Item2, postData: JsonConvert.SerializeObject(dataDict));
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

                        if ((int)contentJO["resCode"] == 0)
                        {
                            res.Data = true;
                            err = "";
                        }
                        else
                        {
                            err = (string)contentJO["resMsg"];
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
        public override async Task<ResponseModel<List<CarLocInfo>>> GetCarLocInfoList(string parkId, string plateNo, int pageIndex = 1, int pageSize = 4)
        {
            string err = string.Empty;
            ResponseModel<List<CarLocInfo>> res = new ResponseModel<List<CarLocInfo>>();
            ResponseModel<ParkExternCall> result = null;
            res.Data = new List<CarLocInfo>();

            try
            {
                pageIndex = pageIndex > 1 ? pageIndex - 1 : 0;//从零开始
                var dataDict = new Dictionary<string, string>();
                dataDict.Add("parkId", parkId);
                dataDict.Add("plateNo", plateNo.ToUpper());
                dataDict.Add("pageIndex", pageIndex.ToString());
                dataDict.Add("pageSize", pageSize.ToString());
                var data = await Init("GetCarLocInfoList", dataDict);

               result = await HttpRequestUtil.SendRequest(MallID, "GetCarLocInfoList", new List<string>
                    {
                       data.Item1
                    }, 0, IsProduct, pid: PID, methodConfig: data.Item2, postData: JsonConvert.SerializeObject(dataDict));

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["resCode"] == 0)
                    {
                        JArray array = (JArray)contentJO["data"];
                        if (array == null || array.Count == 0)
                            err = "无相关记录";
                        else
                        {
                            foreach (var pls in array)
                            {
                                res.Data.Add(new CarLocInfo()
                                {
                                    ParkID = (int)pls["parkId"],
                                    //ParkName = (string)pls["parkName"],
                                    //AreaName = (string)pls["Area"],//区域
                                    SpaceNo = (string)pls["spaceNo"],//停车位编号
                                    PlateNo = plateNo,
                                    FloorName = (string)pls["floorName"],//楼层名称
                                    CarImage = (string)pls["image"],//车辆图片
                                });
                            }
                        }
                    }
                    else
                    {
                        err = (string)contentJO["resMsg"];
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
                if (res.Data?.Count > 0)//轮循2个结果拼接起来，没有数据第三方返回的resCode!=0
                {
                    err = "";
                }
                HandleRes(err, res, result);
            }

            return res;
        }
        #endregion

        /// <summary>
        /// 加密 128位
        /// </summary>
        /// <param name="input"></param>
        /// <param name="key"></param>
        /// <param name="iv"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static string AESEncrypt(string input, string key, string iv)
        {
            // Check arguments.
            if (input == null || input.Length <= 0)
                throw new ArgumentNullException(nameof(input));
            if (key == null || key.Length <= 0)
                throw new ArgumentNullException(nameof(key));
            if (iv == null || iv.Length <= 0)
                throw new ArgumentNullException(nameof(iv));
            byte[] encrypted;


            // Create an Aes object
            // with the specified key and IV.
            using (var aesAlg = Aes.Create())
            {
                if (aesAlg == null) return null;
                aesAlg.Key = Encoding.UTF8.GetBytes(key);
                aesAlg.IV = Encoding.UTF8.GetBytes(iv);

                // Create the streams used for encryption.
                using (var msEncrypt = new MemoryStream())
                {
                    // Create an encryptor to perform the stream transform.
                    using (var csEncrypt = new CryptoStream(msEncrypt, aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV), CryptoStreamMode.Write))
                    {
                        using (var swEncrypt = new StreamWriter(csEncrypt))
                        {
                            //Write all data to the stream.
                            swEncrypt.Write(input);
                        }

                        encrypted = msEncrypt.ToArray();
                    }
                }
            }

            return Convert.ToBase64String(encrypted);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="input"></param>
        /// <param name="key"></param>
        /// <param name="iv"></param>
        /// <returns></returns>
        public static string AESDecrypt(string input, string key, string iv)
        {
            // Check arguments.
            if (input == null || input.Length <= 0)
                throw new ArgumentNullException(nameof(input));
            if (key == null || key.Length <= 0)
                throw new ArgumentNullException(nameof(key));
            if (iv == null || iv.Length <= 0)
                throw new ArgumentNullException(nameof(iv));

            // Declare the string used to hold
            // the decrypted text.
            string plaintext;

            // Create an Aes object
            // with the specified key and IV.
            using (var aesAlg = Aes.Create())
            {
                if (aesAlg == null) return null;
                aesAlg.Key = Encoding.UTF8.GetBytes(key);
                aesAlg.IV = Encoding.UTF8.GetBytes(iv);

                // Create the streams used for decryption.
                using (var msDecrypt = new MemoryStream(Convert.FromBase64String(input)))
                {
                    // Create a decryptor to perform the stream transform.
                    using (var csDecrypt = new CryptoStream(msDecrypt, aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV), CryptoStreamMode.Read))
                    {
                        using (var srDecrypt = new StreamReader(csDecrypt))
                        {
                            // Read the decrypted bytes from the decrypting stream
                            // and place them in a string.
                            plaintext = srDecrypt.ReadToEnd();
                        }
                    }
                }
            }

            return plaintext;
        }
    }
}
