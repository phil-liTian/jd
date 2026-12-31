package com.jd.mallcoo.service.contract.enums; /**
 * 发放结果
 */
import com.jd.mallcoo.enums.CommonEnum;

public enum SendResultStatus implements CommonEnum {
    /**
     * 无意义 | 0
     */
    None(0, ""),

    /**
     * 成功 | 1
     */
    Success(1, "成功"),

    /**
     * 失败 | 2
     */
    Failure(2, "失败"),

    /**
     * 发放中 | 3
     */
    Sending(3, "发放中");

    private final int code;
    private final String desc;

    SendResultStatus(int code, String desc) {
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
