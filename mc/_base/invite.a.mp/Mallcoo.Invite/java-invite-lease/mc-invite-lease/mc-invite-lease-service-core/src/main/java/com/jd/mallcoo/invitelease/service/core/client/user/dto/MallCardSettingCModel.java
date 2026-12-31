package com.jd.mallcoo.invitelease.service.core.client.user.dto;

import com.fasterxml.jackson.annotation.JsonProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2025-01-13
 */
public class MallCardSettingCModel {
    /**
     * id
     */
    @JsonProperty("ID")
    private String id ;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    private long mallId;
    /**
     * 是否有猫酷登录密码
     */
    @JsonProperty("HaveAppPassword")
    private Boolean haveAppPassword ;

    /**
     * 新用户注册说明
     */
    @JsonProperty("UseRegDesc")
    private String useRegDesc;
    /**
     * 开卡字段列表
     */
    @JsonProperty("RequiredFieldsList")
    private List<MallCardFieldsSettingCModel> requiredFieldsList;

    /**
     * 个人资料字段列表
     */
    @JsonProperty("ProfileFieldsList")
    private List<MallCardFieldsSettingCModel> profileFieldsList;

    /**
     * 绑卡必填字段列表
     */
    @JsonProperty("MustFieldsList")
    private List<MallCardFieldsSettingCModel> mustFieldsList;

    /**
     * 开卡字段关联数据
     */
    @JsonProperty("MallCardOptionsList")
    private List<MallCardOptionsCModel> mallCardOptionsList;

    /**
     * 完善个人资料页文案
     */
    @JsonProperty("CompleteMaterialDesc")
    private String completeMaterialDesc;

    /**
     * 登录方式
     */
    @JsonProperty("LoginType")
    private List<Integer> loginType;

    /**
    *会员卡使用说明
    *
    *private string CardUseDesc;
     */
    /** <summary>
    * 是否支持换绑会员卡
    */
    @JsonProperty("IsChangeMallCard")
    private Boolean hasChangeMallCard;

    /**
     * 是否支持会员卡开卡
     */
    @JsonProperty("IsOpenCard")
    private Boolean hasOpenCard;
    /**
     * 是否支持会员卡绑卡功能
     */
    @JsonProperty("IsBingCard")
    private Boolean hasBingCard;
    /**
     * 微信中是否默认开卡
     */
    @JsonProperty("IsWXOpenCard")
    private Boolean hasWXOpenCard;
    /**
     * 微信是否默认生成用户
     */
    @JsonProperty("IsWXCreatUser")
    private Boolean hasWXCreatUser;
    /**
     * 是否开启会员卡自动升级
     */
    @JsonProperty("IsCardAutoUpgrade")
    private Boolean hasCardAutoUpgrade;

    /**
     * 是否开启会员卡自动降级
     */
    @JsonProperty("IsCardAutoDegrade")
    private Boolean hasCardAutoDegrade;
    /**
     * 是否注册即开卡
     */
    @JsonProperty("IsRegisterOpenCard")
    private Boolean hasRegisterOpenCard;
    /**
     * 是否使用第三方会员卡
     */
    @JsonProperty("IsThirdCRM")
    private Boolean hasThirdCRM;
    /**
     *  CRM类型（1：mallcoocrm，2：第三方crm，3：mallcoo集团crm）
     */
    @JsonProperty("CRMType")
    private int crmType;
    /**
     * 允许修改开卡字段
     */
    @JsonProperty("IsModifyFields")
    private Boolean hasModifyFields;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public Boolean getHaveAppPassword() {
        return haveAppPassword;
    }

    public void setHaveAppPassword(Boolean haveAppPassword) {
        this.haveAppPassword = haveAppPassword;
    }

    public String getUseRegDesc() {
        return useRegDesc;
    }

    public void setUseRegDesc(String useRegDesc) {
        this.useRegDesc = useRegDesc;
    }

    public List<MallCardFieldsSettingCModel> getRequiredFieldsList() {
        return requiredFieldsList;
    }

    public void setRequiredFieldsList(List<MallCardFieldsSettingCModel> requiredFieldsList) {
        this.requiredFieldsList = requiredFieldsList;
    }

    public List<MallCardFieldsSettingCModel> getProfileFieldsList() {
        return profileFieldsList;
    }

    public void setProfileFieldsList(List<MallCardFieldsSettingCModel> profileFieldsList) {
        this.profileFieldsList = profileFieldsList;
    }

    public List<MallCardFieldsSettingCModel> getMustFieldsList() {
        return mustFieldsList;
    }

    public void setMustFieldsList(List<MallCardFieldsSettingCModel> mustFieldsList) {
        this.mustFieldsList = mustFieldsList;
    }

    public List<MallCardOptionsCModel> getMallCardOptionsList() {
        return mallCardOptionsList;
    }

    public void setMallCardOptionsList(List<MallCardOptionsCModel> mallCardOptionsList) {
        this.mallCardOptionsList = mallCardOptionsList;
    }

    public String getCompleteMaterialDesc() {
        return completeMaterialDesc;
    }

    public void setCompleteMaterialDesc(String completeMaterialDesc) {
        this.completeMaterialDesc = completeMaterialDesc;
    }

    public List<Integer> getLoginType() {
        return loginType;
    }

    public void setLoginType(List<Integer> loginType) {
        this.loginType = loginType;
    }

    public Boolean getHasChangeMallCard() {
        return hasChangeMallCard;
    }

    public void setHasChangeMallCard(Boolean hasChangeMallCard) {
        this.hasChangeMallCard = hasChangeMallCard;
    }

    public Boolean getHasOpenCard() {
        return hasOpenCard;
    }

