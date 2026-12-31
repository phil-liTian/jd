using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 省市区
    /// </summary>
    public class RegionModel
    {
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 父级ID
        /// </summary>
        public long ParentID { get; set; }

        /// <summary>
        /// 级别
        /// </summary>
        public int Depth { get; set; }
    }

    public class GetRegionRequest: RequestModel
    {
        public long ParentID { get; set; }
    }

    public class GetRegionListResponse : ResponseModel<List<RegionModel>>
    {

    }

    /// <summary>
    /// 省市区
    /// </summary>
    public class RegionModelV2
    {
        /// <summary>
        /// code
        /// </summary>
        public string code { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string name { get; set; }

        /// <summary>
        /// sub
        /// </summary>
        public List<RegionCity> sub { get; set; }


        public class RegionCity
        {
            /// <summary>
            /// code
            /// </summary>
            public string code { get; set; }

            /// <summary>
            /// 名称
            /// </summary>
            public string name { get; set; }

            /// <summary>
            /// sub
            /// </summary>
            public List<RegionDistricts> sub { get; set; }
        }

        public class RegionDistricts
        {
            /// <summary>
            /// code
            /// </summary>
            public string code { get; set; }

            /// <summary>
            /// 名称
            /// </summary>
            public string name { get; set; }
        }
    }

    public class GetRegionListV2Response : ResponseModel<List<RegionModelV2>>
    {

    }

    public class SearchRegionRequest : RequestModel {

        public string provinceName { get; set; }

        public string cityName { get; set; }

        public string dintinctName { get; set; }
    }

    public class SearchRegionResponse
    {
        public string provinceCode { get; set; }
        public string provinceName { get; set; }
        public string cityCode { get; set; }
        public string cityName { get; set; }
        public string dintinctCode { get; set; }
        public string dintinctName { get; set; }
    }
}
