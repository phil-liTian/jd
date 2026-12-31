using Mc.MemberPro.ContractModel.Service.V1.Privilege;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.Task.Privilege
{
    /// <summary>
    /// 接收BI上传
    /// </summary>
    public class UpLoadDataModel
    {
        /// <summary>
        /// 请求ID
        /// </summary>
        public string RequestID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 营销规则ID
        /// </summary>
        public string RuleID { get; set; }

        /// <summary>
        /// 营销规则名称
        /// </summary>
        public string RuleName { get; set; }

        /// <summary>
        /// 触发时间
        /// </summary>
        public DateTime GrandTime { get; set; }

        /// <summary>
        /// 发放的营销资源内容
        /// </summary>
        public List<ResourceContent> ResourceContentList { get; set; }
    }
}
