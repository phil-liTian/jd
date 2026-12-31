using MongoDB.Bson.Serialization.Attributes;
using Mc.Mall.Enum;
using System;
using Repository.IEntity;
using System.Collections.Generic;

namespace Mc.Custom.Entity.CityMembership
{


    /// <summary>
    /// 城市勋章
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CityMedal : IAutoIncr<long>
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
        /// 城市勋章外部编号
        /// </summary>
        public string CityMedalRefID { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 默认图
        /// </summary>
        public string DImage { get; set; }

        /// <summary>
        /// 高亮图
        /// </summary>
        public string HImage { get; set; }

        /// <summary>
        /// 是否跳转第三方小程序
        /// </summary>
        public bool IsJumpApplet { get; set; }

        /// <summary>
        /// 小程序appid
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 小程序路径
        /// </summary>
        public string Path { get; set; }

        /// <summary>
        /// 小程序参数
        /// </summary>
        public string ExtraData { get; set; }


        /// <summary>
        /// 权重
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; } = Status.Normal;
        
        /// <summary>
        /// 是否删除
        /// </summary>
        public bool IsDel { get; set; } = false;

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

    }
    
}
