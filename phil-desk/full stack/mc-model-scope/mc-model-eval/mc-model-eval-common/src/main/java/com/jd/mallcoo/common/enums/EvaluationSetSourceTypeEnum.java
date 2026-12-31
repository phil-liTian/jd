package com.jd.mallcoo.common.enums;

/**
 * 评测集数据来源类型。
 */
public enum EvaluationSetSourceTypeEnum implements CommonEnum {
    /**
     * 从模型识别记录中在线抽样。
     */
    ONLINE_MODEL(1, "线上模型识别"),
    /**
     * Excel 文件导入。
     */
    EXCEL(2, "离线导入"),

    /**
     * 评测集迭代
     */
    DERIVE(3, "评测集迭代"),

    /**
     * 从 Doris 订单最终人工识别结果中在线抽样。
     */
    ONLINE_MANUAL(4, "线上人工识别");

    private final Integer code;

    private final String desc;

    EvaluationSetSourceTypeEnum(Integer code, String desc) {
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
