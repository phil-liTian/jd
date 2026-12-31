using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Custom.ClientApp.Service.ContractModel.LeaseOA
{
    /// <summary>
    /// 
    /// </summary>
    public class GetCheckLeaseItemModel
    {
        /// <summary>
        /// 
        /// </summary>
        public List<StockAddressModel> stock { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public bool isSoonRemand { get; set; }

    }

}
