using MallCoo.Framework.MongoDB;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Park.BaseRepository;
using Mc.Park.Entity;
using Mc.Park.Enum;
using Mc.Park.Service.ContractModel;
using Mc.Park.Service.Repository;
using Mc.Park.ThirdParty;
using Mc.Park.ThirdParty.Util;
using Mc.PayCenter.Protocol;
using MongoDB.Driver;
using Newtonsoft.Json;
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

namespace Mc.Park.Service
{
    public class CUPCarService : BasicParkService
    {
        /// <summary>
        /// 获取银联车主平台绑定信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<CUPBindInfoResponse> GetCUPBindStatus(CUPBindInfoRequest request)
        {
            CUPBindInfoResponse res = new CUPBindInfoResponse();
            var model = await cupBindRepo.GetAsync(x => x.UID == request.UID && x.MallID == request.MallID && x.Status == CUPBindStatus.Normal);
            if (model != null)
            {
                res.Data = new CUPBindInfoModel();
                res.Data.MallID = model.MallID;
                res.Data.OrderId = model.OrderId;
                res.Data.SignId = model.SignId;
                res.Data.Status = model.Status;
                res.Data.UID = model.UID;
            }
            return res;
        }

        /// <summary>
        /// 新增授权关系
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel> PostCUPBind(PostCUPBindRequest request)
        {
            ContractModel.ResponseModel res = new ContractModel.ResponseModel();
            var model = await cupBindRepo.GetAsync(x => x.UID == request.UID && x.MallID == request.MallID && x.Status == CUPBindStatus.Normal);
            if (model != null)
            {
                return res;
            }

            model = new CUPBind();
            model.MallID = request.MallID;
            model.OrderId = request.OrderId;
            model.SignId = request.SignId;
            model.Status = CUPBindStatus.Normal;
            model.UID = request.UID;

            await cupBindRepo.InsertAsync(model);

            return res;
        }

        /// <summary>
        /// 删除绑定关系
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel> DelCUPBind(CUPBindInfoRequest request)
        {
            ContractModel.ResponseModel res = new ContractModel.ResponseModel();
            await cupBindRepo.FindOneAndUpdateAsync(x => x.UID == request.UID && x.MallID == request.MallID && x.Status == CUPBindStatus.Normal, x => x.Set(m => m.Status, CUPBindStatus.Delete));

            return res;
        }

        public async Task GetTokenCallback(string signNo, string cardNo, string bankCardType, string orderId)
        {
            string desc = string.Format("getToken回调：{0}，{1}，{2}，{3}", signNo, cardNo, bankCardType, orderId);
            ParkFeeOrderLog log = new ParkFeeOrderLog(new ParkFeeOrder { MallID = 10008, ParkID = 1 }, desc);
            await RepositoryContainer.Resolve<ParkFeeOrderLogRepo>().InsertAsync(log);
        }

