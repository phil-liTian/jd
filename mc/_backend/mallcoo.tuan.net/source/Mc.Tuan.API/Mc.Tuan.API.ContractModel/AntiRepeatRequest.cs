using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel
{
    public class AntiRepeatRequest : UserRequestBase
    {
        /// <summary>
        /// 防重复提交标识
        /// </summary>
        public string _R { get; set; }
    }
}
