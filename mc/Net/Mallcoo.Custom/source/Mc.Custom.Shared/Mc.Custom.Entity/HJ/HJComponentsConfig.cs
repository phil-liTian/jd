using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.HJ
{
    /// <summary>
    /// 荟聚
    /// </summary>
    [BsonIgnoreExtraElements]
    public class HJComponentsConfig : LBaseMPEntity
    {
        /// <summary>
        /// 首页定制-每周精选
        /// </summary>
        public List<ContentModel> WeekGoodChoiceList { get; set; }

        /// <summary>
        /// 个人中心-会员活动
        /// </summary>
        public List<ContentModel> MemberActivityList { get; set; }
        /// <summary>
        /// 首页定制-荟聚服务
        /// </summary>
        public ContentModel HJServiceModule1{ get; set; }
        public ContentModel HJServiceModule2{ get; set; }
        public ContentModel HJServiceModule3{ get; set; }
        public ContentModel HJServiceModule4{ get; set; }
        public ContentModel HJServiceModule5{ get; set; }
        public ContentModel HJServiceModule6{ get; set; }
    }
    public class ContentModel
    {

        /// <summary>
        /// 名称
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 名称
        /// </summary>

        public string SubTitle { get; set; }

        /// <summary>
        /// 图片链接
        /// </summary>
        public string ImageUrl { get; set; }

        /// <summary>
        /// 跳转链接
        /// </summary>
        public string JumpUrl { get; set; }
        /// <summary>
        /// 系统功能组件-功能名
        /// </summary>
        public string JumpUrlTitle { get; set; }
        /// <summary>
        /// 系统功能组件-res
        /// </summary>
        public string JumpUrlRes { get; set; }
        
        [BsonDateTimeOptions(Kind=DateTimeKind.Local)]
        public DateTime HJTime { get; set; }
    }

}
