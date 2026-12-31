using Mc.PayCenter.Enum.Std;
using Mc.Tuan.AllClientService.Entity;
using Mc.Tuan.AllClientService.Entity.Pay;

namespace Mc.Tuan.AllClientService
{
    public class PayService
    {
        /// <summary>
        /// 查询支付渠道
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <param name="getReal"></param>
        /// <returns></returns>
        public static async Task<List<SupportPayChannelModel>> GetPayChannelSupportListAsync()
        {
            List<SupportPayChannelModel> result = new List<SupportPayChannelModel>()
            {
            };
            var payRequest = new PayCenter.Protocol.Std.GetPayChannelSupportListRequest() { };
            var channelRes = await PayCenter.Client.PayService.Instance.GetPayChannelSupportListAsync(payRequest);

            if (channelRes != null && channelRes.Code == 1 && channelRes.Data != null && channelRes.Data.PayChannelList != null)
            {

                foreach (var itemChannel in channelRes.Data.PayChannelList)
                {
                    SupportPayChannelModel channelModel = new SupportPayChannelModel()
                    {
                        Channel = itemChannel.Channel,
                        ChannelName = itemChannel.ChannelName
                    };
                    result.Add(channelModel);
                }
            }
            return result;
        }

        /// <summary>
        /// 同步获取支付渠道信息
        /// </summary>
        /// <returns></returns>
        public static List<SupportPayChannelModel> GetPayChannelSupportList()
        {
            List<SupportPayChannelModel> result = new List<SupportPayChannelModel>()
            {
            };
            var payRequest = new PayCenter.Protocol.Std.GetPayChannelSupportListRequest() { };
            var channelRes = PayCenter.Client.PayService.Instance.GetPayChannelSupportList(payRequest);

            if (channelRes != null && channelRes.Code == 1 && channelRes.Data != null && channelRes.Data.PayChannelList != null)
            {

                foreach (var itemChannel in channelRes.Data.PayChannelList)
                {
                    SupportPayChannelModel channelModel = new SupportPayChannelModel()
                    {
                        Channel = itemChannel.Channel,
                        ChannelName = itemChannel.ChannelName
                    };
                    result.Add(channelModel);
                }
            }
            return result;
        }


        /// <summary>
        ///校验商场是否开启商圈收付通
        /// </summary>
        /// <returns></returns>
        public static async Task<bool> CheckMallBusinessCirclePayChannelEnabled(long mallId)
        {
            try
            {
                var payRequest = new PayCenter.Protocol.Std.MallPlatformPayChannelRequest()
                {
                    MallId = mallId,
                    PayTarget = 1
                };
                var channelRes = await PayCenter.Client.PayService.Instance.GetMallPlatformPayChannelAsync(payRequest);

                if (channelRes != null && channelRes.Code == 1 && channelRes.Data != null && channelRes.Data.PlatformPayChannelList != null)
                {

                    //需要所有渠道都支持分账，2025-07-14，这里有个问题，如果是只用微信小程序支付，但不支持分账的话，应该把分账功能关闭
                    //此处先不改
                    var wxBusinessCirclePayInfo = channelRes.Data.PlatformPayChannelList.Where(p => p.Channel == (int)PayChannel.WxBusinessCirclePay).FirstOrDefault();

                    if (wxBusinessCirclePayInfo != null && wxBusinessCirclePayInfo.PayTargetList.Contains(1))
                    {
                        return true;
                    }
                    // 70 是通联
                    var wxTongLianPayInfo = channelRes.Data.PlatformPayChannelList.Where(p => p.Channel == 70).FirstOrDefault();
                    if (wxTongLianPayInfo != null && wxTongLianPayInfo.PayTargetList.Contains(1))
                    {
                        return true;
                    }
                }
            }
            catch { }
            return false;
        }


        /// <summary>
        /// 获取商场平台支付渠道账号
        /// </summary>
        /// <returns></returns>
        public static async Task<List<MallPlatformPayAccountModel>> GetMallPlatformChannelPayAccountList(long mallId)
        {
            List<MallPlatformPayAccountModel> result = new List<MallPlatformPayAccountModel>()
            {
            };

            try
            {
                var payRequest = new PayCenter.Protocol.Std.PlatformMallPayAccountRequest()
                {
                    MallId = mallId,
                    Type = 1
                };
                var channelRes = await PayCenter.Client.PayService.Instance.GetPlatformMallPayAccountsAsync(payRequest);

                if (channelRes != null && channelRes.Code == 1 && channelRes.Data != null && channelRes.Data.MallPayAccounts != null)
                {
                    foreach (var itemChannel in channelRes.Data.MallPayAccounts)
                    {

                        MallPlatformPayAccountModel channelModel = new MallPlatformPayAccountModel()
                        {
                            //ChannelName = itemChannel.Channel == 70 ? "通联" : (itemChannel.Channel == 47 ? "微信" : "--"),
                            ChannelName = itemChannel.ChannelMchNo,  // 改为渠道号逗号隔开
                            MchId = itemChannel.MchId,
                            ChannelMchNo = itemChannel.ChannelMchNo
                        };
                        if (result != null && result.Count > 0)
                        {
                            var findEn = result.Find(x => x.MchId == itemChannel.MchId);
                            if(findEn != null)
                            {
                                findEn.ChannelName = findEn.ChannelName + "," + itemChannel.ChannelMchNo;
                            }
                            else
                            {
                                result.Add(channelModel);
                            }
                        }
                        else
                        {
                            result.Add(channelModel);
                        }
                    }
                }
            }
            catch { }
            return result;
        }
    }
}
