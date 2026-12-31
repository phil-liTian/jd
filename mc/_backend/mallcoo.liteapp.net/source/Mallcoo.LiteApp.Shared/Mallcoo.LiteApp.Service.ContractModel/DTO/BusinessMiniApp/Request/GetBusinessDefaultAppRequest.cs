using Mallcoo.LiteApp.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel
{
    /// <summary>
    /// 获取默认小程序
    /// </summary>
    public class GetBusinessDefaultAppRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 业务
        /// </summary>
        public CommonCodeBussiness CommonCodeBussiness { get; set; }

        /// <summary>
        /// 查询key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return MallId.ToString();
        }
    }
}
