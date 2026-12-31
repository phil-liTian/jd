using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    public class GetWineCellarListRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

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
        /// 寄存方式 
        /// </summary>
        public string DepositItemName { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 酒窖状态
        /// </summary>
        public CellarStatus? CellarStatus { get; set; }

        /// <summary>
        /// 下单人手机号
        /// </summary>
        public string Mobile { get; set; }

        #region 寄存开始时间
        /// <summary>
        /// 定制开始时间[开始]
        /// </summary>
        public DateTime? StartTimeStart { get; set; }

        /// <summary>
        /// 定制开始时间[结束]
        /// </summary>
        public DateTime? StartTimeEnd { get; set; }
        #endregion

        public GetWineCellarListRequest()
        {
            this.PageIndex = 1;
            this.PageSize = 10;
        }
    }
}
