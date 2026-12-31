using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.MP.Config
{
    public class BaseParam
    {
        public long MallID { get; set; }
        public string Updator { get; set; }
        public long UpdatorID { get; set; }
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人名称
        /// </summary>
        public string Creator { get; set; }
    }
}
