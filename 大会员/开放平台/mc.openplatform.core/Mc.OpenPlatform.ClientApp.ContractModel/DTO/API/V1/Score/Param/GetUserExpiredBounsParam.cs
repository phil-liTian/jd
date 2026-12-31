using Mc.OpenPlatform.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Score.Param
{
    public class GetUserExpiredBounsParam : BaseParam
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }


        /// <summary>
        /// 会员卡号
        /// </summary>
        public string MallCardNo { get; set; }

    }
}
