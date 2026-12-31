//using Mc.CacheEntity;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    #region 会员基本信息
    /// <summary>
    /// 会员基本信息
    /// </summary>
    public class UserCenterCModel
    {
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 头像
        /// </summary>
        public string Avatar { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 异步开卡状态
        /// </summary>
        public int SyncState { get; set; }

        /// <summary>
        /// 异步卡开失败状态码(7:超时，1成功，其他是失败)
        /// </summary>
        public int SyncErrCode { get; set; }

        /// <summary>
        /// 异步开卡提示
        /// </summary>
        public string SyncMsg { get; set; }

        /// <summary>
        /// 卡图片
        /// </summary>
        public string CardPhoto { get; set; }

        /// <summary>
        /// 二维码
        /// </summary>
        public string QrCode { get; set; }

        /// <summary>
        /// 条形码
        /// </summary>
        public string BarCode { get; set; }

        /// <summary>
        /// 卡等级
        /// </summary>
        public string CardTitle { get; set; }

        /// <summary>
        /// 升级后会员卡名称
        /// </summary> 
        public string CardTitleUP { get; set; }
        /// <summary>
        /// 升级所需积分
        /// </summary> 
        public double UpdateBonus { get; set; }

        /// <summary>
        /// 会员卡升级起始积分
        /// </summary>
        public double CardDegreedeBonus { get; set; }

        /// <summary>
        /// 积分(累计的)
        /// </summary>
        public double TotalBonus { get; set; }
        /// <summary>
        /// 消费总额
        /// </summary>
        public double TotalConsume { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public double? Bonus { get; set; }

        /// <summary>
        /// 会员卡使用说明
        /// </summary>
        public string CardUseDesc { get; set; }

        /// <summary>
        /// 是否支持开卡
        /// </summary>
        public bool IsOpenCard { get; set; }

        /// <summary>
        /// 是否支持绑卡
        /// </summary>
        public bool IsBindCard { get; set; }

        /// <summary>
        /// 重新开卡时，是否不需要填写会员开卡字段
        /// </summary>
        public bool IsNotFillFieldForReCreateMallCard { get; set; }

        /// <summary>
        /// 是否支持第三方会员卡
        /// </summary>
        public bool IsThirdCRM { get; set; }

        /// <summary>
        /// 是否支持会员卡解除绑定
        /// </summary>
        public bool IsUnbindMallCard { get; set; }

        /// <summary>
        /// 是否支持换会员卡
        /// </summary>
        public bool IsChangeMallCard { get; set; }

        /// <summary>
        /// 是否需要选卡
        /// </summary>
        public bool IsNeedChooseCard { get; set; }
        /// <summary>
        /// 是否开启会员卡自动升级
        /// </summary>
        public bool IsCardAutoUpgrade { get; set; }

        /// <summary>
        /// 是否设置密码（开关）
        /// </summary>
        public bool IsHasPwd { get; set; }
    }

    #region Get我的页面会员基本信息
    public class UserCenterGetRequest : RequestModel,ISearchKey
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
            return string.Format("mid:{0}", MallID.ToString());
        }
    }

    public class UserCenterGetResponse : ResponseModel<UserCenterCModel>
    {

    }

    #endregion
    #endregion

    //#region 会员卡生成二维码 及 验证码
    ///// <summary>
    ///// 会员卡生成二维码 及 验证码
    ///// </summary>
    //public class GetMallCardQrCode
    //{
    //    /// <summary>
    //    /// 二维码
    //    /// </summary>
    //    public string QrCode { get; set; }

    //    /// <summary>
    //    /// 条形码
    //    /// </summary>
    //    public string BarCode { get; set; }

    //    /// <summary>
    //    /// 动态码刷新（间隔）时间
    //    /// </summary>
    //    public int RefreshTime { get; set; }

    //    /// <summary>
    //    /// 验证码
    //    /// </summary>
    //    public string VerificationCode { get; set; }
    //}

    //public class GetMallCardQrCodeResponse : ResponseModel<GetMallCardQrCode>
    //{

    //}
    //#endregion

    #region 功能模块展示
    /// <summary>
    /// 功能模块展示
    /// </summary>
    public class UserCenterSettingCModel
    {
        /// <summary>
        /// 所在商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 个人中心模板样式：1|无会员信息背景图、有会员卡图，2|有会员信息背景图、有会员卡图，3|有会员信息背景图、无会员卡图
        /// </summary>
        public int TemplateStyle { get; set; }

        /// <summary>
        /// 个人中心页面元素列表
        /// </summary>
        public List<UCBasePageItemCModel> PageItemList { get; set; }

        /// <summary>
        /// 功能模块组
        /// </summary>
        public List<FunctionModuleCModel> FunctionList { get; set; }

        /// <summary>
        /// 会员信息
        /// </summary>
        public UserInfoModuleCModel UserInfo { get; set; }

        /// <summary>
        /// 会员卡
        /// </summary>
        public UserCardModuleCModel UserCard { get; set; }

        /// <summary>
        /// 全局设置
        /// </summary>
        public PageGlobalSettingCModel GlobalSetting { get; set; }

        /// <summary>
        /// 富文本组件列表
        /// </summary>
        public List<UCArticlePageItem> ArticleList { get; set; }

        /// <summary>
        /// 自定义组件列表
        /// </summary>
        public List<UCCustomPageItemCModel> CustomList { get; set; }
        
        /// <summary>
        /// 首页通用行组件HtmlCode列表
        /// </summary>
        public List<string> RowHtmlCodeList { get; set; }

        public List<object> MyList { get; set; }
    }

    /// <summary>
    /// 自定义组件
    /// </summary>
    public class RowHtmlCModel : UCBasePageItemCModel
    {
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// Html
        /// </summary>
        public string Html { get; set; }
    }

    /// <summary>
    /// 自定义组件
    /// </summary>
    public class UCCustomPageItemCModel : UCBasePageItemCModel
    {
        /// <summary>
        /// CustomPageItem表的ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// Html
        /// </summary>
        public string Html { get; set; }
        /// <summary>
        /// Js
        /// </summary>
        public string Js { get; set; }
        /// <summary>
        /// Css
        /// </summary>
        public string Css { get; set; }
    }

    /// <summary>
    /// 全局设置
    /// </summary>
    public class PageGlobalSettingCModel
    {
        /// <summary>
        /// 背景色
        /// </summary>
        public string BgColor { get; set; }
        /// <summary>
        /// 背景图
        /// </summary>
        public string BgPhoto { get; set; }
    }

    /// <summary>
    /// 个人中心页面元素
    /// </summary>
    public class UCBasePageItemCModel
    {
        /// <summary>
        /// 个人中心页面组件
        /// </summary>
        public UCPageItemType? PageItemType { get; set; }
        /// <summary>
        /// 组件ID（根据类型确定在滚屏表、首页菜单表或图文模板表）
        /// </summary>
        public long PageAsseID { get; set; }

        /// <summary>
        /// 组件名称
        /// </summary>
        public string PageAsseName { get; set; }

        /// <summary>
        /// 背景色
        /// </summary>
        public string BgColor { get; set; }
        /// <summary>
        /// 文字颜色
        /// </summary>
        public string FontColor { get; set; }
        /// <summary>
        /// 上边距
        /// </summary>
        public int MarginTop { get; set; }
    }

    /// <summary>
    /// 功能模块
    /// </summary>
    public class FunctionModuleCModel: UCBasePageItemCModel
    {
        /// <summary>
        /// 列表中的序号，从1开始递增
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 样式
        /// </summary>
        public FunctionStyle FunctionStyle { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 具体系统功能
        /// </summary>
        public ActivityType? ActivityType { get; set; }
        /// <summary>
        /// 图标URL
        /// </summary>
        public string IconURL { get; set; }
        /// <summary>
        /// 宽
        /// </summary>
        public int IconWidth { get; set; }
        /// <summary>
        /// 高
        /// </summary>
        public int IconHeight { get; set; }
        /// <summary>
        /// 内容类型：url:跳转URL|sysfunc：系统功能
        /// </summary>
        public string CmsType { get; set; }
        /// <summary>
        /// 功能URL
        /// </summary>
        public string FuntionURL { get; set; }
        /// <summary>
        /// 系统功能资源ID
        /// </summary>
        public long SysfunctionResID { get; set; }
        /// <summary>
        /// 排序权重
        /// </summary>
        public int Rank { get; set; }
        /// <summary>
        /// 选项（一个系统功能可能会有多级选项，此处为最后一级的选项）
        /// </summary>
        public MSysfunctionList? TarOption { get; set; }
        /// <summary>
        /// 每行按钮个数，0就是自动
        /// </summary>
        public int ButtonNumPerRow { get; set; }
        /// <summary>
        /// 功能列表项
        /// </summary>
        public List<FunctionModuleCModel> FuncItemList { get; set; }

        public FunctionModuleCModel()
        {
            PageItemType = UCPageItemType.FunctionModel;
        }
    }

    /// <summary>
    /// 会员信息
    /// </summary>
    public class UserInfoModuleCModel : UCBasePageItem
    {
        /// <summary>
        /// 会员信息样式（1左头像可加底图、2中头像加底图、3左头像加底图[目前已没有样式3]）
        /// </summary>
        public int UserInfoStyle { get; set; }
        /// <summary>
        /// 会员信息背景图
        /// </summary>
        public string UserInfoBgPhoto { get; set; }
        /// <summary>
        /// 文字颜色
        /// </summary>
        public string FontColor { get; set; }
        /// <summary>
        /// 会员信息背景图类型
        /// </summary>
        public UserInfoBgType BgType { get; set; }
        /// <summary>
        /// 登录后是否显示会员卡卡样,true为显示
        /// </summary>
        public bool? HasCardBg { get; set; }
        /// <summary>
        /// 会员信息中的按钮列表，收藏店铺、新消息、签到这三个按钮，此前的数据为null显示全部
        /// </summary>
        public List<UserInfoButton> ButtonList { get; set; }

        public UserInfoModuleCModel()
        {
            PageItemType = UCPageItemType.UserInfo;
        }
    }

    /// <summary>
    /// 会员卡
    /// </summary>
    public class UserCardModuleCModel : UCBasePageItem
    {
        /// <summary>
        /// 会员卡样式（1大图、2小图标）
        /// </summary>
        public int UserCardStyle { get; set; }

        public UserCardModuleCModel()
        {
            PageItemType = UCPageItemType.UserCard;
        }
    }

    #region Get
    public class UserCenterSettingGetRequest : RequestModel, Raven.Rpc.IContractModel.ISearchKey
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
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }

    public class UserCenterSettingGetResponse : ResponseModel<UserCenterSettingCModel>
    {

    }
    #endregion
    #endregion

    #region 会员升降级配置
    public class MemberGradeSettingCModel
    {
        /// <summary>
        /// 是否开启会员卡自动升级
        /// </summary>
        public bool IsCardAutoUpgrade { get; set; }

        /// <summary>
        /// C端升降级攻略页面类型，0代表无，1代表标准页面，2代表自定义页面
        /// </summary>
        public int StrategyType { get; set; }

        /// <summary>
        /// C端升降级攻略页面URL
        /// </summary>
        public string StrategyURL { get; set; }
    }

    public class GetMemberGradeSettingRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID.ToString());
        }
    }

    public class GetMemberGradeSettingResponse : ResponseModel<MemberGradeSettingCModel>
    {

    }
    #endregion
}
