package com.jd.mallcoo.mp.common.enums;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 审核状态
 */
public enum ApplyState implements CommonEnum {
    
    Reject(1, "驳回"),
    Pass(2, "运营已审核（通过）"),
    UnReview(3, "待审核(销管审核中)"),
    SaleManagerReviewed(4, "销管已审核（项目审核中）"),
    ProjectReviewed(5, "项目已审核（运营审核中）");
    
    private final int code;
    private final String desc;
    
    ApplyState(int code, String desc) {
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
     * 根据 code 获取枚举值
     *
     * @param code 状态码
     * @return 对应的枚举值，找不到返回 null
     */
    public static ApplyState fromCode(Integer code) {
        if (code == null) {
            return null;
        }
        for (ApplyState state : values()) {
            if (state.code == code) {
                return state;
            }
        }
        return null;
    }
}
