package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 判断是否本应用引导开卡参数
 */
@Data
public class CheckIsDevTransParam {
    /**
     * 会员卡号（与手机号二选一）
     */
    @JsonProperty("MallCardNo")
    private String mallCardNo;

    /**
     * 手机号（与会员卡号二选一）
     */
    @JsonProperty("Mobile")
    private String mobile;
}
