using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ShoppingService.Express
{
    /// <summary>
    /// 物流公司返回Response
    /// </summary>
    public class ExpressComponyResponse
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 快递公司编号
        /// </summary>
        public string CompanyCode { get; set; }
        /// <summary>
        /// 快递公司名称
        /// </summary>
        public string CompanyName { get; set; }
    }
}
