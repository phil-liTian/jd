using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Enum
{
    /// <summary>
    /// 下载类型
    /// </summary>
    [Description("下载类型")]
    public enum DownLoadType : int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 全部下载
        /// </summary>
        [Description("全部下载")]
        All=1,

        /// <summary>
        /// 未下载
        /// </summary>
        [Description("未下载")]
        NotDownLoad = 2,

        /// <summary>
        /// 选择区间
        /// </summary>
        [Description("选择区间")]
        SelSection = 3,


    }

    /// <summary>
    /// 二维码生成标志
    /// </summary>
    [Description("二维码生成标志")]
    public enum GenerateType:int
    {
        /// <summary>
        /// 无意义的，防止某些序列化工具在序列化时报错
        /// </summary>
        [Description("无意义的，防止某些序列化工具在序列化时报错")]
        None = 0,

        /// <summary>
        /// 未开始
        /// </summary>
        [Description("未开始")]
        NotStart = 1,

        /// <summary>
        /// 生成中
        /// </summary>
        [Description("生成中")]
        GenerationIn =1,

        /// <summary>
        /// 完成
        /// </summary>
        [Description("完成")]
        complete =2,
    }


}
