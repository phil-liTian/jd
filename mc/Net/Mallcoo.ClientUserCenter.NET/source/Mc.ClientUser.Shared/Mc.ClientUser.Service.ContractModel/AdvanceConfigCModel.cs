using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.ContractModel
{
    public class GetAdvanceConfigRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        
    }
    public class GetAdvanceConfigResponse : ResponseModel<GetAdvanceConfigCModel>
    {

    }

    public class GetAdvanceConfigCModel
    {
        public long ID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单消费金额支持录入外币 
        /// </summary>
        public bool AmountSupportForeign { get; set; }

        /// <summary>
        /// 外币汇率
        /// </summary>
        public List<ExchangeRateItem> ExchangeRateItems { get; set; }
    }
}
