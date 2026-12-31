using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel
{
    /// <summary>
    /// 获取小程序短码内容
    /// </summary>
    public class GetWxaShortCodeOrignRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// Key
        /// </summary>
        public long Key { get; set; }

        public bool NewScheme { get; set; }

        /// <summary>
        /// 查询key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return Key.ToString();
        }
    }
}
