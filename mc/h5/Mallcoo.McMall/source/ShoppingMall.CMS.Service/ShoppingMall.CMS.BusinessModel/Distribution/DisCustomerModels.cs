using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Distribution
{
    /// <summary>
    /// 分销参与客户列表 请求DTO
    /// </summary>
    public class DisCustomerRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 分销员编号
        /// </summary>
        public string DistributerNo { get; set; }
        
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 完成交易开始时间
        /// </summary>
        public DateTime? SPayTime { get; set; }

        /// <summary>
        /// 完成交易截止时间
        /// </summary>
        public DateTime? EPayTime { get; set; }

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

        public DisCustomerRequest()
        {
            PageIndex = 1;
            PageSize = 10;
        }
    }

    /// <summary>
    /// 分销参与客户列表 返回DTO
    /// </summary>
    public class DisCustomerResponse
    {
        /// <summary>
        /// 分销客户列表
        /// </summary>
        public List<DistributionCustomer> DisCustomers { get; set; }

        /// <summary>
        /// 总数量
        /// </summary>
        public long TotalCount { get; set; }

        public DisCustomerResponse()
        {
            DisCustomers = new List<DistributionCustomer>();
        }

    }
}
