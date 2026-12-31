using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.SDK.PayUtil;
using Mc.PayCenter.Util;
using Newtonsoft.Json;
using System.Security.Cryptography;
using System.Text;

namespace Mc.PayCenter.SDK.CmbPay
{
    /// <summary>
    /// 招行一网通支付工具类
    /// </summary>
    public class CmbPayUtil
    {
        static readonly string PubKeyGetUrl = GlobalConfigContainerUtil.Instance().CmbPubKeyGetUrl;
        static readonly string UserPayUrl = GlobalConfigContainerUtil.Instance().CmbUserPayUrl;
        static readonly string OrderQueryUrl = GlobalConfigContainerUtil.Instance().CmbOrderQueryUrl;
        //static readonly string RefundUrl = GlobalConfigContainerUtil.Instance().CmbRefundUrl";
        //static readonly string RefundQueryUrl = GlobalConfigContainerUtil.Instance().CmbRefundQueryUrl;
        static readonly string UserSignUrl = GlobalConfigContainerUtil.Instance().CmbUserSignUrl;
        //招行免密接口
        /// <summary>
        /// 
        /// </summary>
        static readonly string CmbDoBusinessUrl = GlobalConfigContainerUtil.Instance().CmbDoBusinessUrl;
        //static readonly string NoSecRefundUrl = GlobalConfigContainerUtil.Instance().CmbNoSecRefundUrl;
        //static readonly string NoSecQueryUrl = GlobalConfigContainerUtil.Instance().CmbNoSecQueryUrl;
        static readonly string NoSecUserSignUrl = GlobalConfigContainerUtil.Instance().CmbNoSecUserSignUrl;
        //招行二维码支付
        static readonly string CmbQRPayUrl = GlobalConfigContainerUtil.Instance().CmbQRPayUrl;
        static readonly string RefundUrlV2 = GlobalConfigContainerUtil.Instance().CmbRefundUrlV2;
        static readonly string RefundQueryUrlV2 = GlobalConfigContainerUtil.Instance().CmbRefundQueryUrlV2;


        static Log _log = new Log(nameof(CmbPayUtil));


        /// <summary>
        /// 无感执行超时时间
        /// </summary>
        static  readonly int _noSecTimeOutMillisecond = 1200;


        /// <summary>
        /// 招行组装Html
        /// </summary>
        /// <typeparam name="TOrder"></typeparam>
        /// <param name="account"></param>
        /// <param name="order"></param>
        /// <param name="returnUrl"></param>
        /// <returns></returns>
        public static string UnifiedOrder(CmbPayAccount account, PaymentOrder order, string returnUrl)
        {
            CmbRequestModel<CmbPayParams> request = new CmbRequestModel<CmbPayParams>();
            request.AssembleData(account, order);
            if (!string.IsNullOrEmpty(returnUrl))
            {
                request.ReqData.ReturnUrl = returnUrl;
            }
            request.Sign = CmbPayUtil.MakeSign(request, account.PrivateKey);
            string result = CmbDataBuilder.BuildSubmitForm(request, UserPayUrl);
            return result;
        }

        /// <summary>
        /// 获取支付签名
        /// </summary>
        /// <returns></returns>
        public static string UserSign(CmbPayAccount account, long mallid, string accountid, string accountVersion, string userId, string returnUrl)
        {
            CmbRequestModel<CmbUserSignParams> request = new CmbRequestModel<CmbUserSignParams>();
            request.AssembleData<object>(account, null);
            request.ReqData.returnUrl = returnUrl;
            request.ReqData.agrNo = "CMB" + mallid + userId;
            request.ReqData.noticePara = mallid + "|" + accountid + "|" + accountVersion;//mallid|accountid|accountVersion
            request.ReqData.userID = userId;
            request.Sign = CmbPayUtil.MakeSign(request, account.PrivateKey);
            string result = CmbDataBuilder.BuildSubmitForm(request, UserSignUrl);
            return result;
        }

