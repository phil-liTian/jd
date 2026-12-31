using Mc.PayCenter.Data.MongoRepositorys;
using Mc.PayCenter.Entity.Pay;
using Mc.PayCenter.Enum;
using Mc.PayCenter.IProvider;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using Mc.PayCenter.SDK.JdAggregate;
using Mc.PayCenter.Util;

namespace Mc.PayCenter.PaymentProvider.BillProvider
{
    /// <summary>
    /// 聚合账单相关实现
    /// </summary>
    [DependencyIoc(typeof(IBillProvider), (int)PayChannel.JdAggregate)]
    public class JdAggregateBillProvider : BaseBillProvider<JdaPayAccount>
    {

        private IShopChannelPayAccountConfigRepository _channelPayAccountConfigRep;
        private IPayChannelRepository payChannelRepository;

        public JdAggregateBillProvider(Microsoft.Extensions.DependencyInjection.IServiceCollection _services):base(_services)
        {
            _channelPayAccountConfigRep = ObjectFactory.GetInstance<IShopChannelPayAccountConfigRepository>(_services);
            payChannelRepository = ObjectFactory.GetInstance<IPayChannelRepository>(_services);
        }
        /// <summary>
        /// 渠道二级商户资金账单下载
        /// </summary>
        /// <param name="billDate"></param>
        /// <param name="account"></param>
        /// <param name="channel"></param>
        /// <param name="channelMchId"></param>
        /// <returns></returns>
        public async override Task<BillDownLoadResponse> ChannelMerchantBillDownLoad(string billDate, JdaPayAccount account, int channel, string channelMchId)
        {
            BillDownLoadResponse result = new BillDownLoadResponse()
            {
                IsSuccess = false,
                JdAResult = ""
            };

            var response = await JdAggregatePayUtil.GetMerchantFundFlowBill(billDate, channelMchId, account);

            if (response.IsSuccess() && response.Data != null && !string.IsNullOrEmpty(response.Data.DownloadUrl))
            {
                var billData = JdAggregatePayUtil.GetDataTableUrlDownLoad(response.Data.DownloadUrl, channelMchId);

                if (!string.IsNullOrEmpty(billData))
                {
                    result.JdAResult = billData;
                    result.IsSuccess = true;
                }
            }
            //{
            //    foreach (var item in response.download_bill_list)
            //    {
            //        //获取二进制返回内容，商户账单
            //        var billByteData = await WxPayNewUtil.GetByteUrlDownLoad(item.download_url, account);
            //        //对encrypt_key先做Base64解码
            //        byte[] keyData = Convert.FromBase64String(item.encrypt_key);
            //        //获取密钥原文：对解码结果使用商户证书私钥进行RSA解密，指定填充方式为最优非对称加密填充(OAEP)
            //        var decryptKey = WxRsaEncryptUtil.RSADecryptByte(keyData, account.Certificate);
            //        //账单明文，附加数据包填空
            //        var result = WxAesGcmUtil.AesGcmDecryptByte("", item.nonce, billByteData, decryptKey);
            //        return result;
            //    }
            //}
            return result;
        }
        /// <summary>
        /// 资金账单下载
        /// </summary>
        /// <param name="billDate"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override Task<string> FundFlowBillDownLoad(string billDate, JdaPayAccount account)
        {
            throw new NotImplementedException();
        }
        /// <summary>
        /// 资金交易账单下载
        /// </summary>
        /// <param name="billDate"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override Task<string> FundTradeBillDownLoad(string billDate, JdaPayAccount account)
        {
            throw new NotImplementedException();
        }
        /// <summary>
        /// 获取商户资金账单
        /// </summary>
        /// <param name="billDate"></param>
        /// <param name="account"></param>
        /// <returns></returns>
        public override Task<string> MerchantFundFlowBillDownLoad(string billDate, JdaPayAccount account)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 获取渠道账户信息
        /// </summary>
        /// <param name="channel"></param>
        /// <param name="mchId"></param>
        /// <returns></returns>
        public override async Task<FundBillChannelInfo> ChannelAccountInfoQuery(int channel, long mchId)
        {
            var channelPayAccountList = await _channelPayAccountConfigRep.GetChannelPayAccountConfigsByMchId(mchId);
            if (channelPayAccountList == null || channelPayAccountList.Count <= 0)
            {
                throw new Entity.Exceptions.McPayException(ResponseCode.ShopPayAccountIsError);
            }
            var whiteBillPayAccount = channelPayAccountList.Where(t => t.Channel == (int)PayChannel.JdaWhiteBill).FirstOrDefault();
            var wxPayAccount = channelPayAccountList.Where(t => t.Channel == (int)PayChannel.JdaWxPay).FirstOrDefault();
            if (whiteBillPayAccount == null && wxPayAccount == null)
            {
                throw new Entity.Exceptions.McPayException(ResponseCode.CurrentShopAccountNotFoundOrComplete);
            }
            FundBillChannelInfo result = new FundBillChannelInfo();
            result.Channel = channel;
            var channelInfo = await payChannelRepository.GetByEnum(channel);
            result.ChannelName = channelInfo.DetailName;
            result.MchNo = whiteBillPayAccount?.CustomerNum??wxPayAccount?.CustomerNum;
            result.Extension = new List<string>{
                     "资金明细账单内将包含业务交易、退款、手续费等该账户资金变动的所有明细内容",
                     "确认获取后将在2小时内发送至填写的邮箱",
                     "POS账单暂不支持导出"
                    };
            return result;
        }
    }
}
