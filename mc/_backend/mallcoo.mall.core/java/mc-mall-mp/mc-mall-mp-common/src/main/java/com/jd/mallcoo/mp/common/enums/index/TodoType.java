package com.jd.mallcoo.mp.common.enums.index;

import com.jd.mallcoo.mp.common.enums.CommonEnum;

/**
 * 待处理类型[废弃]
 *
 * @author mallcoo
 */
public enum TodoType implements CommonEnum {
    /**
     * 待审核团购退单
     */
    WAIT_AUDIT_TUAN(1, "待审核团购退单"),
    /**
     * 待审核活动报名
     */
    WAIT_AUDIT_ACTIVITY_SIGN(2, "待审核活动报名"),
    /**
     * 待审核拍照积分
     */
    WAIT_AUDIT_PHOTOGRAPH(3, "待审核拍照积分"),
    /**
     * 新增意见反馈
     */
    ADD_OPINION_FEEDBACK(4, "新增意见反馈"),
    /**
     * 新增商户评论
     */
    ADD_SHOP_COMMENT(5, "新增商户评论");

    private final int code;
    private final String desc;

    TodoType(int code, String desc) {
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