        /// <summary>
        /// 更新公钥
        /// </summary>
        public static async Task<string> UpdatePublicKey(CmbPayAccount account)
        {
            CmbRequestModel<PubKeyParams> request = new CmbRequestModel<PubKeyParams>();
            request.AssembleData<object>(account, null);
            var result = await CmbNetClient.ExcuteAsync<PubKeyParams, PubKeyModel>(request, account.PrivateKey, PubKeyGetUrl, false);
            //if (VerifySign(result.sign, result.rspData.FbPubKey, MakeStrToSign<PubKeyModel>(result)))
            //{
            if (result.rspData.RspCode == "SUC0000")
            {
                //获取到最新的公钥信息
                return result.rspData.FbPubKey;
            }
            else
            {
                throw new Exception("获取异常：" + result.rspData.RspMsg);
            }
            //}
            //throw new Exception("验签失败");
        }

        /// <summary>
        /// 发起退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<CmbResult<RefundResult>> Refund(RefundOrder order, CmbPayAccount account, PaymentOrder paymentOrder)
        {
            CmbRequestModel<RefundData> request = new CmbRequestModel<RefundData>();
            request.AssembleData(account, order);
            request.ReqData.date = paymentOrder.PaymentTime.ToString("yyyyMMdd");
            var refundResult = await CmbNetClient.ExcuteAsync<RefundData, RefundResult>(request, account.PrivateKey, RefundUrlV2, false);
            return refundResult;
        }

        /// <summary>
        /// 退款查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<CmbResult<RefundOrderQueryResult>> RefundQuery(RefundOrder order, CmbPayAccount account)
        {
            CmbRequestModel<RefundOrderQueryData> request = new CmbRequestModel<RefundOrderQueryData>();
            request.AssembleData(account, order);
            var refundOrderQueryResult = await CmbNetClient.ExcuteAsync<RefundOrderQueryData, RefundOrderQueryResult>(request, account.PrivateKey, RefundQueryUrlV2, false);
            return refundOrderQueryResult;
        }

        /// <summary>
        /// 订单查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<CmbResult<CmbOrderQueryResult>> OrderQuery(PaymentOrder order, CmbPayAccount account)
        {
            CmbRequestModel<CmbOrderQueryData> request = new CmbRequestModel<CmbOrderQueryData>();
            request.AssembleData(account, order);
            var orderQueryResult = await CmbNetClient.ExcuteAsync<CmbOrderQueryData, CmbOrderQueryResult>(request, account.PrivateKey, OrderQueryUrl, false);
            return orderQueryResult;
        }


        /// <summary>
        /// 进行签名
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="request"></param>
        public static string MakeSign<T>(CmbRequestModel<T> request, string signKey) where T : ICmbRequestData, new()
        {
            var dic = TypeInfoUtil.GetSignDictionary(request.ReqData);
            var keys = dic.Keys.ToArray();
            Array.Sort(keys, (a, b) => string.Compare(a, b, StringComparison.Ordinal));
            StringBuilder signSb = new StringBuilder();
            foreach (var k in keys)
            {
                if (dic[k] is ValueType || dic[k] is string)
                {
                    signSb.Append($"{k}={dic[k] }&");
                }
                else
                {
                    signSb.Append($"{k}={JsonConvert.SerializeObject(dic[k])}&");
                }
            }
            var signString = signSb.ToString().TrimEnd('&');
            return Sha256Encrypt(signString, signKey);
        }

        #region 签名方法

        /// <summary>
        /// Sha256加密
        /// </summary>
        /// <param name="strToSign"></param>
        /// <param name="sMerchantKey"></param>
        /// <returns></returns>
        private static string Sha256Encrypt(string strToSign, string sMerchantKey)
        {
            //拼接支付密钥
            strToSign += "&" + sMerchantKey;
            //SHA-256签名
            byte[] baSrc = Encoding.GetEncoding("UTF-8").GetBytes(strToSign.ToString());
            SHA256 sha = new SHA256CryptoServiceProvider();
            byte[] baResult = sha.ComputeHash(baSrc);
            //转为16进制字符串
            return HexString(baResult);
        }

