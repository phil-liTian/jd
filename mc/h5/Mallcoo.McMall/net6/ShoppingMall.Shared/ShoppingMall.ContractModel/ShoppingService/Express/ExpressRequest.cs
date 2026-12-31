using ShoppingMall.Enum.Express;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ShoppingService.ExpressRequest
{
    /// <summary>
    /// 保存物流运单信息
    /// </summary>
    public class ExpressRequest
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 平台类型 1 电商
        /// </summary>
        public SourceType SourceType { get; set; }
        /// <summary>
        /// 运单信息
        /// </summary>
        public List<ExpressInfo> Expresses { get; set; }
    }
    /// <summary>
    /// 物流运单号信息
    /// </summary>
    public class ExpressInfo
    {
        /// <summary>
        /// 物流公司Id
        /// </summary>
        public string ExpressCompanyCode { get; set; }
        /// <summary>
        /// 运单号
        /// </summary>
        public string ExpressNumber { get; set; }

        /// <summary>
        /// 配送地址人手机号 顺丰快递必填
        /// </summary>
        public string Phone { get; set; }
    }
}
