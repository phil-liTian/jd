using Mc.OpenPlatform.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.User.Model
{
    public class GetUserByOpenUIDModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

    }

    public class GetUserByOpenUIDResponse : ResponseModel<GetUserByOpenUIDModel> { }
}