        /// <summary>
        /// 字节数组转换为16进制字符串
        /// </summary>
        /// <param name="baSrc"></param>
        /// <returns></returns>
        private static string HexString(byte[] baSrc)
        {
            if (baSrc == null)
            {
                return "";
            }
            int nByteNum = baSrc.Length;
            StringBuilder sbResult = new StringBuilder(nByteNum * 2);
            for (int i = 0; i < nByteNum; i++)
            {
                char chHex;
                byte btHigh = (byte)((baSrc[i] & 0xF0) >> 4);
                if (btHigh < 10)
                {
                    chHex = (char)('0' + btHigh);
                }
                else
                {
                    chHex = (char)('A' + (btHigh - 10));
                }
                sbResult.Append(chHex);

                byte btLow = (byte)(baSrc[i] & 0x0F);
                if (btLow < 10)
                {
                    chHex = (char)('0' + btLow);
                }
                else
                {
                    chHex = (char)('A' + (btLow - 10));
                }
                sbResult.Append(chHex);
            }
            return sbResult.ToString();
        }

        #endregion


        #region 验签方法

        /// <summary>
        /// 获取待验签字符串
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static string MakeStrToSign(Dictionary<string, object> request)
        {
            var keys = request.Keys.ToArray();
            Array.Sort(keys, (a, b) => string.Compare(a, b, StringComparison.Ordinal));
            StringBuilder signSb = new StringBuilder();
            foreach (var k in keys)
            {
                if (request[k] is ValueType || request[k] is string)
                {
                    signSb.Append($"{k}={request[k] }&");
                }
                else
                {
                    signSb.Append($"{k}={JsonConvert.SerializeObject(request[k])}&");
                }
            }
            var signString = signSb.ToString().TrimEnd('&');

            return signString;
        }
        /// <summary>
        /// 验证签名
        /// </summary>
        /// <returns></returns>
        public static bool VerifySign(string notify, string pubKey)
        {
            var result = CmbDataBuilder.ConvertFromJson<CmbNotifyResponse>(notify);

            var strToSign = MakeStrToSign(result.noticeData);
            return isValidSignature(strToSign, result.sign, pubKey);
        }


        /// <summary>
        /// 验证签名
        /// </summary>
        /// <param name="strToSign"></param>
        /// <param name="strSign"></param>
        /// <param name="publicKey"></param>
        /// <returns></returns>
        public static bool isValidSignature(string strToSign, string strSign, string publicKey)
        {
            byte[] bSource = Encoding.UTF8.GetBytes(strToSign);
            byte[] bSigdat = Convert.FromBase64String(strSign);
            byte[] bCert = null;
            try
            {
                bCert = Convert.FromBase64String(publicKey);
            }
            catch (System.Exception ex)
            {
                Console.WriteLine("证书异常：" + ex.Message);
                return false;
            }
            try
            {
                RSA rsaPub = RSA.Create();
                rsaPub.ImportSubjectPublicKeyInfo(bCert, out _);
                if (!rsaPub.VerifyData(bSource, bSigdat, HashAlgorithmName.SHA1, RSASignaturePadding.Pkcs1))
                {
                    Console.WriteLine("验证签名失败");
                    return false;
                }
            }
            catch (System.Exception ex)
            {
                Console.WriteLine("验证签名异常：" + ex.Message);
                return false;
            }
            return true;
        }
        /// <summary>
        /// 比较方法
        /// </summary>
        /// <param name="a"></param>
        /// <param name="b"></param>
        /// <returns></returns>
        private static bool CompareBytearrays(byte[] a, byte[] b)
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
        #endregion


        #region 免密支付方法

