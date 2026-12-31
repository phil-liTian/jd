using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.JNWD
{
    /// <summary>
    /// 万达会员协议
    /// </summary>
    public class WDMembershipAgreement: LIDEntity
    {
        /// <summary>
        /// 协议标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 协议内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 是否删除
        /// </summary>
        public virtual bool IsDel { get; set; }
    }
}
