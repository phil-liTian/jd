package com.jd.mallcoo.open.api.web.model.sms.param;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * [发送短消息接口]参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class SendMsgParam {

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 短信内容
     */
    @JsonProperty("Content")
    private String content;
}
