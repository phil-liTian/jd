package com.jd.mallcoo.service.contract.dto.v1.rule.model;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 保存券模板中推送的核销商户信息 回参
 */
@ApiModel("保存券模板中推送的核销商户信息 回参")
public class SaveVerificationRuleModel {

    @ApiModelProperty(value = "版本ID", required = false)
    private long VersionID;


    public SaveVerificationRuleModel() {
    }

    public SaveVerificationRuleModel(long versionID) {
        VersionID = versionID;
    }

    public long getVersionID() {
        return VersionID;
    }

    public void setVersionID(long versionID) {
        VersionID = versionID;
    }
}
