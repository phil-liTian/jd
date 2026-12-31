using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.YJHJ
{
    public class BindMallCardResponse
    {

        /// <summary>
        /// 猫酷会员卡号
        /// </summary>
        public string mallcooCardNo { get; set; }
        /// <summary>
        /// 是否猫酷新会员
        /// </summary>
        public bool newMember { get; set; }
    }
}
