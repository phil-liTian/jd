using Mc.Custom.Code;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.SVC
{
    #region 创建支付订单
    /// <summary>
    /// 创建支付订单 Request
    /// </summary>
    public class CreatePayOrderRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 订单来源
        /// </summary>
        public DataSource OrderSource { get; set; }

        /// <summary>
        /// 购买数量
        /// </summary>
        public int BuyCount { get; set; } = 1;

        /// <summary>
        /// 总价
        /// </summary>
        public double TotalMoney { get; set; }

        /// <summary>
        /// 实际支付金额
        /// </summary>
        public double PayMoney { get; set; }

        /// <summary>
        /// 支付订单支付结果页地址
        /// </summary>
        public string CallbackUrl { get; set; }

    }


    /// <summary>
    /// 创建支付订单 Response 
    /// </summary>
    public class CreatePayOrderResponse : ResponseModel<CreatePayOrderModel>
    {

    }

    /// <summary>
    /// 创建支付订单response model
    /// </summary>
    public class CreatePayOrderModel
    {
        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 支付订单ID
        /// </summary>
        public string PayOrderID { get; set; }
    }
    #endregion

    /// <summary>
    /// 查询订单 Request
    /// </summary>
    public class OrderListRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 支付状态
        /// </summary>
        public PayOrderStatus? Status { get; set; }

        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>
        /// 页容量
        /// </summary>
        public int PageSize { get; set; }
    }

    /// <summary>
    /// 查询订单 Response
    /// </summary>
    public class OrderListResponse : ResponseModel<List<OrderModel>>
    {
        /// <summary>
        /// 总数
        /// </summary>
        public long Count { get; set; }
    }

    /// <summary>
    /// model
    /// </summary>
    public class OrderModel
    {
        /// <summary>
        /// 储值卡订单ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 订单名
        /// </summary>
        public string OrderName { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 购买数量
        /// </summary>
        public int BuyCount { get; set; }

        /// <summary>
        /// 总价
        /// </summary>
        public double TotalMoney { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        public double PayMoney { get; set; }

        /// <summary>
        /// 状态(撤销|-1,待支付|1,已支付|2, 超时|-2)
        /// </summary>
        public PayOrderStatus OrderStatus { get; set; }

        /// <summary>
        ///创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 储值卡充值状态
        /// </summary>
        public RechargeStatus RechargeStatus { get; set; }

        /// <summary>
        /// 储值卡充值备注
        /// </summary>
        public string RechargeRemark { get; set; }
    }

    /// <summary>
    /// 获取存值卡流水
    /// </summary>
    public class GetLedgersRequest : CommonRequest
    {
        /// <summary>
        /// 开始日期
        /// </summary>
        public string BeginDate { get; set; }
        /// <summary>
        /// 结束日期
        /// </summary>
        public string EndDate { get; set; }
    }

    /// <summary>
    /// 订单详情 Request
    /// </summary>
    public class OrderDetailRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }
    }

    /// <summary>
    /// 订单详情 Response
    /// </summary>
    public class OrderDetailResponse : ResponseModel<OrderModel>
    {

    }

    /// <summary>
    /// 天籁之音
    /// </summary>
    public class GetGoodsRequest : CommonRequest
    {
        /// <summary>
        /// 日期
        /// </summary>
        public string Date { get; set; }

        /// <summary>
        /// PID
        /// </summary>
        public string PID { get; set; }
    }
}
