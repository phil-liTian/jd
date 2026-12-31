package com.jd.mallcoo.custom.contract.dto.taikoo;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

public class PartnerConfig {
    @ApiModelProperty(value = "合作方名称")
    @JsonProperty("PartnerName")
    private String partnerName;

    @ApiModelProperty(value = "启用保级商场配置")
    @JsonProperty("EnableAddProtectionRecord")
    private Boolean enableAddProtectionRecord;

    public String getPartnerName() {
        return partnerName;
    }

    public void setPartnerName(String partnerName) {
        this.partnerName = partnerName;
    }

    public Boolean getEnableAddProtectionRecord() {
        return enableAddProtectionRecord;
    }

    public void setEnableAddProtectionRecord(Boolean enableAddProtectionRecord) {
        this.enableAddProtectionRecord = enableAddProtectionRecord;
    }
}
