package com.jd.mallcoo.custom.mp.contract.request.zhgjt;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 身份展示配置保存请求
 */
public class SaveIdentityDisplayConfigRequest extends BaseMallIDRequest {

    @ApiModelProperty(value = "身份展示配置列表")
    private List<ConfigItem> configList;

    public List<ConfigItem> getConfigList() { return configList; }
    public void setConfigList(List<ConfigItem> configList) { this.configList = configList; }

    /**
     * 单条配置项
     */
    public static class ConfigItem {

        @ApiModelProperty(value = "身份类型编码")
        private String identityTypeCode;

        @ApiModelProperty(value = "身份类型名称")
        private String identityTypeName;

        @ApiModelProperty(value = "是否展示")
        private Boolean isDisplay;

        @ApiModelProperty(value = "跳转链接（非必填）")
        private String jumpLink;

        @ApiModelProperty(value = "跳转链接系统ID（非必填）")
        private String jumpSysId;

        @ApiModelProperty(value = "Icon图标（非必填）")
        private String icon;

        @ApiModelProperty(value = "展示权重（数字越小越靠前）")
        private Integer displayWeight;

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
    }
}
