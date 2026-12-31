package com.jd.mallcoo.mp.common.enums.promotion;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * PromotionDisplayStyle
 */
public enum PromotionDisplayStyle implements CommonEnum {
    SmallGraphic(1, "模式1：原来的图文模式，不变 | 1"),
    BigGraphicVerlay(2, "模式2：原来的大图模式 | 2"),
    BigImage(3, "模式3：模式2去掉加上去的底部文字遮罩。即只展示上传的大图 | 3"),
    BigGraphicSeparate(4, "模式4：将原本在模式2中展示的活动名称和活动时间（精确到日）移至图片下方单独区域 | 4"),
    TwoGraphic(5, "模式5：一行展示两个活动。每个活动上方为图片（中图），下方为活动名称和活动时间（精确到日）。图片可单独上传，若未上传，则从大图中截取370*230（同模式1的处理方式） | 5");
    
    private final int code;
    private final String desc;
    
    PromotionDisplayStyle(int code, String desc) {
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
