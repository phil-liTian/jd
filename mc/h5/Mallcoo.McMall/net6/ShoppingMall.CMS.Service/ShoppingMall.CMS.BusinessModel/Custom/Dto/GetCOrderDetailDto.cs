using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Dto
{
    /// <summary>
    /// 获取定制单详情
    /// </summary>
    public class GetCOrderDetailDto
    {
        /// <summary>
        /// 订单ID
        /// </summary>
        public long COrderID { get; set; }

        /// <summary>
        /// 发货方式  1 物流  2 寄存
        /// </summary>
        public CDeliverTypeEnum DeliverType { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public COrderStatus COrderStatus { get; set; }

        /// <summary>
        /// 订单总金额
        /// </summary>
        public double TotalPrice { get; set; }

        /// <summary>
        /// 订单总积分
        /// </summary>
        public double TotalPoints { get; set; }

        /// <summary>
        /// 商品拣货 列表
        /// </summary>
        public List<CSkuModel> SkuList { get; set; }

        /// <summary>
        /// 商品定制列表
        /// </summary>
        public List<CustomeizeModel> CustomList { get; set; }


        /// <summary>
        /// 收货信息或寄存信息
        /// </summary>
        public COrderDetailOther CustomInfo { get; set; }

        /// <summary>
        /// 是否拣货
        /// </summary>
        public bool IsPickUp { get; set; }

        /// <summary>
        /// 总数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 猫管家 是否展示 去寄送 去发货按钮
        /// </summary>
        public bool ShowSendBtn { get; set; }

        public GetCOrderDetailDto()
        {
            SkuList = new List<CSkuModel>();
            CustomList = new List<CustomeizeModel>();
            CustomInfo = new COrderDetailOther();
        }
    }

    /// <summary>
    /// 收货信息或寄存信息
    /// </summary>
    public class COrderDetailOther
    {
        /// <summary>
        /// 姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 联系方式
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 收货地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        /// 寄存方式
        /// </summary>
        public string Deposit { get; set; }

        /// <summary>
        /// 寄存有效期
        /// </summary>
        public int  DepositValidity { get; set; }
    }

    /// <summary>
    /// 商品定制明细
    /// </summary>
    public class CustomeizeModel : CSkuModel
    {

        /// <summary>
        /// 定制订单ID
        /// </summary>
        public long COrderID { get; set; }

        ///// <summary>
        ///// 定制订单明细ID
        ///// </summary>
        //public long COrderDetailID { get; set; }

        /// <summary>
        /// 寄语主标题
        /// </summary>
        public string WishsTitle { get; set; }

        /// <summary>
        /// 寄语副标题
        /// </summary>
        public string WishsContent { get; set; }

        /// <summary>
        /// 寄语主标题字体
        /// </summary>
        public string WTTypeface { get; set; }

        /// <summary>
        /// 寄语副标题字体
        /// </summary>
        public string WCTypeface { get; set; }

        /// <summary>
        /// 酒标定制是否完成
        /// </summary>
        public bool IsWineLabelOver { get; set; }

        /// <summary>
        /// 寄语定制是否完成
        /// </summary>
        public bool IsWishsOver { get; set; }
    }


    /// <summary>
    /// 根据sku聚合商品数量
    /// </summary>
    public class CSkuModel
    {
        /// <summary>
        /// 订单明细ID
        /// </summary>
        public long COrderDetailID { get; set; }
        /// <summary>
        /// SKU编号
        /// </summary>
        public string SkuCode { get; set; }

        /// <summary>
        /// 酒体属性值
        /// </summary>
        public string Property1ValueName { get; set; }

        /// <summary>
        /// 风味属性值
        /// </summary>
        public string Property2ValueName { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 酒标背景名称
        /// </summary>
        public string WineLabel { get; set; }
    }
}
