using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 日志类型
    /// </summary>
    [Description("日志类型")]
    public enum LogType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 新增
        /// </summary>
        [Description("新增")]
        Add = 1,

        /// <summary>
        /// 修改
        /// </summary>
        [Description("修改")]
        Update = 2,

        /// <summary>
        /// 删除
        /// </summary>
        [Description("删除")]
        Delete = 3,

        /// <summary>
        /// 导入
        /// </summary>
        [Description("导入")]
        Import = 4,

        /// <summary>
        /// 修改库存
        /// </summary>
        [Description("修改库存")]
        UpdateStoreCount = 5,

        /// <summary>
        /// 统计
        /// </summary>
        [Description("统计")]
        Statistics = 6,

        /// <summary>
        /// 修改状态
        /// </summary>
        [Description("修改状态")]
        UpdateState = 7,

        /// <summary>
        /// 接口
        /// </summary>
        [Description("接口")]
        API = 8,

        /// <summary>
        /// 导入数据发现已经删除然后自动恢复
        /// </summary>
        [Description("导入数据发现已经删除然后自动恢复")]
        ImportDeleteRecovery = 9,
    }
}
