using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class CouponOrderDetailDomain
    {
        public long Count { get; set; }

        public OrderType OrderType { get; set; }

        public List<CouponOrderDetailModel> CouponOrderDetails { get; set; }

        public CouponOrderDetailDomain()
        {
            this.CouponOrderDetails = new List<CouponOrderDetailModel>();
        }
    }

    public class CouponOrderDetailModel
    {
        /// <summary>
        /// 猫酷订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 猫酷订单明细ID
        /// </summary>
        public long OrderDetailID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }
        
        /// <summary>
        /// 规格名称
        /// </summary>
        public string SpecName { get; set; }

        /// <summary>
        /// 券模板名称
        /// </summary>
        public string CVRName { get; set; }

        /// <summary>
        /// 券模板编号
        /// </summary>
        public string CVRNo { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        // <summary>
        /// 券订单明细状态 （1|发放成功 2|发放失败 3|已退款）
        /// </summary>
        public CODetailStatus CODetailStatus { get; set; }

        /// <summary>
        /// 状态描述
        /// </summary>
        public string CODetailStatusName { get; set; }

        /// <summary>
        /// 发券失败原因
        /// </summary>
        public string SendFailMsg { get; set; }

        /// <summary>
        /// 抖音撤销同步状态 1 同步失败 默认0 
        /// </summary>
        public int CancelSyncStatus { get; set; }

    }
}
