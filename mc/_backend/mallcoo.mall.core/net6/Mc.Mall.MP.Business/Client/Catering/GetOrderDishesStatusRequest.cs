using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Catering.ClientApp.Service.ContractModel
{
    public class GetOrderDishesStatusRequest : RequestModel
    {
        public long MallID { get; set; }

        //
        // 摘要:
        //     商户ID列表
        public List<long> ShopIDs { get; set; }
    }
}