        #region 云闪付无感支付
        private static readonly string url = "http://ysf.bcbip.cn/";//测试，生产|https://partner.95516.com/
                                                                               //private static readonly string privatekey = "MIIEogIBAAKCAQEAwEYn317V2l2vQLw5fS4aKr7VlOcS0yV6J0653Zktnf5yA1Fj1YGar81wGScY5aKqv6dvPSqWZjT97XS7Gu7SdyCJZJogprlvXQZBcXmOgP5APGdTeGFdfpZlLDzg60gthTOsjZNOftkdMexFpHNs3LjIZVp0JIlqEFaa5ljaFuT+08EGnL/QWPBCd+2vsGGiWrq+nHdQKBZJIgz1xv5K/onp6ly/qqUfPYmM45ei2oAMTBjnWpWoFiLFcIY4rrcHyqGCxhTQIJBz38jYbRBzL0B4JT4OerS9TqvY+fwNVRnZrQFLmBSMTyo6n92EaaTd0wjwyKJlDqjVCMYtw2e98QIDAQABAoIBAGrtGPNxq//6JaIciuQApXCsG97o+mEN8Ha3o0mHDAVXIVSTCLANmVa3KuXyBjh+U/KtTIF5k5ZXVfed+QerVMQHBiE6TXoqmbHj7rUKYqN9wX9V/udtTi89uBn36SUvSJFRAV7iUr7cQw4mVTx1LE87O8aRnRFMkf1wDEiZlP8xdfKjAsEhPLEj7orka4nIrQ9WV92+umKrdbaLRIDzOd3j5W8qO4ChFxn4YQHyJlNHAjSs3VllUUkSXfizqgXfsCw9uYDTZhL4xcFr/TPTVTSKnrHwPk/rFXpTfyEA5NvfELXE0AW1fdOGnxmOfY+DKOhket0rbcZ+AQgM8SysijkCgYEA9/oCNiT4ZP7AzeSaFYJVCWBpRcX89/lqE4VSrVXgQ7e9juWjy385GW0ANUfANR5l5+O4xD4WIW2kkEa4042Umb6X0XJor+gp/dmhBRB0zM+fRKC/dkt5IDfO1hYyWrJ9x8nxz+Wm5AM0NrPbWZga4oGm0FkJVnRBtpO1LRdzx+cCgYEAxn7DOs/G32prsjon7/+wTyP2FITlXNKLujLshqVLTMsMrEBqYKv1anLEvr+LOrrXq3uyxLSp0f7vE9VgFL+9kEhuhK2IQSkjUdWmJHos+JkzSyu3q6Pdd4rsLFB6fr/4i4KfgbEgEpP/NmVRQCv2SkzHoUnOZC9p1WgHpugRMGcCgYBpPOPVYKk+C1N9zaeKu04ldZIXt2edQW9AK5Oj1k8fzgmXbGOwCCUOYlD1S6cJpAXxfJY8SnEP7L0rMahct7g560X48En3ZVr0zXhlcs9u4CoicOnwZSVZg/W2q6LhFOEGefCyny7Nk4KEOJ49jqzSNd26jB7HXv1IY7U/FrXfPwKBgDN5PeFrbjQTodf3EtI+6RasyayqhdwbUVa4y/Niu/MvGJs2nR9ymFLBblnUzCMvvqveiQ5Pl1Y4mQD4rVDUJDFdRyOq6JGVPG6FS+9bq3vQJqgQrzGYbd8JLJOVTx69Y5OyDPER4LJQpLcTcQ2GGPlNjds6i4YZcYWA07MprQNzAoGAYWT7cNAzIZvDrpOcoJZzMcaVyIkZBgUT1M4vtKUTNBFmO8skdVdSAP708VsKtWmzUXHF0cQ3aUNFpmECZ4qkVIqZ7xSzlcottIXGJTnMTlKG+A2taLPk1SHz7qqL9YboNkcPvcvixfVZnAwRsjgNUw2JhiF+nZ4mEsLuQ6OxnMQ=";
         string privatekey = @"MIIEogIBAAKCAQEAwEYn317V2l2vQLw5fS4aKr7VlOcS0yV6J0653Zktnf5yA1Fj
1YGar81wGScY5aKqv6dvPSqWZjT97XS7Gu7SdyCJZJogprlvXQZBcXmOgP5APGdT
eGFdfpZlLDzg60gthTOsjZNOftkdMexFpHNs3LjIZVp0JIlqEFaa5ljaFuT+08EG
nL/QWPBCd+2vsGGiWrq+nHdQKBZJIgz1xv5K/onp6ly/qqUfPYmM45ei2oAMTBjn
WpWoFiLFcIY4rrcHyqGCxhTQIJBz38jYbRBzL0B4JT4OerS9TqvY+fwNVRnZrQFL
mBSMTyo6n92EaaTd0wjwyKJlDqjVCMYtw2e98QIDAQABAoIBAGrtGPNxq//6JaIc
iuQApXCsG97o+mEN8Ha3o0mHDAVXIVSTCLANmVa3KuXyBjh+U/KtTIF5k5ZXVfed
+QerVMQHBiE6TXoqmbHj7rUKYqN9wX9V/udtTi89uBn36SUvSJFRAV7iUr7cQw4m
VTx1LE87O8aRnRFMkf1wDEiZlP8xdfKjAsEhPLEj7orka4nIrQ9WV92+umKrdbaL
RIDzOd3j5W8qO4ChFxn4YQHyJlNHAjSs3VllUUkSXfizqgXfsCw9uYDTZhL4xcFr
/TPTVTSKnrHwPk/rFXpTfyEA5NvfELXE0AW1fdOGnxmOfY+DKOhket0rbcZ+AQgM
8SysijkCgYEA9/oCNiT4ZP7AzeSaFYJVCWBpRcX89/lqE4VSrVXgQ7e9juWjy385
GW0ANUfANR5l5+O4xD4WIW2kkEa4042Umb6X0XJor+gp/dmhBRB0zM+fRKC/dkt5
IDfO1hYyWrJ9x8nxz+Wm5AM0NrPbWZga4oGm0FkJVnRBtpO1LRdzx+cCgYEAxn7D
Os/G32prsjon7/+wTyP2FITlXNKLujLshqVLTMsMrEBqYKv1anLEvr+LOrrXq3uy
xLSp0f7vE9VgFL+9kEhuhK2IQSkjUdWmJHos+JkzSyu3q6Pdd4rsLFB6fr/4i4Kf
gbEgEpP/NmVRQCv2SkzHoUnOZC9p1WgHpugRMGcCgYBpPOPVYKk+C1N9zaeKu04l
dZIXt2edQW9AK5Oj1k8fzgmXbGOwCCUOYlD1S6cJpAXxfJY8SnEP7L0rMahct7g5
60X48En3ZVr0zXhlcs9u4CoicOnwZSVZg/W2q6LhFOEGefCyny7Nk4KEOJ49jqzS
Nd26jB7HXv1IY7U/FrXfPwKBgDN5PeFrbjQTodf3EtI+6RasyayqhdwbUVa4y/Ni
u/MvGJs2nR9ymFLBblnUzCMvvqveiQ5Pl1Y4mQD4rVDUJDFdRyOq6JGVPG6FS+9b
q3vQJqgQrzGYbd8JLJOVTx69Y5OyDPER4LJQpLcTcQ2GGPlNjds6i4YZcYWA07Mp
rQNzAoGAYWT7cNAzIZvDrpOcoJZzMcaVyIkZBgUT1M4vtKUTNBFmO8skdVdSAP70
8VsKtWmzUXHF0cQ3aUNFpmECZ4qkVIqZ7xSzlcottIXGJTnMTlKG+A2taLPk1SHz
7qqL9YboNkcPvcvixfVZnAwRsjgNUw2JhiF+nZ4mEsLuQ6OxnMQ=";
        private static readonly string publickey = @"MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAqKKfzgnfkF/BfYYM7hZUdox28CxGSnj7WMAmb5zLoCJHJqPgyVaXST9AqKZrfrxBLahdhwXnm90TpJzVjS/iWEbreIfyZAjI9jOLij9I70W42nDdu3QLFZJo9nuuZAP30wk1rDsqrZhtnmFuDzjylXikubpMXVDy46qU1bEuOR0ddrOt32eOREpUp31f7hZD1kpTbuOn+CSBPZVEnCjb9inCr/Oz4Z/bsSgPYDDP99XEzA/4Vtkk1A6HvrcL3S9vktcWSCkW0ih605Mv/QdmvvBK6M89rlOYDfsl1KMoKGELZ/Jv49JJCVGQXdj0SkjOdd6mI+txGBS+/EzzZXQeOQIDAQAB";
        private const string contentType = "application/json;charset=utf-8";
        private static readonly string merId = "M201905131409408B70E";//云闪付合作伙伴开放平台入驻的商户号 
        private static readonly string serProvId = "S20190513103750FBE89";//云闪付服务商标识

