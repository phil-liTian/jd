using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using ShoppingMall.Entity.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    public class GetWineCellarGetDetailResponse
    {
        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 规格名称
        /// </summary>
        public string SpecName { get; set; }

        /// <summary>
        /// 用户名称
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 订单总金额-退款金额
        /// </summary>
        public double SubTotalPrice { get; set; }

        /// <summary>
        /// 订单总积分-退款积分
        /// </summary>
        public double SubTotalPoints { get; set; }

        /// <summary>
        /// 续费单明细
        /// </summary>
        public List<RenewOrder> RenewOrders { get; set; }

        public GetWineCellarGetDetailResponse()
        {
            this.RenewOrders = new List<RenewOrder>();
        }
    }

}
