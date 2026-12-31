package com.jd.mallcoo.mp.mp.contract.response.mall;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.pojo.entity.MallCardFieldsSetting;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 会员卡设置DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "会员卡设置")
public class MallCardSettingDTO {

    @Schema(description = "ID")
    @JsonProperty("ID")
    private String id;

    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private Long mallID;

    @Schema(description = "商场名称")
    @JsonProperty("MallName")
    private String mallName;

    @Schema(description = "集团商场id")
    @JsonProperty("MallGroupID")
    private Long mallGroupID;

    @Schema(description = "是否使用第三方会员卡")
    @JsonProperty("IsThirdCRM")
    private Boolean isThirdCRM;

    @Schema(description = "CRM类型（1：mallcoocrm(云单商场)，2：本地第三方crm，3：mallcoo集团crm2.0,4:本地mallcoocrm(2.0)5:本地mallcoocrm(3.0),6:mallcoo集团crm3.0）")
    @JsonProperty("CRMType")
    private Integer crmType;

    @Schema(description = "是否有猫酷登录密码")
    @JsonProperty("HaveAppPassword")
    private Boolean haveAppPassword;

    @Schema(description = "登录方式")
    @JsonProperty("LoginType")
    private List<Integer> loginType;

    @Schema(description = "会员卡使用说明")
    @JsonProperty("CardUseDesc")
    private String cardUseDesc;

    @Schema(description = "新用户注册说明")
    @JsonProperty("UseRegDesc")
    private String useRegDesc;

    @Schema(description = "是否支持会员卡解除绑定（此字段2.0发布后废弃）")
    @JsonProperty("IsUnbindMallCard")
    private Boolean isUnbindMallCard;

    @Schema(description = "是否支持换绑会员卡")
    @JsonProperty("IsChangeMallCard")
    private Boolean isChangeMallCard;

    @Schema(description = "是否支持会员卡开卡")
    @JsonProperty("IsOpenCard")
    private Boolean isOpenCard;

    @Schema(description = "是否支持会员卡绑卡功能")
    @JsonProperty("IsBingMallCard")
    private Boolean isBingMallCard;

    @Schema(description = "微信中是否默认开卡")
    @JsonProperty("IsWXOpenCard")
    private Boolean isWXOpenCard;

    @Schema(description = "微信是否默认生成用户")
    @JsonProperty("IsWXCreatUser")
    private Boolean isWXCreatUser;

    @Schema(description = "是否支持merge积分")
    @JsonProperty("IsMergeBonus")
    private Boolean isMergeBonus;

    @Schema(description = "是否注册即开卡")
    @JsonProperty("IsRegisterOpenCard")
    private Boolean isRegisterOpenCard;

    @Schema(description = "允许修改开卡字段")
    @JsonProperty("IsModifyFields")
    private Boolean isModifyFields;

    @Schema(description = "是否是默认用户协议内容")
    @JsonProperty("IsDefaultUserAgreementContent")
    private Boolean isDefaultUserAgreementContent;

    @Schema(description = "用户协议内容")
    @JsonProperty("UserAgreementContent")
    private String userAgreementContent;

    @Schema(description = "用户协议自定义文案")
    @JsonProperty("UserAgreementDiyDesc")
    private String userAgreementDiyDesc;

    @Schema(description = "用户协议版本")
    @JsonProperty("UserAgreementVersion")
    private Integer userAgreementVersion;

    @Schema(description = "会员升降级规则财年开始时间（月份）")
    @JsonProperty("FiscalStartMonth")
    private Integer fiscalStartMonth;

    @Schema(description = "绑卡查询类型")
    @JsonProperty("BindSearchType")
    private Integer bindSearchType;

    @Schema(description = "是否支持用户注销账号")
    @JsonProperty("IsUserAccountLogout")
    private Boolean isUserAccountLogout;

    @Schema(description = "开卡字段列表")
    @JsonProperty("RequiredFieldsList")
    private List<MallCardFieldsSetting> requiredFieldsList;

    @Schema(description = "个人资料字段列表")
    @JsonProperty("ProfileFieldsList")
    private List<MallCardFieldsSetting> profileFieldsList;

    @Schema(description = "绑卡必填字段列表")
    @JsonProperty("MustFieldsList")
    private List<MallCardFieldsSetting> mustFieldsList;

    @Schema(description = "完善个人资料页文案")
    @JsonProperty("CompleteMaterialDesc")
    private String completeMaterialDesc;

    @Schema(description = "是否使用卡号默认配置")
    @JsonProperty("IsCardNoDefault")
    private Boolean isCardNoDefault;

    @Schema(description = "自定义会员卡前缀")
    @JsonProperty("CardNoPre")
    private String cardNoPre;

    @Schema(description = "卡号数字部分长度")
    @JsonProperty("CardNoLength")
    private Integer cardNoLength;

    @Schema(description = "old 条形二维码展示方式|废弃")
    @JsonProperty("IsDisplayDefault")
    private Boolean isDisplayDefault;

    @Schema(description = "new 条形二维码展示方式")
    @JsonProperty("CodeDisplayMode")
    private Integer codeDisplayMode;

    @Schema(description = "是否刷新(条形二维码刷新方式)")
    @JsonProperty("IsCodeRefresh")
    private Boolean isCodeRefresh;

    @Schema(description = "条形二维码自动刷新数(秒)")
    @JsonProperty("CodeActiveRefreshNumber")
    private Integer codeActiveRefreshNumber;

    @Schema(description = "是否开启会员卡自动升级")
    @JsonProperty("IsCardAutoUpgrade")
    private Boolean isCardAutoUpgrade;

    @Schema(description = "是否开启会员卡自动降级")
    @JsonProperty("IsCardAutoDegrade")
    private Boolean isCardAutoDegrade;

    @Schema(description = "最后一次修改时间")
    @JsonProperty("UpdateTime")
    private LocalDateTime updateTime;

    @Schema(description = "修改人ID")
    @JsonProperty("UpdatorID")
    private Long updatorID;

    @Schema(description = "修改人")
    @JsonProperty("Updator")
    private String updator;

    @Schema(description = "注册成功提示文案")
    @JsonProperty("RegisterSuccessTip")
    private String registerSuccessTip;

    @Schema(description = "开卡成功提示文案")
    @JsonProperty("OpenSuccsessTip")
    private String openSuccsessTip;
}
