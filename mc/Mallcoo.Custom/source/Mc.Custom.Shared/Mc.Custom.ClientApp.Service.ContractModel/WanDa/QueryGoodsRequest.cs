using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.WanDa
{
    /// <summary>
    /// 查询电子价签商品列表
    /// </summary>
    public class QueryGoodsRequest: PageRequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 业态ID
        /// </summary>
        public string Cid { get; set; } = "";
    }
}
