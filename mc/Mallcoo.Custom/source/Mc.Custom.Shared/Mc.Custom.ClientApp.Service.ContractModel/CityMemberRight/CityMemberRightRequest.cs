using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.CityMemberRight
{
    /// <summary>
    /// 七宝 城市会员 权益列表
    /// </summary>
    public class CityMemberRightRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public long UID { get; set; }

        //
        // 摘要:
        //     /// 二级业态ID ///
        //public int SubCategoryID { get; set; }

        public long CityMedalID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 广场Code
        /// </summary>
        public string plazaCode { get; set; }
        /// <summary>
        /// 标签名称
        /// </summary>
        public string tagName { get; set; }
        /// <summary>
        /// 是否线下扫码点亮
        /// </summary>
        public bool isScanQRCode { get; set; }


        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }
    }
    public class CityMemberRightResponse : ResponseModel<List<CityMemberRightInfo>>
    {

    }
    public class CityMemberRightInfo
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 城市会员权益编号
        /// </summary>
        public string MembershipRightNo { get; set; }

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
        /// 权重
        /// </summary>
        public int Rank { get; set; }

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
        public DateTime EStartTime { get; set; }

        /// <summary>
        /// 有效期-结束
        /// </summary>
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



    public class CityMedalResponse : ResponseModel<List<CityMedalInfo>>
    {

    }
    public class CityMedalInfo
    {
        /// <summary>
        ///自增主键
        /// </summary>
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
        public Status Status { get; set; }

    }


    /// <summary>
    /// 线下七宝完成 城市会员信息，
    /// bindingPlazaCodes
    /// G001Z003K0075,G001Z003C0002
    /// bindingPlazaNames
    /// 肇庆印象汇,深圳印力中心(对应bindingPlazaCodes)
    /// </summary>
    public class CityMemberInfoModel
    {
        public List<CustomizeTagVo> data { get; set; }
        public string message { get; set; }
        public int status { get; set; }
    }

    public class CustomizeTagVo
    {
        /// <summary>
        /// 会员id
        /// </summary>
        public long memberId { get; set; }
        /// <summary>
        /// 广场code
        /// </summary>
        public string plazaCode { get; set; }
        /// <summary>
        /// 广场名称
        /// </summary>
        public string plazaName { get; set; }
        /// <summary>
        /// 标签id
        /// </summary>
        public string tagId { get; set; }
        /// <summary>
        /// 标签名称
        /// </summary>
        public string tagName { get; set; }
    }






}
