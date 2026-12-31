using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.WanDa
{
    public class QueryGoodsResponse : ResponseModel<List<GoodModel>>
    {
        /// <summary>
        /// 总数
        /// </summary>
        [DataMember(Name = "c")]
        public int Count { get; set; }
    }
}
