using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User
{
    /// <summary>
    /// 修改会员状态事件
    /// </summary>
    public class ChangeMallCardStatusParam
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
        ///     卡号
        ///</summary>
        public string CardNo { get; set; }

        ///<summary>
        ///     状态
        ///</summary>
        public Status Status { get; set; }

        /// <summary>
        ///     备注
        /// </summary>
        public string Remark { get; set; }
    }
}
