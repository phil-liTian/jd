package com.jd.mallcoo.open.api.web.model.park.param;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 会员权益参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class MemberRightsParam {

    /**
     * 会员卡号
     */
    @JsonProperty("CardNo")
    private String cardNo;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;
}
