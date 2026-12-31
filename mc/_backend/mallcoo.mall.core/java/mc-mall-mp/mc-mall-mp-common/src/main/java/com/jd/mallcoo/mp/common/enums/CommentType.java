package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 评论类别
 */
public enum CommentType implements CommonEnum {
    
    ShopComment(1, "商户评论"),
    FilmComment(2, "电影评论");
    
    private final int code;
    private final String desc;
    
    CommentType(int code, String desc) {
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
