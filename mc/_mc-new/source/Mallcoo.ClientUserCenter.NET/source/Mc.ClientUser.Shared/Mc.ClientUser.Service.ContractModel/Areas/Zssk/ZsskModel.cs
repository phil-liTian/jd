using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.ContractModel
{
    /// <summary>
    /// 
    /// </summary>
    public class CreateUserForPassRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

    }

    public class CreateUserForPassResponse : ResponseModel<CreateUserForPassCModel>
    {

    }

    public class CreateUserForPassCModel 
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

    }


    public class MallCardUpdateTaskRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public string CardRefID { get; set; }

    }

}
