using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.PMSN.SysConsole.OwnerClass
{
    public class ModifyUserData
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID集合
        /// </summary>
        public string MallIDList { get; set; }

    }
}
