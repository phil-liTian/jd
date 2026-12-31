using MongoDB.Bson.Serialization.Attributes;
using Mc.Mall.Enum;
using System;
using Repository.IEntity;
using System.Collections.Generic;

namespace Mc.Custom.Entity.CityMembership
{


    /// <summary>
    /// 自定义会员权益——静安大悦城
    /// 城市会员权益--七宝
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CityMembershipRights : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 城市会员权益编号
        /// </summary>
        public string MembershipRightNo { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 头图
        /// </summary>
        public string TitleImage { get; set; }

        /// <summary>
        /// 富文本内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 是否线下点亮领取
        /// </summary>
        public bool IsScanQRCode { get; set; }

        /// <summary>
        /// 是否奖励积分
        /// </summary>
        public bool IsRewardBonus { get; set; }

        /// <summary>
        /// 奖励积分数
        /// </summary>
        public int RewardBonus { get; set; }

        /// <summary>
        /// 是否奖励券
        /// </summary>
        public bool IsRewardCoupon { get; set; }

        /// <summary>
        /// 奖励券列表
        /// </summary>
        public List<PutInCoupon> CouponRuleList { get; set; }

        /// <summary>
        /// 奖励游戏机会
        /// </summary>
        public bool IsRewardGame { get; set; }

        /// <summary>
        /// 游戏
        /// </summary>
        public List<RewardGame> RewardGameList { get; set; }

        /// <summary>
        /// 城市勋章ID
        /// </summary>
        public long CityMedalID { get; set; }
        /// <summary>
        /// 城市勋章标题
        /// </summary>
        public string CityMedalName { get; set; }


        /// <summary>
        /// 权重
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; } = Status.Normal;

        ///// <summary>
        ///// 一级分类ID
        ///// </summary>
        //public long CategoryID { get; set; }
        ///// <summary>
        ///// 一级分类
        ///// </summary>
        //public string CategoryName { get; set; }
        ///// <summary>
        ///// 二级分类ID
        ///// </summary>
        //public long? SubCategoryID { get; set; }
        ///// <summary>
        ///// 二级分类ID列表
        ///// </summary>
        //public List<int> SubCategoryIDs { get; set; } = new List<int>();
        ///// <summary>
        ///// 二级分类
        ///// </summary>
        //public string SubCategoryName { get; set; }
        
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


    public class RewardGame
    {
        /// <summary>
        /// 游戏编号
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 游戏类型
        /// </summary>
        public string TypeName { get; set; }

        /// <summary>
        /// 游戏名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 有效期-开始
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EStartTime { get; set; }

        /// <summary>
        /// 有效期-结束
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EEndTime { get; set; }

        /// <summary>
        /// 机会数
        /// </summary>
        public int RewardCount { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }
    }

    /// <summary>
    /// 投放券
    /// </summary>
    public class PutInCoupon
    {
        /// <summary>
        /// 券投放ID
        /// </summary>
        public long PutID { get; set; }

        /// <summary>
        /// 券编码
        /// </summary>
        public long RuleID { get; set; }


        //
        // 摘要:
        //     卡券类型
        public int Type { get; set; } = 0;

        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 库存
        /// </summary>
        public int StoreCount { get; set; }

        /// <summary>
        /// 可用
        /// </summary>
        public int StoreOverCount { get; set; }

        /// <summary>
        /// 投放量
        /// </summary>
        public int PutInCount { get; set; }

        [BsonIgnore]
        public int? UpdatePutInCount { get; set; }

        /// <summary>
        /// 剩余量
        /// </summary>
        public int RemainCount { get; set; }

        /// <summary>
        /// 发放方
        /// </summary>
        public string MallOrShopName { get; set; }

        /// <summary>
        /// 是否支持口令验证
        /// </summary>
        public bool IsPwdForVerify { get; set; }

        /// <summary>
        /// 派发数量
        /// </summary>
        public int RewardCount { get; set; }
    }

}
