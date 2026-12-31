using Mc.PayCenter.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 获取商户进件信息
    /// </summary>
    public class GetAccountApplyMessageRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 渠道二级商户号
        /// </summary>
        public string MchNo { get; set; }

        /// <summary>
        /// 门店编号
        /// </summary>
        public string ShopNum { get; set; }

        /// <summary>
        /// 设备编号
        /// </summary>
        public string SN { get; set; }

        /// <summary>
        /// 商户进件渠道
        /// </summary>
        public int PayChannel { get; set; }

        /// <summary>
        /// 店铺Id
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 商户号Id
        /// </summary>
        public long MchId { get; set; }

        /// <summary>
        /// 搜索的key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return ShopNum;
        }
    }
}
