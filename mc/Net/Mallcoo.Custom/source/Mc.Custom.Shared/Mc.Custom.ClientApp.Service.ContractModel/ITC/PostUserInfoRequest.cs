using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.ITC
{
    /// <summary>
    /// 提交用户信息
    /// </summary>
    public class PostUserInfoRequest:BaseMallIdUIDRequest
    {
        /// <summary>
        /// 用户字段信息
        /// </summary>
        public string mcSetting { get; set; }
        /// <summary>
        /// 关键字
        /// </summary>
        /// <returns></returns>
        public override string GetSearchKey()
        {
            return $"Mallid:{Mallid},UID:{UID}";
        }
    }
}
