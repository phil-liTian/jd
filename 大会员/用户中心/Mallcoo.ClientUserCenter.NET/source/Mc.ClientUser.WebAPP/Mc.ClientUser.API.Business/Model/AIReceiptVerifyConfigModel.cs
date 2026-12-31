using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.Business.Model
{
    /// <summary>
    /// AI小票审核配置实体
    /// </summary>
    public class AIReceiptVerifyConfigModel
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
}
