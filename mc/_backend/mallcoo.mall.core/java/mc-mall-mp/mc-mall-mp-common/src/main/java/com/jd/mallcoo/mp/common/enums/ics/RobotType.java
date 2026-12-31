package com.jd.mallcoo.mp.common.enums.ics;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 在线对话机器人 | 1
 */
public enum RobotType implements CommonEnum {
    OnlineDialog(1, "在线对话机器人"),
    IVR(2, "语音应答机器人");
    
    private final int code;
    private final String desc;
    
    RobotType(int code, String desc) {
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

    /**
     * 根据code获取枚举
     *
     * @param code 代码
     * @return 枚举
     */
    public static RobotType fromCode(Integer code) {
        if (code == null) {
            return null;
        }
        for (RobotType type : RobotType.values()) {
            if (type.getCode() == code) {
                return type;
            }
        }
        return null;
    }
}
