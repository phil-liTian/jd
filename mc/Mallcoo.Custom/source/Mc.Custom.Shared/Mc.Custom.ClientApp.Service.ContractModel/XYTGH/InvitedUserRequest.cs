using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XYTGH
{
    /// <summary>
    /// 获取邀请用户的信息
    /// </summary>
    public class InvitedUserRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long InvitedUID { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID},inviteduid:{InvitedUID}";
        }
    }

    public class InvitedUserResponse : ResponseModel<InvitedUserModel>
    {

    }

    public class InvitedUserModel
    {
        /// <summary>
        /// 头像
        /// </summary>
        public string Avatar { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
    }
}
