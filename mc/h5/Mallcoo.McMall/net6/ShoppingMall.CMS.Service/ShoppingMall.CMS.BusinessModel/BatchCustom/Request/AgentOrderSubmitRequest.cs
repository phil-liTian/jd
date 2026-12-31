using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.BatchCustom.Request
{
    /// <summary>
    /// 平台代下单接口
    /// </summary>
    public class AgentOrderSubmitRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 经销商手机号
        /// </summary>
        public string AgentMobile { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品skuID
        /// </summary>
        public string SkuID { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 收件人
        /// </summary>
        public string Receiver { get; set; }

        /// <summary>
        /// 收件人手机号
        /// </summary>
        public string ReceiverPhone { get; set; }
        
        /// <summary>
        /// 收件地址
        /// </summary>
        public string ReceiveAddress { get; set; }

        /// <summary>
        /// 活动地址
        /// </summary>
        public long ActID { get; set; }

        /// <summary>
        /// 活动类型
        /// </summary>
        public ActTypeEnum ActType { get; set; }

        #region 标品酒 相关 （私定商品配置）

        /// <summary>
        /// 酒标ID
        /// </summary>
        public long LabelID { get; set; }

        /// <summary>
        /// 酒标背景ID 
        /// </summary>
        public long LabelBackID { get; set; }

        /// <summary>
        /// 私定人姓名
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 私定人姓名 字体
        /// </summary>
        public string WTFont { get; set; }

        /// <summary>
        /// 寄语内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 寄语内容 字体
        /// </summary>
        public string WCFont { get; set; }

        /// <summary>
        /// 寄语内容 字体大小
        /// </summary>
        public string WCFontSize { get;set; }

        /// <summary>
        /// 寄语内容 水平位置
        /// </summary>
        public string WCTextAlign { get; set; }

        /// <summary>
        /// 寄语内容 垂直位置
        /// </summary>
        public string WCVerticalAlign { get; set; }

        /// <summary>
        /// 酒体年份
        /// </summary>
        public string Year { get; set; }

        /// <summary>
        /// 私定人姓名合成图片
        /// </summary>
        public string TitleImg { get; set; }

        /// <summary>
        /// 寄语内容 合成图
        /// </summary>
        public string ContentImg { get; set; }

        #endregion
    }
}
