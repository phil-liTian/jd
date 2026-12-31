using Mc.MallCardHelper;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Xml.Linq;

namespace Mc.InvoiceCenter.ClientApp.Service
{
    public class InvoiceOrdersService
    {
        /// <summary>
        /// 证书
        /// </summary>
        private static Dictionary<string, string> _dicCer = new Dictionary<string, string>()
        {
            { "0","..\\Certificate\\11108_Cer_Test.cer"},
            { "2","..\\Certificate\\11108_Cer.cer"}
        };
        private static Dictionary<string, string> _dicCerPwd = new Dictionary<string, string>()
        {
            { "0",""},
            { "2","78028C"}
        };
        /// <summary>
        /// 购方名称
        /// </summary>
        private static Dictionary<string, string> _dicXSF_MC = new Dictionary<string, string>()
        {
            { "0","百旺电子测试2"},
            { "2","深圳市天安云谷物业服务有限公司"}
        };
        private static Dictionary<string, string> _dicXSF_DZDH = new Dictionary<string, string>()
        {
            { "0","深圳科技园"},
            { "2","深圳市龙岗区坂田街道雪岗路2018号天安云谷产业园一期1栋A座1F 0755-85236957"}
        };
        private static Dictionary<string, string> _dicXSF_YHZH = new Dictionary<string, string>()
        {
            { "0","3213213213"},
            { "2","民生银行深圳坂田支行  1835014170000039"}
        };
        /// <summary>
        /// 
        /// </summary>
        private static Dictionary<string, string> _dicAppID = new Dictionary<string, string>()
        {
            { "0","6d29f136114544bcc73edcce960c430231183cc192c433e2b9ebcad56e8ceb08"},
            { "2","114e06a2e5211b307e6af421da7fc1a96bfb15d8fddaeee41b7efa153483e6eb"}
        };
        private static Dictionary<string, string> _dicAppKey = new Dictionary<string, string>()
        {
            { "0","5EE6C2C11DD421F2"},
            { "2","8E96032ACA807842"}
        };
        public static async Task<HttpResponseMessage> VerifySign(string xmlParam, string EnvironmentType)
        {
            string xml = "<RESPONSE><RSCODE>{0}</RSCODE><MSG>{1}</MSG></RESPONSE>";
            string xmlresult = "";
            try
            {
                EnvironmentType = "2";
                string CerAddress = HttpContext.Current.Server.MapPath(_dicCer[EnvironmentType]);
                if (!string.IsNullOrEmpty(xmlParam))
                {
                    string xmldec = xmlParam;
                    string shopNo = SafeUtil.GetXmlElementText(xmldec, "shopNo");
                    string orderNo = SafeUtil.GetXmlElementText(xmldec, "orderNo");
                    string amt = SafeUtil.GetXmlElementText(xmldec, "amt");
                    string orderDate = SafeUtil.GetXmlElementText(xmldec, "orderDate");
                    string fptAccount = SafeUtil.GetXmlElementText(xmldec, "fptAccount");
                    string openId = SafeUtil.GetXmlElementText(xmldec, "openId");
                    string phone = SafeUtil.GetXmlElementText(xmldec, "phone");
                    string email = SafeUtil.GetXmlElementText(xmldec, "email");
                    string project = SafeUtil.GetXmlElementText(xmldec, "project");
                    string head = SafeUtil.GetXmlElementText(xmldec, "head");
                    string nsrsbh = SafeUtil.GetXmlElementText(xmldec, "nsrsbh");
                    string gmf_nsrsbh = SafeUtil.GetXmlElementText(xmldec, "gmf_nsrsbh");
                    string gmf_yhzh = SafeUtil.GetXmlElementText(xmldec, "gmf_yhzh");
                    string gmf_dzdh = SafeUtil.GetXmlElementText(xmldec, "gmf_dzdh");
                    string sign = SafeUtil.GetXmlElementText(xmldec, "sign");
                    string version = SafeUtil.GetXmlElementText(xmldec, "VERSION");
                    StringBuilder builder = new StringBuilder();
                    builder.Append("shopNo=" + shopNo).Append("&").Append("orderNo=" + orderNo).Append("&").Append("amt=" + amt).Append("&").Append("orderDate=" + orderDate).Append("&").Append("fptAccount=" + fptAccount).Append("&").Append("openId=" + openId).Append("&").Append("phone=" + phone).Append("&").Append("email=" + email).Append("&").Append("project=" + project).Append("&").Append("head=" + head).Append("&").Append("nsrsbh=" + nsrsbh).Append("&").Append("gmf_nsrsbh=" + gmf_nsrsbh).Append("&").Append("gmf_yhzh=" + gmf_yhzh).Append("&").Append("gmf_dzdh=" + gmf_dzdh);
                    if (SafeUtil.Verify(builder.ToString(), sign, CerAddress, _dicCerPwd[EnvironmentType]))
                    {
                        double amount = double.Parse(amt);
                        double se = (amount / (1 + 0.05)) * 0.05;
                        List<object> list = new List<object>();
                        var details = new
                        {
                            FPHXZ = "0",//发票行性质
                            SPBM = "3040502020200000000",//商品编码
                            ZXBM = "",//自行编码
                            YHZCBS = "0",//优惠政策标识
                            LSLBS = "",//零税率标识
                            ZZSTSGL = "",//增值税特殊管理
                            XMMC = "停车费",//项目名称
                            GGXH = "",//规格型号
                            DW = "",//计量单位
                            XMSL = "1",//项目数量
                            XMDJ = (amount - se).ToString("N2"),//项目单价
                            XMJE = (amount - se).ToString("N2"),//项目金额
                            SL = "0.05",//税率
                            SE = se.ToString("N2"),//税额
                            BY1 = "",//发票
                            BY2 = "",
                            BY3 = "",
                            BY4 = "",
                            BY5 = ""
                        };
                        list.Add(details);
                        var dataFPKJ = new
                        {
                            REQUEST_COMMON_FPKJ = new
                            {
                                FPQQLSH = orderNo,//发票请求流水号
                                BMB_BBH = version,//编码版本号
                                ZSFS = "0",//征税方式
                                KPLX = "0",//开票类型
                                XSF_NSRSBH = nsrsbh,//销售方纳税人识别号
                                XSF_MC = _dicXSF_MC[EnvironmentType],//销售方名称
                                XSF_DZDH = _dicXSF_DZDH[EnvironmentType],//销售方地址、电话
                                XSF_YHZH = _dicXSF_YHZH[EnvironmentType],//销售方银行账号
                                GMF_NSRSBH = gmf_nsrsbh,//购买方纳税人识别号
                                GMF_MC = head,//购买方名称
                                GMF_DZDH = gmf_dzdh,//购买方地址、电话
                                GMF_YHZH = gmf_yhzh,//购买方银行账号
                                GMF_SJH = phone,//购买方手机号
                                GMF_DZYX = email,//购买方电子邮箱
                                FPT_ZH = fptAccount,//购买方发票通平台账户
                                WX_OPENID = openId,//微信 openId
                                KPR = "林云琪",//开票人
                                SKR = "许金金",//收款人
                                FHR = "方东全",//复核人
                                YFP_DM = "",//原发票代码
                                YFP_HM = "",//原发票号码
                                JSHJ = amount,//价税合计
                                HJJE = (amount - se).ToString("N2"),//合计金额
                                HJSE = se.ToString("N2"),//合计税额
                                KCE = "",//扣除额
                                BZ = "",//备注
                                HYLX = "0",//0 商业、 1 其它
                                BY1 = "",
                                BY2 = "",
                                BY3 = "",
                                BY4 = "",
                                BY5 = "",
                                BY6 = "",
                                BY7 = "",
                                BY8 = "",
                                BY9 = "",
                                BY10 = "",
                                COMMON_FPKJ_XMXXS = new
                                {
                                    COMMON_FPKJ_XMXX = list
                                },
                            }
                        };

                        string jsondate = JsonConvert.SerializeObject(dataFPKJ);
                        string appid = _dicAppID[EnvironmentType];
                        string interfaceCode = "DFXJ1001";
                        string interfaceId = "";
                        string AesKey = _dicAppKey[EnvironmentType];
                        string requestCode = "DZFPQZ";
                        string requestTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        string responseCode = "DS";
                        string dataExchangeId = responseCode + interfaceCode + DateTime.Now.ToString("yyyyMMdd") + DateTime.Now.ToString("HHmmsssfff");
                        var content = Convert.ToBase64String(Encoding.UTF8.GetBytes(jsondate));
                        var contentKey = SafeUtil.AesEncrypt(SafeUtil.ToMd532(content).ToLower(), AesKey);

                        var data = new
                        {
                            @interface = new
                            {
                                globalInfo = new
                                {
                                    appId = appid,
                                    interfaceId = interfaceId,
                                    interfaceCode = interfaceCode,
                                    requestCode = requestCode,
                                    requestTime = requestTime,
                                    responseCode = responseCode,
                                    dataExchangeId = dataExchangeId
                                },
                                returnStateInfo = new
                                {
                                    returnCode = "",
                                    returnMessage = ""
                                },
                                Data = new
                                {
                                    dataDescription = new
                                    {
                                        zipCode = "0"
                                    },
                                    content = content,
                                    contentKey = contentKey
                                },
                            },
                        };

                        var ret = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
                        {
                            MallID = 11108,
                            Method = "CreateNotifyBill",
                            Args = new List<string> { JsonConvert.SerializeObject(data) }
                        }));
                        if (ret.Code != 1)
                        {
                            xmlresult = string.Format(xml, "5", ret.Message);
                            return new HttpResponseMessage { Content = new StringContent(xmlresult, Encoding.GetEncoding("UTF-8"), "text/xml") };

                        }
                        var invoiceData = JsonConvert.DeserializeObject<InvoiceData>(ret.Data);
                        if (invoiceData != null)
                        {
                            if (invoiceData.returnCode == "0000" && invoiceData.returnMessage.Contains("此发票已经开具过"))
                            {
                                xmlresult = string.Format(xml, "0", invoiceData.returnMessage);
                            }
                            else
                            {
                                xmlresult = string.Format(xml, invoiceData.returnCode, invoiceData.returnMessage);
                            }
                        }
                        else
                        {
                            xmlresult = string.Format(xml, "1", ret.Message + "开票失败");
                        }
                    }
                    else
                    {
                        xmlresult = string.Format(xml, "2", "验签失败");
                    }
                }
            }
            catch (Exception ex)
            {
                xmlresult = string.Format(xml, "3", ex.Message);
            }
            HttpResponseMessage result = new HttpResponseMessage { Content = new StringContent(xmlresult, Encoding.GetEncoding("UTF-8"), "text/xml") };
            return result;
        }
    }
    public class SafeUtil
    {
        /// <summary>
        /// 验证签名
        /// </summary>第 7 页
        /// <param name="OriginalString">原文： UTF8 编码</param>
        /// <param name="SignatureString">签名： base64 编码的字节</param>
        /// <param name="publicKeyPath">公钥路径</param>
        /// <returns> 验签结果</returns>
        public static bool Verify(string OriginalString, string SignatureString, string publicKeyPath, string dicCerPwd)
        {
            //将 base64 签名数据转码为字节
            byte[] signedBase64 = Convert.FromBase64String(SignatureString);
            byte[] orgin = Encoding.UTF8.GetBytes(OriginalString);
            X509Certificate2 x509_Cer1 = new X509Certificate2(publicKeyPath, dicCerPwd);
            RSACryptoServiceProvider oRSA = new RSACryptoServiceProvider();
            oRSA.FromXmlString(x509_Cer1.PublicKey.Key.ToXmlString(false));
            bool bVerify = oRSA.VerifyData(orgin, "SHA1", signedBase64);
            return bVerify;

        }

        public static string GetXmlElementText(string xmlText, string elementName, bool ignoreNamespace = false)
        {
            try
            {
                if (ignoreNamespace)
                {
                    //删掉所有的xmlns、xsi属性,但包含soap头的除外
                    string filter = @"xmlns(:(?!soap)\w+)?=""([^""]+)""|xsi(:\w+)?=""([^""]+)""";
                    xmlText = Regex.Replace(xmlText, filter, "");
                }
                XDocument xDoc = XDocument.Parse(xmlText);
                var element = xDoc.Descendants(elementName).FirstOrDefault();
                if (element != null)
                {
                    return element.Value;
                }
            }
            catch { }
            return string.Empty;
        }

        public static string AesEncrypt(string str, string key)
        {
            if (string.IsNullOrEmpty(str))
            {
                return null;
            }

            Byte[] toEncryptArray = Encoding.UTF8.GetBytes(str);

            RijndaelManaged rm = new RijndaelManaged
            {
                Key = Encoding.UTF8.GetBytes(key),
                Mode = CipherMode.ECB,
                Padding = PaddingMode.PKCS7
            };

            ICryptoTransform cTransform = rm.CreateEncryptor();
            Byte[] resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);

            return Convert.ToBase64String(resultArray, 0, resultArray.Length);
        }
        public static string AesDecrypt(string str, string key)
        {
            if (string.IsNullOrEmpty(str))
            {
                return null;
            }

            Byte[] toEncryptArray = Convert.FromBase64String(str);

            RijndaelManaged rm = new RijndaelManaged
            {
                Key = Encoding.UTF8.GetBytes(key),
                Mode = CipherMode.ECB,
                Padding = PaddingMode.PKCS7
            };

            ICryptoTransform cTransform = rm.CreateDecryptor();
            Byte[] resultArray = cTransform.TransformFinalBlock(toEncryptArray, 0, toEncryptArray.Length);

            return Encoding.UTF8.GetString(resultArray);
        }

        public static string ToMd532(string s, string encoder = "UTF-8", bool Upper = true)
        {
            if (s == null)
            {
                return string.Empty;
            }
            var encoding = Encoding.GetEncoding(encoder);
            MD5 md5 = MD5.Create();
            byte[] bytes = md5.ComputeHash(encoding.GetBytes(s));
            string mdsStr = string.Join("", bytes.Select(b => b.ToString("X2")));
            if (Upper == false)
            {
                return mdsStr.ToLower();
            }
            return mdsStr;
        }

        /// <summary>
        /// 验证签名
        /// </summary>
        /// <param name="data">原文： UTF8 编码</param>
        /// <param name="privateKeyPath">证书路径：
        ///certs/mycert.key</param>
        /// <returns> 验签</returns>
        public string Sign(string data, string privateKeyPath)
        {
            RSACryptoServiceProvider rsaCsp = LoadCertificateFile(privateKeyPath);
            byte[] dataBytes = Encoding.UTF8.GetBytes(data);
            byte[] signatureBytes = rsaCsp.SignData(dataBytes, "SHA1");
            return Convert.ToBase64String(signatureBytes);
        }

        private byte[] GetPem(string type, byte[] data)
        {
            string pem = Encoding.UTF8.GetString(data);
            string header = String.Format("-----BEGIN {0}-----", type);
            string footer = String.Format("-----END {0}-----",
            type);
            int start = pem.IndexOf(header) + header.Length;
            int end = pem.IndexOf(footer, start);

            string base64 = pem.Substring(start, (end - start));
            return Convert.FromBase64String(base64);
        }

        private RSACryptoServiceProvider LoadCertificateFile(string filename)
        {
            using (FileStream fs = File.OpenRead(filename))
            {
                byte[] data = new byte[fs.Length];
                byte[] res = null;
                fs.Read(data, 0, data.Length);
                if (data[0] != 0x30)
                {
                    res = GetPem("RSA PRIVATE KEY", data);
                }
                try
                {
                    RSACryptoServiceProvider rsa = DecodeRSAPrivateKey(res);
                    return rsa;
                }
                catch (Exception)
                {
                }
                return null;
            }
        }

        private RSACryptoServiceProvider DecodeRSAPrivateKey(byte[] privkey)
        {
            byte[] MODULUS, E, D, P, Q, DP, DQ, IQ;

            // --------- Set up stream to decode the asn.1 encoded RSA private key ------
            MemoryStream mem = new MemoryStream(privkey);
            BinaryReader binr = new BinaryReader(mem); //wrapMemory Stream with BinaryReader for easy reading
            byte bt = 0;
            ushort twobytes = 0;
            int elems = 0;
            try
            {
                twobytes = binr.ReadUInt16();
                if (twobytes == 0x8130) //data read as littleendian order(actual data order for Sequence is 30 81)
                {
                    binr.ReadByte(); //advance 1 byte
                }
                else if (twobytes == 0x8230)
                {
                    binr.ReadInt16(); //advance 2 bytes
                }
                else
                {
                    return null;
                }

                twobytes = binr.ReadUInt16();
                if (twobytes != 0x0102) //version number
                {
                    return null;
                }

                bt = binr.ReadByte();
                if (bt != 0x00)
                {
                    return null;
                }


                //------ all private key components are Integer sequences ----
                elems = GetIntegerSize(binr);
                MODULUS = binr.ReadBytes(elems);

                elems = GetIntegerSize(binr);
                E = binr.ReadBytes(elems);

                elems = GetIntegerSize(binr);
                D = binr.ReadBytes(elems);

                elems = GetIntegerSize(binr);
                P = binr.ReadBytes(elems);

                elems = GetIntegerSize(binr);
                Q = binr.ReadBytes(elems);

                elems = GetIntegerSize(binr);
                DP = binr.ReadBytes(elems);

                elems = GetIntegerSize(binr);
                DQ = binr.ReadBytes(elems);

                elems = GetIntegerSize(binr);
                IQ = binr.ReadBytes(elems);


                // ------- create RSACryptoServiceProvider instance and initialize with public key -----
                CspParameters CspParameters = new CspParameters
                {
                    Flags = CspProviderFlags.UseMachineKeyStore
                };
                RSACryptoServiceProvider RSA = new RSACryptoServiceProvider(1024, CspParameters);
                RSAParameters RSAparams = new RSAParameters();
                RSAparams.Modulus = MODULUS;
                RSAparams.Exponent = E;
                RSAparams.D = D;
                RSAparams.P = P;
                RSAparams.Q = Q;
                RSAparams.DP = DP;
                RSAparams.DQ = DQ;
                RSAparams.InverseQ = IQ;
                RSA.ImportParameters(RSAparams);
                return RSA;
            }
            catch (Exception)
            {

                return null;
            }
            finally
            {
                binr.Close();
            }
        }

        private int GetIntegerSize(BinaryReader binr)
        {
            byte bt = 0;
            byte highbyte = 0x00;
            byte lowbyte = 0x00;
            int count = 0;
            bt = binr.ReadByte();
            if (bt != 0x02) //expect integer
            {
                return 0;
            }

            bt = binr.ReadByte();

            if (bt == 0x81)
            {
                count = binr.ReadByte(); // data size in next byte
            }
            else
            if (bt == 0x82)
            {
                highbyte = binr.ReadByte(); // data size i2 bytes
                lowbyte = binr.ReadByte();
                byte[] modint = { lowbyte, highbyte, 0x00, 0x00 };
                count = BitConverter.ToInt32(modint, 0);
            }
            else
            {
                count = bt; // we already have the data size
            }

            while (binr.ReadByte() == 0x00)
            { //remove high order zeros in data
                count -= 1;
            }
            binr.BaseStream.Seek(-1, SeekOrigin.Current);
            //last ReadByte wasn't a removed zero, so back up a byte
            return count;
        }
    }

    public class InvoiceData
    {
        public string returnCode { get; set; }
        public string returnMessage { get; set; }

    }
    public class InvoiceRequest
    {
        public string xmlParam { get; set; }
    }
}