        private static readonly string parkApiUrl = ConfigUtil.EnvironmentType == 2 ? "http://m.mallcoo.cn/api/park/" : "http://m-t.mallcoo.cn/api/park/";//预发布
                    
        /// <summary>
        /// 申请token
        /// </summary>
        /// <param name="mid"></param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<string>> GetToken(long mid = 0)
        {
            string method = "GetToken";
            Dictionary<string, string> parms = new Dictionary<string, string>();
            parms.Add("merId", merId);
            parms.Add("serProvId", serProvId);
            parms.Add("reqTime", DateTime.Now.ToString("yyyyMMddHHmmss"));

            string signContent = GetSignContent(parms);
            var shadata = SHA256(signContent).ToLower();
            string rsaSign = GetRSA2Sign(shadata);

            parms.Add("signature", rsaSign);
            string body = JsonConvert.SerializeObject(parms);

            ContractModel.ResponseModel<string> res = new ContractModel.ResponseModel<string>();
            var result = await HttpRequestUtil.SendRequest(mid, method, url + "gateway/api/sptoken/getToken", body, contentType, "POST");
            if (result.Code == 1)
            {
                JObject jobj = JObject.Parse(result.Data.Response);
                if ((string)jobj["respCode"] == "00")
                {
                    Dictionary<string, string> resParms = new Dictionary<string, string>();
                    resParms.Add("respMsg", (string)jobj["respMsg"]);
                    resParms.Add("respCode", (string)jobj["respCode"]);
                    resParms.Add("token", (string)jobj["token"]); 
                    string resSignContent = GetSignContent(resParms);
                    var resShadata = SHA256(resSignContent).ToLower();
                    string resSign = (string)jobj["signature"];
                    var verifySign = RSACheckContent(resShadata, resSign);
                    if(!verifySign)
                    {
                        res.Code = 0;
                        res.Message = "数据来源不正确";
                        return res;
                    }
                    string token = (string)jobj["token"];
                    //拿token->去无感签约页面(绑定银行卡和个人信息，orderId唯一，返回签约号，orderId)
                    var callbackurl = System.Web.HttpUtility.UrlEncode(parkApiUrl+"test/GetTokenCallback");//http%3a%2f%2fm-t.mallcoo.cn%2fapi%2fpark%2ftest%2fGetTokenCallback
                    var h5 = url + "/senseless_h5/#/page1?token=" + token + "&cbUrl=" + callbackurl + "&orderId=" + parms["reqTime"];
                    res.Data = h5;
                }
                else
                {
                    res.Code = 0;
                    res.Message = (string)jobj["respMsg"];
                }
            }
            return res;
        }

