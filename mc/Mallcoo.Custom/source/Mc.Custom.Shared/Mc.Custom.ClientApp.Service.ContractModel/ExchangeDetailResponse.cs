using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel
{

    public class ExchangeDetailModel
    {
        /// <summary>
        /// 当前积分
        /// </summary>
        public double CurrentPoint { get; set; }

        /// <summary>
        /// 兑换规则描述
        /// </summary>
        public string ExchangeRuleDesc { get; set; }

        ///// <summary>
        ///// 手机号
        ///// </summary>
        //public string Mobile { get; set; }
    }

    public class ExchangeDetailResponse : ResponseModel<ExchangeDetailModel>
    {

    }

}
