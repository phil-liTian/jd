using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User
{
    /// <summary>
    /// [获取会员信息接口]返回结果
    /// </summary>
    public class CheckIsDevTransModel
    {

        /// <summary>
        /// 该会员是否开发者引导开/绑卡的（线上）
        /// </summary>
        public bool MembIsDevTrans { get; set; }


    }
}
