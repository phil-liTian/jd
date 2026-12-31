package com.jd.mallcoo.mp.common.enums.common;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * MJs事件类型
 *
 * @author mallcoo
 */
public enum MJsEvent implements CommonEnum {
    /**
     * 页面加载
     */
    PAGE_LOAD(1, "页面加载"),
    /**
     * 点击事件
     */
    CLICK(2, "点击事件"),
    /**
     * 分享事件
     */
    SHARE(3, "分享事件"),
    /**
     * 提交表单
     */
    SUBMIT_FORM(4, "提交表单");

    private final int code;
    private final String desc;

    MJsEvent(int code, String desc) {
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
