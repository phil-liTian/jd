package com.jd.mallcoo.open.api.web.model.user.param;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;

/**
 * 线下系统会员信息变更通知接口参数
 */
@Data
public class UpdateNoticeParam {
    /**
     * 第三方会员ID（crm会员ID）
     */
    @JsonProperty("ThirdPartyCardID")
    private String thirdPartyCardID;

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;
}
