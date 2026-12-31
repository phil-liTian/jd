using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 会员权益
    /// </summary>
    public class VipInterestsPageItem : BasePageItem
    {
        /// <summary>
        /// 会员卡样式【0、无；1、样式1；2、样式2】
        /// </summary>
        public int MemberCardStyle { get; set; } = 1;
        /// <summary>
        /// 一行展示个数
        /// </summary>
        public int ShowCountByLine { get; set; } = 3;
        /// <summary>
        /// 显示效果【1、平铺；2、向左滑动】
        /// </summary>
        public int Showeffect { get; set; } = 1;
        /// <summary>
        /// 显示行数【1、1行；2、2行；3、3行】
        /// </summary>
        public int RevealRows { get; set; } = 2;
        //上边距 MarginTop 
        /// <summary>
        /// 权益标题文案【1、跟随系统；2、图片上传】
        /// </summary>
        public int TitleStyle { get; set; } = 1;
        /// <summary>
        /// 权益标题颜色
        /// </summary>
        public string TitleColer { get; set; }
        /// <summary>
        /// 权益标题图片
        /// </summary>
        public string TitleImg { get; set; }
        /// <summary>
        /// 权益名称颜色
        /// </summary>
        public string NameColor { get; set; }
        /// <summary>
        /// 权益描述颜色
        /// </summary>
        public string DescColor { get; set; }
        /// <summary>
        /// 分割线颜色
        /// </summary>
        public string SplitLineColor { get; set; }
        /// <summary>
        /// 构造
        /// </summary>
        public VipInterestsPageItem()
        {
            PageAsse = PageAsse.VipMemberInterests;
        }
    }
}
