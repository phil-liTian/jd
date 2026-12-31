package com.jd.mallcoo.invoicecenter.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author : penghaiqing3
 * @date : 2023/10/18 14:27
 * @desc : 文件描述
 */
public class AliInvoiceTitleModel {
    @ApiModelProperty(value = "是否默认 可选值： false：非默认 true：默认抬头")
    @JsonProperty("IsDefault")
    private boolean isDefault;

    @ApiModelProperty(value = "支付宝用户登录名（脱敏后登录名） 该字段输出接口只限 alipay.ebpp.invoice.title.dynamic.get")
    @JsonProperty("LogonId")
    private String logonId;

    @ApiModelProperty(value = "开户行账号")
    @JsonProperty("OpenBankAccount")
    private String openBankAccount;

    @ApiModelProperty(value = "开户行")
    @JsonProperty("OpenBankName")
    private String openBankName;

    @ApiModelProperty(value = "纳税人识别号")
    @JsonProperty("TaxRegisterNo")
    private String taxRegisterNo;

    @ApiModelProperty(value = "发票抬头名称")
    @JsonProperty("TitleName")
    private String titleName;

    @ApiModelProperty(value = "发票类型 可选值： PERSONAL（个人抬头） CORPORATION（公司抬头）")
    @JsonProperty("TitleType")
    private String titleType;

    @ApiModelProperty(value = "地址")
    @JsonProperty("UserAddress")
    private String userAddress;

    @ApiModelProperty(value = "用户邮箱")
    @JsonProperty("UserEmail")
    private String userEmail;

    @ApiModelProperty(value = "支付宝用户id 说明：动态码获取抬头时接口（alipay.ebpp.invoice.title.dynamic.get ）用户id返回结果为加密后密文 其他情况用户id来源于用户授权")
    @JsonProperty("UserId")
    private String userId;

    @ApiModelProperty(value = "联系电话，支持手机和固话两种格式")
    @JsonProperty("UserMobile")
    private String userMobile;

    public boolean isDefault() {
        return isDefault;
    }

    public void setDefault(boolean aDefault) {
        isDefault = aDefault;
    }

    public String getLogonId() {
        return logonId;
    }

    public void setLogonId(String logonId) {
        this.logonId = logonId;
    }

    public String getOpenBankAccount() {
        return openBankAccount;
    }

    public void setOpenBankAccount(String openBankAccount) {
        this.openBankAccount = openBankAccount;
    }

    public String getOpenBankName() {
        return openBankName;
    }

    public void setOpenBankName(String openBankName) {
        this.openBankName = openBankName;
    }

    public String getTaxRegisterNo() {
        return taxRegisterNo;
    }

    public void setTaxRegisterNo(String taxRegisterNo) {
        this.taxRegisterNo = taxRegisterNo;
    }

    public String getTitleName() {
        return titleName;
    }

    public void setTitleName(String titleName) {
        this.titleName = titleName;
    }

    public String getTitleType() {
        return titleType;
    }

    public void setTitleType(String titleType) {
        this.titleType = titleType;
    }

    public String getUserAddress() {
        return userAddress;
    }

    public void setUserAddress(String userAddress) {
        this.userAddress = userAddress;
    }

    public String getUserEmail() {
        return userEmail;
    }

    public void setUserEmail(String userEmail) {
        this.userEmail = userEmail;
    }

    public String getUserId() {
        return userId;
    }

    public void setUserId(String userId) {
        this.userId = userId;
    }

    public String getUserMobile() {
        return userMobile;
    }

    public void setUserMobile(String userMobile) {
        this.userMobile = userMobile;
    }
}
