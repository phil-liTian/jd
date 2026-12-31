package com.jd.mallcoo.common.enums.model;

import com.jd.mallcoo.common.enums.CommonEnum;

/**
 * 接口协议类型枚举
 *
 * @author mallcoo
 */
public enum ApiClientTypeEnum implements CommonEnum {
    OPEN_AI_COMPLETIONS(1, "openai-completions"),
    OPEN_AI_EMBEDDING(2, "openai-embedding"),
    MALLCOO_API(3, "mallcoo-api"),
    PADDLE_OCR(4, "paddleocr"),
    ;

    private final Integer code;
    private final String desc;

    ApiClientTypeEnum(Integer code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    @Override
    public Integer getCode() {
        return code;
    }

    @Override
    public String getDesc() {
        return desc;
    }
}