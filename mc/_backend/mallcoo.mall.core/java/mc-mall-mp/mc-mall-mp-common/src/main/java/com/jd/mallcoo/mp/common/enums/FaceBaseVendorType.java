package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 人脸识别基准厂商
 */
public enum FaceBaseVendorType implements CommonEnum {
    
    HuangXiaoLu(1, "黄小鹿"),
    HorizonRobotics(2, "地平线"),
    Vion(3, "文安智能"),
    Aibee(4, "爱彼"),
    Actiview(5, "星视度"),
    SenseTime(6, "商汤科技"),
    Reconova(7, "瑞为"),
    ZhiMaTech(8, "芝麻科技");
    
    private final int code;
    private final String desc;
    
    FaceBaseVendorType(int code, String desc) {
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
