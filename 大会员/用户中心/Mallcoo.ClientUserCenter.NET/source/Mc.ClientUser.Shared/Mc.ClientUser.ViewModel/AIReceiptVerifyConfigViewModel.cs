using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ViewModel
{
    /// <summary>
    /// AI小票审核配置实体
    /// </summary>
    public class AIReceiptVerifyConfigViewModel
    {
        /// <summary>
        /// 是否支持小票识别(AI小票审核系统)
        /// </summary>
        public bool IsOpenInvoiceDiscern { get; set; }
        /// <summary>
        /// 是否猫酷众包审核(全托管小票审核服务)
        /// </summary>
        public bool IsMallcooOutSource { get; set; }
        /// <summary>
        /// 营销中心是否授权(AI小票审核系统有效授权或者全托管小票审核服务有效授权)
        /// </summary>
        public bool IsAppStoreGranted { get; set; }
    }

    /// <summary>
    /// AI小票审核商场插件实体
    /// </summary>
    public class AIRVMallPluginDetailModel
    {
        public long ID { get; set; }
        /// <summary>
        /// 产品ID
        /// </summary>
        public int? ProdID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 产品名称
        /// </summary>
        public string ProdName { get; set; }
        /// <summary>
        /// 维保状态
        /// </summary>
        public Mallcoo.PMS.Contract.Enums.MaintStatus? MaintStatus { get; set; }
        /// <summary>
        /// 产品使用状态
        /// </summary>
        public Mallcoo.PMS.Contract.Enums.ProdStatus? ProdStatus { get; set; }
        /// <summary>
        /// 有效期开始时间
        /// </summary>
        public DateTime StartTime { get; set; }
        /// <summary>
        /// 有效期结束时间
        /// </summary>
        public DateTime EndTime { get; set; }
    }
}
