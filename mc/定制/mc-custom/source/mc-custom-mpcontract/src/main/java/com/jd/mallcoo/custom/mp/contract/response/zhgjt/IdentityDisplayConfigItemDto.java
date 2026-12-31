package com.jd.mallcoo.custom.mp.contract.response.zhgjt;

import io.swagger.annotations.ApiModelProperty;

/**
 * 身份展示配置项 DTO
 */
public class IdentityDisplayConfigItemDto {

    @ApiModelProperty(value = "记录ID")
    private Long id;

    @ApiModelProperty(value = "身份类型编码")
    private String identityTypeCode;

    @ApiModelProperty(value = "身份类型名称")
    private String identityTypeName;

    @ApiModelProperty(value = "是否展示")
    private Boolean isDisplay;

    @ApiModelProperty(value = "跳转链接")
    private String jumpLink;

    @ApiModelProperty(value = "跳转链接系统ID")
    private String jumpSysId;

    @ApiModelProperty(value = "Icon图标")
    private String icon;

    @ApiModelProperty(value = "展示权重（数字越小越靠前）")
    private Integer displayWeight;

    @ApiModelProperty(value = "是否已配置（true=已有配置记录，false=未配置）")
    private Boolean isConfigured;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public String getIdentityTypeCode() { return identityTypeCode; }
    public void setIdentityTypeCode(String identityTypeCode) { this.identityTypeCode = identityTypeCode; }
    public String getIdentityTypeName() { return identityTypeName; }
    public void setIdentityTypeName(String identityTypeName) { this.identityTypeName = identityTypeName; }
    public Boolean getIsDisplay() { return isDisplay; }
    public void setIsDisplay(Boolean isDisplay) { this.isDisplay = isDisplay; }
    public String getJumpLink() { return jumpLink; }
    public void setJumpLink(String jumpLink) { this.jumpLink = jumpLink; }
    public String getJumpSysId() { return jumpSysId; }
    public void setJumpSysId(String jumpSysId) { this.jumpSysId = jumpSysId; }
    public String getIcon() { return icon; }
    public void setIcon(String icon) { this.icon = icon; }
    public Integer getDisplayWeight() { return displayWeight; }
    public void setDisplayWeight(Integer displayWeight) { this.displayWeight = displayWeight; }
    public Boolean getIsConfigured() { return isConfigured; }
    public void setIsConfigured(Boolean isConfigured) { this.isConfigured = isConfigured; }
}
