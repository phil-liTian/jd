using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Custom.MP.WebSite.Util.BI
{
    public class Segment
    {
        [JsonProperty("id")]
        public long SegmentID { get; set; }


        [JsonProperty("MallID")]
        public long MallID { get; set; }

        /// <summary>
        /// 标签时项目ID为-1的是系统预设标签
        /// </summary>
        [JsonProperty("projectID")]
        public long ProjectID { get; set; }

        /// <summary>            
        /// 类别，1： 分群；2：标签
        /// </summary>
        [JsonProperty("type")]
        public int Type { get; set; }

        #region 通用属性

        [JsonProperty("text")]
        public string Name { get; set; }

        [JsonProperty("userID")]
        public long UserID { get; set; }

        [JsonProperty("userName")]
        public string UserName { get; set; }


        /// <summary>
        /// 打标签条件（结果分群为hash）
        /// </summary>
        [JsonProperty("definition")]
        public string Definition { get; set; }

        #endregion

        #region 分群

        /// <summary>
        /// 结果分群 类别
        /// </summary>
        [JsonProperty("category")]
        public string Category { get; set; }

        /// <summary>
        /// 结果分群查询页
        /// </summary>
        [JsonProperty("referrerUrl")]
        public string ReferrerUrl { get; set; }

        /// <summary>
        /// 引用的标签集合
        /// </summary>
        [JsonProperty("referredTags")]
        public IEnumerable<string> ReferredTags { get; set; }

        #endregion


        #region 新版标签

        /// <summary>
        /// 是否新版标签 新的都是true 和历史数据区分
        /// </summary>
        [JsonProperty("isNewTag")]
        public bool IsNewTag { get; set; }

        /// <summary>
        /// 标签来源 主动创建或查询结果打标签
        /// </summary>
        [JsonProperty("mode")]
        public string Mode { get; set; }

        /// <summary>
        /// 执行状态 1: 执行中，2：清除中，3: 执行成功，4：执行失败，5：等待执行
        /// </summary>
        [JsonProperty("action")]
        public ActionType? Action { get; set; }

        //预设还原code
        [JsonProperty("code")]
        public string Code { get; set; }

        /// <summary>
        /// 是否预设标签
        /// </summary>
        [JsonProperty("isDefault")]
        public bool IsDefault { get; set; }

        /// <summary>
        /// 预设标签分组ID
        /// </summary>
        [JsonProperty("defaultGroupID")]
        public long DefaultGroupID { get; set; }

        /// <summary>
        /// 预设标签分组名称
        /// </summary>
        [JsonProperty("defaultGroupName")]
        public string DefaultGroupName { get; set; }

        /// <summary>
        /// 预设标签分类ID
        /// </summary>
        [JsonProperty("defaultCategoryID")]
        public long DefaultCategoryID { get; set; }

        /// <summary>
        /// 预设标签分类名称
        /// </summary>
        [JsonProperty("defaultCategoryName")]
        public string DefaultCategoryName { get; set; }

        /// <summary>
        /// 分组打标签分组
        /// </summary>
        [JsonProperty("selectedGroup")]
        public string SelectedGroup { get; set; }


        /// <summary>
        /// 新版打标签结果
        /// </summary>
        [JsonProperty("tagExeResult")]
        public string[] TagExeResult { get; set; }

        #endregion
    }

    public enum ActionType
    {
        Executing = 1,
        Clearing = 2,
        Completed = 3,
        Failure = 4,
        Waiting = 5
    }

}