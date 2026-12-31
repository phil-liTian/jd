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
    public class MallTagsParam : BaseParam
    {
        /// <summary>
        /// 是否需要获取该mall对应的集团项目的标签
        /// </summary>
        public Boolean IsShowGroup { get; set; }

    }
}
