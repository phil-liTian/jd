using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 激活分账接收方请求参数
    /// </summary>
    public class ActiveShareReceiverRequest : RequestModel, ISearchKey, IRequestValidate
    {
        /// <summary>
        /// 商户Id
        /// </summary>
        public long MchId { get; set; }

        /// <summary>
        /// 商场mallid
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopId { get; set; }
        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }

        /// <summary>
        /// 获取请求Key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            if (MchId > 0)
            {
                return MchId.ToString();
            }
            else
            {
                return ShopId.ToString();
            }
        }
        /// <summary>
        /// 校验
        /// </summary>
        /// <returns></returns>
        public bool Validate()
        {
            return MallId>0 && Channel>0 && (MchId>0|| ShopId>0);
        }
    }
}
