package com.jd.mallcoo.open.api.web.model.sms.entity;

import com.jd.mallcoo.open.api.web.enums.SmsSendType;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 短信请求实体
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class SmsRequest {

    /**
     * 商场ID
     */
    private Long mallID;

    /**
     * 手机号
     */
    private String mobile;

    /**
     * 短信内容
     */
    private String message;

    /**
     * 扩展参数
     */
    private Integer e;

    /**
     * 来源
     */
    private String source;

    /**
     * 短信发送类型
     */
    private Integer smsSendType;

    /**
     * 构建验证码短信请求
     */
    public static SmsRequest buildCheckCode(Long mallID, String mobile, String message) {
        SmsRequest request = new SmsRequest();
        request.setMallID(mallID);
        request.setMobile(mobile);
        request.setMessage(message);
        request.setSmsSendType(SmsSendType.CHECK_CODE.getCode());
        request.setE(0);
        return request;
    }

    /**
     * 构建内容短信请求
     */
    public static SmsRequest buildContent(Long mallID, String mobile, String message) {
        SmsRequest request = new SmsRequest();
        request.setMallID(mallID);
        request.setMobile(mobile);
        request.setMessage(message);
        request.setSmsSendType(SmsSendType.CONTENT.getCode());
        request.setE(0);
        return request;
    }
}
