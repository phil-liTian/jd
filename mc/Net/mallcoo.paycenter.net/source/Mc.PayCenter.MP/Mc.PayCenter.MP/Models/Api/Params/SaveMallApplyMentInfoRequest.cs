using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 进件信息保存请求实体
    /// </summary>
    public class SaveMallApplyMentInfoRequest
    {
        /// <summary>
        /// 提交数据
        /// </summary>
        public string FormData { get; set; }
        /// <summary>
        /// 版本
        /// </summary>
        public string initVersion { get; set; }
    }
}