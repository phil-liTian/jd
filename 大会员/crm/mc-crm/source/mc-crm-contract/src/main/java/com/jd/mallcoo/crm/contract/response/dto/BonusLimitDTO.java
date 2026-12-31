package com.jd.mallcoo.crm.contract.response.dto;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

@ApiModel(value = "积分超上限配置")
public class BonusLimitDTO {

    @ApiModelProperty(value = "超上限积分处理方式：0代表消费积分积0分，其他积分直接驳回，1代表进超上限积分审核列表")
    public int bonusLimitSetting;

    @ApiModelProperty(value = "积分超上限待审核行数")
    public long bonusLimitCount;

    @ApiModelProperty(value = "重定向地址")
    public String redirectUrl;

    public int getBonusLimitSetting() {
        return bonusLimitSetting;
    }

    public void setBonusLimitSetting(int bonusLimitSetting) {
        this.bonusLimitSetting = bonusLimitSetting;
    }

    public long getBonusLimitCount() {
        return bonusLimitCount;
    }

    public void setBonusLimitCount(long bonusLimitCount) {
        this.bonusLimitCount = bonusLimitCount;
    }

    public String getRedirectUrl() {
        return redirectUrl;
    }

    public void setRedirectUrl(String redirectUrl) {
        this.redirectUrl = redirectUrl;
    }
}
