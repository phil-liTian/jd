package com.jd.mallcoo.sms.center.common.enums;

/**
 * @author lxq
 * @date 2023-04-25
 */
public enum SmsState  implements CommonEnum{
    /**
     * 冻结
     */
    FREEZE(-1,"冻结"),
    /**
     * 正常
     */
    NORMAL(0,"正常");
    private final int code;
    private final String desc;

    SmsState(int code, String desc) {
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

    public SmsState valueOf(Integer code){
        return  CommonEnum.getEnum(code,SmsState.class);
    }
}
