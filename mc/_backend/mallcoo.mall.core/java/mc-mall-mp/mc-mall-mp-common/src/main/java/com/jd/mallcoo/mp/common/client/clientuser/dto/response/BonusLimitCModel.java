package com.jd.mallcoo.mp.common.client.clientuser.dto.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

@Data
public class BonusLimitCModel {

    /// <summary>超上限积分处理方式：0代表消费积分积0分，其他积分直接驳回，1代表进超上限积分审核列表</summary>
    @JsonProperty("BonusLimitSetting")
    private Integer bonusLimitSetting;

    /// <summary>超上限积分待审核数量</summary>
    @JsonProperty("BonusLimitCount")
    private Long bonusLimitCount;

    /// <summary>重定向地址(跳转地址)</summary>
    @JsonProperty("RedirectUrl")
    private String redirectUrl;
}
