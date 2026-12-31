using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Enum
{
    public enum ModifySettlementStatus
    {
        /// <summary>
        /// 无意义数据 防止转换失败
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        ///草稿保存
        /// </summary>
        [Description("")]
        DraftSave = 1,
        /// <summary>
        /// 已提交
        /// </summary>
        [Description("已提交")]
        Submitted = 2,
        /// <summary>
        /// 修改成功
        /// </summary>
        [Description("修改成功")]
        Success = 3,
        /// <summary>
        /// 已驳回
        /// </summary>
        [Description("已驳回")]
         Failed = 4
    }
}
