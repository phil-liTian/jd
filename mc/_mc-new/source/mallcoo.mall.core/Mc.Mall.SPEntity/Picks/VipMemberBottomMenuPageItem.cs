using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 付费会员底栏
    /// </summary>
    public class VipMemberBottomMenuPageItem: BasePageItem
    {
        /// <summary>
        /// 会员卡样式【0、无；1、样式1；2、样式2】
        /// </summary>
        public int CardStyle { get; set; } = 1;
        /// <summary>
        /// 左按钮背景色
        /// </summary>
        public string LeftBtnBGColor { get; set; }
        /// <summary>
        /// 左按钮文字颜色
        /// </summary>
        public string LeftBtnFontColor { get; set; }
        /// <summary>
        /// (右)钮背景色
        /// </summary>
        public string BtnBGColor { get; set; }
        /// <summary>
        /// (右)按钮文字颜色
        /// </summary>
        public string BtnFontColor { get; set; }
        /// <summary>
        /// 底色
        /// </summary>
        public string BottomColor { get; set; }
        /// <summary>
        /// 分享按钮图片
        /// </summary>
        public string ShareBtnImg { get; set;}
        /// <summary>
        /// 兑换按钮图片
        /// </summary>
        public string ExchangeBtnImg { get; set; }
        /// <summary>
        /// 分享海报图片
        /// </summary>
        public string ShareImg { get; set; }
        /// <summary>
        /// 分享文案
        /// </summary>
        public string ShareContent { get; set; }
        /// <summary>
        /// 构造
        /// </summary>
        public VipMemberBottomMenuPageItem()
        {
            PageAsse = Enum.PageAsse.VipMemberBottomMenu;
        }
    }
}
