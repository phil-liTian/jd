package com.jd.mallcoo.common.apidto.mall.response;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.util.List;

/**
 * 商场配置模型
 */
@ApiModel("商场配置模型")
public class MallConfigModel {

    @ApiModelProperty(value = "是否开启核销口令", required = false)
    private boolean HasPasswordForVerify;

    @ApiModelProperty(value = "核销口令(不可重复,字母加数字，最多12个)", required = false)
    private String PasswordForVerify;

    @ApiModelProperty(value = "是否需要注册验证码", required = false)
    private boolean IsRegVerifiCode;

    @ApiModelProperty(value = "是否使用区块地图", required = false)
    private boolean IsUseBlockMap;

    @ApiModelProperty(value = "是否使用蜂鸟地图", required = false)
    private boolean IsUseFengMap;

    @ApiModelProperty(value = "是否检查登录手机号", required = false)
    private boolean IsCheckPhoneForLogin;

    @ApiModelProperty(value = "第三方地图URL", required = false)
    private String ThirdMapUrl;

    @ApiModelProperty(value = "是否支持国际手机号", required = false)
    private boolean IsInternationalMobileNumber;

    @ApiModelProperty(value = "国际手机代码ID集合", required = false)
    private List<Long> InternationalMobileIDList;

    @ApiModelProperty(value = "允许更换手机号", required = false)
    private boolean IsAllowChangeMobile;

    @ApiModelProperty(value = "允许切换账号", required = false)
    private boolean IsChangeAccount;

    @ApiModelProperty(value = "是否集团商场", required = false)
    private boolean IsGroup;

    @ApiModelProperty(value = "第三方授权登录(1:招商APP)", required = false)
    private List<Integer> OauthLogin;

    public MallConfigModel() {
    }

    public boolean getHasPasswordForVerify() {
        return HasPasswordForVerify;
    }

    public void setHasPasswordForVerify(boolean HasPasswordForVerify) {
        this.HasPasswordForVerify = HasPasswordForVerify;
    }

    public String getPasswordForVerify() {
        return PasswordForVerify;
    }

    public void setPasswordForVerify(String PasswordForVerify) {
        this.PasswordForVerify = PasswordForVerify;
    }

    public boolean getIsRegVerifiCode() {
        return IsRegVerifiCode;
    }

    public void setIsRegVerifiCode(boolean IsRegVerifiCode) {
        this.IsRegVerifiCode = IsRegVerifiCode;
    }

    public boolean getIsUseBlockMap() {
        return IsUseBlockMap;
    }

    public void setIsUseBlockMap(boolean IsUseBlockMap) {
        this.IsUseBlockMap = IsUseBlockMap;
    }

    public boolean getIsUseFengMap() {
        return IsUseFengMap;
    }

    public void setIsUseFengMap(boolean IsUseFengMap) {
        this.IsUseFengMap = IsUseFengMap;
    }

    public boolean getIsCheckPhoneForLogin() {
        return IsCheckPhoneForLogin;
    }

    public void setIsCheckPhoneForLogin(boolean IsCheckPhoneForLogin) {
        this.IsCheckPhoneForLogin = IsCheckPhoneForLogin;
    }

    public String getThirdMapUrl() {
        return ThirdMapUrl;
    }

    public void setThirdMapUrl(String ThirdMapUrl) {
        this.ThirdMapUrl = ThirdMapUrl;
    }

    public boolean getIsInternationalMobileNumber() {
        return IsInternationalMobileNumber;
    }

    public void setIsInternationalMobileNumber(boolean IsInternationalMobileNumber) {
        this.IsInternationalMobileNumber = IsInternationalMobileNumber;
    }

    public List<Long> getInternationalMobileIDList() {
        return InternationalMobileIDList;
    }

    public void setInternationalMobileIDList(List<Long> InternationalMobileIDList) {
        this.InternationalMobileIDList = InternationalMobileIDList;
    }

    public boolean getIsAllowChangeMobile() {
        return IsAllowChangeMobile;
    }

    public void setIsAllowChangeMobile(boolean IsAllowChangeMobile) {
        this.IsAllowChangeMobile = IsAllowChangeMobile;
    }

    public boolean getIsChangeAccount() {
        return IsChangeAccount;
    }

    public void setIsChangeAccount(boolean IsChangeAccount) {
        this.IsChangeAccount = IsChangeAccount;
    }

    public boolean getIsGroup() {
        return IsGroup;
    }

    public void setIsGroup(boolean IsGroup) {
        this.IsGroup = IsGroup;
    }

    public List<Integer> getOauthLogin() {
        return OauthLogin;
    }

    public void setOauthLogin(List<Integer> OauthLogin) {
        this.OauthLogin = OauthLogin;
    }
}
