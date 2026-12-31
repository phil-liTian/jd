using Mc.Custom.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Community
{
    /// <summary>
    /// 新天地-圈子
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class Circle : LBaseMPEntity
    {
        /// <summary>
        /// 圈子编号
        /// </summary>
        public string CircleNo { get; set; }
        /// <summary>
        /// 圈子名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 英文名
        /// </summary>
        public string EnglishName{get;set;}
        /// <summary>
        /// 简介
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 缩略图
        /// </summary>
        public string SmallImage { get; set; }
        /// <summary>
        /// 背景图
        /// </summary>
        public string BackGroundImage { get; set; }
        /// <summary>
        /// 列表图
        /// </summary>
        public string ListImage { get; set; }
        /// <summary>
        /// 加入圈子的真实数量
        /// </summary>
        public long JoinCount { get; set; }
        /// <summary>
        /// 加入圈子数的基数（用于数量放大）
        /// </summary>
        public long BaseJoinCount { get; set; }
        /// <summary>
        /// 发布内容的数量
        /// </summary>
        public long ContentCount { get; set; }
        /// <summary>
        /// 权重
        /// </summary>
        public long Rank { get; set; }
        /// <summary>
        /// 标签
        /// </summary>
        public string Label { get; set; }

        /// <summary>
        /// 包含券
        /// </summary>
        public List<CircleCoupon> CouponList { get; set; }
        /// <summary>
        /// banner
        /// </summary>
        public List<Banner> BannerList { get; set; }
        /// <summary>
        /// 在线状态
        /// </summary>
        public OnLineStatus Status { get; set; } = OnLineStatus.OnLine;
        #region  2022-6-10新增内容 渝北吾悦定制奖励(接口通用，后台不通用)
        /// <summary>
        /// 首页推荐图
        /// </summary>
        public string HomePageRecommend { get; set; }
        #endregion
    }
}
