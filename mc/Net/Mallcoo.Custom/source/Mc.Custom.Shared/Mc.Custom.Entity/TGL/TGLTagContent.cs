using Mc.Custom.Enum.Common;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.TGL
{
    [Serializable]
    [BsonIgnoreExtraElements]
    public class TGLTagContent: LBaseMPEntity
    {
        /// <summary>
        ///标签
        /// </summary>
        public List<TagModel> TagList { get; set; }

        #region 通用

        /// <summary>
        /// 展示标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 图片
        /// </summary>
        public string Picture { get; set; }


        /// <summary>
        /// 权重
        /// </summary>
        public int Rank { get; set; }

        #endregion

        public TGLTagContent()
        {
            TagList = new List<TagModel>();
        }

    }

    /// <summary>
    /// tags
    /// </summary>
    public class TagModel
    {
        public string ID { get; set; }

        public string Name { get; set; }

    }


}
