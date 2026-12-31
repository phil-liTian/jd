using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    public class GetCOrderListRequest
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
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 批量定制单单号
        /// </summary>
        public string BCOrderNo { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 是否寄存 -1| 表示全部  1 | 表示是 0 | 表示否
        /// </summary>
        public int? IsDeposit { get; set; }

        /// <summary>
        /// 定制单状态
        /// </summary>
        public COrderStatus? COrderStatus { get; set; }

        /// <summary>
        /// 定制单状态
        /// </summary>
        public List<COrderStatus> COrderStatusList { get; set; }

        /// <summary>
        /// 下单人手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 下单开始时间
        /// </summary>
        public DateTime? OrderStartTime { get; set; }

        /// <summary>
        /// 下单结束时间
        /// </summary>
        public DateTime? OrderEndTime { get; set; }

        #region 定制开始时间
        /// <summary>
        /// 定制开始时间[开始]
        /// </summary>
        public DateTime? StartTimeStart { get; set; }

        /// <summary>
        /// 定制开始时间[结束]
        /// </summary>
        public DateTime? StartTimeEnd { get; set; }
        #endregion

        #region 定制结束时间
        /// <summary>
        /// 定制结束时间[开始]
        /// </summary>
        public DateTime? EndTimeStart { get; set; }

        /// <summary>
        /// 定制结束时间[结束]
        /// </summary>
        public DateTime? EndTimeEnd { get; set; }
        #endregion

        /// <summary>
        /// 发货筛选开始时间
        /// </summary>
        public DateTime? OrderSendStartTime { get; set; }

        /// <summary>
        /// 发货筛选结束时间
        /// </summary>
        public DateTime? OrderSendEndTime { get; set; }


        /// <summary>
        /// 快递单号
        /// </summary>
        public string ExpressNbr { get; set; }

        /// <summary>
        /// 是否开票
        /// </summary>
        public bool? OpenInvice { get; set; }

        /// <summary>
        /// 开具方式
        /// </summary>
        public InvoiceIssuedType? InvoiceType { get; set; }

        public GetCOrderListRequest()
        {
            this.PageIndex = 1;
            this.PageSize = 10;
        }
    }
}
