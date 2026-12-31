using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.CSBCSJZDYC
{
    /// <summary>
    /// 荟聚
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CSBCSJZDYCTabBar : LBaseMPEntity
    {
        /// <summary>
        /// 首页定制-每周精选
        /// </summary>
        public List<ContentModel> OutsideList { get; set; }

        /// <summary>
        /// 个人中心-会员活动
        /// </summary>
        public List<ContentModel> InsideList { get; set; }
    }
    public class ContentModel
    {

        /// <summary>
        /// 名称
        /// </summary>
        public string Title { get; set; }

        public string HighLight { get; set; }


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

        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime HJTime { get; set; }
    }
}
