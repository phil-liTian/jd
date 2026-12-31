package com.jd.mallcoo.common.enums.model;

import com.jd.mallcoo.common.enums.CommonEnum;

import java.util.Set;

/**
 * 订单来源类型枚举
 *
 * @author mallcoo
 */
public enum SourceTypeEnum implements CommonEnum {
    PHOTOBONUS(1, "小票系统"),
    EVALUATION(2, "评估中心"),
    MODEL_TEST(3, "模型测试")
    ;

    private final Integer code;
    private final String desc;

    SourceTypeEnum(Integer code, String desc) {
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

    /**
     * 跳过路由解析链的来源类型（评估/模型测试直接按 modelVersionId 构造单版本路由）。
     */
    public static final Set<Integer> BYPASS_ROUTING_SOURCE_TYPES = Set.of(
            SourceTypeEnum.EVALUATION.getCode(), SourceTypeEnum.MODEL_TEST.getCode());
}