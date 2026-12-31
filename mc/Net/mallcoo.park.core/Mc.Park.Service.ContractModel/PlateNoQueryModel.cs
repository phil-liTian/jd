using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class PlateNoQueryModel
    {
        public string user_id { get; set; }

        public string plateNo { get; set; }

        public long parkId { get; set; }

        public long mallId { get; set; }
    }

    public class PlateNoQueryRequest : RequestModel, ISearchKey
    {
        public string auth_code { get; set; }

        public string access_token { get; set; }

        public string car_id { get; set; }

        public string parking_id { get; set; }

        public string GetSearchKey()
        {
            return $"{car_id}_{parking_id}";
        }
    }

    public class PlateNoQueryResponse : ResponseModel<PlateNoQueryModel>
    {

    }
}
