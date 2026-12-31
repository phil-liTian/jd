using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO
{
    /// <summary>
    /// 查询商场所拥有的小程序，支持批量查询
    /// </summary>
    public class GetWxMiniAppRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场列表，如果这个字段传入了，就不会再取MallId了
        /// </summary>
        public List<long> MallIdList { get; set; }

        /// <summary>
        /// 是否需要发布的小程序列表(默认为false,不需要判断小程序是否发布)
        /// </summary>
        public bool IsPublish { get; set; }

        /// <summary>
        /// 小程序类型 0：所有小程序列表，1、微信小程序 2、支付宝小程序
        /// 如果是null,表示1，微信小程序
        /// </summary>
        public int? LiteAppType { get; set; }
     
    }
}
