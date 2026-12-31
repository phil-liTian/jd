package com.jd.mallcoo.mp.common.enums.pagebuild;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

public enum PageFocusPhotoStyle implements CommonEnum {
    BannerNarrow(1, "横幅（窄）"),
    BannerWide(2, "横幅（宽）"),
    BannerFullScreen(3, "全屏幕"),
    BannerCustomer(4, "");
    
    private final int code;
    private final String desc;
    
    PageFocusPhotoStyle(int code, String desc) {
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
