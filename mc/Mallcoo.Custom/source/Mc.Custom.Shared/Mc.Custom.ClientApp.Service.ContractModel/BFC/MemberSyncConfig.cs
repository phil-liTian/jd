using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.BFC
{
    /// <summary>
    /// 
    /// </summary>
    public class MallTagConfig
    {
        /// <summary>
        /// 
        /// </summary>
        public MallTagConfig()
        {
            MemberTag = new List<long>();
        }
        /// <summary>
        /// 同步至哪些商场
        /// </summary>
        public long SyncToMall { get; set; }
        /// <summary>
        /// 会员标签
        /// </summary>
        public List<long> MemberTag { get; set; }
        /// <summary>
        /// 是否开启
        /// </summary>
        public bool IsEnable { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class MemberSyncConfig
    {
        /// <summary>
        /// 
        /// </summary>
        public List<MallTagConfig> MallTagConfigs { get; set; }
        /// <summary>
        /// 是否同步给 书店 化妆品 超市
        /// </summary>
        public bool MemberDataTo { get; set; }
        /// <summary>
        /// 是否开启
        /// </summary>
        public bool IsEnable { get; set; }
        /// <summary>
        /// 是否同步至百盛
        /// </summary>
        public bool IsBaiSheng { get; set; }
    }
}
