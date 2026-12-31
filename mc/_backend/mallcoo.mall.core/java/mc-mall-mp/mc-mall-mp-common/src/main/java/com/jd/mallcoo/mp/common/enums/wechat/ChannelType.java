package com.jd.mallcoo.mp.common.enums.wechat;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 直接关注公众号
 */
public enum ChannelType implements CommonEnum {
    FocusPublicAccount(0, "直接关注公众号"),
    AbroadPQRCode(1, "固定带参二维码"),
    ScanPQRCode(2, "扫码积分"),
    WifiOnceClick(3, "一键上网"),
    ShareFollows(4, "分享关注"),
    CircumShake(5, "周边摇一摇"),
    CashRedPacket(6, "现金红包");
    
    private final int code;
    private final String desc;
    
    ChannelType(int code, String desc) {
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
