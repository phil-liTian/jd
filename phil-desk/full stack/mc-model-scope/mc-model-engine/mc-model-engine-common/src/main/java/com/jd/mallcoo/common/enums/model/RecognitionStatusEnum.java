package com.jd.mallcoo.common.enums.model;

import com.jd.mallcoo.common.enums.CommonEnum;

/**
 * 识别状态枚举（字段级仅用 SUCCESS/FAILED，PARTIAL 仅出现在整笔聚合层）
 *
 * @author mallcoo
 */
public enum RecognitionStatusEnum implements CommonEnum {
    SUCCESS(1, "成功"),
    PARTIAL(2, "部分成功"),
    FAILED(3, "失败");

    private final Integer code;
    private final String desc;

    RecognitionStatusEnum(Integer code, String desc) {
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
