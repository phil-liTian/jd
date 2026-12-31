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
    public class DOrderDetailListRequest
    {
        /// <summary>
        /// 分销订单ID
        /// </summary>
       public long DOrderID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        public DOrderDetailListRequest()
        {
        }
    }

    /// <summary>
    /// 分销订单明细列表返回DTO
    /// </summary>
    public class DOrderDetailListResponse
    {
        /// <summary>
        /// 分销订单列表
        /// </summary>
        public List<DisOrderDetailModel> DisOrderDetails { get; set; }
        
        public DOrderDetailListResponse()
        {
            DisOrderDetails = new List<DisOrderDetailModel>();
        }

    }

    public class DisOrderDetailModel
    {
        /// <summary>
        /// 编号
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 商户
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 分销交易单号
        /// </summary>
        public string DTradeNo { get; set; }
        
        /// <summary>
        /// 佣金计算方式
        /// </summary>
        public CommissionType CommissionType { get; set; }

        /// <summary>
        /// 佣金比例- 用于记录
        /// </summary>
        public double DItemRate { get; set; }

        /// <summary>
        /// 佣金金额 - 用于记录
        /// </summary>
        public decimal DItemAmount { get; set; }

        /// <summary>
        /// 计算出来的sku单数量的佣金
        /// </summary>
        public decimal PerDisAmount { get; set; }

        /// <summary>
        /// 佣金总计
        /// 佣金方式为按金额： 则value= PerDisAmount * 购买数量
        /// </summary>
        public decimal TotalDisAmount { get; set; }

        /// <summary>
        /// 支付佣金 - 每次退款成功后，都需要扣除
        /// </summary>
        public decimal SubDisAmount { get; set; }
        
        /// <summary>
        /// 分销订单明细状态
        /// </summary>
        public DOrderDetailStatus DOrderDetailStatus { get; set; }
        
        /// <summary>
        /// 描述字段 - 用于记录分佣失败的原因
        /// </summary>
        public string Comment { get; set; }

        #region 冗余字段

        /// <summary>
        /// 分销员账号
        /// </summary>
        public string Distributor { get; set; }

        /// <summary>
        /// 分销员手机号
        /// </summary>
        public string DistributerMobile { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 分销活动名称
        /// </summary>
        public string DAName { get; set; }

        /// <summary>
        /// 分销活动类型
        /// </summary>
        public DisActivityType DisActivityType { get; set; }

        /// <summary>
        /// 下单数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 退还数量
        /// </summary>
        public int BackQuantity { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        public string UserMobile { get; set; }

        /// <summary>
        /// 销售价
        /// </summary>
        public decimal SumPrice { get; set; }
        
        #endregion

        public DisOrderDetailModel()
        {
          
        }
    }
}
