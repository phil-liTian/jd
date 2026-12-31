package com.jd.mallcoo.mp.pojo.entity;

import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.index.Indexed;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 会员卡设置实体
 */
@Data
@Document(collection = "MallCardSetting")
public class MallCardSetting {

    /**
     * ID
     */
    @Id
    private String id;

    /**
     * 商场ID
     */
    @Indexed
    @Field("MallID")
    private Long mallID;

    /**
     * 商场名称
     */
    @Field("MallName")
    private String mallName;

    /**
     * 集团商场id
     */
    @Field("MallGroupID")
    private Long mallGroupID;

    /**
     * 是否使用第三方会员卡
     */
    @Field("IsThirdCRM")
    private Boolean isThirdCRM;

    /**
     * CRM类型（1：mallcoocrm(云单商场)，2：本地第三方crm，3：mallcoo集团crm2.0,4:本地mallcoocrm(2.0)5:本地mallcoocrm(3.0),6:mallcoo集团crm3.0）
     */
    @Field("CRMType")
    private Integer crmType;

    /**
     * 是否有猫酷登录密码
     */
    @Field("HaveAppPassword")
    private Boolean haveAppPassword;

    /**
     * 登录方式
     */
    @Field("LoginType")
    private List<Integer> loginType;

    /**
     * 会员卡使用说明
     */
    @Field("CardUseDesc")
    private String cardUseDesc;

    /**
     * 新用户注册说明
     */
    @Field("UseRegDesc")
    private String useRegDesc;

    /**
     * 是否支持会员卡解除绑定（此字段2.0发布后废弃）
     */
    @Field("IsUnbindMallCard")
    private Boolean isUnbindMallCard;

    /**
     * 是否支持换绑会员卡
     */
    @Field("IsChangeMallCard")
    private Boolean isChangeMallCard;

    /**
     * 是否支持会员卡开卡
     */
    @Field("IsOpenCard")
    private Boolean isOpenCard;

    /**
     * 是否支持会员卡绑卡功能
     */
    @Field("IsBingMallCard")
    private Boolean isBingMallCard;

    /**
     * 微信中是否默认开卡
     */
    @Field("IsWXOpenCard")
    private Boolean isWXOpenCard;

    /**
     * 微信是否默认生成用户
     */
    @Field("IsWXCreatUser")
    private Boolean isWXCreatUser;

    /**
     * 是否支持merge积分
     */
    @Field("IsMergeBonus")
    private Boolean isMergeBonus;

    /**
     * 是否注册即开卡
     */
    @Field("IsRegisterOpenCard")
    private Boolean isRegisterOpenCard;

    /**
     * 允许修改开卡字段
     */
    @Field("IsModifyFields")
    private Boolean isModifyFields;

    /**
     * 是否是默认用户协议内容
     */
    @Field("IsDefaultUserAgreementContent")
    private Boolean isDefaultUserAgreementContent;

    /**
     * 用户协议内容
     */
    @Field("UserAgreementContent")
    private String userAgreementContent;

    /**
     * 用户协议自定义文案
     */
    @Field("UserAgreementDiyDesc")
    private String userAgreementDiyDesc;

    /**
     * 用户协议版本
     */
    @Field("UserAgreementVersion")
    private Integer userAgreementVersion;

    /**
     * 会员升降级规则财年开始时间（月份）
     */
    @Field("FiscalStartMonth")
    private Integer fiscalStartMonth;

    /**
     * 绑卡查询类型
     */
    @Field("BindSearchType")
    private Integer bindSearchType;

    /**
     * 是否支持用户注销账号
     */
    @Field("IsUserAccountLogout")
    private Boolean isUserAccountLogout;

    /**
     * 开卡字段列表
     */
    @Field("RequiredFieldsList")
    private List<MallCardFieldsSetting> requiredFieldsList;

    /**
     * 个人资料字段列表
     */
    @Field("ProfileFieldsList")
    private List<MallCardFieldsSetting> profileFieldsList;

    /**
     * 绑卡必填字段列表
     */
    @Field("MustFieldsList")
    private List<MallCardFieldsSetting> mustFieldsList;

    /**
     * 完善个人资料页文案
     */
    @Field("CompleteMaterialDesc")
    private String completeMaterialDesc;

    /**
     * 是否使用卡号默认配置
     */
    @Field("IsCardNoDefault")
    private Boolean isCardNoDefault;

    /**
     * 自定义会员卡前缀
     */
    @Field("CardNoPre")
    private String cardNoPre;

    /**
     * 卡号数字部分长度
     */
    @Field("CardNoLength")
    private Integer cardNoLength;

    /**
     * 条形二维码展示方式|废弃
     */
    @Field("IsDisplayDefault")
    private Boolean isDisplayDefault;

    /**
     * new 条形二维码展示方式
     */
    @Field("CodeDisplayMode")
    private Integer codeDisplayMode;

    /**
     * 是否刷新(条形二维码刷新方式)
     */
    @Field("IsCodeRefresh")
    private Boolean isCodeRefresh;

    /**
     * 条形二维码自动刷新数(秒)
     */
    @Field("CodeActiveRefreshNumber")
    private Integer codeActiveRefreshNumber;

    /**
     * 是否开启会员卡自动升级
     */
    @Field("IsCardAutoUpgrade")
    private Boolean isCardAutoUpgrade;

    /**
     * 是否开启会员卡自动降级
     */
    @Field("IsCardAutoDegrade")
    private Boolean isCardAutoDegrade;

    /**
     * 最后一次修改时间
     */
    @Field("UpdateTime")
    private LocalDateTime updateTime;

    /**
     * 修改人ID
     */
    @Field("UpdatorID")
    private Long updatorID;

    /**
     * 修改人
     */
    @Field("Updator")
    private String updator;

    /**
     * 注册成功提示文案
     */
    @Field("RegisterSuccessTip")
    private String registerSuccessTip;

    /**
     * 开卡成功提示文案
     */
    @Field("OpenSuccsessTip")
    private String openSuccsessTip;
}
