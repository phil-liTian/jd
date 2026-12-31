using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.ContractModel
{
    /// <summary>
    /// 
    /// </summary>
    public class SuggestForCVRParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        public string FieldName { get; set; }

        public string FieldValue { get; set; }

        public int MaxSelectSize { get; set; }
        
    }
}
