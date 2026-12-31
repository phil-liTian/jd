using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 多个商场共用一个微信公众号
    /// </summary>
    public class WeixinShareAppModel
    {
        /// <summary>
        /// 同一个APPID下的MallID
        /// </summary>
        public long MallID { get; set; }
    }

    public class GetWeixinShareAppRequest : RequestModel
    {
        /// <summary>
        /// 商场ID列表
        /// </summary>
        public List<long> MallIDList { get; set; }
    }

    public class GetWeixinShareAppResponse : ResponseModel<List<WeixinShareAppModel>> { }
}
