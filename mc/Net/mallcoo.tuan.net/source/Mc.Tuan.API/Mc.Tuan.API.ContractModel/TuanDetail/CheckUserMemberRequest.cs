using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.TuanDetail
{
    public class CheckUserMemberRequest: DiagRequest
    {
        public long MallID { get; set; }

        public long UserID { get; set; }

        public long TuanID { get; set; }
    }
}
