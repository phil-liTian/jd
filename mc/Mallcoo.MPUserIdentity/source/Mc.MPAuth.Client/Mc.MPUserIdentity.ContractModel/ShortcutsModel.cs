using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.ContractModel
{
   /// <summary>
   /// 修改快捷方式实体对象
   /// </summary>
    public class ShortcutsModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long? UserID { get; set; }

        /// <summary>
        /// 快捷功能
        /// </summary>
        public List<string> Shortcuts { get; set; }
        
        /// <summary>
        /// 快捷功能Url地址
        /// </summary>
        public List<string> ShortcutsUrl { get; set; }

        /// <summary>
        /// 无参构造函数
        /// </summary>
        public ShortcutsModel()
        {
            Shortcuts = new List<string>();
            ShortcutsUrl = new List<string>();
        }

    }
}
