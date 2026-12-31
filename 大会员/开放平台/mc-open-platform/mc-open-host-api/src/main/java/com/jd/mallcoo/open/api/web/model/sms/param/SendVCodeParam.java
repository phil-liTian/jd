package com.jd.mallcoo.open.api.web.model.sms.param;

import com.jd.mallcoo.open.api.web.enums.SMSType;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * [发送短信验证码接口]参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class SendVCodeParam {

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 短信验证码类型
     */
    @JsonProperty("SmsType")
    private SMSType smsType;
}
