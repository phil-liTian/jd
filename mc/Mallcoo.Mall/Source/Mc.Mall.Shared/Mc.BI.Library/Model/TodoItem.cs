using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.BI.Library.Model
{
    /// <summary>
    /// 待处理事项
    /// </summary>
    public class TodoItem
    {

        /// <summary>
        /// 待处理名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 待处理跳转地址
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 待处理数量
        /// </summary>
        public long Count { get; set; }


    }
}
