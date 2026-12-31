using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Incentive.Entity.Rule.Model
{
    /// <summary>
    /// 参与的会员卡类型
    /// </summary>
    public class JoinCardType
    {
        /// <summary>
        /// 卡类型ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 卡类型名称（后台在设置参与会员卡时，冗余此字段）
        /// </summary>
        public string Name { get; set; }
    }
}
