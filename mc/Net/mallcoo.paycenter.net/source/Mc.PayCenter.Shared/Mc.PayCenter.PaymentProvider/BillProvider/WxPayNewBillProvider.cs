using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Entity.PayAccountConfig;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.WxPayNew;
using Mc.PayCenter.Util;


namespace Mc.PayCenter.PaymentProvider.BillProvider
{
    /// <summary>
    /// 微信收付通账单相关实现
    /// </summary>
    [DependencyIoc(typeof(IBillProvider), (int)PayChannel.WxPayNew)]
    public class WxPayNewBillProvider : BaseBillProvider<WxPayNewAccount>
    {

        private IShopChannelPayAccountConfigRepository _channelPayAccountConfigRep;
        readonly IMerchantFundFlowBillRepository _merchantFlowBillRep;
        readonly IShopApplyMentOrderRepository _shopApplyMentOrderRep;
        private readonly IPayChannelRepository payChannelRepository;

        public WxPayNewBillProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services) : base(_services)
        {
            _channelPayAccountConfigRep = ObjectFactory.GetInstance<IShopChannelPayAccountConfigRepository>(_services);
            _merchantFlowBillRep = ObjectFactory.GetInstance<IMerchantFundFlowBillRepository>(_services);
            _shopApplyMentOrderRep = ObjectFactory.GetInstance<IShopApplyMentOrderRepository>(_services);
            payChannelRepository = ObjectFactory.GetInstance<IPayChannelRepository>(_services);
        }

        /// <summary>
        /// 商户资金账单导出
        /// </summary>
        /// <returns></returns>
        public async override Task<string> MerchantFundFlowBillDownLoad(string billDate, WxPayNewAccount account)
        {
            var response = await WxPayNewUtil.MerchantFundFlowBill(billDate, account);
            if (response != null && response.download_bill_count > 0)
            {
                foreach (var item in response.download_bill_list)
                {
                    //获取二进制返回内容，商户账单
                    var billByteData = await WxPayNewUtil.GetByteUrlDownLoad(item.download_url, account);
                    //对encrypt_key先做Base64解码
                    byte[] keyData = Convert.FromBase64String(item.encrypt_key);
                    //获取密钥原文：对解码结果使用商户证书私钥进行RSA解密，指定填充方式为最优非对称加密填充(OAEP)
                    var decryptKey = WxRsaEncryptUtil.RSADecryptByte(keyData, account.Certificate);
                    //账单明文，附加数据包填空
                    var result = WxAesGcmUtil.AesGcmDecryptByte("", item.nonce, billByteData, decryptKey);
                    return result;
                }
            }
            return "false";
        }

        /// <summary>
        /// 交易账单下载
        /// </summary>
        /// <returns></returns>
        public async override Task<string> FundTradeBillDownLoad(string billDate, WxPayNewAccount account)
        {
            //获取交易账单
            var response = await WxPayNewUtil.FundTradeBill(billDate, account);
            if (response != null && !string.IsNullOrEmpty(response.download_url))
            {
                return await WxPayNewUtil.GetStringUrlDownLoad(response.download_url, account);
            }
            return "false";
        }

