using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Custom.ClientApp.Service.ContractModel.LeaseOA
{
    /// <summary>
    /// 
    /// </summary>
    public class GetStockAddressesModel
    {
        /// <summary>
        /// 
        /// </summary>
        public LeaseConfigModel StockAddress { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public bool IsSameAddress { get; set; }

    }
   
}
