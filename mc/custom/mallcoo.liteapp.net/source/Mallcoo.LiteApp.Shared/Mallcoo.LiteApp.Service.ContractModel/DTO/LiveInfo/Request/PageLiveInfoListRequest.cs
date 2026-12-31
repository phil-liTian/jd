using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO
{
    public class PageLiveInfoListRequest : RequestModel
    {
        public long MallId { get; set; }
        public string AppId { get; set; }
        public int PageSize { get; set; }
        public int PageIndex { get; set; }
    }
}
