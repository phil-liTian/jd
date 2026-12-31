using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Model.Order
{
    public  class CouponSendModel
    {
        /// <summary>
        /// 券ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 卡券投放ID
        /// </summary>
        public string CardVoucherRealID { get; set; }

        /// <summary>
        /// 券种类
        /// </summary>
        public string TypeName { get; set; }

        /// <summary>
        /// 券编号
        /// </summary>
        public string RuleNo { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>                              
        public string Name { get; set; }

        /// <summary>
        /// 发券数量
        /// </summary>
        public int Count { get; set; }
    }
}
