using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Groupon.Param
{
    public class AddGiftBagChanceParam
    {
        /// <summary>
        /// 用户在当前应用下的唯一标识(相当于用户ID)
        /// </summary>
        public string OpenUserID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string MallCardNo { get; set; }

        /// <summary>
        /// 第三方会员ID(猫酷的外部编号)
        /// </summary>
        public string RefID { get; set; }

        /// <summary>
        /// 套餐大礼包ID
        /// </summary>
        public long PackageRuleID { get; set; }

        /// <summary>
        /// 本次增加机会
        /// </summary>
        public int Count { get; set; }


    }
}
