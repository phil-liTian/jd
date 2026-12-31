using Mallcoo.LiteApp.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models.Model
{
    public class PublishListModel
    {
        public Pager<PublishListPageEntity> PublishList { get; set; }
    }

    public class PublishListPageEntity
    {
        public long ID { get; set; }

        ///// <summary>
        ///// 本次发布的基本配置
        ///// </summary>
        //public PublishConfigModel PublishConfig { get; set; }

        public string BranchName { get; set; }

        public string Version { get; set; }

        public string ReleaseTypeText { get; set; }

        public string Creator { get; set; }

        /// <summary>
        /// 本次发布的状态描述
        /// </summary>
        public string PublishStateDesc { get; set; }

        /// <summary>
        /// 本次发布的状态的值
        /// </summary>
        public int PublishState { get; set; }

        ///// <summary>
        ///// 小程序发布记录
        ///// </summary>
        //public List<PublishRecordModel> Record { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 开始执行时间
        /// </summary>
        public DateTime? BeginProcessTime { get; set; }

        /// <summary>
        /// 结束执行时间
        /// </summary>
        public DateTime? EndProcessTime { get; set; }
    }
}
