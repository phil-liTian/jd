using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ContractModel
{
    /// <summary>
    /// 开卡字段
    /// </summary>
    public class MallCardSettingCModel
    {
        /// <summary>
        /// ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 证件号码
        /// </summary>
        public string IDCard { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 集团商场id
        /// </summary>
        public long? MallGroupID { get; set; }

        /// <summary>
        /// App注册时是否需要手机验证码
        /// </summary>
        public bool IsNeedCheckMobile { get; set; }

        #region 配置
        /// <summary>
        /// 注册即开卡
        /// </summary>
        public int? RegistAndOpenCard { get; set; }

        /// <summary>
        /// 是否需要完善信息
        /// </summary>
        public int? IsNeedUpdateMallCard { get; set; }

        /// <summary>
        /// 会员卡是否有密码
        /// </summary>
        public int? HavePassword { get; set; }

        /// <summary>
        /// 会员卡支付是否需要密码
        /// </summary>
        public bool CardPayHavePassword { get; set; }

        /// <summary>
        /// 密码是否与CRM同步
        /// </summary>
        public int? UseMallPassword { get; set; }

        /// <summary>
        /// 是否有猫酷登录密码
        /// </summary>
        public int? HaveAppPassword { get; set; }

        /// <summary>
        /// 获取会员信息字段(Mobile手机号|1,IDNo身份证号|2,MobileAndIDNo手机号和身份证号|3)
        /// </summary>
        public int GetMemberInfoField { get; set; }

        /// <summary>
        /// 登录方式
        /// </summary>
        public List<int> LoginType { get; set; }

        /// <summary>
        /// 绑卡方式 true|是否是选卡绑定，false|填
        /// </summary>
        public int? IsSelCardToBind { get; set; }

        /// <summary>
        /// 是否有多张卡(暂未使用)
        /// </summary>
        public bool HaveMultiCard { get; set; }

        /// <summary>
        /// 开卡是否需要图片验证
        /// </summary>
        public int? OpenCardNeedCheckImage { get; set; }

        ///// <summary>
        ///// 是否需要关注商场微信公众号
        ///// </summary>
        //public bool IsAttentionMallPN;

        /// <summary>
        /// 商场公众号二维码图片
        /// </summary>
        public string MallWeixinPhoto { get; set; }

        /// <summary>
        /// 商场公众号二维码图片的文字说明
        /// </summary>
        public string WeixinPhotoText { get; set; }
        #endregion

        /// <summary>
        /// 开卡必填字段列表
        /// </summary>
        public List<MallCardFieldsSettingCModel> RequiredFieldsList { get; set; }

        /// <summary>
        /// 选填字段列表
        /// </summary>
        public List<MallCardFieldsSettingCModel> OptionalFieldsList { get; set; }

        /// <summary>
        /// 完善会员信息字段列表
        /// </summary>
        public List<MallCardFieldsSettingCModel> ModifyMemberFieldsList { get; set; }

        /// <summary>
        /// 绑卡必填字段
        /// </summary>
        public List<MallCardFieldsSettingCModel> RequiredBindFieldsList { get; set; }

        /// <summary>
        /// 会员联动选项
        /// </summary>
        public List<MallCardLinkedOptionsCModel> MallCardLinkedOptionCMList { get; set; }

        /// <summary>
        /// 会员选项
        /// </summary>
        public List<MallCardOptionsCModel> MallCardOptionsCMList; 

        /// <summary>
        /// 验证手机号页面提示
        /// </summary>
        public string MobileTips { get; set; }

        /// <summary>
        /// 会员卡关联页提示（绑卡提示）
        /// </summary>
        public string MemberTips { get; set; }

        /// <summary>
        /// 开卡提示
        /// </summary>
        public string ActCardTips { get; set; }

        /// <summary>
        /// 完善资料提示
        /// </summary>
        public string UpdateCardInfoTips { get; set; }

        /// <summary>
        /// 开卡成功赠送积分数
        /// </summary>
        public double? OpenCardSendBonus { get; set; }

        /// <summary>
        /// 绑卡成功赠送积分数
        /// </summary>
        public double? BindCardSendBonus { get; set; }

        /// <summary>
        /// 完善所有资料赠送积分数
        /// </summary>
        public double? AddAllInfoSendBonus { get; set; }

        /// <summary>
        /// 开卡成功提示文字 （为空默认提示：开卡成功）
        /// </summary>
        public string OpenCardSuccessMassage { get; set; }

        /// <summary>
        /// 绑卡成功提示文字（为空默认提示：绑卡成功）
        /// </summary>
        public string BindCardSuccessMassage { get; set; }
    }

    #region 字段设置 MallCardFieldsSettingCModel
    /// <summary>
    /// 字段设置
    /// </summary>
    public class MallCardFieldsSettingCModel
    {
        /// <summary>
        /// 字段
        /// </summary>
        public MallCardFieldsCModel Field { get; set; }

        /// <summary>
        /// 输入类型
        /// Text单行文本输入框|1,Area多行文本输入框|2,Suggest输入框|3,Radiobutton单选钮|4,
        /// Checkbox复选框|5,Datepicker日期类型|6,Dropdownbox下拉框|7,Linkeddropdownbox联动下拉框|8,
        /// Number数字类型|9
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 占位提示
        /// </summary>
        public string PlaceHolder { get; set; }

        /// <summary>
        /// 字段最小长度，默认为0的时候不做判断
        /// </summary>
        public int MinLength { get; set; }

        /// <summary>
        /// 字段最大长度，默认为0的时候不做判断
        /// </summary>
        public int MaxLength { get; set; }
    }
    #endregion

    #region 会员卡必填、选填、完善信息字段 MallCardFieldsCModel
    /// <summary>
    /// 会员卡必填、选填、完善信息字段
    /// </summary>
    public class MallCardFieldsCModel
    {
        /// <summary>
        /// ID
        /// </summary>
        public string _id;

        /// <summary>
        /// 字段英文名称
        /// </summary>
        public string Name;

        /// <summary>
        /// 中文说明
        /// </summary>
        public string Desc;

        /// <summary>
        /// 排序
        /// </summary>
        public int Sort;
    }
    #endregion

    #region 会员选项集合 MallCardOptionsCModel
    /// <summary>
    /// 会员选项集合
    /// </summary>
    public class MallCardOptionsCModel
    {
        /// <summary>
        /// 字段英文名称
        /// </summary>
        public string Name;

        /// <summary>
        /// 会员选项集合
        /// </summary>
        public List<MallCardOptionCModel> MallCardOptionCMList;
    }
    #endregion

    #region 会员选项 MallCardOptionCModel
    /// <summary>
    /// 会员选项
    /// </summary>
    public class MallCardOptionCModel
    {
        /// <summary>
        /// id
        /// </summary>
        public string ID;

        /// <summary>
        /// 名称
        /// </summary>
        public string Name;
    }
    #endregion

    #region 会员联动选项集合 MallCardLinkedOptionsCModel
    /// <summary>
    /// 会员联动选项集合
    /// </summary>
    public class MallCardLinkedOptionsCModel
    {
        /// <summary>
        /// 字段英文名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 会员选项集合
        /// </summary>
        public MallCardLinkedOptionCModel MallCardLinkedOptionCM;
    }
    #endregion

    #region 会员联动选项 MallCardLinkedOptionCModel
    /// <summary>
    /// 会员联动选项
    /// </summary>
    public class MallCardLinkedOptionCModel
    {
        /// <summary>
        /// 一级选项
        /// </summary>
        public List<MallCardLinkedOptionItemCModel> MallCardLinkedOptionItemCMList1;

        /// <summary>
        /// 二级选项
        /// </summary>
        public List<MallCardLinkedOptionItemCModel> MallCardLinkedOptionItemCMList2;

        /// <summary>
        /// 三级选项
        /// </summary>
        public List<MallCardLinkedOptionItemCModel> MallCardLinkedOptionItemCMList3;
    }
    #endregion

    #region 会员选项值 MallCardLinkedOptionItemCModel
    /// <summary>
    /// 会员选项值
    /// </summary>
    public class MallCardLinkedOptionItemCModel
    {
        /// <summary>
        /// pid
        /// </summary>
        public string ParentID;

        /// <summary>
        /// 选项
        /// </summary>
        public List<MallCardOptionCModel> MallCardOptionCMList;

    }
    #endregion
    
}
