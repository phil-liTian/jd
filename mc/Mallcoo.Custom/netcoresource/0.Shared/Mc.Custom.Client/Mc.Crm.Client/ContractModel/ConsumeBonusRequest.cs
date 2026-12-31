using System;
using System.Collections.Generic;
using System.Text;
using Raven.Rpc.IContractModel;

namespace Mc.Crm.Client.ContractModel
{
    public class ConsumeBonusRequest : RequestModel,ISearchKey
    {
        /// <summary>
        /// 订单号
        /// </summary>
        public string orderNo { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string cardNo { get; set; }

        public string GetSearchKey()
        {
            return $"{orderNo},{cardNo}";
        }
    }
}
