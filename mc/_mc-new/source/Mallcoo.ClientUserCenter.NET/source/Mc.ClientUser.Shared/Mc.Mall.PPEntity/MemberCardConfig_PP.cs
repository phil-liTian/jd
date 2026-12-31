
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;

namespace Mc.Mall.PPEntity
{
    /// <summary>
    /// 商场/商家会员卡配置
    /// 
    [BsonIgnoreExtraElements]
    public class MemberCardConfig_PP:IEntity<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long? MallID;

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName;

        /// <summary>
        /// 商家ID
        /// </summary>
        public long? ShopID;

        /// <summary>
        /// 商家名称
        /// </summary>
        public string ShopName;

        /// <summary>
        /// 会员卡名称
        /// </summary>
        public string Title;

        /// <summary>
        /// 卡类别代码 （有的商场只返回代码，不返回名称）
        /// </summary>
        public string Code;

        /// <summary>
        /// 会员卡等级 [0~10 数字越大等级越高]
        /// </summary>
        public int Level;

        /// <summary>
        /// 会员卡图片
        /// </summary>
        public string Photo;

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status;
        /// <summary>
        /// 集团商场ID
        /// </summary>
        public long? MallGroupID;


        /// <summary>
        /// 构造函数
        /// </summary>
        public MemberCardConfig_PP()
        {
            Level = 0;
        }
    }

}
