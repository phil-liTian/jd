using Mc.MallCardHelper;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.ClientApp.Service.ContractModel.Invite
{
    /// <summary>
    /// 获取邀请用户的信息
    /// </summary>
    public class InvitedUserRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long InvitedUID { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID},inviteduid:{InvitedUID}";
        }
    }

    public class InvitedUserResponse : ResponseModel<InvitedUserModel>
    {

    }

    public class InvitedUserModel
    {
        /// <summary>
        /// 头像
        /// </summary>
        public string Avatar { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }

    }

    public class ActivityInvitedUserResponse : ResponseModel<ActivityInvitedUserModel>
    {

    }

    public class ActivityInvitedUserModel: InvitedUserModel
    {
        /// <summary>
        /// 企微配置ID 
        /// </summary>
        public long BusinessConfigId { get; set; }

        /// <summary>
        /// 企微二维码
        /// </summary>
        public string WeiXinQrCode { get; set; }

        /// <summary>
        /// 企微邀新数量是否包含本身
        /// </summary>
        public bool? ItSelf { get; set; }

        /// <summary>
        /// 券已发完
        /// </summary>
        public bool IsOver { get; set; }
    }

    /// <summary>
    /// 获取生日礼，升级礼的信息
    /// </summary>
    public class CouponGroupRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 券投放渠道 27：生日礼遇  28：升级礼遇
        /// </summary>
        public long CouponChannel { get; set; }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }
    }
    /// <summary>
    /// 获取券分组返回值
    /// </summary>
    public class CouponGroupResponse : ResponseModel<List<CardGroupModel>>
    {
        /// <summary>
        /// 领取时卡等级ID
        /// </summary>

        [DataMember(Name = "ReceiveCardID")]
        public long ReceiveCardID { get; set; }
    }
    /// <summary>
    /// 卡级分组
    /// </summary>
    public class CardGroupModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        //public long MallID { get; set; }

        /// <summary>
        /// 卡等级ID
        /// </summary>
        public long CardID { get; set; }

        /// <summary>
        /// 卡等级标题
        /// </summary>
        public string CardTitle { get; set; }


        /// <summary>
        /// 卡样
        /// </summary>
        public string CardPhoto { get; set; }

        /// <summary>
        /// 券组
        /// </summary>
        public List<CouponGroupModel> CouponGroupList { get; set; }
    }
    /// <summary>
    /// 分组信息
    /// </summary>
    public class CouponGroupModel
    {

        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 是否已领取 0:未领取 1：已领取  2：没权限
        /// </summary>
        public int HasBeen { get; set; }

        /// <summary>
        /// 卡等级ID
        /// </summary>
        public long CardID { get; set; }

        /// <summary>
        /// 券投放渠道 27：生日礼遇  28：升级礼遇
        /// </summary>
        public long CouponChannel { get; set; }

        /// <summary>
        /// 分组标题
        /// </summary>
        public string GroupTitle { get; set; }

        /// <summary>
        /// 组中券列表
        /// </summary>
        public List<CouponInfo> CouponInfoList { get; set; }

    }

    /// <summary>
    /// 券信息
    /// </summary>
    public class CouponInfo
    {

        /// <summary>
        /// 券投放规则表 ID
        /// </summary>
        public long CouponRulesID { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string SubName { get; set; }

        /// <summary>
        /// 投放量
        /// </summary>
        public int PutInCount { get; set; }

        /// <summary>
        /// 剩余量
        /// </summary>
        public int RemainCount { get; set; }

        /// <summary>
        /// 券Icon
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// 限定月领取数量 0;不限制
        /// </summary>
        public int RewardCount { get; set; }

        /// <summary>
        /// 已领取数量 
        /// </summary>
        public int ReceivedCount { get; set; }

        /// <summary>
        /// 券投放ID
        /// </summary>
        public long PutID { get; set; }

        /// <summary>
        /// 券ID
        /// </summary>
        public long RuleID { get; set; }

    }

    /// <summary>
    /// 获取生日礼，升级礼的信息
    /// </summary>
    public class ReceiveCouponRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 领取券的规则ID
        /// </summary>
        public long CouponRulesID { get; set; }

        /// <summary>
        /// 券分组ID
        /// </summary>
        public long CouponGroupID { get; set; }

        /// <summary>
        /// 卡等级ID
        /// </summary>
        public long CardID { get; set; }

        /// <summary>
        /// 券投放渠道 27：生日礼遇  28：升级礼遇
        /// </summary>
        public long CouponChannel { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }
    }



}
