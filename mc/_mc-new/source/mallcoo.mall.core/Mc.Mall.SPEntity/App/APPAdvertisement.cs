using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// APP广告
    /// </summary>
    [BsonIgnoreExtraElements]
    public class APPAdvertisement : IAutoIncr<long>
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
        /// APP信息ID
        /// </summary>
        public long ProjectAppID { get; set; }

        /// <summary>
        /// APP广告名称
        /// </summary>
        public string AdvertisementName { get; set; }

        /// <summary>
        /// 广告类型
        /// </summary>
        public AdvertisementType AdvertisementType { get; set; }

        /// <summary>
        /// 上线时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 下线时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 动画效果
        /// </summary>
        public AnimationEffectsType AnimationEffects { get; set; }

        /// <summary>
        /// 跳转地址组件ID
        /// </summary>
        public long SysfunctionResID { get; set; }

        /// <summary>
        /// 跳转地址
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 广告图
        /// </summary>
        public string AdvertisementPhoto { get; set; }

        /// <summary>
        /// 背景图片
        /// </summary>
        public string BGColor { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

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
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public APPAdvertisement()
        {
            AdvertisementType = AdvertisementType.LoadPageAdvertisement;
            AnimationEffects = AnimationEffectsType.AutomaticSkip;
            StartTime = DateTime.Now.Date;
            EndTime = DateTime.Now.Date;
            Status = Enum.Status.Normal;
            CreateTime = DateTime.Now;
        }
    }
}
