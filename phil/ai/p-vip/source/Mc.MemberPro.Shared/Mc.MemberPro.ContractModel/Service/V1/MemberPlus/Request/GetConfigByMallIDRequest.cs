using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.Service.V1.MemberPlus
{
    /// <summary>
    /// 获取某个用户的付费会员信息 入参
    /// </summary>
    public class GetConfigByMallIDRequest : BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }
}
