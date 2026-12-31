using Mc.Custom.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Custom.MP.WebSite.Models.YXC
{
    public class OwnerMemberModel
    {
        /// <summary>
        /// 手机号
        /// </summary>
        [SubDisplayName("手机号", 1)]
        public string Mobile { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        [SubDisplayName("姓名", 2)]
        public string FullName { get; set; }
        /// <summary>
        /// 公司名称
        /// </summary>
        [SubDisplayName("公司名称", 3)]
        public string CompanyName { get; set; }
        /// <summary>
        /// 标签名称【ID】
        /// </summary>
        [SubDisplayName("标签名称【ID】", 4)]
        public string TagName { get; set; }
        /// <summary>
        /// CRM系统标签【ID】
        /// </summary>
        [SubDisplayName("CRM系统标签【ID】", 5)]
        public string CRMTagName { get; set; }
        /// <summary>
        /// 会员创建状态
        /// </summary>
        [SubDisplayName("会员创建状态", 6)]
        public string MemberCreateStatusName { get; set; }
        /// <summary>
        /// 导入时间
        /// </summary>
        [SubDisplayName("导入时间", 7)]
        public string CreateTime { get; set; }
        /// <summary>
        /// 导入人
        /// </summary>
        [SubDisplayName("导入人", 8)]
        public string Creator { get; set; }
        /// <summary>
        /// 标签状态
        /// </summary>
        [SubDisplayName("标签状态", 9)]
        public string TagStatusName { get; set; }
        /// <summary>
        /// CRM系统标签状态
        /// </summary>
        [SubDisplayName("CRM系统标签状态", 10)]
        public string CRMTagStatusName { get; set; }
    }
}