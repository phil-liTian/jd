using Mc.Custom.Entity.BusinessModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.MerchantSynchModel
{
    /// <summary>
    /// 第三方同步日志
    /// </summary>
    public class MerchantSynchLog: LBaseMPEntity
    {
        /// <summary>
        /// 第三方商户信息
        /// </summary>
        public MerchantSynch CrmShop { get; set; }
        /// <summary>
        /// 商场id
        /// </summary>
        public long mallid { get; set; }
        /// <summary>
        /// 同步状态
        /// </summary>
        public Enum.LD.SyncStatus SyncStatus { get; set; }
        /// <summary>
        /// 失败原因
        /// </summary>
        public string ErrLog { get; set; }
        /// <summary>
        /// 同步时间
        /// </summary>
        public DateTime SyncTime { get; set; }
    }
}
