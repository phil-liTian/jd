using Mc.PayCenter.Entity.PlatformAccountConfig;
using Mc.PayCenter.Enum;
using Mc.PayCenter.ProviderEntity;
using Mc.PayCenter.SDK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.IProvider
{
    /// <summary>
    /// 账单相关provider
    /// </summary>
    public interface IBillProvider
    {
        /// <summary>
        /// 资金交易账单下载
        /// </summary>
        /// <param name="platformAccount"></param>
        /// <param name="billDate"></param>
        /// <returns></returns>
        Task<string> FundTradeBillDownLoad(PlatformAccount platformAccount, string billDate);

        /// <summary>
        /// 商户资金账单下载
        /// </summary>
        /// <param name="platformAccount"></param>
        /// <param name="billDate"></param>
        /// <returns></returns>
        Task<string> MerchantFundFlowBillDownLoad(PlatformAccount platformAccount, string billDate);

        /// <summary>
        /// 资金账单下载
        /// </summary>
        /// <param name="platformAccount"></param>
        /// <param name="billDate"></param>
        /// <returns></returns>
        Task<string> FundFlowBillDownLoad(PlatformAccount platformAccount, string billDate);

        /// <summary>
        /// 渠道二级商户资金账单下载
        /// </summary>
        /// <param name="billDate"></param>
        /// <param name="channel"></param>
        /// <param name="spAccountId"></param>
        /// <param name="channelMchId"></param>
        /// <returns></returns>
        Task<BillDownLoadResponse> ChannelMerchantBillDownLoad(string billDate, int channel = (int)PayChannel.WxPayNew, long spAccountId = 0, string channelMchId = "");
        /// <summary>
        /// 获取渠道账户信息
        /// </summary>
        /// <param name="channelMchId"></param>
        /// <param name="shopId"></param>
        /// <param name="mallId"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        Task<FundBillChannelInfo> ChannelAccountInfoQuery(long channelMchId, long shopId, long mallId, int channel);
    }
}
