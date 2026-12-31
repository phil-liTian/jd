
using Mc.Park.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class OfflineDeductionTypesModel
    {
        public string DeduContent { get; set; }

        public List<DeductionType> OfflineDeductionTypes { get; set; }

        public List<string> OfflineOrderRecord { get; set; }

        public Dictionary<string, string> OrderRecordName { get; set; }
    }

    public class OfflineDeductionTypesRequest : RequestModel, ISearchKey
    {
        public long ParkID;

        public long MallID;

        public string GetSearchKey()
        {
            return $"{MallID}_{ParkID}";
        }
    }

    public class OfflineDeductionTypesResponse : ResponseModel<OfflineDeductionTypesModel>
    {

    }
}
