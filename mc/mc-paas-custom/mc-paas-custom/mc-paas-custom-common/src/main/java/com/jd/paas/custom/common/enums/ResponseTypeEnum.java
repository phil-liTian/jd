package com.jd.paas.custom.common.enums;

/**
 * @Author penghaiqing3
 * @Date 2025/2/26 20:45
 * @Desc 响应类型
 */
public enum ResponseTypeEnum implements CommonEnum  {

    /**
     * 无
     */
    NONE(0,"无"),

    /**
     * 系统功能
     */
    SYSTEM(1,"系统功能"),

    /**
     * 自定义链接
     */
    CUSTOM_URL(2,"自定义"),

    /**
     * 小程序跳转
     */
    MINI_PROGRAM(3,"小程序跳转"),

    /**
     * 图片弹窗
     */
    IMAGE_OPEN(4,"图片弹窗");



    private final int code;
    private final String desc;

    ResponseTypeEnum(int code, String desc) {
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
