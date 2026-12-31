using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.DataSyncModel
{
    /// <summary>
    /// 业态模型
    /// </summary>
    public class CommercialInfoModel
    {
        public CommercialInfoModel()
        {
            SubCommercial = new List<CommercialInfoModel>();
        }
        /// <summary>
        /// 业态code
        /// </summary>
        public string CommercialCode { get; set; }
        /// <summary>
        /// 业态名称
        /// </summary>
        public string CommercialTitle { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string CommercialID { get; set; }
        /// <summary>
        /// 业务层级1|2
        /// </summary>
        public string CommercialLevel { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<CommercialInfoModel> SubCommercial { get; set; }
    }
}
