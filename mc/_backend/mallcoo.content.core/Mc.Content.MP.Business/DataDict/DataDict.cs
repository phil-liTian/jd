using Mc.Content.Enum;
using Mc.Mall.Enum;
using System.Collections.Generic;

namespace Mc.Park.MP.Business
{
    public static class DataDict
    {
        #region 状态字典
        /// <summary>
        /// 状态字典
        /// </summary>
        public readonly static Dictionary<Status, string> StatusDict = new Dictionary<Status, string>()
        {
            {Status.Normal, "正常"},
            {Status.Freezed,"冻结"},
            {Status.Deleted,"删除"}
        };

        /// <summary>
        /// 状态字典
        /// </summary>
        public readonly static Dictionary<Status, string> StatusDictSimple = new Dictionary<Status, string>()
        {
            {Status.Normal, "正常"},
            {Status.Deleted,"删除"}
        };
        #endregion

        #region 内容管理
        public readonly static Dictionary<ArticleStatus, string> ArticleStatusDic = new Dictionary<ArticleStatus, string>()
        {
            {ArticleStatus.Draft, "草稿"},
            {ArticleStatus.Frozen, "已冻结"},
            {ArticleStatus.Published, "已发表"}
        };
        #endregion
    }
}
