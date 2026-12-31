using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class UserInfoModel
    {
        /// <summary>
        /// 用户手机
        /// </summary>
        public string Moblie { get; set; }
    }

    public class GetUserInfoModelRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }

        public long UID { get; set; }
        
        public string GetSearchKey()
        {
            return $"{MallID}_{UID}";
        }
    }

    public class GetUserInfoModelResponse : ResponseModel<UserInfoModel>
    {

    }
}
