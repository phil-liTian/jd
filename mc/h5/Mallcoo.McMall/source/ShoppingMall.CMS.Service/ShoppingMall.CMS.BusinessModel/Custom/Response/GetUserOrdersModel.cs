using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    /// <summary>
    /// 根据获取用户订单（智齿客服）
    /// </summary>
    public class GetUserOrderModel
    {
        /// <summary>
        /// 订单信息集合
        /// </summary>
        public List<GetUserOrdersModel> OrderModelList { get; set; }

        /// <summary>
        /// 总数量
        /// </summary>
        public long TotalCount { get; set; }

        /// <summary>
        /// 分页ID
        /// </summary>
        public long PageID { get; set; }
    }

    /// <summary>
    /// 根据获取用户订单（智齿客服）
    /// </summary>
    public class GetUserOrdersModel
    {
        /// <summary>
        /// 定制单ID（CustomOrderID.ID）
        /// </summary>
        public long COrderID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 订单总额
        /// </summary>
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// 订单优惠总额
        /// </summary>
        public decimal Promotion { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public string OrderStatus { get; set; }

        /// <summary>
        /// 下单时间
        /// </summary>
        public DateTime OrderTime { get; set; }

        /// <summary>
        /// 订单明细
        /// </summary>
        public List<UserOrderItem> OrderItem { get; set; }

        /// <summary>
        /// 物流信息
        /// </summary>
        public LogisticsInfo Logistics { get; set; }

        /// <summary>
        /// 交易单ID
        /// </summary>
        public long OrderTradeID { get; set; }

        /// <summary>
        /// 发货方式  1 物流  2 寄存
        /// </summary>
        public CDeliverTypeEnum DeliverType { get; set; }

        /// <summary>
        /// 寄送方式描述
        /// </summary>
        public string DeliverDesc { get; set; }


        #region 订单可修改标识判断
        /// <summary>
        /// 是否可修改收货地址
        /// </summary>
        public bool CanUpdateReceiveAddress { get; set; }

        /// <summary>
        /// 是否可修改定制信息
        /// </summary>
        public bool CanUpdateCustomInfo { get; set; }
        #endregion

        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActID { get; set; }

        public GetUserOrdersModel()
        {
            OrderItem = new List<UserOrderItem>();
            Logistics = new LogisticsInfo();
        }
    }

    /// <summary>
    /// 订单Item 
    /// </summary>
    public class UserOrderItem
    {
        /// <summary>
        /// 定制单明细ID
        /// </summary>
        public long COrderDetailID { get; set; }

        /// <summary>
        /// 商品图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 商品总数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 单价（商品原单价）
        /// </summary>
        public decimal SalePrice { get; set; }

        /// <summary>
        /// 总价
        /// </summary>
        public decimal TotalPrice { get; set; }
    }


    /// <summary>
    /// 物流信息
    /// </summary>
    public class LogisticsInfo
    {

        /// <summary>
        /// 是否展示物流
        /// </summary>
        public bool ShowLogistics { get; set; }

        /// <summary>
        /// 发货人地址
        /// </summary>
        public string SendAddress { get; set; }

        /// <summary>
        /// 收货人
        /// </summary>
        public string Receiver { get; set; }

        /// <summary>
        /// 收货人电话
        /// </summary>
        public string ReceiverPhone { get; set; }

        /// <summary>
        /// 所属省id
        /// </summary>
        public int ProvinceID { get; set; }

        /// <summary>
        /// 所属省份名称
        /// </summary>
        public string Province { get; set; }

        /// <summary>
        /// 所属城市ID
        /// </summary>
        public int CityID { get; set; }

        /// <summary>
        /// 所属城市名称
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 所属街区ID
        /// </summary>
        public int DistrictID { get; set; }

        /// <summary>
        /// 所属街区名称
        /// </summary>
        public string District { get; set; }

        /// <summary>
        /// 乡镇、街道ID
        /// </summary>
        public int TownID { get; set; }

        /// <summary>
        /// 乡镇、街道名称
        /// </summary>
        public string Town { get; set; }
        /// <summary>
        /// 收货地址
        /// </summary>
        public string ReceiveAddress { get; set; }

        /// <summary>
        /// 物流公司编号
        /// </summary>
        public string ExpressComCode { get; set; }
        /// <summary>
        /// 物流公司名
        /// </summary>
        public string ExpressComName { get; set; }
        /// <summary>
        /// 快递单号
        /// </summary>
        public string ExpressNumber { get; set; }

        /// <summary>
        /// 物流状态
        /// </summary>
        public string ExpressStatus { get; set; }
    }
}
