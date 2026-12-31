using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Invite.MP.WebSite.Models.Member
{
    public class MallMemberTagModel
    {

        public List<CTag> data { get; set; }

        public List<TypeModel> data2 { get; set; }

        /// <summary>
        /// 会员标签
        /// </summary>
        //public List<CTag> MemberTags { get; set; }

        /// <summary>
        /// 预设标签
        /// </summary>
        //public List<CTag> DefaultTags { get; set; }

        /// <summary>
        /// 自定义标签
        /// </summary>
        //public List<CTag> CustomTags { get; set; }

        /// <summary>
        /// 第三方标签
        /// </summary>
        //public List<CTag> ThirdPartyTags { get; set; }

        public MallMemberTagModel()
        {
            //MemberTags = new List<CTag>();
            //DefaultTags = new List<CTag>();
            //CustomTags = new List<CTag>();
            //ThirdPartyTags = new List<CTag>();
            data = new List<CTag>();
            data2 = new List<TypeModel>();
        }


    }
    /// <summary>
    /// tags
    /// </summary>
    public class CTag
    {
        public string ID { get; set; }

        public string Name { get; set; }

        public int TypeID { get; set; }

    }

    public class TypeModel
    {
        public int ID { get; set; }
        public string Name { get; set; }
    }

    public class BIProjectTags
    {
        public int code { get; set; }
        public string msg { get; set; }
        public List<ProjectTags> tags { get; set; }
    }


    public class ProjectTags
    {
        public long ProjectId { get; set; }

        public string ProjectName { get; set; }

        /// <summary>
        /// 项目类型 0单项目 1集团 
        /// </summary>
        public int ProjectType { get; set; }

        /// <summary>
        /// 预设标签
        /// </summary>
        public List<Tag> DefaultTags { get; set; }

        /// <summary>
        /// 自定义标签
        /// </summary>
        public List<Tag> CustomTags { get; set; }

        /// <summary>
        /// 第三方标签
        /// </summary>
        public List<Tag> ThirdPartyTags { get; set; }
    }

    public class Tag
    {
        /// <summary>
        /// 标签名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 标签分组（预设标签：对应segment表的DefaultCategoryName字段 自定义标签：Group和Name一样）
        /// </summary>
        public string Group { get; set; }

        /// <summary>
        /// 标签分类（预设标签：对应segment表的DefaultGroupName字段）
        /// </summary>
        public string Type { get; set; }

        /// <summary>
        /// 标签用户数
        /// </summary>
        public int ExecuteCount { get; set; }
    }

}