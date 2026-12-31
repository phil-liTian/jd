using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Models
{
    /// <summary>
    /// 日志接口
    /// </summary>
    public interface ILogModel
    {
        /// <summary>
        /// 获得日志标题
        /// </summary>
        /// <returns></returns>
        string GetLogTitle();
    }
}