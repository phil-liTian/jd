package com.jd.mallcoo.open.api.web.model.sms.entity;

import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 短信发送结果
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class SmsResult {

    /**
     * 状态码 1=成功, 0=失败
     */
    private int m;

    /**
     * 错误信息
     */
    private String _e;

    /**
     * 返回数据
     */
    private String d;

    /**
     * 是否成功
     */
    public boolean isSuccess() {
        return m == 1;
    }

    /**
     * 创建成功结果
     */
    public static SmsResult success() {
        SmsResult result = new SmsResult();
        result.setM(1);
        return result;
    }

    /**
     * 创建失败结果
     */
    public static SmsResult fail(String errorMsg) {
        SmsResult result = new SmsResult();
        result.setM(0);
        result.set_e(errorMsg);
        return result;
    }
}
