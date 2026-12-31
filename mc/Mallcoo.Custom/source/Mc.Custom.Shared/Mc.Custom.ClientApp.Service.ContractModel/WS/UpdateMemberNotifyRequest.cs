using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.WS
{
    /// <summary>
    /// 更新会员资料通知
    /// </summary>
    public  class UpdateMemberNotifyRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 是否完善了必填字段
        /// </summary>
        public bool IsPerfectMustField { get; set; }
        /// <summary>
        /// 是否完善了所有字段
        /// </summary>
        public bool IsPerfectAllField { get; set; }
        /// <summary>
        /// 是否来自开卡
        /// </summary>
        public bool IsFromOpenCard { get; set; }

    }
}
