using Raven.Rpc.IContractModel;
using System;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 商圈进入请求参数
    /// </summary>
    public class BusinessCircleEntranceRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// uid
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// appId
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return MallID.ToString();
        }
    }
}
