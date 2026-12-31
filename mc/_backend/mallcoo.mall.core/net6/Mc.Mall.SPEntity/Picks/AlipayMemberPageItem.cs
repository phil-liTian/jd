using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 支付宝会员卡
    /// </summary>
    public class AlipayMemberPageItem : BasePageItem
    {
        /// <summary>
        /// 支持的应用集合
        /// </summary>
        public List<int> SupportApplyList { get; set; }
        /// <summary>
        /// 会员卡图像
        /// </summary>
        public string UserCardAvatar { get; set; }
        /// <summary>
        /// 会员卡名称
        /// </summary>
        public string UserCardName { get; set; }
        /// <summary>
        /// 展示效果【1、颜色；2、图片】
        /// </summary>
        public int DisplayEffect { get; set; }
        /// <summary>
        /// 卡片颜色
        /// </summary>
        public string UserCardColor { get; set; }
        /// <summary>
        /// 卡片背景图
        /// </summary>
        public string UserCardBgImg { get; set; }
        /// <summary>
        /// 构造
        /// </summary>
        public AlipayMemberPageItem()
        {
            PageAsse = PageAsse.AlipayMember; 

        }
    }
}
