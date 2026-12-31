using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Market.Client.Contract.Request
{
    /// <summary>
    /// 查询商品涉及的活动信息
    /// </summary>
    public class GetGoodsActivityInfoListToCRequest : RequestModel
    {
        public int businessType { get; set; }
        public long goodsId { get; set; }
        public long mallId { get; set; }
    }
}
