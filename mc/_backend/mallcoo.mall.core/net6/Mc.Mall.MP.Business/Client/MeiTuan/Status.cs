using System.ComponentModel;

namespace Mc.MeiTuan
{
    public enum Status
    {
        [Description("删除")]
        Deleted = -1,
        [Description("禁用")]
        Freezed,
        [Description("启用")]
        Normal
    }
}
