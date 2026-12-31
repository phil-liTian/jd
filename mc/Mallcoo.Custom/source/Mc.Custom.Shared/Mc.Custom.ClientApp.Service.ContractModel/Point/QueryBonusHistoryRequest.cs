using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Point
{ 

    /// <summary>
    /// 
    /// </summary>
    public class QueryBonusHistoryRequest: BaseRequest, ISearchKey
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int PageIndex { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int PageSize { get; set; }
        public override string GetSearchKey()
        {
            return "MallID:" + MallID + ",UserID:" + UserID;
        }
    }
}
