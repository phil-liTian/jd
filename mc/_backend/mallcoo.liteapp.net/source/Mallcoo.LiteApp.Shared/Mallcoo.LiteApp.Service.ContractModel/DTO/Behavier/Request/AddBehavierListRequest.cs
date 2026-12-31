using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO
{
    
    public class AddBehavierListRequest : RequestModel
    {
        public List<BehavierData> BehavierList { get; set; }
    }

    public class BehavierData
    {
        public string AppPath { get; set; }

        public long MallId { get; set; }

        public long UserId { get; set; }

        public string UUID { get; set; }

        public DateTime OccurrenceTime { get; set; }
    }
}
