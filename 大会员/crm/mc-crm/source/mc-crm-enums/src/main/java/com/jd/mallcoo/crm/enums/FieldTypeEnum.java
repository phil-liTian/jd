package com.jd.mallcoo.crm.enums;

/**
 * 用户资料备注字段配置时，字段输入类型枚举
 *
 * @author yuanchengman
 * @date 2021-04-30
 */
public enum FieldTypeEnum implements CommonEnum {
    TEXT(1, "文本类"),
    TEXT_MULTI(2, "文本类（多行）"),
    NUMBER(3, "数字类"),
    CAR_NO(4, "车牌类"),
    SELECT(5, "单选类"),
    SELECT_MULTI(6, "多选类"),
    DATETIME(7, "日期类"),
    PICTURE(8, "图片类"),
    REGION(9, "省市区"),
    CASCADER(10, "多级下拉选择"),
    CREDENTIALS(11, "证件类"),
    ;

    private int code;
    private String desc;

    FieldTypeEnum(int code, String desc) {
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
