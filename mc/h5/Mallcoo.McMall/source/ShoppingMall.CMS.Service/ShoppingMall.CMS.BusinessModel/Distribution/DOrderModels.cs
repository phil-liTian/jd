using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Distribution
{
    /// <summary>
    /// 分销订单明细列表请求DTO
    /// </summary>
    public class DOrderListRequest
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
        /// 分销活动ID
        /// </summary>
        public long DAID { get; set; }

        /// <summary>
        /// 分销业务订单号
        /// </summary>
        public string DOrderNo { get; set; }

        /// <summary>
        /// 分销交易订单号
        /// </summary>
        public string DTradeNo { get; set; }

        /// <summary>
        /// 分销付款订单号（Transfer返回）
        /// </summary>
        public string TransferOrderId { get; set; }

        /// <summary>
        /// 分销员账号 - 名称
        /// </summary>
        public string Distributor { get; set; }

        /// <summary>
        /// 分销员手机号
        /// </summary>
        public string DistributerMobile { get; set; }

        /// <summary>
        /// 分销员来源类型
        /// </summary>
        public int DistributerType { get; set; }

        /// <summary>
        /// 分销交易单状态过滤
        /// </summary>
        public int DTradeStatus { get; set; }
        
        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { get; set; }

        public DOrderListRequest()
        {
            PageIndex = 1;
            PageSize = 10;
        }
    }

    /// <summary>
    /// 分销订单明细列表返回DTO
    /// </summary>
    public class DOrderListResponse
    {
        /// <summary>
        /// 分销订单列表
        /// </summary>
        public List<DisOrderModel> DisOrders { get; set; }

        /// <summary>
        /// 总数量
        /// </summary>
        public long TotalCount { get; set; }

        public DOrderListResponse()
        {
            DisOrders = new List<DisOrderModel>();
        }

    }

    public class DisOrderModel
    {
        /// <summary>
        /// 分销订单ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 分销业务订单号
        /// </summary>
        public string DOrderNo { get; set; }

        /// <summary>
        /// 分销交易列表
        /// </summary>
        public List<DisTradeModel> DisTrades { get; set; }

        public DisOrderModel()
        {
            DisTrades = new List<DisTradeModel>();
        }
    }

    /// <summary>
    /// 分销交易单 Model
    /// </summary>
    public class DisTradeModel
    {
        /// <summary>
        /// 编号
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 分销交易单号
        /// </summary>
        public string DTradeNo { get; set; }

        /// <summary>
        /// 付款中心订单号
        /// </summary>
        public string TransferOrderId { get; set; }

        /// <summary>
        /// 分销员编号
        /// </summary>
        public string DistributerNo { get; set; }

        /// <summary>
        /// 分销员名称
        /// </summary>
        public string Distributor { get; set; }

        /// <summary>
        /// 分销员手机号
        /// </summary>
        public string DistributerMobile { get; set; }

        /// <summary>
        /// 分销员来源
        /// </summary>
        public DistributerType DistributerType { get; set; }

        /// <summary>
        /// 来源名称 来源商场，输出商场名称| 来源商户，输出商户名称| 来源用户，输出用户
        /// </summary>
        public string DistributerSourceName { get; set; }

        /// <summary>
        /// 佣金总计 
        /// </summary>
        public decimal TotalDisAmount { get; set; }

        /// <summary>
        /// 实付佣金
        /// </summary>
        public decimal SubDisAmount { get; set; }

        /// <summary>
        /// 解冻时间，即佣金发放时间
        /// </summary>
        public DateTime? ReleaseTime { get; set; }

        /// <summary>
        /// 提现时间， 由提现回调回写
        /// </summary>
        public DateTime? WithdrawTime { get; set; }

        /// <summary>
        /// 分销交易单状态
        /// </summary>
        public DTradeStatus DTradeStatus { get; set; }

        public List<DisOrderDetailModel> DisOrderDetails { get; set; }

        public DisTradeModel()
        {
            DisOrderDetails = new List<DisOrderDetailModel>();
        }
    }
}
