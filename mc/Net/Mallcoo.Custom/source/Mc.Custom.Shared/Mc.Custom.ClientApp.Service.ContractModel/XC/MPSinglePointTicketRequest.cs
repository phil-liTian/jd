using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XC
{
    public class GetMPSinglePointTicketRequest : BaseRequest
    {
        /// <summary>
        /// 新城AccountID
        /// </summary>
        public string AccountID { get; set; }
        /// <summary>
        /// 有效期-天
        /// </summary>
        public int Expires { get; set; }

        public override string GetSearchKey()
        {
            return $"accountId:{AccountID},expires:{Expires}";
        }
        public override string verify()
        {
            if (string.IsNullOrEmpty(AccountID) || Expires < 1)
            {
                return "参数错误";
            }
            return base.verify();
        }
    }

    public class MPSinglePointTicketAuthRequest : BaseRequest, ISearchKey
    {
        public string Ticket { get; set; }

        /// <summary>
        /// 项目编号
        /// </summary>
        public long PrjID { get; set; } = 0;

        public string GetSearchKey()
        {
            return Ticket;
        }
        public override string verify()
        {
            if (string.IsNullOrEmpty(Ticket))
            {
                return "参数错误";
            }
            return base.verify();
        }
    }

}
