using Mc.Gift.MP.ContractModel.PayCenter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.MP.Service.Gift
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
        /// 获取支付渠道描述
        /// </summary>
        /// <param name="channelList"></param>
        /// <param name="channel"></param>
        /// <returns></returns>
        public static string GetPayChannelDesc(List<SupportPayChannelModel> channelList, int channel)
        {
            string channelDesc = "--";
            if (channel <= 0)
            {
                return channelDesc;
            }
            if (channelList == null && channelList.Count <= 0)
            {
                return channel.ToString();
            }
            var payChannelInfo = channelList.Where(p => p.Channel == channel).FirstOrDefault();
            if (payChannelInfo != null && !string.IsNullOrEmpty(payChannelInfo.ChannelName))
            {
                return payChannelInfo.ChannelName;
            }
            else
            {
                return channel.ToString();
            }
        }
    }
}