        /// <summary>
        /// 用户无感签约信息查询
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="signNo">签约号</param>
        /// <param name="orderId">订单id 保证唯一 小于等于20位</param>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<string>> GetSign(long mid,string signNo,string orderId)
        {
            string method = "GetSign";
            Dictionary<string, string> parms = new Dictionary<string, string>();
            parms.Add("merId", merId);//云闪付合作伙伴开放平台入驻的商户号 
            parms.Add("serProvId", serProvId);//云闪付服务商标识
            parms.Add("signNo", signNo);
            parms.Add("orderId", orderId);

            string signContent = GetSignContent(parms);
            var shadata = SHA256(signContent).ToLower();
            string rsaSign = GetRSA2Sign(shadata);

            parms.Add("signature", rsaSign);
            string body = JsonConvert.SerializeObject(parms);

            ContractModel.ResponseModel<string> res = new ContractModel.ResponseModel<string>();
            var result = await HttpRequestUtil.SendRequest(mid, method, url + "gateway/api/senseless-pay/basic/contract/getSign", body, contentType, "POST");
            if (result.Code == 1)
            {
                JObject jobj = JObject.Parse(result.Data.Response);
                if ((string)jobj["respCode"] == "00")
                {
                    Dictionary<string, string> resParms = new Dictionary<string, string>();
                    resParms.Add("certType", (string)jobj["certType"]);
                    resParms.Add("signTime", (string)jobj["signTime"]);
                    resParms.Add("accountName", (string)jobj["accountName"]);
                    resParms.Add("bankCardNo", (string)jobj["bankCardNo"]);
                    resParms.Add("orderId", (string)jobj["orderId"]);
                    resParms.Add("signStatus", (string)jobj["signStatus"]);
                    resParms.Add("bankCardType", (string)jobj["bankCardType"]);
                    resParms.Add("mobile", (string)jobj["mobile"]);
                    resParms.Add("signNo", (string)jobj["signNo"]);
                    resParms.Add("certNo", (string)jobj["certNo"]);
                    resParms.Add("respMsg", (string)jobj["respMsg"]);
                    resParms.Add("merId", (string)jobj["merId"]);
                    resParms.Add("respCode", (string)jobj["respCode"]);
                    string resSignContent = GetSignContent(resParms);
                    var resShadata = SHA256(resSignContent).ToLower();
                    string resSign = (string)jobj["signature"];
                    var verifySign = RSACheckContent(resShadata, resSign);
                    if (!verifySign)
                    {
                        res.Code = 0;
                        res.Message = "数据来源不正确";
                        return res;
                    }
                    string signStatus = (string)jobj["signStatus"];
                    //string _signNo = (string)jobj["signNo"];
                    //string bankCardType = (string)jobj["bankCardType"];
                    //string bankCardNo = (string)jobj["bankCardNo"];
                    res.Data = signStatus;
                }
                else
                {
                    res.Code = 0;
                    res.Message = (string)jobj["respMsg"];
                }
            }
            return res;
        }

