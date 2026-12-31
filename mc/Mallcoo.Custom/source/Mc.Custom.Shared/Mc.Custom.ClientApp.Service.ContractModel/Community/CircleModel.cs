using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Community
{
    /// <summary>
    /// 圈子
    /// </summary>
    public class BaseCircleModel
    {
        /// <summary>
        /// 圈子名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 加入人数
        /// </summary>
        public long JoinCount { get; set; }
        /// <summary>
        /// 是否已经加入
        /// </summary>
        public bool IsJoin { get; set; }
    }
    /// <summary>
    /// 圈子详情
    /// </summary>
    public class CircleModel : BaseCircleModel
    {
        /// <summary>
        /// 简介
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 加入圈子的用户头像
        /// </summary>
        public List<string> UserAvatars { get; set; }
        /// <summary>
        /// 背景图
        /// </summary>
        public string BackGroundImage { get; set; }
        ///// <summary>
        ///// 包含券
        ///// </summary>
        //public List<CircleCouponModel> CouponList { get; set; }
        /// <summary>
        /// banner
        /// </summary>
        public List<BannerModel> BannerList { get; set; }
        /// <summary>
        /// 缩略图
        /// </summary>
        public string SmallImage { get; set; }
    }
    /// <summary>
    /// 圈子列表实体
    /// </summary>
    public class CircleListModel : BaseCircleModel
    {

        /// <summary>
        /// 简介
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 背景图
        /// </summary>
        public string BackGroundImage { get; set; }
        /// <summary>
        /// 加入圈子的用户头像
        /// </summary>
        public List<string> UserAvatars { get; set; }
        /// <summary>
        /// 英文名
        /// </summary>
        public string EnglishName { get; set; }
        /// <summary>
        /// 首页推荐图
        /// </summary>
        public string HomePageRecommend { get; set; }

    }
    /// <summary>
    /// 选择圈子
    /// </summary>
    public class SelectCircleListModel : BaseCircleModel
    {
        /// <summary>
        /// 背景图
        /// </summary>
        public string BackGroundImage { get; set; }
        /// <summary>
        /// 加入圈子的用户头像
        /// </summary>
        public List<string> UserAvatars { get; set; }
        /// <summary>
        /// 发布内容数量
        /// </summary>
        public long ContentCount { get; set; }

        /// <summary>
        ///标签
        /// </summary>
        public string Label { get; set; }
    }
    /// <summary>
    /// 聚合查询需要的使用的model
    /// </summary>
    public class UserAvatarModel
    {
        /// <summary>
        /// CircleID
        /// </summary>
        public long CircleID { get; set; }
        /// <summary>
        /// 加入圈子的用户头像
        /// </summary>
        public List<string> UserAvatars { get; set; }

    }

    /// <summary>
    /// 圈子券详情
    /// </summary>
    public class CircleCouponModel
    {
        /// <summary>
        /// 券图片（跟券无关选择券之后上传的图片）
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 券投放ID
        /// </summary>
        public long PutID { get; set; }
        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 是否领取
        /// </summary>
        public bool IsCollect { get; set; }
        /// <summary>
        /// 有效期
        /// </summary>
        public string ValidityPeriod { get; set; }
        /// <summary>
        /// 券ID
        /// </summary>
        public long CVIID { get; set; }
        /// <summary>
        /// 权重
        /// </summary>
        public long Rank { get; set; }
        /// <summary>
        /// 剩余量
        /// </summary>
        public long RemainCount { get; set; }
    }

}
