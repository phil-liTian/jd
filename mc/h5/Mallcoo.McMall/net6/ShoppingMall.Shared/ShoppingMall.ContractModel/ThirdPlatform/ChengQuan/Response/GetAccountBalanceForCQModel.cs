using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ThirdPlatform.Response
{
    /// <summary>
    /// 查询账户余额
    /// </summary>
    public class GetAccountBalanceForCQModel
    {
        /// <summary>
        /// 商户余额(单位：元)
        /// </summary>
        public decimal Balance { get; set; }
    }
}
