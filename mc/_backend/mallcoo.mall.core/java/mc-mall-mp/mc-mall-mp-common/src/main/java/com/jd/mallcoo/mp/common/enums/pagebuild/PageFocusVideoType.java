package com.jd.mallcoo.mp.common.enums.pagebuild;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

public enum PageFocusVideoType implements CommonEnum {
    GeneralCode(1, "视频网站通用代码"),
    Upload(2, "上传");
    
    private final int code;
    private final String desc;
    
    PageFocusVideoType(int code, String desc) {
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
