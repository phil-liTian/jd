package com.jd.mallcoo.open.api.web.model.customization.user;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;

/**
 * 通过手机号获取会员卡参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetMemberCardByMobileParam {

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;
}
