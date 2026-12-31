package com.jd.mallcoo.open.api.web.model.score.param;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 获取用户即将清零积分参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetUserExpiredBounsParam {

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 商场会员卡号
     */
    @JsonProperty("MallCardNo")
    private String mallCardNo;
}
