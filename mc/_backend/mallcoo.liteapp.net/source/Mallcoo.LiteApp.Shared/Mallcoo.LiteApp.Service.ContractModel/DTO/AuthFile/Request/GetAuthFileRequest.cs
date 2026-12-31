using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO
{
    /// <summary>
    /// 认证文件获取
    /// </summary>
    public class GetAuthFileRequest : RequestModel
    {
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 文件名称
        /// </summary>
        public string Name { get; set; }
    }
}
