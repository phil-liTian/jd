using System.ComponentModel;

namespace Mc.PayCenter.Enum.Upload
{
    /// <summary>
    /// 压缩文件格式
    /// </summary>
    public enum UnZipFileType
    {
        /// <summary>
        /// 无意义
        /// </summary>
        [Description("")]
        None = 0,
        /// <summary>
        /// zip格式
        /// </summary>
        [Description("zip")]
        Zip = 1,
        /// <summary>
        /// rar格式
        /// </summary>
        [Description("rar")]
         Rar= 2,
        /// <summary>
        /// 7z格式
        /// </summary>
        [Description("7z")]
        SevenZ = 3
    }
}
