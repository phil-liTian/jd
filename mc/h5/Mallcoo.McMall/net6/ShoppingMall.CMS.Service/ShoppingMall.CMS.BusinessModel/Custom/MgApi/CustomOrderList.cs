using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Api.Request
{
    /// <summary>
    ///  猫管家定制单列表入参
    /// </summary>
    public class CustomOrderListRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 搜索关键字，支持订单号和商品码
        /// </summary>
        public string SearchKey { get; set; }


        /// <summary>
        /// 订单类型  1 物流单 2 储存单
        /// </summary>
        public CDeliverTypeEnum? DeliverType { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public int OrderStatus { get; set; }

        /// <summary>
        /// 完成时间
        /// </summary>
        public DateTime? CompleteTime { get; set; }

        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { get; set; }

        public CustomOrderListRequest()
        {
            PageIndex = 1;
            PageSize = 10;
        }

    }
    /// <summary>
    ///  猫管家定制单列表出参
    /// </summary>
    public class CustomOrderListResponse
    {
        public List<CustomOrderModel> CustomOrderList { get; set; }

        /// <summary>
        /// 总数量
        /// </summary>
        public long TotalCount { get; set; }

        /// <summary>
        ///服务器时间
        /// </summary>
        public DateTime ServerTime { get; set; }

    }

    /// <summary>
    /// 猫管家定制单
    /// </summary>
    public class CustomOrderModel
    {
        public long ID { get; set; }

        /// <summary>
        /// 原订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 原订单编号  （Order表）
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 订单总金额
        /// </summary>
        public double TotalPrice { get; set; }

        /// <summary>
        /// 订单总积分
        /// </summary>
        public double TotalPoints { get; set; }

        /// <summary>
        /// 订单总金额-退款金额
        /// </summary>
        public double SubTotalPrice { get; set; }

        /// <summary>
        /// 订单总积分-退款积分
        /// </summary>
        public double SubTotalPoints { get; set; }

        /// <summary>
        /// 订单下商品总数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 商品拣货 列表
        /// </summary>
        public List<CSkuModel> SkuList { get; set; }

        /// <summary>
        /// 订单状态
        /// </summary>
        public int OrderStatus { get; set; }

        /// <summary>
        /// 订单状态描述
        /// </summary>
        public string OrderStatusDesc { get; set; }

        /// <summary>
        /// 是否索要发票
        /// </summary>
        public bool HadInvoice { get; set; }

        /// <summary>
        /// 订单类型  1 物流单 2 储存单
        /// </summary>
        public CDeliverTypeEnum DeliverType { get; set; }

        /// <summary>
        /// 是否展示退款
        /// </summary>
        public bool ShowRefund { get; set; }

        /// <summary>
        /// 是否已打印 1 已打印
        /// </summary>
        public int Reprint { get; set; }

        /// <summary>
        /// 订单时间 yyyy-MM-dd HH:mm:ss
        /// </summary>
        public string OrderTime { get; set; }

        /// <summary>
        /// 订单完成时间
        /// </summary>
        public string CompleteTime { get; set; }

        /// <summary>
        /// 批量定制单单号
        /// </summary>
        public string BatchOrderNo { get; set; }

    }

    public class CustomOrderPickupRequest
    {
        /// <summary>
        /// 定制单ID
        /// </summary>
        public long CustomOrderId;
    }

    public class FinishCustomRequest
    {
        /// <summary>
        /// 定制单明细ID
        /// </summary>
        public long CustomOrderDetailId;


        /// <summary>
        /// 1. 酒标定制 2.寄语定制
        /// </summary>
        public int type;
    }
    public class FinishAllCustomRequest
    {
        /// <summary>
        /// 定制单ID
        /// </summary>
        public long CustomOrderId;
    }

}
