using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    public class MyPromotionModel
    {
        public long ID { get; set; }

        public string Name { get; set; }

        public string SubTitle { get; set; }

        public string Photo { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public int AuditStatus { get; set; }

        public int Status { get; set; }

        public int Version { get; set; }
    }

    public class MyPromotionRequest : RequestModel
    {
        public long MallID { get; set; }

        public int PageIndex { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }

    public class MyPromotionListResponse : ResponseModel<List<MyPromotionModel>> { }
}
