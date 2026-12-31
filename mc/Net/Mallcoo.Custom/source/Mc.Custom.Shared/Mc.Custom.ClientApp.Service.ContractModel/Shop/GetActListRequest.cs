using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Shop
{
    /// <summary>
    /// 查询商户的团活惠列表的请求信息
    /// </summary>
    public class GetActListRequest : RequestModel, ISearchKey
    {
        /// <summary>
        ///商户ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long  MallID { get; set; }
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID},shopid:{ShopID}";
        }
    }
}
