using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.ClientApp.Service.ContractModel.Invite
{
    /// <summary>
    /// 写入授权登录ID
    /// </summary>
    public class AuthApplyRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        /// <summary>
        ///邀新活动ID
        /// </summary>
        public long ActivityID { get; set; }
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
            return $"mid:{MallID};activity:{ActivityID}";
        }
    }
}
