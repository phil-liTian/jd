using Mc.MemberPro.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.Service.V1.Privilege
{
    /// <summary>
    /// 营销活动发放 资源内容
    /// </summary>
    public class ResourceContent
    {
        /// <summary>
        /// 营销资源类型【必填】
        /// </summary>
        public PrivilegeResourceType Type { get; set; }

        /// <summary>
        /// 资源名称（例：如果是券则显示券名称，如果是积分则无值）
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 批次ID（券：三级渠道ID，而且每张券都不一样）
        /// </summary>
        public string BatchID { get; set; }

        /// <summary>
        /// 资源ID（例：如果是券就显示券模板ID，类型为积分则无值）
        /// </summary>
        public string RefID { get; set; }

        /// <summary>
        /// 数量（如果是券就填券数量，如果是积分则填积分数量）
        /// </summary>
        public double Quantity { get; set; }
    }
}
