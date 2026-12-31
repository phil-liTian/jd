package com.jd.mallcoo.crm.code;

import com.jd.mallcoo.crm.code.mp.MpBizCodeEnum;

/**
 * 通用异常状态码 0-1000
 */
public enum BizCodeEnum {
    //region 基础异常 0-100

    ERROR(-1, "未知异常"),
    SUCCESS(1, "成功"),
    FAIL(0, "失败"),
    PARAMS_ERROR(2, "参数异常"),
    REPEAT_SUBMIT(3, "重复提交数据"),
    DATA_IS_NULL(4, "数据不存在"),
    TIME_OUT(5, "接口超时"),
    SIGN_ERR(6, "验签错误"),
    SUBMIT_DUPLICATE(7, "重复提交"),
    //endregion

    //region 集团异常
    ORGANIZE_NOT_EXIST(101, "集团不存在"),
    ORGANIZE_FREEZE(102, "集团已冻结"),
    OGNIZE_NOT_NORMAL(103, "集团不存在或已冻结"),
    //endregion

    //业务池异常
    BUSINESS_POOL_NOT_EXIST(101, "业务池不存在"),
    BUSINESS_POOL_FREEZE(102, "业务池已冻结"),
    BUSINESS_POOL_NOT_NORMAL(103, "业务池不存在或已冻结"),
    //

    //region 项目异常
    PROJECT_NOT_EXIST(111, "项目不存在"),
    PROJECT_FREEZE(112, "项目已冻结"),
    PROJECT_NOT_NORMAL(113, "项目不存在或已冻结"),
    //endregion

    //region 用户异常
    USER_NOT_EXIST(121, "用户不存在"),
    USER_FREEZ(122, "用户已冻结"),
    USER_NOT_NORMAL(123, "用户不存在或已冻结"),
    //endregion

    //region 商户异常
    SHOP_NOT_EXIST(131, "商户不存在"),
    SHOP_FREEZ(132, "商户已冻结"),
    SHOP_NOT_NORMAL(133, "商户不存在或已冻结"),
    //endregion

    //积分池异常
    BONUS_POOL_NOT_EXIST(141, "积分池不存在"),
    BONUS_POOL_FREEZE(142, "积分池已冻结"),
    BONUS_POOL_NOT_NORMAL(143, "积分池不存在或已冻结"),

    CATEGORY_NORMAL(211,"业态不存在"),

    CATEGORY_NOT_EMPTY(210,"业态非空"),
    ;
    /**
     * 枚举值
     */
    private final int code;

    /**
     * 枚举描述
     */
    private final String desc;

    BizCodeEnum(int code, String desc) {
        this.code = code;
        this.desc = desc;
    }

    public int getCode() {
        return code;
    }

    public String getDesc() {
        return desc;
    }

    public static MpBizCodeEnum getEnum(int code) {
        for (MpBizCodeEnum e : MpBizCodeEnum.values()) {
            if (e.getCode() == code) {
                return e;
            }
        }

        throw new IllegalArgumentException();
    }
}
