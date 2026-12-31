
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel.Custom
{
    /// <summary>
    /// 转赠明细
    /// </summary>
    public class GiftDetailResponse
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 酒窖编号
        /// </summary>
        public string CellarNo { get; set; }

        /// <summary>
        /// 转赠人头像
        /// </summary>
        public string SenderAvatar { get; set; }

        /// <summary>
        /// 购买时间
        /// </summary>
        public DateTime? ButTime { get; set; }

        /// <summary>
        /// 转赠数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 属性值1名称，用于酒体
        /// </summary>
        public string PropertyValueName1 { get; set; }

        /// <summary>
        /// 属性值2名称，用户风味
        /// </summary>
        public string PropertyValueName2 { get; set; }

        /// <summary>
        /// 酒标名称
        /// </summary>
        public string WineLabelName { get; set; }

        /// <summary>
        /// 酒标正面图 OrderCustomizeDetail.Type= 酒标 =>Photo1 
        /// </summary>
        public string WineLabelPhoto { get; set; }

        /// <summary>
        /// 酒标背景图  OrderCustomizeDetail.Type= 酒标背景 =>Photo1
        /// </summary>
        public string WineLabelBackPhoto { get; set; }
        
        /// <summary>
        /// 主标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }

        /// <summary>
        /// 转赠状态
        /// </summary>
        public GiftStatus GiftStatus { get; set; }

        /// <summary>
        /// 图片  
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 单价 (TotalPrice-ServiceFee)/Quantity
        /// </summary>
        public double SalePrice { get; set; }

        /// <summary>
        /// 单价积分 TotalPoints/Quantity
        /// </summary>
        public double SalePoints { get; set; }

        /// <summary>
        /// 订单总金额-退款金额
        /// </summary>
        public double SubTotalPrice { get; set; }

        /// <summary>
        /// 订单总积分-退款积分
        /// </summary>
        public double SubTotalPoints { get; set; }

        /// <summary>
        /// 当前寄存方式
        /// </summary>
        public string DepositItemName { get; set; }

        /// <summary>
        /// 发货方式  1 配送  2 寄存
        /// </summary>
        public CDeliverTypeEnum DeliverType { get; set; }

        /// <summary>
        /// 寄语主题 合成图
        /// </summary>
        public string WishTitleImg { get; set; }

        /// <summary>
        /// 寄语内容 合成图
        /// </summary>
        public string WishContentImg { get; set; }

        /// <summary>
        /// 转赠码
        /// </summary>
        public string GiftCode { get; set; }

        /// <summary>
        /// 瓶型  liquor 标准瓶型  liquor_gold 金标瓶型
        /// </summary>
        public string BottleType { get; set; }
    }
}
