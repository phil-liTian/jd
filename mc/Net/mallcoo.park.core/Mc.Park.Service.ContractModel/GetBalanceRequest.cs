using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    /// <summary>
    /// 停车费减免,余额
    /// </summary>
    public class GetBalanceRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{ShopID}";
        }
    }

    public class BalanceModel
    {
        /// <summary>
        /// 余额
        /// </summary>
        public int Amount { get; set; }
    }

    public class GetBalanceResponse : ResponseModel<BalanceModel>
    {

    }

    public class GetWXCodeUrlRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}";
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class GetWXCodeUrlModel
    {
        /// <summary>
        /// 链接
        /// </summary>
        public string WXCodeUrl { get; set; }
    }

    public class GetWXCodeUrlResopnse : ResponseModel<GetWXCodeUrlModel>
    {

    }
}
