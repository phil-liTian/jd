using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YiJia.Tenant.ContractModel
{
    public class MallInfoRequest : RequestModel
    {
        public long MallID { get; set; } = 0;
    }

    public class ShopListRequest : MallInfoRequest
    {
        public string FloorName { get; set; }
        public string Keyword { get; set; }
        public string FirstCategory { get; set; }
        public string SecondCategory { get; set; }
        public List<string> ThirdCategory { get; set; }
        public int Num { get; set; } = 0;
    }

    public class CategoryListRequest : MallInfoRequest
    {
        /// <summary>
        /// 一级业态 1
        /// </summary>
        public int Type { get; set; } = 1;
        public string Name { get; set; }
    }

    public class MapSVGRequest : MallInfoRequest
    {
        public long FloorID { get; set; }
        public long? BlockID { get; set; }
    }
}
