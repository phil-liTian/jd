using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel.MallGroup
{
    /// <summary>
    /// 
    /// </summary>
    public class GetAllMallByGroupIDRequest : RequestModel
    {
        /// <summary>
        /// 集团ID列表
        /// </summary>
        public List<long> GroupIDList { get; set; }
    }
}
