using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    public class PosTicketBonusReq: RequestModel,ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 审核状态
        /// </summary>
        public Mall.Enum.PosTicketBonusStatus? PosTicketBonusStatus { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int PageSize { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }

    }

    public class PosTicketBonusIdReq : RequestModel,ISearchKey
    {
        public int ID { get; set; }
        
        public string GetSearchKey()
        {
            return string.Format("id:{0}", ID);
        }
    }

}
