using Mc.Custom.Enum.DYC;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.DYC
{
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ModuleContent : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 配置ID
        /// </summary>
        public long CID { get; set; }
        /// <summary>
        ///标签（模式二，三，四使用）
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
        /// 跳转链接
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 权重
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        #endregion

        #region 模式二，三
        /// <summary>
        /// 时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? Time { get; set; }
        #endregion

        #region 模式三
        /// <summary>
        /// 展示标题
        /// </summary>
        public string SubTitle { get; set; }
        /// <summary>
        /// 价格
        /// </summary>
        public Double Price { get; set; }
        #endregion 

        #region 模式四
        /// <summary>
        /// 积分值
        /// </summary>
        public int Integral { get; set; }
        #endregion

        #region 记录
        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime;

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateTime { get; set; }
        #endregion

        public ModuleContent()
        {
            TagList = new List<TagModel>();
        }
    }
}
