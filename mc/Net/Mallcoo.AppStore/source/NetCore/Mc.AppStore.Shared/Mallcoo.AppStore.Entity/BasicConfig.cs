using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mallcoo.AppStore.Entity
{
    /// <summary>
    /// 基础配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BasicConfig: IAutoIncr<string>
    {
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 购买提示语
        /// </summary>
        public string BuyToolTip { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 首页滚屏
        /// </summary>
        public List<ScrollPicture> ScrollPictureList { get; set; }

        /// <summary>
        /// 插件类型
        /// </summary>
        public List<PluginType> PluginTypeList { get; set; }

        /// <summary>
        /// 热门推荐
        /// </summary>
        public List<HotPlugin> HotPluginList { get; set; }
    }

    [BsonIgnoreExtraElements]
    public class ScrollPicture
    {
        /// <summary>
        /// 编号ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 移动端图片
        /// </summary>
        public string Picture1 { get; set; }
        /// <summary>
        /// PC端图片
        /// </summary>
        public string Picture { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 跳转链接
        /// </summary>
        public string OutLink { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int Sort { get; set; }
    }

    [BsonIgnoreExtraElements]
    public class PluginType
    {
        /// <summary>
        /// 编号ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int Sort { get; set; }

        /// <summary>
        /// 父
        /// </summary>
        public string ParentID { get; set; }


    }

    [BsonIgnoreExtraElements]
    public class HotPlugin
    {
        /// <summary>
        /// 编号ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 应用ID
        /// </summary>
        public long PluginID { get; set; }

        /// <summary>
        /// 应用名称
        /// </summary>
        public string PluginName { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int Sort { get; set; }


    }
}
