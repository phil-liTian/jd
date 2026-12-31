package com.jd.mallcoo.mp.common.enums.mallcard;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 会员卡字段输入类型
 */
public enum MallCardFieldsType implements CommonEnum {
    Text(0, "文本类"),
    Area(1, "文本类（多行）"),
    Suggest(2, "输入框"),
    Radiobutton(3, "单选类（Radio button）"),
    Checkbox(4, "多选类"),
    Datepicker(5, "日期类"),
    Dropdownbox(6, "单选类"),
    Linkeddropdownbox(7, "联动下拉框"),
    Number(8, "数字类"),
    Photo(9, "图片类"),
    Password(10, "密码类"),
    ProCityArea(11, "省市区"),
    VehicleNumber(12, "车牌号"),
    ManyCheckBox(13, "多选类（CheckBox）"),
    MultiLevelLinkage(14, "多级下拉选择"),
    Credentials(15, "证件类");
    
    private final int code;
    private final String desc;
    
    MallCardFieldsType(int code, String desc) {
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