        /// <summary>
        /// 用户无感解约 
        /// </summary>
        /// <returns></returns>
        public async Task<ContractModel.ResponseModel<string>> UnSign(long mid,string signNo)
        {
            string method = "UnSign";
            Dictionary<string, string> parms = new Dictionary<string, string>();
            parms.Add("merId", merId);//云闪付合作伙伴开放平台入驻的商户号 
            parms.Add("serProvId", serProvId);//云闪付服务商标识
            parms.Add("signNo", signNo);

            string signContent = GetSignContent(parms);
            var shadata = SHA256(signContent).ToLower();
            string rsaSign = GetRSA2Sign(shadata);

            parms.Add("signature", rsaSign);
            string body = JsonConvert.SerializeObject(parms);
            ContractModel.ResponseModel<string> res = new ContractModel.ResponseModel<string>();
            var result = await HttpRequestUtil.SendRequest(mid, method, url + "gateway/api/senseless-pay/basic/contract/unSign", body, contentType, "POST");
            if (result.Code == 1)
            {
                JObject jobj = JObject.Parse(result.Data.Response);

                Dictionary<string, string> resParms = new Dictionary<string, string>();
                resParms.Add("respMsg", (string)jobj["respMsg"]);
                resParms.Add("respCode", (string)jobj["respCode"]);
                string resSignContent = GetSignContent(resParms);
                var resShadata = SHA256(resSignContent).ToLower();
                string resSign = (string)jobj["signature"];
                var verifySign = RSACheckContent(resShadata, resSign);
                if (!verifySign)
                {
                    res.Code = 0;
                    res.Message = "数据来源不正确";
                    return res;
                }
                if ((string)jobj["respCode"] != "00")
                {
                    res.Code = 0;
                    res.Message = (string)jobj["respMsg"];
                }
            }
            return res;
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

        #region 签名与验签
        public string GetSignContent(IDictionary<string, string> parameters)
        {
            // 第一步：把字典按Key的字母顺序排序
            IDictionary<string, string> sortedParams = new SortedDictionary<string, string>(parameters);
            Array.Sort(sortedParams.Keys.ToArray(), string.CompareOrdinal);//ASCII码从小到大排序
            IEnumerator<KeyValuePair<string, string>> dem = sortedParams.GetEnumerator();

            // 第二步：把所有参数名和参数值串在一起
            StringBuilder query = new StringBuilder();
            while (dem.MoveNext())
            {
                string key = dem.Current.Key;
                string value = dem.Current.Value;
                //if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(value))
                //{
                    query.Append(key).Append("=").Append(value).Append("&");
                //}
            }
            string content = query.ToString().Substring(0, query.Length - 1);
            return content;
        }

        public string GetRSA2Sign(string data, string charset = "")
        {
            byte[] signatureBytes = null;
            try
            {
                RSACryptoServiceProvider rsaCsp = null;
                //字符串获取
                rsaCsp = LoadCertificateString();

                byte[] dataBytes = null;
                if (string.IsNullOrEmpty(charset))
                {
                    dataBytes = Encoding.UTF8.GetBytes(data);
                }
                else
                {
                    dataBytes = Encoding.GetEncoding(charset).GetBytes(data);
                }
                if (null == rsaCsp)
                {
                    throw new Exception("您使用的私钥格式错误，请检查RSA私钥配置" + ",charset = " + charset);
                }
                signatureBytes = rsaCsp.SignData(dataBytes, "SHA256");
                //signatureBytes = rsaCsp.SignData(dataBytes, "SHA1");//update by zh

            }
            catch (Exception ex)
            {
                throw new Exception("您使用的私钥格式错误，请检查RSA私钥配置" + ",charset = " + charset);
            }

            return Convert.ToBase64String(signatureBytes);
        }

        private RSACryptoServiceProvider LoadCertificateString()
        {
            byte[] data = null;
            //读取
            data = Convert.FromBase64String(privatekey);

            try
            {
                RSACryptoServiceProvider rsa = DecodeRSAPrivateKey(data);
                return rsa;
            }
            catch (Exception ex)
            {

            }
            return null;
        }

        private RSACryptoServiceProvider DecodeRSAPrivateKey(byte[] privkey, string signType = "RSA")
        {
            byte[] MODULUS, E, D, P, Q, DP, DQ, IQ;

            // --------- Set up stream to decode the asn.1 encoded RSA private key ------
            MemoryStream mem = new MemoryStream(privkey);
            BinaryReader binr = new BinaryReader(mem);  //wrap Memory Stream with BinaryReader for easy reading
            byte bt = 0;
            ushort twobytes = 0;
            int elems = 0;
            try
            {
                twobytes = binr.ReadUInt16();
                if (twobytes == 0x8130) //data read as little endian order (actual data order for Sequence is 30 81)
                    binr.ReadByte();    //advance 1 byte
                else if (twobytes == 0x8230)
                    binr.ReadInt16();    //advance 2 bytes
                else
                    return null;

                twobytes = binr.ReadUInt16();
                if (twobytes != 0x0102) //version number
                    return null;
                bt = binr.ReadByte();
                if (bt != 0x00)
                    return null;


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
                //CspParameters CspParameters = new CspParameters();
                //CspParameters.Flags = CspProviderFlags.UseMachineKeyStore;

                int bitLen = 1024;
                if ("RSA2".Equals(signType))
                {
                    bitLen = 2048;
                }

                //RSACryptoServiceProvider RSA = new RSACryptoServiceProvider(bitLen, CspParameters);
                RSACryptoServiceProvider RSA = new RSACryptoServiceProvider(bitLen);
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
            catch (Exception ex)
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
            byte lowbyte = 0x00;
            byte highbyte = 0x00;
            int count = 0;
            bt = binr.ReadByte();
            if (bt != 0x02)		//expect integer
                return 0;
            bt = binr.ReadByte();

            if (bt == 0x81)
                count = binr.ReadByte();	// data size in next byte
            else
                if (bt == 0x82)
            {
                highbyte = binr.ReadByte(); // data size in next 2 bytes
                lowbyte = binr.ReadByte();
                byte[] modint = { lowbyte, highbyte, 0x00, 0x00 };
                count = BitConverter.ToInt32(modint, 0);
            }
            else
            {
                count = bt;     // we already have the data size
            }

            while (binr.ReadByte() == 0x00)
            {	//remove high order zeros in data
                count -= 1;
            }

            binr.BaseStream.Seek(-1, SeekOrigin.Current);		//last ReadByte wasn't a removed zero, so back up a byte
            return count;
        }

        public static string SHA256(string data)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(data);
            byte[] hash = SHA256Managed.Create().ComputeHash(bytes);

            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < hash.Length; i++)
            {
                builder.Append(hash[i].ToString("X2"));
            }

            return builder.ToString();
        }

