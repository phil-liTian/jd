using System.ComponentModel;

namespace Mc.Content.Enum
{
    public enum ArticleStatus
    {
        /// <summary>
        /// 草稿 | 0
        /// </summary>
        [Description("草稿")]
        Draft = 0,
        /// <summary>
        /// 已发表 | 1
        /// </summary>
        [Description("已发表")]
        Published = 1,
        /// <summary>
        /// 已冻结 | 2
        /// </summary>
        [Description("已冻结")]
        Frozen = 2,
    }
}
