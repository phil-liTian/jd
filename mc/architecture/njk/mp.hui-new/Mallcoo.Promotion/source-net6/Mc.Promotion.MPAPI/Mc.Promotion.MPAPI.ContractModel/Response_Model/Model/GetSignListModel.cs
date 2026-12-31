using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MPAPI.ContractModel.Response_Model.Model
{
    /// <summary>
    /// 查询报名记录列表
    /// </summary>
    public class GetSignListModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActID { get; set; }
        /// <summary>
        /// 报名记录ID
        /// </summary>
        public long SignID { get; set; }
        /// <summary>
        /// 用户昵称
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 用户手机号
        /// </summary>
        public string UserMobile { get; set; }
        /// <summary>
        /// 报名审核状态（null表示不需要审核）
        /// </summary>
        public AuditStatus? AuditStatus { get; set; }
        /// <summary>
        /// 显示状态【1、待审核；2、未签到；3、已签到】
        /// </summary>
        public int ShowStatus { get; set; }
        /// <summary>
        ///报名时间
        /// </summary>
        public string SignTime { get; set; }
        /// <summary>
        ///场次开始时间
        /// </summary>
        public string SessionStartTime { get; set; }
        /// <summary>
        ///场次结束时间
        /// </summary>
        public string SessionEndTime { get; set; }

    }
}