        public bool RSACheckContent(string signContent, string sign, string charset ="utf-8", string signType="RSA")
        {
            try
            {
                if (string.IsNullOrEmpty(charset))
                {
                    charset = "GBK";
                }

                // 公钥处理
                var sPublicKeyPEM = "-----BEGIN PUBLIC KEY-----\r\n";
                sPublicKeyPEM += publickey;
                sPublicKeyPEM += "-----END PUBLIC KEY-----\r\n\r\n";

                if ("RSA2".Equals(signType))
                {
                    using (RSACryptoServiceProvider rsa = new RSACryptoServiceProvider())
                    {
                        rsa.PersistKeyInCsp = false;
                        RSAParameters paraPub = ConvertFromPublicKeyCore(publickey);
                        rsa.ImportParameters(paraPub);
                        bool bVerifyResultOriginal = rsa.VerifyData(Encoding.GetEncoding(charset).GetBytes(signContent), "SHA256", Convert.FromBase64String(sign));
                        return bVerifyResultOriginal;
                    }

                }
                else
                {
                    RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
                    rsa.PersistKeyInCsp = false;
                    RSACryptoServiceProviderExtension.LoadPublicKeyPEM(rsa, sPublicKeyPEM);

                    //SHA1CryptoServiceProvider sha1 = new SHA1CryptoServiceProvider();//update zh
                    SHA256CryptoServiceProvider sha1 = new SHA256CryptoServiceProvider();
                    bool bVerifyResultOriginal = rsa.VerifyData(Encoding.GetEncoding(charset).GetBytes(signContent), sha1, Convert.FromBase64String(sign));
                    return bVerifyResultOriginal;
                }
            }
            catch
            {
                return false;
            }

        }


