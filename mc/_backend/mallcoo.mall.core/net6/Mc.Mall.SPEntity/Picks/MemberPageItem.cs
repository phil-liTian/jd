using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 会员卡片
    /// </summary>
    public class MemberPageItem : BasePageItem
    {
        /// <summary>
        /// 是否打开支付即积分
        /// </summary>
        public bool? IsOpenDefray { get; set; }
        /// <summary>
        /// 支持的应用集合
        /// </summary>
        public List<int> SupportApplyList { get; set; }
        /// <summary>
        /// 支付宝MallID
        /// </summary>
        public string AlipayMallID { get; set; }

        /// <summary>
        /// 会员卡片
        /// </summary>
        public MemberPageItem()
        {
            PageAsse = PageAsse.Member;
        }
    }
}
