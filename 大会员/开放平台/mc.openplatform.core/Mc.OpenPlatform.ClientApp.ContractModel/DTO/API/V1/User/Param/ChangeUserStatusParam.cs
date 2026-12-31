using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User
{
    /// <summary>
    /// 修改用户状态 接口参数
    /// </summary>
    public class ChangeUserStatusParam
    {
        ///<summary>
        ///     线下CRM会员关联ID
        ///</summary>
        public string RefID { get; set; }

        ///<summary>
        ///     手机号
        ///</summary>
        public string Mobile { get; set; }

        ///<summary>
        ///     状态
        ///</summary>
        public Status Status { get; set; }

        ///<summary>
        ///     修改人ID
        ///</summary>
        public long UpdatorID { get; set; }

        ///<summary>
        ///     修改人
        ///</summary>
        public string Updator { get; set; }
    }
}
