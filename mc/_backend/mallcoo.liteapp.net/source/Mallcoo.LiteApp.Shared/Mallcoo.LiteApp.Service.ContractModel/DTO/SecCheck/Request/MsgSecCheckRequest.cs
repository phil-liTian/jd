using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO
{
    public class MsgSecCheckRequest : RequestModel
    {
        /// <summary>
        /// MallId
        /// </summary>
        public long MallId { get; set; }

        public string AppId { get; set; }

        /// <summary>
        /// 检测文本
        /// </summary>
        public string MsgContent { get; set; }

    }
}
