using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json.Linq;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 汇金星力城 测试|10563  正式|10564 
    /// </summary>
    public class HjxlcParkService : BaseParkService
    {
        #region 构造函数
        /// <summary>
        /// 上海广场购物中心
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="isProduct"></param>
        public HjxlcParkService(long mid, bool isProduct = false, long pid = 0)
            : base(mid, isProduct, pid)
        {

        }
        #endregion
        static string publicKey = @"MIGfMA0GCSqGSIb3DQEBAQUAA4GNADCBiQKBgQCchHquiqVn02rxadvtNfQvlWjRNwZ7MKIER2iXAg59iJFNHAOmccYr5KBfvWRb01iy/zitLlFmADQU63sVUwHR9srKpUJgaBBz4cApRzeWFOa2Ej5bNa9Q3GdfHGc1ZZecxKy5Z5duIJutUNJKs4toIhmGRN5Dh05PuScU9v1nfQIDAQAB";
        static string privateKey = "";
        /// <summary>
        /// 渠道号
        /// </summary>
        static string chanelId = "85100100";
        /// <summary>
        /// 
        /// </summary>
        static string keyNo = "abcdefghijklmnopqrstuvwx";

        byte[] key = Encoding.UTF8.GetBytes(keyNo);
        byte[] iv = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 };      //当模式为ECB时，IV无用  

        public string GetPostdata(string pars)
        {
            StringBuilder sb = new StringBuilder();
            //byte[] key = Encoding.UTF8.GetBytes(keyNo);
            //byte[] iv = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 };      //当模式为ECB时，IV无用  
            byte[] data = Encoding.UTF8.GetBytes(pars);

            //1 BASE64(渠道号)
            string firstSegment = Convert.ToBase64String(Encoding.UTF8.GetBytes((chanelId)));
            //2 BASE64(RSA(3DES密钥))
            //var base64Encode = Convert.ToBase64String(Encoding.GetEncoding("UTF-8").GetBytes("abcdefghijklmnopqrstuvwx"));
            //byte[] key = Convert.FromBase64String(base64Encode);
            byte[] byteRsaEncode = RSAEncrypt(key);
            string secondSegment = Convert.ToBase64String(byteRsaEncode);
            //3 BASE64(3DES(报文原文))
            //string thirdSegment = DES64Encrypt(pars, key);
            var byteDesEncode = Des3EncodeECB(key, iv, data);
            string thirdSegment = Convert.ToBase64String(byteDesEncode);
            sb.Append(firstSegment);
            sb.Append("|");
            sb.Append(secondSegment);
            sb.Append("|");
            sb.Append(thirdSegment);

            return sb.ToString();
        }
        
        #region 停车费查询
        /// <summary>
        /// 停车费查询接口
        /// </summary>
        public override async Task<ResponseModel<ParkingFeeInfo>> GetParkingPaymentInfo(string plateNo, string barcode, string cardNo, string memberCardID = "", string memberCardNo = "", string memberMobile = "", int freeMinutes = 0, double freeAmount = 0, string couponId = "", string parkId = "-1")
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<ParkingFeeInfo> res = new ResponseModel<ParkingFeeInfo>();
            try
            {
                string pars = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" +
                "<msg service=\"getPreOrder\" sysName=\"attach\" sign=\"RSA\" serialNumber=\"" + (parkId + DateTime.Now.ToString("yyyyMMddHHmmssffffff")) + "\" termId=\"1519806858000\" termAdd=\"23.23,23.45\" termBrand=\"android\" osVersion=\"android\" appVersion=\"1.1.24\" tokenValue=\"\" userId=\"\" mchntId=\"800085100100005\" channelId=\"" + chanelId+"\">" +
                "<carPlate>"+plateNo+"</carPlate>" +
                "<parkId>"+parkId+"</parkId>" +
                "<flagToken>0</flagToken>" +
                "<appCode>eparking</appCode>" +
                "</msg>";

                var postdata = GetPostdata(pars);

                //StringBuilder sb = new StringBuilder();
                ////1 BASE64(渠道号)
                //string firstSegment = Convert.ToBase64String(Encoding.UTF8.GetBytes((chanelId)));
                ////2 BASE64(RSA(3DES密钥))
                ////var base64Encode = Convert.ToBase64String(Encoding.GetEncoding("UTF-8").GetBytes("abcdefghijklmnopqrstuvwx"));
                ////byte[] key = Convert.FromBase64String(base64Encode);
                //byte[] key = Encoding.UTF8.GetBytes("abcdefghijklmnopqrstuvwx");
                //byte[] iv = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 };      //当模式为ECB时，IV无用  
                //byte[] data1 = Encoding.UTF8.GetBytes(pars);

                //try
                //{

                //    byte[] byteRsaEncode = RSAEncrypt(key);
                //    string secondSegment = Convert.ToBase64String(byteRsaEncode);
                //    //3 BASE64(3DES(报文原文))
                //    //string thirdSegment = DES64Encrypt(pars, key);

                //    var byteDesEncode = Des3EncodeECB(key, iv, data1);
                //    string thirdSegment = Convert.ToBase64String(byteDesEncode);
                //    sb.Append(firstSegment);
                //    sb.Append("|");
                //    sb.Append(secondSegment);
                //    sb.Append("|");
                //    sb.Append(thirdSegment);

                //}
                //catch (Exception e)
                //{
                //}
                //string postdata = sb.ToString();

                result = await HttpRequestUtil.SendRequest(MallID, "GetParkingPaymentInfo", new List<string>() { postdata }, 1, IsProduct, pid: PID);

                if (result.Code == 1)
                {
                    var seqment = result.Data.Response.Split('|');
                    if (seqment.Length == 3)
                    {
                        byte[] base64ResultData = Convert.FromBase64String(seqment[2]);
                        err = Encoding.UTF8.GetString(base64ResultData);
                    }
                    else
                    {
                        byte[] resultbase64 = Convert.FromBase64String(seqment[1]);
                        var responseEncodeData = Des3DecodeECB(key, iv, resultbase64);
                        var xmlData = Encoding.UTF8.GetString(responseEncodeData).Replace("\0","");
                        XmlDocument docRoot = new XmlDocument();
                        docRoot.XmlResolver = null;
                        docRoot.LoadXml(xmlData);
                        XmlNode node = docRoot.SelectSingleNode("msg");
                        if (node.Attributes["respCode"].Value == "000000")
                        {
                            foreach(XmlNode n in node.ChildNodes)
                            {
                                int minutes = 0;
                                DateTime inTime = DateTime.MinValue;
                                var supplyerDetail = node.SelectSingleNode("supplyerDetail").InnerText;
                                if (!string.IsNullOrEmpty(supplyerDetail))
                                {
                                    var joSupplyer = JObject.Parse(supplyerDetail);
                                    minutes = (int)((double)joSupplyer["timeLong"] * 60);
                                    inTime = (DateTime)joSupplyer["inTime"];
                                }
                                res.Data = new ParkingFeeInfo()
                                {
                                    FeeId = node.SelectSingleNode("orderId").InnerText,//停车场交易号      
                                    EntryTime = inTime,
                                    ParkingMinutes = minutes,    // 停车时长（分钟）
                                    ParkingTotalFee = (double)decimal.Parse(node.SelectSingleNode("txnAmt").InnerText), // 单位(分)                          
                                    ParkingFee = (double)decimal.Parse(node.SelectSingleNode("payAmt").InnerText), // 单位(分)
                                    FreeAmount = freeAmount, // 优惠总金额
                                    //PaidAmount = ((double)resultData["realCharge"]), // 已经支付过的金额
                                };
                                break;
                            }
                        }
                        else
                        {
                            err = node.Attributes["respDesc"].Value;
                        }
                    }
                    //JObject contentJO = JObject.Parse(result.Data.Response);
                    //if ((int)contentJO["subCode"] == 1000)
                    //{
                    //    var decryptData = RSADecrypt(Convert.FromBase64String((string)contentJO["bizContent"]));
                    //    JObject decryptDataJO = JObject.Parse(decryptData);
                    //    var resultData = decryptDataJO["data"];
                    //    if (resultData != null && resultData.ToString() != "")
                    //    {
                    //        var inTime = DateTime.Parse((string)resultData["inTime"]);
                    //        var outTime = DateTime.Parse((string)resultData["outTime"]);
                    //        res.Data = new ParkingFeeInfo()
                    //        {
                    //            FeeId = (string)resultData["orderId"],//停车场交易号      
                    //            EntryTime = inTime,
                    //            ParkingMinutes = (int)(outTime - inTime).TotalMinutes,    // 停车时长（分钟）
                    //            ParkingTotalFee = ((double)resultData["payCharge"]), // 单位(分)                          
                    //            ParkingFee = ((double)resultData["payCharge"]), // 单位(分)
                    //            FreeAmount = freeAmount, // 优惠总金额
                    //            PaidAmount = ((double)resultData["realCharge"]), // 已经支付过的金额
                    //            ParkName = (string)resultData["parkName"],
                    //            ParkCode = (string)resultData["parkId"],
                    //        };
                    //    }
                    //    else
                    //    {
                    //        err = (string)decryptDataJO["msg"];
                    //    }
                    //}
                    //else
                    //{
                    //    err = (string)contentJO["subMsg"];
                    //}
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
            /*0|999902|6Kej5a+G6ZSZ6K+v
             * <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<msg tradeId="PL1807020000351933" tradeStat="OK" serialNumber="1519786957000" respDesc="查询成功!" respCode="000000" sign="RSA" isSuccess="SUCCESS">
    <orderId>PL1807020000351933</orderId>
    <parkId>135</parkId>
    <parkName>eParking停车场1</parkName>
    <payTag>1</payTag>
    <txnAmt>11500</txnAmt>
    <payAmt>11500</payAmt>
    <resType>parkingPre</resType>
    <resId>粤A111</resId>
    <resName>临时停车[粤A111]</resName>
    <mchntId>800085100100005</mchntId>
    <mchntName>博大</mchntName>
    <mchntPre>0|0</mchntPre>
    <notifySysName>parking</notifySysName>
    <notifySysUrl>http://219.140.165.62:8080/parking/gw</notifySysUrl>
    <orderSummary>临时车缴费</orderSummary>
    <timeLong>74时47分50秒</timeLong>
    <supplyerDetail>{"supplyerId":"","inTime":"2018-06-29 13:03:06","timeLong":"2.80"}</supplyerDetail>
    <tradeStatus>Created</tradeStatus>
    <attach>{"parkingDetail":"请在15分钟以内出场，如超时将在出口重新缴费"}</attach>
</msg>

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

                //var json = new
                //{
                //    orderId = order.FeeID,
                //    plateId = order.PlateNo,
                //    parkId = order.ThirdParkCode,
                //    parkName = order.ParkName,
                //    payMode = 11,//
                //    realCharge = (int)order.PaidAmount,
                //    payCharge = (int)order.ParkingFee,
                //    payTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                //    couponMoney = (int)order.FreeAmount,
                //    openId = order.OpenId,
                //    tagId = order.OrderNo
                //};
                //var data = JsonConvert.SerializeObject(json);
                //var bizContent = Convert.ToBase64String(RSAEncrypt(data));
                //var token = await GetToken();

                string pars = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>" +
                "<msg service=\"notifythirdPayOrderResult\" sysName=\"attach\" sign=\"RSA\" serialNumber=\""+ (order.ThirdParkCode + DateTime.Now.ToString("yyyyMMddHHmmssffffff")) + "\" termId=\"1519806858000\" termAdd=\"23.23,23.45\" termBrand=\"android\" osVersion=\"android\" appVersion=\"1.1.24\" tokenValue=\"\" userId=\"\" mchntId=\"800085100100005\" channelId=\""+chanelId+"\">" +
                "<orderId>"+order.FeeID+"</orderId>" +
                "<resId>"+order.PlateNo+"</resId>" +
                "<parkId>"+order.ThirdParkCode+"</parkId>" +
                "<resType>parkingPre</resType>" +
                "<resName>临停缴费</resName>" +
                "<txnAmt>"+order.ParkingFee+"</txnAmt>" +
                "<payAmt>"+order.OrderPrice+"</payAmt>" +
                "<tradeStatus>Paid</tradeStatus>" +
                "<tradeCode>000000</tradeCode>" +
                "<tradeDesc>支付成功</tradeDesc>" +
                "<payType>21</payType>" + //21：猫酷支付 12：支付宝 13：微信
                "<thirdpayNumber>"+order.OrderTradeNo+"</thirdpayNumber>" +
                "</msg>";

                var postdata = GetPostdata(pars);

                //StringBuilder sb = new StringBuilder();
                ////1 BASE64(渠道号)
                //string firstSegment = Convert.ToBase64String(Encoding.UTF8.GetBytes((chanelId)));
                ////2 BASE64(RSA(3DES密钥))
                ////var base64Encode = Convert.ToBase64String(Encoding.GetEncoding("UTF-8").GetBytes("abcdefghijklmnopqrstuvwx"));
                ////byte[] key = Convert.FromBase64String(base64Encode);
                //byte[] key = Encoding.UTF8.GetBytes("abcdefghijklmnopqrstuvwx");
                //byte[] iv = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 };      //当模式为ECB时，IV无用  
                //byte[] data1 = Encoding.UTF8.GetBytes(pars);

                //try
                //{

                //    byte[] byteRsaEncode = RSAEncrypt(key);
                //    string secondSegment = Convert.ToBase64String(byteRsaEncode);
                //    //3 BASE64(3DES(报文原文))
                //    //string thirdSegment = DES64Encrypt(pars, key);

                //    var byteDesEncode = Des3EncodeECB(key, iv, data1);
                //    string thirdSegment = Convert.ToBase64String(byteDesEncode);
                //    sb.Append(firstSegment);
                //    sb.Append("|");
                //    sb.Append(secondSegment);
                //    sb.Append("|");
                //    sb.Append(thirdSegment);

                //}
                //catch (Exception e)
                //{
                //}
                //string postdata = sb.ToString();

                for (int i = -1; (i < retryCount) && !res.Data; i++)
                {
                    if (order.ParkingFee > 0)
                    {
                        result = await HttpRequestUtil.SendRequest(MallID, "PayParkingFee", new List<string>() { postdata }, 1, IsProduct, pid: PID);
                    }
                    else
                    {
                        result = new ResponseModel<ParkExternCall>();
                        result.Data = new ParkExternCall();
                        result.Data.Response = "{\"resCode\":\"0\",\"Introduction\":\"猫酷处理0元逻辑\"}";
                    }

                    if (result.Code == 1)
                    {
                        var seqment = result.Data.Response.Split('|');
                        if (seqment.Length == 3)
                        {
                            byte[] base64ResultData = Convert.FromBase64String(seqment[2]);
                            var msg = Encoding.UTF8.GetString(base64ResultData); 
                        }
                        else
                        {
                            byte[] resultbase64 = Convert.FromBase64String(seqment[1]);
                            var responseEncodeData = Des3DecodeECB(key, iv, resultbase64);
                            var xmlData = Encoding.UTF8.GetString(responseEncodeData).Replace("\0", "");
                            XmlDocument docRoot = new XmlDocument();
                            docRoot.XmlResolver = null;
                            docRoot.LoadXml(xmlData);
                            XmlNode node = docRoot.SelectSingleNode("msg");
                            if (node.Attributes["respCode"].Value == "000000")
                            {
                                res.Data = true;
                            }
                            else
                            {
                                err = node.Attributes["respDesc"].Value;
                            }
                        }
                        
                        //JObject contentJO = JObject.Parse(result.Data.Response);
                        //if ((int)contentJO["subCode"] == 1000)
                        //{
                        //    var decryptData = RSADecrypt(Convert.FromBase64String((string)contentJO["bizContent"]));
                        //    res.Data = true;
                        //    err = "";
                        //}
                        //else
                        //{
                        //    err = (string)contentJO["subMsg"];
                        //}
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

        #region RSA
        public byte[] RSAEncrypt(string text)
        {
            using (var rsaProvider = new RSACryptoServiceProvider())
            {
                string key = RSAPublicKeyJava2DotNet(publicKey);

                var inputBytes = Encoding.UTF8.GetBytes(text);
                rsaProvider.FromXmlString(key);
                int bufferSize = (rsaProvider.KeySize / 8) - 11;
                var buffer = new byte[bufferSize];
                using (MemoryStream inputStream = new MemoryStream(inputBytes), outputStream = new MemoryStream())
                {
                    while (true)
                    { //分段加密
                        int readSize = inputStream.Read(buffer, 0, bufferSize);
                        if (readSize <= 0)
                        {
                            break;
                        }
                        var temp = new byte[readSize];
                        Array.Copy(buffer, 0, temp, 0, readSize);
                        var encryptedBytes = rsaProvider.Encrypt(temp, false);
                        outputStream.Write(encryptedBytes, 0, encryptedBytes.Length);
                    }
                    return outputStream.ToArray();
                }
            }
        }

        public byte[] RSAEncrypt(byte[] k)
        {
            using (var rsaProvider = new RSACryptoServiceProvider())
            {
                string key = RSAPublicKeyJava2DotNet(publicKey);

                //var inputBytes = Encoding.UTF8.GetBytes(text);
                rsaProvider.FromXmlString(key);
                int bufferSize = (rsaProvider.KeySize / 8) - 11;
                var buffer = new byte[bufferSize];
                using (MemoryStream inputStream = new MemoryStream(k), outputStream = new MemoryStream())
                {
                    while (true)
                    { //分段加密
                        int readSize = inputStream.Read(buffer, 0, bufferSize);
                        if (readSize <= 0)
                        {
                            break;
                        }
                        var temp = new byte[readSize];
                        Array.Copy(buffer, 0, temp, 0, readSize);
                        var encryptedBytes = rsaProvider.Encrypt(temp, false);
                        outputStream.Write(encryptedBytes, 0, encryptedBytes.Length);
                    }
                    return outputStream.ToArray();
                }
            }
        }

        /// <summary>
        /// RSA解密
        /// </summary>
        /// <param name="privatekey">私钥</param>
        /// <param name="content">待解密字符串</param>
        /// <returns>解密后的字符串</returns>
        public string RSADecrypt(byte[] encryptedBytes)
        {
            using (var provider = RSACryptoService.CreateRsaProviderFromPrivateKey(privateKey/*CacheData.CurrentParam.PrivateKey*/))
            {
                int keySize = provider.KeySize / 8;
                byte[] buffer = new byte[keySize];

                using (MemoryStream input = new MemoryStream(encryptedBytes))
                using (MemoryStream output = new MemoryStream())
                {
                    while (true)
                    {
                        int readLine = input.Read(buffer, 0, keySize);
                        if (readLine <= 0)
                        {
                            break;
                        }
                        byte[] temp = new byte[readLine];
                        Array.Copy(buffer, 0, temp, 0, readLine);
                        byte[] decrypt = provider.Decrypt(temp, false);
                        output.Write(decrypt, 0, decrypt.Length);
                    }
                    return Encoding.UTF8.GetString(output.ToArray());
                }
            }
        }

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


        public class RSACryptoService
        {
            public static RSACryptoServiceProvider CreateRsaProviderFromPrivateKey(string privateKey)
            {
                var privateKeyBits = System.Convert.FromBase64String(privateKey);

                var RSA = new RSACryptoServiceProvider();
                var RSAparams = new RSAParameters();

                using (BinaryReader binr = new BinaryReader(new MemoryStream(privateKeyBits)))
                {
                    byte bt = 0;
                    ushort twobytes = 0;
                    twobytes = binr.ReadUInt16();
                    if (twobytes == 0x8130)
                        binr.ReadByte();
                    else if (twobytes == 0x8230)
                        binr.ReadInt16();
                    else
                        throw new Exception("Unexpected value read binr.ReadUInt16()");

                    twobytes = binr.ReadUInt16();
                    if (twobytes != 0x0102)
                        throw new Exception("Unexpected version");

                    bt = binr.ReadByte();
                    if (bt != 0x00)
                        throw new Exception("Unexpected value read binr.ReadByte()");

                    RSAparams.Modulus = binr.ReadBytes(GetIntegerSize(binr));
                    RSAparams.Exponent = binr.ReadBytes(GetIntegerSize(binr));
                    RSAparams.D = binr.ReadBytes(GetIntegerSize(binr));
                    RSAparams.P = binr.ReadBytes(GetIntegerSize(binr));
                    RSAparams.Q = binr.ReadBytes(GetIntegerSize(binr));
                    RSAparams.DP = binr.ReadBytes(GetIntegerSize(binr));
                    RSAparams.DQ = binr.ReadBytes(GetIntegerSize(binr));
                    RSAparams.InverseQ = binr.ReadBytes(GetIntegerSize(binr));
                }

                RSA.ImportParameters(RSAparams);
                return RSA;
            }

            public static int GetIntegerSize(BinaryReader binr)
            {
                byte bt = 0;
                byte lowbyte = 0x00;
                byte highbyte = 0x00;
                int count = 0;
                bt = binr.ReadByte();
                if (bt != 0x02)
                    return 0;
                bt = binr.ReadByte();

                if (bt == 0x81)
                    count = binr.ReadByte();
                else
                    if (bt == 0x82)
                {
                    highbyte = binr.ReadByte();
                    lowbyte = binr.ReadByte();
                    byte[] modint = { lowbyte, highbyte, 0x00, 0x00 };
                    count = BitConverter.ToInt32(modint, 0);
                }
                else
                {
                    count = bt;
                }

                while (binr.ReadByte() == 0x00)
                {
                    count -= 1;
                }
                binr.BaseStream.Seek(-1, SeekOrigin.Current);
                return count;
            }

            public static RSACryptoServiceProvider CreateRsaProviderFromPublicKey(string publicKeyString)
            {
                // encoded OID sequence for  PKCS #1 rsaEncryption szOID_RSA_RSA = "1.2.840.113549.1.1.1"
                byte[] SeqOID = { 0x30, 0x0D, 0x06, 0x09, 0x2A, 0x86, 0x48, 0x86, 0xF7, 0x0D, 0x01, 0x01, 0x01, 0x05, 0x00 };
                byte[] x509key;
                byte[] seq = new byte[15];
                int x509size;

                x509key = Convert.FromBase64String(publicKeyString);
                x509size = x509key.Length;

                // ---------  Set up stream to read the asn.1 encoded SubjectPublicKeyInfo blob  ------
                using (MemoryStream mem = new MemoryStream(x509key))
                {
                    using (BinaryReader binr = new BinaryReader(mem))  //wrap Memory Stream with BinaryReader for easy reading
                    {
                        byte bt = 0;
                        ushort twobytes = 0;

                        twobytes = binr.ReadUInt16();
                        if (twobytes == 0x8130) //data read as little endian order (actual data order for Sequence is 30 81)
                            binr.ReadByte();    //advance 1 byte
                        else if (twobytes == 0x8230)
                            binr.ReadInt16();   //advance 2 bytes
                        else
                            return null;

                        seq = binr.ReadBytes(15);       //read the Sequence OID
                        if (!CompareBytearrays(seq, SeqOID))    //make sure Sequence for OID is correct
                            return null;

                        twobytes = binr.ReadUInt16();
                        if (twobytes == 0x8103) //data read as little endian order (actual data order for Bit String is 03 81)
                            binr.ReadByte();    //advance 1 byte
                        else if (twobytes == 0x8203)
                            binr.ReadInt16();   //advance 2 bytes
                        else
                            return null;

                        bt = binr.ReadByte();
                        if (bt != 0x00)     //expect null byte next
                            return null;

                        twobytes = binr.ReadUInt16();
                        if (twobytes == 0x8130) //data read as little endian order (actual data order for Sequence is 30 81)
                            binr.ReadByte();    //advance 1 byte
                        else if (twobytes == 0x8230)
                            binr.ReadInt16();   //advance 2 bytes
                        else
                            return null;

                        twobytes = binr.ReadUInt16();
                        byte lowbyte = 0x00;
                        byte highbyte = 0x00;

                        if (twobytes == 0x8102) //data read as little endian order (actual data order for Integer is 02 81)
                            lowbyte = binr.ReadByte();  // read next bytes which is bytes in modulus
                        else if (twobytes == 0x8202)
                        {
                            highbyte = binr.ReadByte(); //advance 2 bytes
                            lowbyte = binr.ReadByte();
                        }
                        else
                            return null;
                        byte[] modint = { lowbyte, highbyte, 0x00, 0x00 };   //reverse byte order since asn.1 key uses big endian order
                        int modsize = BitConverter.ToInt32(modint, 0);

                        int firstbyte = binr.PeekChar();
                        if (firstbyte == 0x00)
                        {   //if first byte (highest order) of modulus is zero, don't include it
                            binr.ReadByte();    //skip this null byte
                            modsize -= 1;   //reduce modulus buffer size by 1
                        }

                        byte[] modulus = binr.ReadBytes(modsize);   //read the modulus bytes

                        if (binr.ReadByte() != 0x02)            //expect an Integer for the exponent data
                            return null;
                        int expbytes = (int)binr.ReadByte();        // should only need one byte for actual exponent data (for all useful values)
                        byte[] exponent = binr.ReadBytes(expbytes);

                        // ------- create RSACryptoServiceProvider instance and initialize with public key -----
                        RSACryptoServiceProvider RSA = new RSACryptoServiceProvider();
                        RSAParameters RSAKeyInfo = new RSAParameters();
                        RSAKeyInfo.Modulus = modulus;
                        RSAKeyInfo.Exponent = exponent;
                        RSA.ImportParameters(RSAKeyInfo);

                        return RSA;
                    }

                }
            }

            public static bool CompareBytearrays(byte[] a, byte[] b)
            {
                if (a.Length != b.Length)
                    return false;
                int i = 0;
                foreach (byte c in a)
                {
                    if (c != b[i])
                        return false;
                    i++;
                }
                return true;
            }
        }

        #endregion

        #region DES
        /// <summary>
        /// des64加密
        /// </summary>
        /// <param name="message">明文</param>
        /// <param name="key">密钥(8位长度的字符串)</param>
        /// <returns>密文</returns>
        public static string DES64Encrypt(string message, string key, PaddingMode paddingMode = PaddingMode.PKCS7)
        {
            if (!string.IsNullOrWhiteSpace(message))
            {
                DES des = new DESCryptoServiceProvider();
                des.Key = Encoding.UTF8.GetBytes(key);
                //des.IV = Encoding.UTF8.GetBytes(key);
                des.Mode = CipherMode.ECB;////兼容其他语言的Des加密算法
                des.Padding = paddingMode;//自动补0 
                byte[] bytes = Encoding.UTF8.GetBytes(message);
                byte[] resultBytes = des.CreateEncryptor().TransformFinalBlock(bytes, 0, bytes.Length);
                return Convert.ToBase64String(resultBytes);
            }
            return "";
        }

        /// <summary>
        /// des64解密
        /// </summary>
        /// <param name="encrypt">密文</param>
        /// <param name="key">密钥(8位长度的字符串)</param>
        /// <returns>明文</returns>
        public static string DES64Decrypt(string encrypt, string key, PaddingMode paddingMode = PaddingMode.PKCS7)
        {
            if (!string.IsNullOrWhiteSpace(encrypt))
            {
                byte[] data = Convert.FromBase64String(encrypt);
                byte[] bKey = Encoding.UTF8.GetBytes(key.Substring(0, 8));
                byte[] bIV = bKey;
                DESCryptoServiceProvider desc = new DESCryptoServiceProvider();
                desc.Mode = CipherMode.ECB;//兼容其他语言的Des加密算法,这两行很重要,不加则会解密出错
                desc.Padding = paddingMode;//自动补0  
                MemoryStream mStream = new MemoryStream();
                CryptoStream cStream = new CryptoStream(mStream, desc.CreateDecryptor(bKey, bIV), CryptoStreamMode.Write);
                cStream.Write(data, 0, data.Length);
                cStream.FlushFinalBlock();
                byte[] result = mStream.ToArray();
                return Encoding.UTF8.GetString(result, 0, result.Length);
            }
            return "";
        }

        /// <summary>  
        /// DES3 ECB模式加密  
        /// </summary>  
        /// <param name="key">密钥</param>  
        /// <param name="iv">IV(当模式为ECB时，IV无用)</param>  
        /// <param name="str">明文的byte数组</param>  
        /// <returns>密文的byte数组</returns>  
        public static byte[] Des3EncodeECB(byte[] key, byte[] iv, byte[] data)
        {             // Create a MemoryStream.  
            MemoryStream mStream = new MemoryStream();
            TripleDESCryptoServiceProvider tdsp = new TripleDESCryptoServiceProvider();
            tdsp.Mode = CipherMode.ECB;
            tdsp.Padding = PaddingMode.PKCS7;
            // Create a CryptoStream using the MemoryStream   
            // and the passed key and initialization vector (IV).  
            CryptoStream cStream = new CryptoStream(mStream,
tdsp.CreateEncryptor(key, iv),
CryptoStreamMode.Write);
            // Write the byte array to the crypto stream and flush it.  
            cStream.Write(data, 0, data.Length);
            cStream.FlushFinalBlock();
            // Get an array of bytes from the   
            // MemoryStream that holds the   
            // encrypted data.  
            byte[] ret = mStream.ToArray();
            // Close the streams.  
            cStream.Close();
            mStream.Close();
            // Return the encrypted buffer.  
            return ret;
        }

        /// <summary>  
        /// DES3 ECB模式解密  
        /// </summary>  
        /// <param name="key">密钥</param>  
        /// <param name="iv">IV(当模式为ECB时，IV无用)</param>  
        /// <param name="str">密文的byte数组</param>  
        /// <returns>明文的byte数组</returns>  
        public static byte[] Des3DecodeECB(byte[] key, byte[] iv, byte[] data)
        {

            // Create a new MemoryStream using the passed   
            // array of encrypted data.  
            MemoryStream msDecrypt = new MemoryStream(data);
            TripleDESCryptoServiceProvider tdsp = new TripleDESCryptoServiceProvider();
            tdsp.Mode = CipherMode.ECB;
            tdsp.Padding = PaddingMode.PKCS7;
            // Create a CryptoStream using the MemoryStream   
            // and the passed key and initialization vector (IV).  
            CryptoStream csDecrypt = new CryptoStream(msDecrypt,
tdsp.CreateDecryptor(key, iv),
CryptoStreamMode.Read);
            // Create buffer to hold the decrypted data.  
            byte[] fromEncrypt = new byte[data.Length];
            // Read the decrypted data out of the crypto stream  
            // and place it into the temporary buffer.  
            csDecrypt.Read(fromEncrypt, 0, fromEncrypt.Length);
            //Convert the buffer into a string and return it.  
            return fromEncrypt;
        }
        #endregion


        public void testRequest(string res)
        {
            byte[] resultbase64 = Convert.FromBase64String(res);
            var responseEncodeData = Des3DecodeECB(key, iv, resultbase64);
            var xmlData = Encoding.UTF8.GetString(responseEncodeData).Replace("\0", "");
            XmlDocument docRoot = new XmlDocument();
            docRoot.XmlResolver = null;
            docRoot.LoadXml(xmlData);

        }
        public void testResponse(string res)
        {
            var seqment = res.Split('|');
            if (seqment.Length == 3)
            {
                byte[] base64ResultData = Convert.FromBase64String(seqment[2]);
                var msg = Encoding.UTF8.GetString(base64ResultData);
            }
            else
            {
                byte[] resultbase64 = Convert.FromBase64String(seqment[1]);
                var responseEncodeData = Des3DecodeECB(key, iv, resultbase64);
                var xmlData = Encoding.UTF8.GetString(responseEncodeData).Replace("\0", "");
                XmlDocument docRoot = new XmlDocument();
                docRoot.XmlResolver = null;
                docRoot.LoadXml(xmlData);
                
            }
        }
    }
}
