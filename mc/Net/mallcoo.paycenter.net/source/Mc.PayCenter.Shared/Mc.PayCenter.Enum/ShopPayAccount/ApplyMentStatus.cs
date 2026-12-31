using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    /// <summary>
    /// 进件状态
    /// </summary>
    public enum ApplyMentStatus
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        ///草稿保存
        /// </summary>
        [Description("草稿保存")]
        DraftSave = 10,
        /// <summary>
        /// 未进件
        /// </summary>
        [Description("未进件")]
         WaitApply= 20,
        /// <summary>
        /// 已申请进件
        /// </summary>
        [Description("已申请进件")]
        Applying = 30,
        /// <summary>
        /// 进件完成
        /// </summary>
        [Description("进件完成")]
        ApplyFinished = 40,
        /// <summary>
        /// 进件失败
        /// </summary>
        [Description("进件失败")]
        ApplyFailed = 50
    }
}
