package com.jd.mallcoo.custom.contract.request.xtd3auth;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 新天地V3 社区身份认证 — 提交认证请求
 */
public class Xtd3AuthSubmitRequest extends BaseUserIdRequest {

    @JsonProperty("AuthType")
    @ApiModelProperty(value = "认证类型：ruianOwner=瑞安业主, ruianOffice=瑞安办公, nearbyOffice=周边办公", required = true)
    private String authType;

    @JsonProperty("UserName")
    @ApiModelProperty(value = "用户名")
    private String userName;

    @JsonProperty("Mobile")
    @ApiModelProperty(value = "手机号")
    private String mobile;

    @JsonProperty("CompanyName")
    @ApiModelProperty(value = "公司名称")
    private String companyName;

    @JsonProperty("OfficeBuilding")
    @ApiModelProperty(value = "办公楼宇")
    private String officeBuilding;

    @JsonProperty("CardImage")
    @ApiModelProperty(value = "名片图片URL")
    private String cardImage;

    public String getAuthType() { return authType; }
    public void setAuthType(String authType) { this.authType = authType; }
    public String getUserName() { return userName; }
    public void setUserName(String userName) { this.userName = userName; }
    public String getMobile() { return mobile; }
    public void setMobile(String mobile) { this.mobile = mobile; }
    public String getCompanyName() { return companyName; }
    public void setCompanyName(String companyName) { this.companyName = companyName; }
    public String getOfficeBuilding() { return officeBuilding; }
    public void setOfficeBuilding(String officeBuilding) { this.officeBuilding = officeBuilding; }
    public String getCardImage() { return cardImage; }
    public void setCardImage(String cardImage) { this.cardImage = cardImage; }
}