    public void setHasOpenCard(Boolean hasOpenCard) {
        this.hasOpenCard = hasOpenCard;
    }

    public Boolean getHasBingCard() {
        return hasBingCard;
    }

    public void setHasBingCard(Boolean hasBingCard) {
        this.hasBingCard = hasBingCard;
    }

    public Boolean getHasWXOpenCard() {
        return hasWXOpenCard;
    }

    public void setHasWXOpenCard(Boolean hasWXOpenCard) {
        this.hasWXOpenCard = hasWXOpenCard;
    }

    public Boolean getHasWXCreatUser() {
        return hasWXCreatUser;
    }

    public void setHasWXCreatUser(Boolean hasWXCreatUser) {
        this.hasWXCreatUser = hasWXCreatUser;
    }

    public Boolean getHasCardAutoUpgrade() {
        return hasCardAutoUpgrade;
    }

    public void setHasCardAutoUpgrade(Boolean hasCardAutoUpgrade) {
        this.hasCardAutoUpgrade = hasCardAutoUpgrade;
    }

    public Boolean getHasCardAutoDegrade() {
        return hasCardAutoDegrade;
    }

    public void setHasCardAutoDegrade(Boolean hasCardAutoDegrade) {
        this.hasCardAutoDegrade = hasCardAutoDegrade;
    }

    public Boolean getHasRegisterOpenCard() {
        return hasRegisterOpenCard;
    }

    public void setHasRegisterOpenCard(Boolean hasRegisterOpenCard) {
        this.hasRegisterOpenCard = hasRegisterOpenCard;
    }

    public Boolean getHasThirdCRM() {
        return hasThirdCRM;
    }

    public void setHasThirdCRM(Boolean hasThirdCRM) {
        this.hasThirdCRM = hasThirdCRM;
    }

    public int getCrmType() {
        return crmType;
    }

    public void setCrmType(int crmType) {
        this.crmType = crmType;
    }

    public Boolean getHasModifyFields() {
        return hasModifyFields;
    }

    public void setHasModifyFields(Boolean hasModifyFields) {
        this.hasModifyFields = hasModifyFields;
    }

    public Boolean getHasDefaultUserAgreementContent() {
        return hasDefaultUserAgreementContent;
    }

    public void setHasDefaultUserAgreementContent(Boolean hasDefaultUserAgreementContent) {
        this.hasDefaultUserAgreementContent = hasDefaultUserAgreementContent;
    }

    public int getUserAgreementVersion() {
        return userAgreementVersion;
    }

    public void setUserAgreementVersion(int userAgreementVersion) {
        this.userAgreementVersion = userAgreementVersion;
    }

    public int getBindSearchType() {
        return bindSearchType;
    }

    public void setBindSearchType(int bindSearchType) {
        this.bindSearchType = bindSearchType;
    }

    public Boolean getHasUserAccountLogout() {
        return hasUserAccountLogout;
    }

    public void setHasUserAccountLogout(Boolean hasUserAccountLogout) {
        this.hasUserAccountLogout = hasUserAccountLogout;
    }

    public int getFiscalStartMonth() {
        return fiscalStartMonth;
    }

    public void setFiscalStartMonth(int fiscalStartMonth) {
        this.fiscalStartMonth = fiscalStartMonth;
    }

    public int getCodeDisplayMode() {
        return codeDisplayMode;
    }

    public void setCodeDisplayMode(int codeDisplayMode) {
        this.codeDisplayMode = codeDisplayMode;
    }

    public Boolean getHasCodeRefresh() {
        return hasCodeRefresh;
    }

    public void setHasCodeRefresh(Boolean hasCodeRefresh) {
        this.hasCodeRefresh = hasCodeRefresh;
    }

    public int getCodeActiveRefreshNumber() {
        return codeActiveRefreshNumber;
    }

    public void setCodeActiveRefreshNumber(int codeActiveRefreshNumber) {
        this.codeActiveRefreshNumber = codeActiveRefreshNumber;
    }

    /**
     * 是否是默认用户协议内容
     */
    @JsonProperty("IsDefaultUserAgreementContent")
    private Boolean hasDefaultUserAgreementContent;
    /**
     * 用户协议自定义文案
     */
    /** private string UserAgreementDiyDesc; */

    /**
     * 用户协议版本 0:标准版，1：自定义文案
     */
    @JsonProperty("UserAgreementVersion")
    private int userAgreementVersion;
    /**
     * 绑卡查询类型
     */
    @JsonProperty("BindSearchType")
    private int bindSearchType;
    /**
     * 是否支持用户注销账号
     */
    @JsonProperty("IsUserAccountLogout")
    private Boolean hasUserAccountLogout;

    /** <summary>
    * 用户协议内容
    */
    /**private string UserAgreementContent;*/

    /** <summary>
    *注册成功提示文案
    */
    /**private string RegisterSuccessTip;*/

    /** <summary>
    * 开卡成功提示文案
    */
    /**private string OpenSuccsessTip;*/

    /**
     * 会员升降级规则财年开始时间（月份）
     */
    @JsonProperty("FiscalStartMonth")
    private int fiscalStartMonth;

    //region {条形二维码配置}
    /**
     * new 条形二维码展示方式
     */
    @JsonProperty("CodeDisplayMode")
    private int codeDisplayMode;
    /**
     * 是否刷新(条形二维码刷新方式)
     */
    @JsonProperty("IsCodeRefresh")
    private Boolean hasCodeRefresh;
    /**
     * 条形二维码自动刷新数(秒)
     */
    @JsonProperty("CodeActiveRefreshNumber")
    private int codeActiveRefreshNumber;
    //endregion

}