        /// <summary>
        /// 资金账单下载
        /// </summary>
        /// <returns></returns>
        public async override Task<string> FundFlowBillDownLoad(string billDate, WxPayNewAccount account)
        {
            //获取资金账单
            var response = await WxPayNewUtil.FundFlowBill(billDate, account);
            if (response != null && !string.IsNullOrEmpty(response.download_url))
            {
                return await WxPayNewUtil.GetStringUrlDownLoad(response.download_url, account);
            }
            return "false";
        }
        /// <summary>
        /// 渠道二级商户资金账单下载
        /// </summary>
        /// <param name="billDate"></param>
        /// <param name="account"></param>
        /// <param name="channel"></param>
        /// <param name="channelMchId"></param>
        /// <returns></returns>
        public override async Task<BillDownLoadResponse> ChannelMerchantBillDownLoad(string billDate, WxPayNewAccount account, int channel, string channelMchId)
        {
            BillDownLoadResponse result = new BillDownLoadResponse()
            {
                IsSuccess = false
            };

            //获取所有进件成功订单
            var shopApplyOrderList = await _shopApplyMentOrderRep.GetAllFinishOrders();
            //进件工单
            ShopApplyMentOrder applyOrder;
            //获取资金账单
            var response = await WxPayNewUtil.MerchantFundFlowBill(billDate, account);

            if (response != null && response.download_bill_count > 0)
            {
                foreach (var item in response.download_bill_list)
                {
                    //获取二进制返回内容，商户账单
                    var billByteData = await WxPayNewUtil.GetByteUrlDownLoad(item.download_url, account);
                    //对encrypt_key先做Base64解码
                    byte[] keyData = Convert.FromBase64String(item.encrypt_key);
                    //获取密钥原文：对解码结果使用商户证书私钥进行RSA解密，指定填充方式为最优非对称加密填充(OAEP)
                    var decryptKey = WxRsaEncryptUtil.RSADecryptByte(keyData, account.Certificate);
                    //账单明文，附加数据包填空
                    var merchantFlowresult = WxAesGcmUtil.AesGcmDecryptByte("", item.nonce, billByteData, decryptKey);

                    //生成账单记录
                    if (!string.IsNullOrEmpty(merchantFlowresult))
                    {
                        string[] merchantBillList = merchantFlowresult.Split(new string[] { "\r\n" }, StringSplitOptions.RemoveEmptyEntries);

                        int merchantBillLen = merchantBillList.Length;

                        for (int i = 0; i < merchantBillLen; i++)
                        {
                            string[] merchantBillArray = merchantBillList[i].Replace("`", "").Split(new string[] { "," }, StringSplitOptions.None);

                            if (i > 0 && i < (merchantBillLen - 2))
                            {
                                MerchantFundFlowBill merchantBill = new MerchantFundFlowBill();
                                if (!string.IsNullOrEmpty(merchantBillArray[0]))
                                {

                                    var mchId = merchantBillArray[11];
                                    applyOrder = new ShopApplyMentOrder();
                                    if (!string.IsNullOrEmpty(mchId))
                                    {
                                        applyOrder = shopApplyOrderList.Where(p => p.MchId == mchId).FirstOrDefault();
                                        if (applyOrder != null && applyOrder.ID > 0)
                                        {
                                            merchantBill.MallId = applyOrder.MallId;
                                        }
                                    }

                                    merchantBill.TradeTime = Convert.ToDateTime(merchantBillArray[0]);
                                    merchantBill.PaymentNumber = merchantBillArray[1];
                                    merchantBill.TransactionId = merchantBillArray[2];
                                    merchantBill.BusinessName = merchantBillArray[3];
                                    merchantBill.BusinessType = merchantBillArray[4];
                                    merchantBill.InoutType = merchantBillArray[5];

                                    if (merchantBillArray[5].Trim() == "收入")
                                    {
                                        merchantBill.FundInoutType = FundInoutType.Income;
                                    }
                                    else if (merchantBillArray[5].Trim() == "支出")
                                    {
                                        merchantBill.FundInoutType = FundInoutType.Outlay;
                                    }
                                    else
                                    {
                                        merchantBill.FundInoutType = FundInoutType.Undetermined;
                                    }
                                    merchantBill.InoutFee = Convert.ToDecimal(merchantBillArray[6]);
                                    merchantBill.BalanceFee = Convert.ToDecimal(merchantBillArray[7]);

                                    merchantBill.Applicant = merchantBillArray[8];
                                    merchantBill.Remarks = merchantBillArray[9];
                                    merchantBill.VoucherNumber = merchantBillArray[10];
                                    merchantBill.MchId = merchantBillArray[11];
                                    merchantBill.AccountType = merchantBillArray[12];
                                    merchantBill.Channel = (int)PayChannel.WxPayNew;
                                    merchantBill.CreateTime = DateTime.Now;
                                    await _merchantFlowBillRep.InsertAsync(merchantBill);
                                }
                            }
                        }
                    }
                }
            }
            result.IsSuccess = true;
            return result;
        }


        /// <summary>
        /// 获取渠道账户信息
        /// </summary>
        /// <param name="channel"></param>
        /// <param name="mchId"></param>
        /// <returns></returns>
        public override async Task<FundBillChannelInfo> ChannelAccountInfoQuery(int channel, long mchId)
        {
            //拼接配置Id
            string configId = $"{mchId}_{(int)channel}";
            var wxChannelPayAccount = await _channelPayAccountConfigRep.GetAsync(configId);
            if (wxChannelPayAccount == null || string.IsNullOrEmpty(wxChannelPayAccount.MchNum))
            {
                throw new Entity.Exceptions.McPayException(ResponseCode.CurrentShopAccountNotFoundOrComplete);
            }

            FundBillChannelInfo result = new FundBillChannelInfo();
            result.Channel = channel;
            result.ChannelName = (await payChannelRepository.GetByEnum(channel)).DetailName;
            result.MchNo = wxChannelPayAccount.MchNum;
            result.Extension = new List<string>{
                     "资金明细账单内将包含业务交易、退款、手续费等该账户资金变动的所有明细内容",
                     "微信仅支持获取1年内的交易明细账单",
                     "确认获取后将在2小时内发送至填写的邮箱"
                    };
            return result;
        }
    }
}