        #region

        internal static RSAParameters ConvertFromPublicKeyCore(string pemFileConent)
        {

            if (string.IsNullOrEmpty(pemFileConent))
            {
                throw new ArgumentNullException("pemFileConent", "This arg cann't be empty.");
            }
            pemFileConent = pemFileConent.Replace("-----BEGIN PUBLIC KEY-----", "").Replace("-----END PUBLIC KEY-----", "").Replace("\n", "").Replace("\r", "");
            byte[] keyData = Convert.FromBase64String(pemFileConent);
            bool keySize1024 = (keyData.Length == 162);
            bool keySize2048 = (keyData.Length == 294);
            if (!(keySize1024 || keySize2048))
            {
                throw new ArgumentException("pem file content is incorrect, Only support the key size is 1024 or 2048");
            }
            byte[] pemModulus = (keySize1024 ? new byte[128] : new byte[256]);
            byte[] pemPublicExponent = new byte[3];
            Array.Copy(keyData, (keySize1024 ? 29 : 33), pemModulus, 0, (keySize1024 ? 128 : 256));
            Array.Copy(keyData, (keySize1024 ? 159 : 291), pemPublicExponent, 0, 3);
            RSAParameters para = new RSAParameters();
            para.Modulus = pemModulus;
            para.Exponent = pemPublicExponent;
            return para;
        }

        #endregion

        #endregion

