package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 微信消息类型
 */
public enum WeixinMessageType implements CommonEnum {
    
    Text(1, "文字"),
    Image(2, "图片"),
    Voice(4, "语音"),
    Video(8, "视频"),
    Location(16, "位置");
    
    private final int code;
    private final String desc;
    
    WeixinMessageType(int code, String desc) {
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
