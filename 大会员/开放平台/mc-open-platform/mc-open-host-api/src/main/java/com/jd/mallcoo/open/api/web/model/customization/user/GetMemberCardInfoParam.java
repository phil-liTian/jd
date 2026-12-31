package com.jd.mallcoo.open.api.web.model.customization.user;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 获取会员卡信息参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetMemberCardInfoParam {
    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 会员卡号
     */
    @JsonProperty("MallCardNo")
    private String mallCardNo;
}
