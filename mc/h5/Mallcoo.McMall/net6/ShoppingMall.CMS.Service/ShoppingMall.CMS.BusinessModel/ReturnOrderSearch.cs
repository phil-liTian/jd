using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class ReturnOrderSearch
    {
        public long GroupID { get; set; }
        
        public long MallID { get; set; }

        public long ShopID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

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
        /// 下单人ID、下单人手机号
        /// </summary>
        public string SearchWords { get; set; }

        /// <summary>
        /// 订单层级类别（0：全部，1：公共库商品订单，2：商场自建商品订单）
        /// </summary>
        public int OrderLevel { get; set; }

        /// <summary>
        /// 请求平台 1 电商后台 2 猫管家
        /// </summary>
        public int Platform { get; set; }


        public List<long> ShopIDList { get; set; }

        /// <summary>
        /// 内部支付方式
        /// </summary>
        public int OwnPayType { get; set; }

        public ReturnOrderSearch()
        {
            this.PageSize = 10;
            this.IsPCL = 0;
            this.Platform = 1;
        }
    }
}
