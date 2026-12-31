using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Entity
{
    /// <summary>
    /// 团购详情
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class TuanDetail : IEntity<long>
    {
        /// <summary>
        /// 同团购ID
        /// </summary>
        [BsonId]
        public long ID
        {
            get;set;
        }
        /// <summary>
        /// 详情
        /// </summary>
        public string Detail { get; set; }
        /// <summary>
        /// 购买须知
        /// </summary>
        public string Readme { get; set; }

        /// <summary>
        /// 分享图片
        /// </summary>
        public string SharePicture { get; set; }
        /// <summary>
        /// 分享标题
        /// </summary>
        public string ShareTitle { get; set; }
        /// <summary>
        /// 分享内容
        /// </summary>
        public string ShareContent { get; set; }

        /// <summary>
        /// H5分享图
        /// </summary>
        public string HSharePicture { get; set; }
        /// <summary>
        /// H5分享标题
        /// </summary>
        public string HShareTitle { get; set; }
        /// <summary>
        /// H5分享内容
        /// </summary>
        public string HShareContent { get; set; }

    }
}
