using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 写入授权登录ID
    /// </summary>
    public class AuthApplyRequest : BaseMallIDRequest
    {
        /// <summary>
        ///订单ID
        /// </summary>
        public long OrderID { get; set; }
        /// <summary>
        /// 订阅授权的Id
        /// </summary>
        public string AuthApplyId { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public new string GetSearchKey()
        {
            return $"mid:{MallID};orderid:{OrderID}";
        }
    }
}
