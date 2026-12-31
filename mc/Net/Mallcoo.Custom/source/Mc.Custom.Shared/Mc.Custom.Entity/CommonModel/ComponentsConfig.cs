using Mc.Custom.Enum.Common;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.CommonModel
{
    /// <summary>
    /// 通用定制组件跳转配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ComponentsConfig:LBaseMPEntity
    {

        /// <summary>
        /// 首页配置组件模块类型
        /// </summary>
        public ComponentsModelType ModelType { get; set; }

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
        /// 图片2链接
        /// </summary>
        public string PhotoUrl { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Mc.Mall.Enum.Status Status { get; set; } = Mc.Mall.Enum.Status.Normal;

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


    }

}
