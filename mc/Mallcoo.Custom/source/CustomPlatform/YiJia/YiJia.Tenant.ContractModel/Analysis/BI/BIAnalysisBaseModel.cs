using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YiJia.Tenant.ContractModel.Analysis.BI
{
    public class BIAnalysisBaseModel
    {
        /// <summary>
        /// 事件发生时间
        /// </summary>
        public string day_dim { get; set; }
        /// <summary>
        /// 店铺ID
        /// </summary>
        public long _shop_id_dim { get; set; }
        /// <summary>
        /// 店铺名(店铺)
        /// </summary>
        public string _shop_name_dim { get; set; }
        /// <summary>
        /// 商场名
        /// </summary>
        public string mallname_dim { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallid_dim { get; set; }
    }
}
