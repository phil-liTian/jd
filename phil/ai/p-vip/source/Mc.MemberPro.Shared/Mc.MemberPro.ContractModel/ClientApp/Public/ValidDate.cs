using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.ClientApp.Public
{
    /// <summary>
    /// 付费会员有效期配置
    /// </summary>
    public class ValidDate
    {
        public int Year { get; set; }

        public int Quarter { get; set; }

        public int Month { get; set; }
        public int Day { get; set; }
    }
}