        /// <summary>
        /// 免密退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <param name="paymentOrder"></param>
        /// <returns></returns>
        public static async Task<CmbResult<NoSecRefundResult>> NoSecRefund(RefundOrder order, CmbPayAccount account, PaymentOrder paymentOrder)
        {
            var logSb = new StringBuilder();
            logSb.AppendLine($"招行无感停车退款支付单号：{order.Id},订单号：{order.OrderNo}");
            CmbRequestModel<NoSecRefundData> request = new CmbRequestModel<NoSecRefundData>();
            request.AssembleData(account, order);
            string _userid = paymentOrder.UserId.ToString();
            if (paymentOrder.UserId == 0)
            {
                _userid = Guid.NewGuid().ToString("N").Substring(0, 20); ;
            }
            request.ReqData.agrNo = "CMB" + order.MallId + _userid;
            request.ReqData.origDate = paymentOrder.PaymentTime.ToString("yyyyMMdd");
            var refundResult = await CmbNetClient.ExcuteAsync<NoSecRefundData, NoSecRefundResult>(request, account.PrivateKey, CmbDoBusinessUrl, false);
            logSb.AppendLine($"招行无感停车退款响应:{JsonConvert.SerializeObject(refundResult)}");
            _log.Info(logSb.ToString());
            return refundResult;
        }
        /// <summary>
        /// 签订支付协议（未安装招商银行APP）
        /// </summary>
        /// <param name="account"></param>
        /// <param name="mallid"></param>
        /// <param name="accountid"></param>
        /// <param name="accountVersion"></param>
        /// <param name="userId"></param>
        /// <param name="returnUrl"></param>
        /// <returns></returns>
        public static string NoSecUserSign(CmbPayAccount account, long mallid, string accountid, string accountVersion, string userId, string returnUrl)
        {
            CmbRequestModel<CmbUserNoSecSignParams> request = new CmbRequestModel<CmbUserNoSecSignParams>();
            request.AssembleData<object>(account, null);
            request.ReqData.returnUrl = returnUrl;
            request.ReqData.agrNo = "CMB" + mallid + userId;
            request.ReqData.noticePara = mallid + "|" + accountid + "|" + accountVersion;//mallid|accountid|accountVersion
            request.ReqData.userID = userId;
            request.Sign = CmbPayUtil.MakeSign(request, account.PrivateKey);
            string result = CmbDataBuilder.BuildSubmitForm(request, NoSecUserSignUrl);
            return result;
        }
        /// <summary>
        /// 免密支付
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <param name="carNumber"></param>
        /// <param name="chargingTime"></param>
        /// <param name="parkingName"></param>
        /// <returns></returns>
        public static async Task<Tuple<CmbResult<CmbNoSecPayResult>, string>> NosecPay(PaymentOrder order, CmbPayAccount account, string carNumber, int chargingTime, string parkingName)
        {
            CmbRequestModel<CmbNoSecPayParams> request = new CmbRequestModel<CmbNoSecPayParams>();
            request.AssembleData(account, order);
            var payResult = new CmbResult<CmbNoSecPayResult>();
            //这里将支付账号版本号传出，以便后续添加支付单查询任务时使用
            order.PayAccountVersion = account.Version;
            var logSb = new StringBuilder();
            var requestData = "";
            //调起停车平台代扣接口
            //加签
            request.Sign = CmbPayUtil.MakeSign(request, account.PrivateKey);
            requestData = string.Format("jsonRequestData={0}&charset=utf-8", CmbDataBuilder.BuildJson(request));
            //payResult = await CmbNetClient.ExcuteWithNoSecAsync<CmbNoSecPayParams, CmbNoSecPayResult>(request, CmbDoBusinessUrl, false);
            _log.Info("招行免密,支付单号{0},请求参数:{1}", order.Id,requestData);
            //获取免密支付结果
            var response = await CmbNetClient.ExcuteAsyncWithTimeOut(CmbDoBusinessUrl, requestData, _noSecTimeOutMillisecond, "application/x-www-form-urlencoded");
            logSb.AppendLine($"招行免密下单响应:{response}");
            _log.Info(logSb.ToString());
            //实体转换
            payResult= CmbDataBuilder.ConvertFromJson<CmbResult<CmbNoSecPayResult>>(response, false);

            return new Tuple<CmbResult<CmbNoSecPayResult>, string>(payResult, requestData);
        }
        /// <summary>
        /// 免密支付退款查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<CmbResult<NoSecPayQueryResult>> NoSecRefundQuery(RefundOrder order, CmbPayAccount account)
        {
            CmbRequestModel<NoSecRefundOrderQueryData> request = new CmbRequestModel<NoSecRefundOrderQueryData>();
            request.AssembleData(account, order);
            var refundOrderQueryResult = await CmbNetClient.ExcuteAsync<NoSecRefundOrderQueryData, NoSecPayQueryResult>(request, account.PrivateKey, CmbDoBusinessUrl, false);
            return refundOrderQueryResult;
        }
        /// <summary>
        /// 免密支付订单查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account">
        /// <returns></returns>
        public static async Task<Tuple<CmbResult<NoSecPayQueryResult>, string>> NoSecOrderQuery(PaymentOrder order, CmbPayAccount account)
        {
            var requestInfo = "";
            CmbRequestModel<CmbNoSecOrderQueryData> request = new CmbRequestModel<CmbNoSecOrderQueryData>();
            request.AssembleData(account, order);
            request.Sign = CmbPayUtil.MakeSign(request, account.PrivateKey);
            requestInfo = string.Format("jsonRequestData={0}&charset=utf-8", CmbDataBuilder.BuildJson(request));
            var orderQueryResult = await CmbNetClient.ExcuteWithNoSecAsync<CmbNoSecOrderQueryData, NoSecPayQueryResult>(request, CmbDoBusinessUrl, false);
            return new Tuple<CmbResult<NoSecPayQueryResult>, string>(orderQueryResult, requestInfo);
        }

