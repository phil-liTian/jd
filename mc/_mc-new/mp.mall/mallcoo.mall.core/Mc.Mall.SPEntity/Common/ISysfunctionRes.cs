using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 系统功能资源接口
    /// </summary>
    public interface ISysfunctionRes
    {
        /// <summary>
        /// 系统功能资源ID
        /// </summary>
        long SysfunctionResID { get; set; }
        /// <summary>
        /// 系统功能结果描述，如优惠>优惠分类>餐饮优惠，或自定义链接URL（页面上也叫打开内容）
        /// </summary>
        string ResDesc { get; set; }
        /// <summary>
        /// 系统功能Url
        /// </summary>
        string Url { get; set; }
        /// <summary>
        /// 选项（一个系统功能可能会有多级选项，此处为最后一级的选项）
        /// </summary>
        Enum.MSysfunctionList? TarOption { get; set; }
    }
}
