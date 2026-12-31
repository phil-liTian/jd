using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.BI.Dict;

namespace WuYue.BI.ContractModel.MP
{
    public class ParkListRequest:RequestModel
    {
        public long MallID { get; set; }
    }


    public class BaseKVRequest : RequestModel {
        public KvType KvType { get; set; }
    }

    public class BaseKVResponse : ResponseModel<Dictionary<int,string>>
    {

    }
}
