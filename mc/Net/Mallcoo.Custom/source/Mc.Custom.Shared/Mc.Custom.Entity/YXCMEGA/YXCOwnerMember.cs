using Mc.Custom.Enum.YXC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.YXCMEGA
{
    /// <summary>
    /// 印象城  业主会员
    /// </summary>
    public class YXCOwnerMember : LBaseMPEntity
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 第三方会员ID
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// mp标签ID
        /// </summary>
        public long TagID { get; set; }
        /// <summary>
        /// mp标签名称
        /// </summary>
        public string TagName { get; set; }
        /// <summary>
        /// crm标签ID
        /// </summary>
        public string CRMTagID { get; set; }
        /// <summary>
        /// crm标签名称
        /// </summary>
        public string  CRMTagName { get; set; }
        /// <summary>
        ///会员创建状态
        /// </summary>
        public OwnerMemberCreateStatus MemberCreateStatus { get; set; } = OwnerMemberCreateStatus.Pending;
        /// <summary>
        /// 会员标签状态
        /// </summary>
        public OwnerMemberTagStatus TagStatus { get; set; } = OwnerMemberTagStatus.None;
        /// <summary>
        /// CRM标签状态
        /// </summary>
        public OwnerMemberTagStatus CRMTagStatus { get; set; } = OwnerMemberTagStatus.None;
        /// <summary>
        /// log
        /// </summary>
        public List<YXCOwnerMemberLog> Logs { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        public string FullName { get; set; }
        /// <summary>
        /// 公司名称
        /// </summary>
        public string CompanyName { get; set; }
    }
    /// <summary>
    ///日志
    /// </summary>
    public class YXCOwnerMemberLog 
    {
        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OperatorID { get; set; }
        /// <summary>
        /// 操作人
        /// </summary>
        public string Operator { get; set; }
        /// <summary>
        /// 操作时间
        /// </summary>
        public DateTime OperateTime { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Operation { get; set; }
    }
}
