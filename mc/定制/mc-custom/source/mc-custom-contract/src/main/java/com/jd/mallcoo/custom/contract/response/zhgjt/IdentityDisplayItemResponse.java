package com.jd.mallcoo.custom.contract.response.zhgjt;

import io.swagger.annotations.ApiModelProperty;

/**
 * 身份展示项 C端响应
 *
 * 返回用户有效身份中需要展示的身份信息
 */
public class IdentityDisplayItemResponse {

    @ApiModelProperty(value = "身份类型编码")
    private String identityTypeCode;

    @ApiModelProperty(value = "展示文案（身份类型名称）")
    private String displayText;

    @ApiModelProperty(value = "跳转链接（为空表示不可点击跳转）")
    private String jumpLink;

    @ApiModelProperty(value = "跳转链接系统ID")
    private String jumpSysId;

    @ApiModelProperty(value = "Icon图标URL")
    private String iconUrl;

    @ApiModelProperty(value = "展示权重（数字越小越靠前）")
    private Integer displayWeight;

    public String getIdentityTypeCode() { return identityTypeCode; }
    public void setIdentityTypeCode(String identityTypeCode) { this.identityTypeCode = identityTypeCode; }
    public String getDisplayText() { return displayText; }
    public void setDisplayText(String displayText) { this.displayText = displayText; }
    public String getJumpLink() { return jumpLink; }
    public void setJumpLink(String jumpLink) { this.jumpLink = jumpLink; }
    public String getJumpSysId() { return jumpSysId; }
    public void setJumpSysId(String jumpSysId) { this.jumpSysId = jumpSysId; }
    public String getIconUrl() { return iconUrl; }
    public void setIconUrl(String iconUrl) { this.iconUrl = iconUrl; }
    public Integer getDisplayWeight() { return displayWeight; }
    public void setDisplayWeight(Integer displayWeight) { this.displayWeight = displayWeight; }
}
