using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO
{
    public class AddDraftTemplateRequest : RequestModel
    {
        /// <summary>
        /// 要删除的模版ID
        /// </summary>
        public long DraftId { get; set; }
    }
}
