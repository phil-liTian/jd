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
    /// 分账关系维护请求参数
    /// </summary>
    public class ProfitShareRelationMaintainRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商户Id（ShopAccount主键）
        /// </summary>
        public long Id { get; set; }
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 进件渠道
        /// </summary>
        public ApplyChannelType ApplyChannel { get; set; }
        /// <summary>
        ///业务渠道请求体
        /// </summary>
        public string Body { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 操作人Id
        /// </summary>
        public long UpdatorId { get; set; }

        /// <summary>
        /// 查询key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return Id.ToString();
        }
    }
}
