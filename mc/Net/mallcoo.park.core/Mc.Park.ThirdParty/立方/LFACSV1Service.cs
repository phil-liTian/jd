using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.Enum;
using Mc.Park.ThirdParty.Util;
using Nest;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 立方，ACS5.0开放平台规范
    /// 支持私钥配置
    /// </summary>
    public class LFACSV1Service : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public LFACSV1Service(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion

        #region 加密等操作


        static string publicKey = @"MIGfMA0GCSqGSIb3DQEBAQUAA4GNADCBiQKBgQCkIethG78RPxB4PWolXoG0+oXoYwEU+X30U6RV8zfExSl2dF5Da3vhGXvCBH9mmx5UYhPmF9DaTXaHGBzBskYJeJfKPRqfwnCz4Tnwec5QvUObQsn5d2UPP6f/DN4+kXAEjbktUGv9/GveRAGIDftRqghlYqMoyhsaQOlSlow54QIDAQAB";
        static string privateKey = @"MIICdwIBADANBgkqhkiG9w0BAQEFAASCAmEwggJdAgEAAoGBAKQh62EbvxE/EHg9aiVegbT6hehjART5ffRTpFXzN8TFKXZ0XkNre+EZe8IEf2abHlRiE+YX0NpNdocYHMGyRgl4l8o9Gp/CcLPhOfB5zlC9Q5tCyfl3ZQ8/p/8M3j6RcASNuS1Qa/38a95EAYgN+1GqCGVioyjKGxpA6VKWjDnhAgMBAAECgYEAgG3uMWk1o7gWGg/sS9tcYRGa0FEP2qqyrQj50StkWvrvy7mYvOaQ430+Qn2kdtQv8lVgPq4qBXeRpHnwnnvxolq4G7BCk9R+FiU1xHYQY8svhAsCA1xw7ZHndsjZ4gEwybKTcRryD8ajC2mpgQ85GJyC2phHL7egJh3xRSCvPsECQQDlmAzEJpi5q2GsB0k/aKV+YFvzGd9V4Xxjsx100jsaFMweFZZFHR2911nmc2p+8OlSYTZWiDqfm9Ulxi43CpI5AkEAtwJ71uc8vSu51l5KdKprvkUFgAf4obMg3Yn0+giYPEpykoIW8J1QMaBknLXsg0Dm9stBlRHR3JnegLwPT8ZE6QJBAKPkwaA4KSfJNoT2Aoy4KAMpyBmmq24D86a8Etf0xuncVMVZBZc6rKN7GhrO4wPQ982txXtJ7gdH14UKjq0N58kCQGpJaP8AwUfkk0Oq83caWwTgNTeMaZwP2rCPpNVqFHA/lJb+MrB/zMllq8lP5xK7qOgAWBBpjwad3pnJnuLn9bECQEKckLrJ2kCX5oMDRLjcTZVqFqiq64QK6fxIKoNC5smnGLPnhZR6DsYHxT0iDSjZ0MqP2BtpSIv+B0k4J86tc0U=";
        static string privateKeyPKCS1 = @"MIICXQIBAAKBgQCkIethG78RPxB4PWolXoG0+oXoYwEU+X30U6RV8zfExSl2dF5Da3vhGXvCBH9mmx5UYhPmF9DaTXaHGBzBskYJeJfKPRqfwnCz4Tnwec5QvUObQsn5d2UPP6f/DN4+kXAEjbktUGv9/GveRAGIDftRqghlYqMoyhsaQOlSlow54QIDAQABAoGBAIBt7jFpNaO4FhoP7EvbXGERmtBRD9qqsq0I+dErZFr678u5mLzmkON9PkJ9pHbUL/JVYD6uKgV3kaR58J578aJauBuwQpPUfhYlNcR2EGPLL4QLAgNccO2R53bI2eIBMMmyk3Ea8g/GowtpqYEPORicgtqYRy+3oCYd8UUgrz7BAkEA5ZgMxCaYuathrAdJP2ilfmBb8xnfVeF8Y7MddNI7GhTMHhWWRR0dvddZ5nNqfvDpUmE2Vog6n5vVJcYuNwqSOQJBALcCe9bnPL0rudZeSnSqa75FBYAH+KGzIN2J9PoImDxKcpKCFvCdUDGgZJy17INA5vbLQZUR0dyZ3oC8D0/GROkCQQCj5MGgOCknyTaE9gKMuCgDKcgZpqtuA/OmvBLX9Mbp3FTFWQWXOqyjexoazuMD0PfNrcV7Se4HR9eFCo6tDefJAkBqSWj/AMFH5JNDqvN3GlsE4DU3jGmcD9qwj6TVahRwP5SW/jKwf8zJZavJT+cSu6joAFgQaY8Gnd6ZyZ7i5/WxAkBCnJC6ydpAl+aDA0S43E2VahaoquuECun8SCqDQubJpxiz54WUeg7GB8U9Ig0o2dDKj9gbaUiL/gdJOCfOrXNF";

        /// <summary>
        /// new Date().getTime() - 28800000 对方计算时间戳方式
        /// </summary>
        /// <returns></returns>
        private long getUtc()
        {
            return ((DateTime.UtcNow.Ticks - 621355968000000000) / 10000) - 28800000;
        }

        #region 钥格式转换

        /// <summary>
        /// RSA公钥格式转换，java->.net   
        /// </summary>    
        /// <param name="publicKey">java生成的公钥</param>    
        /// <returns></returns>    
        public static string RSAPublicKeyJava2DotNet(string publicKey)
        {
            RsaKeyParameters publicKeyParam = (RsaKeyParameters)PublicKeyFactory.CreateKey(Convert.FromBase64String(publicKey));
            return string.Format("<RSAKeyValue><Modulus>{0}</Modulus><Exponent>{1}</Exponent></RSAKeyValue>",
                Convert.ToBase64String(publicKeyParam.Modulus.ToByteArrayUnsigned()),
                Convert.ToBase64String(publicKeyParam.Exponent.ToByteArrayUnsigned()));
        }

        /// <summary>   
        /// RSA私钥格式转换，java->.net   
        /// </summary>    
        /// <param name="privateKey">java生成的RSA私钥</param>    
        /// <returns></returns>    
        public static string RSAPrivateKeyJava2DotNet(string privateKey)
        {
            RsaPrivateCrtKeyParameters privateKeyParam = (RsaPrivateCrtKeyParameters)PrivateKeyFactory.CreateKey(Convert.FromBase64String(privateKey));
            return string.Format("<RSAKeyValue><Modulus>{0}</Modulus><Exponent>{1}</Exponent><P>{2}</P><Q>{3}</Q><DP>{4}</DP><DQ>{5}</DQ><InverseQ>{6}</InverseQ><D>{7}</D></RSAKeyValue>", Convert.ToBase64String(privateKeyParam.Modulus.ToByteArrayUnsigned()),
                Convert.ToBase64String(privateKeyParam.PublicExponent.ToByteArrayUnsigned()),
                Convert.ToBase64String(privateKeyParam.P.ToByteArrayUnsigned()),
                Convert.ToBase64String(privateKeyParam.Q.ToByteArrayUnsigned()),
                Convert.ToBase64String(privateKeyParam.DP.ToByteArrayUnsigned()),
                Convert.ToBase64String(privateKeyParam.DQ.ToByteArrayUnsigned()),
                Convert.ToBase64String(privateKeyParam.QInv.ToByteArrayUnsigned()),
                Convert.ToBase64String(privateKeyParam.Exponent.ToByteArrayUnsigned()));
        }

        #endregion
        public static InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();

        /// <summary>
        /// 私钥签名
        /// </summary>
        /// <param name="contentForSign"></param>
        /// <param name="privateKey"></param>
        /// <returns></returns>
        public string GetSign(string contentForSign, string privateKey)
        {
            if (!string.IsNullOrWhiteSpace(ParkFeeEncryptKey))
            {
                privateKey = ParkFeeEncryptKey;
            }
            var netKey = RSAPrivateKeyJava2DotNet(privateKey); //转换成适用于.net的私钥

            var rsa = new RSACryptoServiceProvider();
            rsa.FromXmlString(netKey); //.net core3.0直接使用，不需要重写

            var rsaClear = new RSACryptoServiceProvider();
            var paras = rsa.ExportParameters(true);
            rsaClear.ImportParameters(paras); //签名返回
            using (var sha256 = new SHA256CryptoServiceProvider())
            {
                var signData = rsa.SignData(Encoding.UTF8.GetBytes(contentForSign), sha256);
                return Convert.ToBase64String(signData);
            }
        }


        private string GetSignParam(SortedDictionary<string, string> dataDict, long utTime)
        {
            StringBuilder builder = new StringBuilder();
            foreach (var key in dataDict.Keys)
            {
                if (dataDict[key] != null)
                {
                    builder.AppendFormat("{0}={1}&", key, dataDict[key]);
                }
            }
            builder.Append($"utc_timestamp={utTime}");

            var json = builder.ToString();
            return json;
        }

        public class AsciiComparer : IComparer<string>
        {
            public int Compare(string x, string y)
            {
                for (int i = 0; i < Math.Min(x.Length, y.Length); i++)
                {
                    if (x[i] != y[i])
                    {
                        return x[i].CompareTo(y[i]);
                    }
                }
                return x.Length.CompareTo(y.Length);
            }
        }

        private string ParseArray(List<LFDiscountType> discountList)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("[");
            foreach (var item in discountList)
            {
                if (item == null)
                {
                    continue;
                }
                else
                {
                    sb.Append($"{{discount_name={item.discount_name}&discount_type={item.discount_type}&discount_value={item.discount_value}}}");
                }
                sb.Append(",");
            }
            if (sb.Length > 1)
            {
                sb.Length--;
            }
            sb.Append("]");
            return sb.ToString();
        }

        private string ParseArrayPay(List<LFDiscountTypePay> discountList)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("[");
            foreach (var item in discountList)
            {
                if (item == null)
                {
                    continue;
                }
                else
                {
                    sb.Append($"{{discount_amount={item.discount_amount}&discount_amount_theory={item.discount_amount_theory}&discount_key={item.discount_key}&discount_name={item.discount_name}&discount_operator_id={item.discount_operator_id}&discount_type={item.discount_type}&discount_value={item.discount_value}}}");
                }
                sb.Append(",");
            }
            if (sb.Length > 1)
            {
                sb.Length--;
            }
            sb.Append("]");
            return sb.ToString();
        }

        protected class LFDiscountType
        {
            public string discount_type { get; set; }
            public string discount_name { get; set; }
            public string discount_value { get; set; }
        }

        protected class LFDiscountTypePay
        {
            public int discount_amount { get; set; }
            public int discount_key { get; set; }
            public string discount_amount_theory { get; set; }
            public string discount_name { get; set; }
            public string discount_value { get; set; } = "";
            public string discount_operator_id { get; set; }
            public string discount_type { get; set; }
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
                string dataParam = string.Empty;

                var utTime = getUtc();

                //var dataTemp = new 
                //{
                //    car_code = "川LK5F58",
                //    car_park_id = "70010549",
                //    car_color = ""
                //};
                //var dataDictTemp = new SortedDictionary<string, string>(new AsciiComparer());
                //dataDictTemp.Add("car_park_id", "70010549");
                //dataDictTemp.Add("car_code", "川LK5F58");
                //dataDictTemp.Add("car_color", "");
                //string paramContent1 = GetSignParam(dataDictTemp, utTime);
                //string signData1 = GetSign(paramContent1, privateKey);

                List<LFDiscountType> discountList = new List<LFDiscountType>();
                if (freeAmount > 0 || freeMinutes > 0)
                {
                    if (freeAmount > 0)
                    {
                        discountList.Add(new LFDiscountType()
                        {
                            discount_name = $"减免{freeAmount.ConvertUnit('/')}元",
                            discount_type = "4",
                            discount_value = freeAmount.ToString()
                        });
                    }
                    if (freeMinutes > 0)
                    {
                        discountList.Add(new LFDiscountType()
                        {
                            discount_name = $"减免{freeMinutes.ConvertUnit('/')}小时",
                            discount_type = "2",
                            discount_value = freeMinutes.ToString()
                        });
                    }
                }
                // 创建 SortedDictionary 并提供自定义比较器
                var dataDict = new SortedDictionary<string, string>(new AsciiComparer());
                dataDict.Add("car_park_id", parkId);
                dataDict.Add("car_code", plateNo);
                GetCarCharge paramData = new GetCarCharge();
                paramData.car_park_id = parkId;
                paramData.car_code = plateNo;

                if (discountList.Count > 0)
                {
                    paramData.discounts = discountList;
                    string discountStr = ParseArray(discountList);
                    dataDict.Add("discounts", discountStr);
                }

                string paramContent = GetSignParam(dataDict, utTime);
                string signData = GetSign(paramContent, privateKey);
                var data = new
                {
                    utc_timestamp = utTime,
                    data = paramData,
                    sign = signData
                };
                dataParam = Newtonsoft.Json.JsonConvert.SerializeObject(data);

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>()
                {
                  MerchantId,
                  dataParam
                }, 1, IsProduct, pid: PID, postData: paramContent);

                if (result.Code == 1)
                {
                    JObject contentJO = JObject.Parse(result.Data.Response);
                    if ((int)contentJO["code"] == 0)
                    {
                        var dataInfo = (JObject)(contentJO["data"]);
                        int ParkingMinutes = 0;
                        string FeeAttachID = string.Empty;
                        try
                        {
                            ParkingMinutes = (int)(DateTime.Now - DateTime.Parse((string)dataInfo["entering_datetime"])).TotalMinutes;
                            var discount_items = (JArray)dataInfo["discount_items"];
                            FeeAttachID = Newtonsoft.Json.JsonConvert.SerializeObject(discount_items);
                        }
                        catch { }
                        res.Data = new ParkingFeeInfo()
                        {
                            FeeId = (string)dataInfo["guid"],//停车场交易号                          
                            EntryTime = DateTime.Parse((string)dataInfo["entering_datetime"]),
                            ParkingMinutes = ParkingMinutes,    // 停车时长（分钟）
                            ParkingTotalFee = (double)dataInfo["amount_receivable"], // 单位(分)                          
                            ParkingFee = (double)dataInfo["amount_received"] + (double)dataInfo["discount_amount"], // 单位(分)
                            FreeAmount = (double)dataInfo["discount_amount"], // 优惠总金额
                            PaidAmount = 0, // 已经支付过的金额
                            FeeAttachID = FeeAttachID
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
        
        protected class GetCarCharge
        {
            public string car_park_id { get; set; }
            public string car_code { get; set; }
            public List<LFDiscountType> discounts { get; set; }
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
                int payType = 4;//修改的是PayTypeDict
                switch (order.PayType)
                {
                    case Park.Enum.PayType.AliAppPay:
                    case Park.Enum.PayType.AliWapPay:
                    case Park.Enum.PayType.AliPay:
                    case Park.Enum.PayType.AliPayWap:
                    case Park.Enum.PayType.AliNoSec:
                    case Park.Enum.PayType.AliJsPay:
                    case Park.Enum.PayType.AliMinPay:
                        payType = 2;
                        break;
                    case Park.Enum.PayType.WeixinPay:
                    case Park.Enum.PayType.MpPay:
                    case Park.Enum.PayType.WftWx:
                    case Park.Enum.PayType.UmsWxPay:
                    case Park.Enum.PayType.WxNoSec:
                    case Park.Enum.PayType.WxMin:
                    case Park.Enum.PayType.WxPointNoSec:
                        payType = 3;
                        break;
                    case Park.Enum.PayType.Cash:
                        payType = 0;
                        break;
                }
                int retryInterval = (methodconfig != null) && (methodconfig.RetryInterval > 1) ? methodconfig.RetryInterval : 1;

                string dataTemp = string.Empty;
                string paramContent = string.Empty;
                int chageType = 11;
                string chargeDateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                // 创建 SortedDictionary 并提供自定义比较器
                var dataDict = new SortedDictionary<string, string>(new AsciiComparer());
                dataDict.Add("car_park_id", order.ThirdParkCode);
                dataDict.Add("car_code", order.PlateNo);
                dataDict.Add("amount_receivable", order.ParkingFee.ToString());
                dataDict.Add("amount_received", order.OrderPrice.ToString());
                dataDict.Add("discount_amount", order.TotalDiscount.ToString());
                dataDict.Add("charge_type", chageType.ToString());
                dataDict.Add("charge_source", payType.ToString());
                dataDict.Add("charge_datetime", chargeDateTime);
                dataDict.Add("pay_trade_no", order.PaymentPlatformTradeNo);
                dataDict.Add("invoice_trade_no", order.OrderTradeNo);
                long utTime = getUtc();
                if (!string.IsNullOrWhiteSpace(order.FeeAttachID))
                {
                    var LFDiscountTypePay = Newtonsoft.Json.JsonConvert.DeserializeObject<List<LFDiscountTypePay>>(order.FeeAttachID);
                    if (LFDiscountTypePay?.Count > 0)
                    {
                        var paramData = new
                        {
                            car_park_id = order.ThirdParkCode,
                            car_code = order.PlateNo,
                            amount_receivable = order.ParkingFee.ToString(),
                            amount_received = order.OrderPrice.ToString(),
                            discount_amount = order.TotalDiscount.ToString(),
                            charge_type = chageType,
                            charge_source = payType,
                            charge_datetime = chargeDateTime,
                            pay_trade_no = order.PaymentPlatformTradeNo,
                            invoice_trade_no = order.OrderTradeNo,
                            discount_items = LFDiscountTypePay
                        };
                        dataDict.Add("discount_items", ParseArrayPay(LFDiscountTypePay));
                        paramContent = GetSignParam(dataDict, utTime);
                        string signData = GetSign(paramContent, privateKey);
                        var data = new
                        {
                            utc_timestamp = utTime,
                            data = paramData,
                            sign = signData
                        };
                        dataTemp = Newtonsoft.Json.JsonConvert.SerializeObject(data);
                    }
                    else
                    {
                        var paramData = new
                        {
                            car_park_id = order.ThirdParkCode,
                            car_code = order.PlateNo,
                            amount_receivable = order.ParkingFee.ToString(),
                            amount_received = order.OrderPrice.ToString(),
                            discount_amount = order.TotalDiscount.ToString(),
                            charge_type = chageType,
                            charge_source = payType,
                            charge_datetime = chargeDateTime,
                            pay_trade_no = order.PaymentPlatformTradeNo,
                            invoice_trade_no = order.OrderTradeNo
                        };
                        paramContent = GetSignParam(dataDict, utTime);
                        string signData = GetSign(paramContent, privateKey);
                        var data = new
                        {
                            utc_timestamp = utTime,
                            data = paramData,
                            sign = signData
                        };
                        dataTemp = Newtonsoft.Json.JsonConvert.SerializeObject(data);
                    }
                }
                else
                {
                    var paramData = new
                    {
                        car_park_id = order.ThirdParkCode,
                        car_code = order.PlateNo,
                        amount_receivable = order.ParkingFee.ToString(),
                        amount_received = order.OrderPrice.ToString(),
                        discount_amount = order.TotalDiscount.ToString(),
                        charge_type = chageType,
                        charge_source = payType,
                        charge_datetime = chargeDateTime,
                        pay_trade_no = order.PaymentPlatformTradeNo,
                        invoice_trade_no = order.OrderTradeNo
                    };
                    paramContent = GetSignParam(dataDict, utTime);
                    string signData = GetSign(paramContent, privateKey);
                    var data = new
                    {
                        utc_timestamp = utTime,
                        data = paramData,
                        sign = signData
                    };
                    dataTemp = Newtonsoft.Json.JsonConvert.SerializeObject(data);
                }
                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>()
                        {
                            MerchantId,
                            dataTemp
                        }, 1, IsProduct, pid: PID, postData: paramContent);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"code\":\"0\",\"msg\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        JObject contentJO = JObject.Parse(result.Data.Response);

                        if ((int)contentJO["code"] == 0)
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

    }
}
