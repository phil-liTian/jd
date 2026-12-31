using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Entity.Inner
{
    public class MemberCardConfig
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID;

        /// <summary>
        /// 图标
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        ///会员卡名称
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 是否付费会员
        /// </summary>
        public bool IsVipCard { get; set; } = false;
    }
}
