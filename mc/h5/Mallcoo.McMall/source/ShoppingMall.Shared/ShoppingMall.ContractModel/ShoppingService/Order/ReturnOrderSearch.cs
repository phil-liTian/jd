using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShoppingMall.Enum;

namespace ShoppingMall.ContractModel.ShoppingService.Order
{
    #region 请求参数

    public class ReturnOrderSearchRequest
    {
        public long MallID { get; set; }

        public long ShopID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 退款单ID集合
        /// </summary>
        public List<long> ReturnOrderIds { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 退款状态
        /// </summary>
        public int ReturnOrderStatus { get; set; }

        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { get; set; }

        public int IsPCL { get; set; }
        /// <summary>
        /// 是否查找集团下所有的订单
        /// </summary>
        public bool IsGroup { get; set; }

        #region 退款完成时间
        /// <summary>
        /// 退款完成时间[开始]
        /// </summary>
        public DateTime? ReturnedTimeStart { get; set; }

        /// <summary>
        /// 退款完成时间[结束]
        /// </summary>
        public DateTime? ReturnedTimeEnd { get; set; }
        #endregion

        /// <summary>
        /// 关键字【订单编号、商品名称】
        /// </summary>
        public string Keyword { get; set; }

        /// <summary>
        /// 订单层级类别（0：全部，1：公共库商品订单，2：商场自建商品订单）
        /// </summary>
        public int OrderLevel { get; set; }

        public ReturnOrderSearchRequest()
        {
            this.PageSize = 10;
            this.IsPCL = 0;
        }
    }
    #endregion

    #region 返回参数
    public class ReturnOrderSearchResponse
    {

        public List<ReturnOrderSModel> ReturnOrderSModels { get; set; }

        /// <summary>
        /// 总数量
        /// </summary>
        public int ReturnOrderCount { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public ReturnOrderSearchResponse()
        {
            this.ReturnOrderSModels = new List<ReturnOrderSModel>();
        }
    }

    public class ReturnOrderSModel
    {
        /// <summary>
        /// 退款单列表
        /// </summary>
        public ReturnOrderItem ReturnOrderItem { get; set; }

        /// <summary>
        /// 退款单明细
        /// </summary>
        public List<OrderDetailItem> ReturnOrderDetailList { get; set; }


        /// <summary>
        /// 退单优惠明细
        /// </summary>
        public List<ReturnOrderPromotionDetailItem> OrderPromotionDetailItems { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public ReturnOrderSModel()
        {
            this.ReturnOrderDetailList = new List<OrderDetailItem>();
            this.OrderPromotionDetailItems = new List<ReturnOrderPromotionDetailItem>();
        }
    }

    #endregion
}
