package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 通过手机号获取会员详情参数
 */
@Data
public class GetMemberInfoByMobileParam {
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 国际区号
     */
    @JsonProperty("InternationalMobileCode")
    private String internationalMobileCode;
}
