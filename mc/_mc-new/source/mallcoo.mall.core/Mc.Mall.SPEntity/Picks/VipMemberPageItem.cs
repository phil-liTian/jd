using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 付费会员卡片设置
    /// </summary>
    public class VipMemberPageItem : BasePageItem
    {
        /// <summary>
        /// 选择样式【0、无；1、样式1；2、样式2】
        /// </summary>
        public int ChoiseStyle { get; set; } = 1;
        /// <summary>
        /// 标题颜色
        /// </summary>
        public string TitleColor { get; set; }
        /// <summary>
        /// 标题颜色演示
        /// </summary>
        public int TitleColorStyle { get; set; } = 0;
        /// <summary>
        /// 会员信息文字颜色
        /// </summary>
        public string MemberFontColor { get; set; }
        /// <summary>
        /// 卡片金额文字颜色
        /// </summary>
        public string PriceColor { get; set; } //= "rgba(239,17,17,1)";
        ///// <summary>
        ///// 付费会员等级背景图
        ///// </summary>
        //public string GradeBgColor { get; set; }
        /// <summary>
        /// 按钮背景色
        /// </summary>
        public string BtnBgColor { get; set; }
        /// <summary>
        /// 按钮文字颜色
        /// </summary>
        public string BtnFontColor { get; set; }
        /// <summary>
        /// 权益图片
        /// </summary>
        public string InterestsImg { get; set; }

        /// <summary>
        /// 付费会员会员卡
        /// </summary>
        public VipMemberPageItem()
        {
            PageAsse = PageAsse.VipMember;
        }
    }
}
