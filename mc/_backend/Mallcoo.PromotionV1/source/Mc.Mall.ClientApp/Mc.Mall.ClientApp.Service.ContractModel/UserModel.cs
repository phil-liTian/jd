using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 用户
    /// </summary>
    public class UserModel
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 用户Token
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// 真实姓名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 头像
        /// </summary>
        public string Avatar { get; set; }
    }

    #region 获取详情
    /// <summary>
    /// 详情参数
    /// </summary>
    public class GetUserRequest : RequestModel
    {
        public long ID { get; set; }
    }

    /// <summary>
    /// 详情结果
    /// </summary>
    public class GetUserResponse : ResponseModel<UserModel>
    {

    }
    #endregion
}
