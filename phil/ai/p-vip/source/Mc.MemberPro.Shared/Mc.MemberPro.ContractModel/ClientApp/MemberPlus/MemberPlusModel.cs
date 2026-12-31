using Mc.MemberPro.Code.Common;
using Mc.MemberPro.ContractModel.ClientApp.Order;
using Mc.MemberPro.ContractModel.ClientApp.Public;
using Mc.MemberPro.Enum;
using Mc.MemberPro.Enum.Member;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ContractModel.ClientApp
{
    /// <summary>
    /// 超级会员主页Model
    /// </summary>
    public class MemberPlusModel
    {
        /// <summary>
        ///所在商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 超级会员Title
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 付费会员宣传文案/描述（未开通用户宣传文案）
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 未开通用户跳转链接 类别
        /// </summary>
        public ConfigDescType DescType { get; set; }
        /// <summary>
        /// 未开通用户跳转链接 Url
        /// </summary>
        public string DescUrl { get; set; }
        /// <summary>
        /// 付费会员收益显示
        /// </summary>
        public bool IncomeVisible { get; set; }

        /// <summary>
        /// 是否显示兑换码总开关（新版），默认开启
        /// </summary>
        public bool IsShowRedeem { get; set; }

        /// <summary>
        /// 首页显示兑换码入口
        /// </summary>
        public bool IsShowRedeemIndex { get; set; }

        /// <summary>
        /// 购买页显示兑换码入口
        /// </summary>
        public bool IsShowRedeemConfirm { get; set; }

        /// <summary>
        /// 分享入口开关，默认关闭
        /// </summary>
        public bool IsShare { get; set; }

        /// <summary>
        /// 用户姓名
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 头像
        /// </summary>
        public string Avatar { get; set; }
        /// <summary>
        /// 付费会员图标
        /// </summary>
        public string Icon { get; set; }
        /// <summary>
        /// 权益总价值
        /// </summary>
        public double TotalCost { get; set; }
        /// <summary>
        /// 付费会员详情页头图
        /// </summary>
        [Obsolete("废弃，改为使用 SlideShowList")]
        public string PageDetailPhoto { get; set; }
        /// <summary>
        /// 付费会员详情页跳转链接
        /// </summary>
        [Obsolete("废弃，改为使用 SlideShowList")]
        public string PageDetailUrl { get; set; }
        /// <summary>
        /// 轮播图
        /// </summary>
        public List<SlideShowModel> SlideShowList { get; set; }
        /// <summary>
        ///  付费会员首页菜单栏
        /// </summary>
        public List<SlideShowModel> PageMenuList { get; set; }

        /// <summary>
        /// 付费会员购买/续费页头图
        /// </summary>
        public string PageBuyPhoto { get; set; }

        /// <summary>
        /// 当前（或过期前）卡级ID
        /// </summary>
        public long CardLevelID { get; set; }

        /// <summary>
        /// 当前（或过期前）卡级名称
        /// </summary>
        public string CardLevelName { get; set; }

        /// <summary>
        /// 一年预计可省金额
        /// </summary>
        public double EstSavedMoney { get; set; }

        /// <summary>
        /// 卡样图片
        /// </summary>
        public string CardLevelPhoto { get; set; }

        /// <summary>
        /// 付费会员购买/续费页跳转链接
        /// </summary>
        public string PageBuyUrl { get; set; }
        /// <summary>
        /// 付费会员详细介绍URL
        /// </summary>
        public string DetailUrl { get; set; }
        /// <summary>
        /// 生效时间
        /// </summary>
        public string EnableTime { get; set; }
        /// <summary>
        /// 过期时间
        /// </summary>
        public string ExpiryTime { get; set; }
        /// <summary>
        /// 付费会员状态
        /// </summary>
        public MemberPlusStatusC MemberPlusStatus { get; set; }
        /// <summary>
        /// 到期前多少天内允许续费
        /// </summary>
        public int RebuyDayBeforeExpired { get; set; }
        ///// <summary>
        ///// 状态（冻结或禁用|0，正常或启用|1）
        ///// </summary>
        //public MemberPlusStatusC Status { get; set; }
        /// <summary>
        /// 会员权益
        /// </summary>
        public List<MemberPlusPrivilegeModel> MemberPlusPrivilegeList { get; set; }

        /// <summary>
        /// 有效的卡级信息，当且仅当当前登录用户未开通或者已冻结时有值
        /// </summary>
        public List<CardLevelShort> CardLevelShortList { get; set; }

        /// <summary>
        /// 是否可购买付费会员（true：可以，false：不可以）
        /// </summary>
        public bool CanBuy { get; set; }

        public MemberPlusModel()
        {
            this.CardLevelShortList = new List<CardLevelShort>();
        }
    }

    /// <summary>
    /// 轮播图DTO
    /// </summary>
    public class SlideShowModel
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 打开内容ID
        /// </summary>
        public long SysfunctionResID { get; set; }

        /// <summary>
        /// 图片url
        /// </summary>
        public string PhotoUrl { get; set; }

        /// <summary>
        /// 跳转链接
        /// </summary>
        public string Url { get; set; }
    }

    /// <summary>
    /// 付费会员权益
    /// </summary>
    public class MemberPlusPrivilegeModel
    {
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 权益名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 权益图标
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 权益点击跳转页面
        /// </summary>
        public PlusPrivilegePageType PageType { get; set; }
        /// <summary>
        /// 权益详情外部页面地址
        /// </summary>
        public string ThirdPageUrl { get; set; }
    }
    
    /// <summary>
    /// 超级会员主页 入参
    /// </summary>
    public class MemberPlusRequest : BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 卡级ID,可为空
        /// </summary>
        public long? CardLevelID { get; set; }
    }

    public class MemberPlusResponse : ResponseModel<MemberPlusModel>
    {

    }

    #region 用户基本信息
    /// <summary>
    /// 用户基本信息
    /// </summary>
    public class UserCModel
    {
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 头像
        /// </summary>
        public string Avatar { get; set; }
    }
    public class UserGetRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>

        public long UserID { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0},uid:{1}", MallID.ToString(), UserID.ToString());
        }
    }
    public class UserGetResponse : ResponseModel<UserCModel>
    {

    }
    #endregion

    #region 超级会员主页 付费会员配置
    /// <summary>
    /// 付费会员配置
    /// </summary>
    public class MemberPlusConfigModel
    {
        /// <summary>
        /// 付费会员名称/标题（例：超级会员）
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 付费会员图标（生效状态下的）
        /// </summary>
        public string EnabledPhoto { get; set; }
        /// <summary>
        /// 付费会员图标（未购买、过期、已冻结状态下的）
        /// </summary>
        public string DisabledPhoto { get; set; }
        /// <summary>
        /// 付费会员详情页头图
        /// </summary>
        public string PageDetailPhoto { get; set; }
        /// <summary>
        /// 付费会员详情页跳转链接
        /// </summary>
        public string PageDetailUrl { get; set; }
        /// <summary>
        /// 付费会员详细介绍URL
        /// </summary>
        public string DetailUrl { get; set; }
    }

    public class MemberPlusConfigRequest: BaseRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }

    public class MemberPlusConfigResponse : ResponseModel<MemberPlusConfigModel>
    {

    }
    #endregion

    #region 超级会员主页 付费会员权益

    #endregion
}
