using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.User
{
    /// <summary>
    /// [根据卡号获取会员接口]参数
    /// </summary>
    public class GetMemberByCardNoParam : BaseParam
    {
        public string MallCardNo { get; set; }
    }
}