        /// <summary>
        /// 关闭免密支付功能
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<CmbResult<NoSecPayClosedResult>> CloseNoSecPayAction(CmbPayAccount account, long mallid, string userId)
        {
            CmbRequestModel<CmbCloseNoSecPayData> request = new CmbRequestModel<CmbCloseNoSecPayData>();
            request.AssembleData<object>(account, null);
            request.ReqData.agrNo = "CMB" + mallid + userId;
            var orderQueryResult = await CmbNetClient.ExcuteAsync<CmbCloseNoSecPayData, NoSecPayClosedResult>(request, account.PrivateKey, CmbDoBusinessUrl, false);
            return orderQueryResult;
        }
        #endregion


        #region 招行二维码支付
        /// <summary>
        /// 招行二维码支付统一下单
        /// </summary>
        /// <param name="account"></param>
        /// <param name="order"></param>
        /// <param name="returnUrl"></param>
        /// <returns></returns>
        public static string QRPayUnifiedOrder(CmbPayAccount account, PaymentOrder order, string returnUrl)
        {
            CmbRequestModel<CmbQRPayParams> request = new CmbRequestModel<CmbQRPayParams>();
            request.AssembleData(account, order);
            if (!string.IsNullOrEmpty(returnUrl))
            {
                request.ReqData.ReturnUrl = returnUrl;
            }
            request.Sign = CmbPayUtil.MakeSign(request, account.PrivateKey);
            string result = CmbDataBuilder.BuildSubmitForm(request, CmbQRPayUrl);
            return result;
        }
        #endregion


        #region   退款V2版本(支持随机立减相关退款)

        /// <summary>
        /// 发起退款
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<CmbResult<RefundResult>> RefundV2(RefundOrder order, CmbPayAccount account, PaymentOrder paymentOrder)
        {
            CmbRequestModel<RefundData> request = new CmbRequestModel<RefundData>();
            request.AssembleData(account, order);
            request.ReqData.date = paymentOrder.PaymentTime.ToString("yyyyMMdd");
            var refundResult = await CmbNetClient.ExcuteAsync<RefundData, RefundResult>(request, account.PrivateKey, RefundUrlV2, false);
            return refundResult;
        }

        /// <summary>
        /// 退款查询
        /// </summary>
        /// <param name="order"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public static async Task<CmbResult<RefundOrderQueryResult>> RefundQueryV2(RefundOrder order, CmbPayAccount account)
        {
            CmbRequestModel<RefundOrderQueryData> request = new CmbRequestModel<RefundOrderQueryData>();
            request.AssembleData(account, order);
            var refundOrderQueryResult = await CmbNetClient.ExcuteAsync<RefundOrderQueryData, RefundOrderQueryResult>(request, account.PrivateKey, RefundQueryUrlV2, false);
            return refundOrderQueryResult;
        }


        #endregion
    }
}
