package com.jd.mallcoo.sms.center.common.enums;

/**
 * @author lxq
 * @date 2023-04-25
 * 彩信类型
 */
public enum MMSType  implements CommonEnum  {
    /**
     * 提交彩信包
     */
    SubmitPackage(0,"提交彩信包"),
    /**
     * 发送彩信
     */
    SendMMS(1,"发送彩信");
    private final int code;
    private final String desc;

    MMSType(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public int getCode() {
        return code;
    }

    @Override
    public String getDesc() {
        return desc;
    }
}