        #endregion
        InterfaceConfigRepo interfaceConfigRepo = RepositoryContainer.Resolve<InterfaceConfigRepo>();
        InterfaceRecoverLogRepo interfaceRecoverLogRepo = RepositoryContainer.Resolve<InterfaceRecoverLogRepo>();
        public async Task RecoverInterface()
        {
            var date = DateTime.Now.AddDays(-90);
            var now = DateTime.Now;
            //1天内 熔断的记录 最近100条
            List<InterfaceRecoverLog> recoverLogList = await interfaceRecoverLogRepo.GetListAsync(x => x.CreateTime > date && x.IsRecovery == false && x.NextRunTime.HasValue && x.NextRunTime.Value < now, null, x => x.CreateTime,SortType.Descending, 100, readPreference: ReadPreference.PrimaryPreferred);
            if (recoverLogList?.Count > 0)
            {
                foreach (var item in recoverLogList)
                {
                    //log.Error("熔断恢复 s interfaceRecoverLog.ID=" + item.ID + " Executed=" + item.Executed);

                    //多台部署，防止执行多次
                    var entity = await interfaceRecoverLogRepo.FindOneAndUpdateAsync(x => x.ID == item.ID && (!x.Executed.HasValue || x.Executed == false), x => x.Set(y => y.Executed, true), writeConcern: WriteConcern.Acknowledged);
                    if (entity == null)
                        continue;

                    var itfs = await interfaceConfigRepo.GetAsync(x => x.MallID == item.MallID, readPreference: ReadPreference.PrimaryPreferred);
                    if (itfs != null && itfs.MethodConfigs?.Count > 0)
                    {
                        var methodConfigs = itfs.MethodConfigs;
                        var method = methodConfigs.Find(x => x.Method == item.MethodName && x.Status == Park.Enum.Status.Freezed);
                        if (method != null)
                        {
                            int succCount = 0;
                            var urlBase = 0 == 0 ? itfs.PreConfig.ParkFeeUrl : itfs.ProConfig.ParkFeeUrl;
                            var urlArray = urlBase.Split(';');
                            string remark = item.Remark + " 响应时长";
                            for (int j = 0; j < urlArray.Length; j++)
                            {
                                var url = urlArray[j] + method.RelativeUrl;
                                for (int i = 0; i < 10; i++)
                                {
                                    var res = await ParkServiceProxy.Request(item.MallID, item.MethodName, url, "", method.ContentType, "POST");
                                    remark += i + ":" + res.Mills + ":date:" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss:fff") + "|";
                                    succCount++;
                                    if (method.TimeOut - res.Mills >= 50)
                                    {
                                        //await Task.Delay(2000);
                                    }
                                    else { break; }
                                }
                            }
                            if (succCount == 10 * urlArray.Length)
                            {
                                method.Status = Park.Enum.Status.Normal;
                                await interfaceConfigRepo.FindOneAndUpdateAsync(x => x.ID == item.InterfaceID, x => x.Set(y => y.MethodConfigs, methodConfigs), writeConcern: WriteConcern.Acknowledged);

                                await interfaceFuseLogRepo.FindOneAndUpdateAsync(x => x.ID == item.InterfaceFuseLogID, x => x.Set(y => y.IsRecovery, true).Set(y => y.RecoverState, 2), writeConcern: WriteConcern.Acknowledged);

                                remark += "；2.已恢复；";
                                await interfaceRecoverLogRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x.Set(y => y.IsRecovery, true).Set(y => y.Remark, remark).Set(y => y.UpdateTime, DateTime.Now).Set(y => y.Updator, "RecoverInterfaceOperJob"), writeConcern: WriteConcern.Acknowledged);
                            }
                            else
                            {
                                //10次验证失败
                                var nextRunTime = item.NextRunInterval > 0 ? item.NextRunTime.Value.AddMinutes(item.NextRunInterval) : DateTime.Now;
                                if (remark.Length > 2000) { remark = "clear"; }
                                remark += "；2.验证失败；本次NextRunTime:" + item.NextRunTime + " 下次NextRunTime:" + nextRunTime;
                                await interfaceRecoverLogRepo.FindOneAndUpdateAsync(x => x.ID == item.ID, x => x.Set(y => y.NextRunTime, nextRunTime).Set(y => y.Remark, remark).Set(y => y.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
                            }
                        }
                    }
                    //log.Error("熔断恢复 e interfaceRecoverLog.ID=" + item.ID + " Executed=" + entity.Executed);
                }
            }
        }
    }
}
