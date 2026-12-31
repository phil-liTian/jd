using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 商场服务商账号查询
    /// </summary>
    public class PlatformAccountRequest : RequestModel, ISearchKey, IRequestValidate
    {
        /// <summary>
        /// 商场mallid
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return MallId.ToString();
        }

        /// <summary>
        /// 基础验证
        /// </summary>
        /// <returns></returns>
        public bool Validate()
        {
            return MallId > 0;
        }
    }
}
