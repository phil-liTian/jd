package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 通过支付宝用户ID获取会员信息参数
 */
@Data
public class GetMemberByAliUserIDParam {
    /**
     * 支付宝用户ID
     */
    @JsonProperty("AliUserID")
    private String aliUserID;
}
