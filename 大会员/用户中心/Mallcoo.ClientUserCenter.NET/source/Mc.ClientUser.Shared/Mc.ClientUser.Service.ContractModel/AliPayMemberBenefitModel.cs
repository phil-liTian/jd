using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.ClientUser.Service.ContractModel
{
    /// <summary>
    /// 
    /// </summary>
    public class AliPayMemberBenefitModel
    {
        /// <summary>
        /// 系统功能资源ID
        /// </summary>
        public long SysfunctionResID { get; set; }
        /// <summary>
        /// 权益标题
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 权益描述
        /// </summary>
        public string PrivilegeDesc { get; set; }
        /// <summary>
        /// 权益开始时间
        /// </summary>
        public DateTime PrivilegeStartTime { get; set; }
        /// <summary>
        /// 权益结束时间
        /// </summary>
        public DateTime PrivilegeEndTime { get; set; }
        /// <summary>
        /// 系统功能结果描述，如优惠>优惠分类>餐饮优惠，或自定义链接URL（页面上也叫打开内容）
        /// </summary>
        public string ResDesc { get; set; }
    }

    /// <summary>
    /// 权益
    /// </summary>
    public class AliPayMemberBenefitResponse : ResponseModel { }
    /// <summary>
    /// 
    /// </summary>
    public class AliPayMemberBenefitRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 卡模板ID
        /// </summary>
        public long MemberCardConfigID { get; set; }
        /// <summary>
        /// 新权益列表
        /// </summary>
        public List<AliPayMemberBenefitModel> BenefitList { get; set; }
    }
}
