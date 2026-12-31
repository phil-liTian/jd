using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class ParkCouponModel
    {
        public string CouponId { get; set; }

        public string CouponName { get; set; }

        public string ExpireTime { get; set; }

        public double CouponAmountOffset { get; set; }

        public double CouponTimeOffset { get; set; }
    }

    public class GetParkCouponRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }

        public long UID { get; set; }

        public long ParkID { get; set; }

        public string PlateNo { get; set; }

        public int PageSize { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{UID}_{ParkID}";
        }
    }

    public class GetParkCouponResponse : ResponseModel<List<ParkCouponModel>>
    {

    }

    public class ApiParkCouponModel
    {
        public long cid { get; set; }

        public string n { get; set; }

        public string et { get; set; }

        public double amount { get; set; }

        public int time { get; set; }
    }

    public class GetApiParkCouponResponse : ResponseModel<List<ApiParkCouponModel>>
    {

    }

    public class UseParkCouponResponse : ResponseModel
    {

    }
}
