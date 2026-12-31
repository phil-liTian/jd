package com.jd.mallcoo.custom.core.client.coupon.mqdto;

public class MQCouponUseNotifyModel extends MQCouponNotify {
    //
    // 摘要:
    //     券ID
    public Long CouponID ;
    //
    // 摘要:
    //     券模板ID
    public Long CVRID ;
    //
    // 摘要:
    //     卡券名称
    public String Name ;
    //
    // 摘要:
    //     卡券类型
    public Integer Type ;
    //
    // 摘要:
    //     核销方（1:不用核销 2：商场 3：商家）
    public Integer Verification ;
    //
    // 摘要:
    //     核销来源（1:猫管家 2：后台 3：口令核销 4 系统）
    public Integer VerificationSource ;
    //
    // 摘要:
    //     核销时间
    public String OperatorTime ;
    //
    // 摘要:
    //     核销商户名称
    public String OperatorShopName ;
    //
    // 摘要:
    //     核销商户ID
    public Long OperatorShopID ;
    //
    // 摘要:
    //     投放ID
    public Long PICMID ;
    //
    // 摘要:
    //     投放ID加密值（与开放平台一致）
    public String PICMIDEncrypt ;
    //
    // 摘要:
    //     核销商场ID
    public Long OperatorMallID ;
    //
    // 摘要:
    //     核销商场名称
    public String OperatorMallName ;
    //
    // 摘要:
    //     核销人名称
    public String OperatorName ;
    //
    // 摘要:
    //     发券时间
    public String SendTime ;
}
