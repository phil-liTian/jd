package com.jd.mallcoo.cardvoucher.clientcode.enums;

import com.jd.mallcoo.cardvoucher.clientcode.common.CommonEnum;

/**
 * 接口客户端代码
 * OpenAPI 客户端错误码枚举
 */
public enum ClientCodeOpenAPI implements CommonEnum {
    
    // ==================== 公用错误码 ====================
    
    /**
     * 未知异常
     */
    Error(-1, "未知异常"),
    
    /**
     * 失败
     */
    Fail(0, "失败"),
    
    /**
     * 成功
     */
    Success(1, "成功"),
    
    /**
     * 参数异常
     */
    ParameterError(2, "参数异常"),
    
    /**
     * 重复提交数据
     */
    RepeatSubmit(3, "重复提交数据"),
    
    /**
     * 请填写完整信息
     */
    MessageIsNotFull(4, "请填写完整信息"),
    
    /**
     * 配置错误
     */
    ConfigIsError(5, "配置错误"),
    
    /**
     * 暂无数据
     */
    DataIsNull(6, "暂无数据"),
    
    /**
     * 数据异常，请联系开发人员
     */
    DataError(7, "数据异常，请联系开发人员"),
    
    // ==================== 券相关错误码 ====================
    
    /**
     * 券未领取，无法核销
     */
    NotReceive(615, "券未领取，无法核销"),
    
    /**
     * 券已经被核销过，无法再次核销
     */
    Used(616, "券已经被核销过，无法再次核销"),
    
    /**
     * 已过期
     */
    Expire(617, "已过期"),
    
    /**
     * 不在使用时间范围内
     */
    TimeIsYetToCome(626, "不在使用时间范围内"),
    
    /**
     * 已经领取过
     */
    CouponReceive(638, "已经领取过"),
    
    /**
     * 核销商户错误
     */
    VerificationShopError(641, "核销商户错误"),
    
    /**
     * 没有发券的权限
     */
    NotSendCouponPower(648, "没有发券的权限"),
    
    /**
     * 追踪ID不能为空
     */
    TraceIDNotEmpty(654, "追踪ID不能为空"),
    
    /**
     * 商户编号错误
     */
    ShopCodeError(661, "商户编号错误"),
    
    /**
     * 核销商户不能为空，此券为商户券如果需要核销则必须传入商户ID
     */
    VerificationShopNotEmpty(662, "核销商户不能为空，此券为商户券如果需要核销则必须传入商户ID"),
    
    /**
     * 券码错误
     */
    VCodeError(664, "券码错误"),
    
    /**
     * 券状态异常无法核销
     */
    NotVerification(665, "券状态异常无法核销");
    
    private final int code;
    private final String desc;
    
    ClientCodeOpenAPI(int code, String desc) {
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
     * 根据代码获取枚举
     * @param code 错误码
     * @return 对应的枚举实例，未找到返回null
     */
    public static ClientCodeOpenAPI getByCode(int code) {
        for (ClientCodeOpenAPI value : values()) {
            if (value.code == code) {
                return value;
            }
        }
        return null;
    }
}
