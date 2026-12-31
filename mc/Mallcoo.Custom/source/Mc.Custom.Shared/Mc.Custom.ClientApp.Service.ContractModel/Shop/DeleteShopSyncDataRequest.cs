using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Shop
{
    public class DeleteShopSyncDataRequest :BaseMallIdRequest
    {
        /// <summary>
        /// 0：楼层映射
        /// 1：商场映射
        /// 2：业态映射
        /// </summary>
        public int type { get; set; }
    }
}
