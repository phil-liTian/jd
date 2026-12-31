using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.BI.Param
{
    /// <summary>
    /// 根据手机号或会员卡号查询付费会员信息入参
    /// </summary>
    public class UserTagsParam : BaseParam
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string MallCardNo { get; set; }

        /// <summary>
        /// OpenUserID
        /// </summary>
        public string OpenUserID { get; set; }

        /// <summary>
        /// 是否是查询集团项目的标签
        /// </summary>
        public Boolean IsGroup { get; set; }

    }
}
