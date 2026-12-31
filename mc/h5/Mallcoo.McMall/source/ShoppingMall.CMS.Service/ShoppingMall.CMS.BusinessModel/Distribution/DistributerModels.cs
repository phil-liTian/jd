using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Distribution
{
    /// <summary>
    /// 分销员列表请求DTO
    /// </summary>
    public class DistributerListRequest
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
        /// 分销员名称
        /// </summary>
        public string Distributor { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 排序字段
        /// </summary>
        public string sf { get; set; }

        /// <summary>
        /// 排序的规格，正序或者倒序
        /// </summary>
        public string sd { get; set; }

        public DistributerListRequest()
        {
            PageIndex = 1;
            PageSize = 10;
        }
    }

    /// <summary>
    /// 分销订单明细列表返回DTO
    /// </summary>
    public class DistributerListResponse
    {
        /// <summary>
        /// 分销员列表
        /// </summary>
        public List<DistributerModel> Distributers { get; set; }

        /// <summary>
        /// 总数量
        /// </summary>
        public long TotalCount { get; set; }

        public string sf { get; set; }

        public string sd { get; set; }

        public DistributerListResponse()
        {
            Distributers = new List<DistributerModel>();
        }

    }

    public class DistributerModel
    {
        /// <summary>
        /// 编号
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }


        /// <summary>
        /// 分销员ID，入猫管家登陆的MP用户ID，或分销的电商用户ID
        /// </summary>
        public long DistributerID { get; set; }

        /// <summary>
        /// 分销员名称
        /// </summary>
        public string Distributor { get; set; }

        /// <summary>
        /// 分销员码
        /// </summary>
        public string DistributerNo { get; set; }
        
        /// <summary>
        /// 分销员来源
        /// </summary>
        public DistributerType DistributerType { get; set; }
        
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 累计客户数 
        /// </summary>
        public long TotalCustomer { get; set; }

        /// <summary>
        /// 累计分销商品数
        /// </summary>
        public long TotalDisProducts { get; set; }

        /// <summary>
        /// 累计订单数 - 所有下单并支付成功的原始订单
        /// </summary>
        public long TotalDisOrders { get; set; }

        /// <summary>
        /// 累计佣金总计 - 下单并支付成功后计算出来的佣金总计，退款不退该佣金总计
        /// </summary>
        public decimal TotalIncome { get; set; }

        #region 冗余展示字段

        /// <summary>
        /// 分销员来源名称 来源商场，输出商场名称| 来源商户，输出商户名称| 来源用户，输出商户名称
        /// </summary>
        public string DistributerSourceName { get; set; }

        #endregion
    }
}
