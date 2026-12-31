package com.jd.mallcoo.custom.contract.base.mq;

import com.jd.mallcoo.custom.contract.base.ICustomValidate;

public class MQUseCouponRequest implements ICustomValidate {
    /// <summary>
    /// 券ID
    /// </summary>
    public long CouponID ;

    /// <summary>
    /// 券模板ID
    /// </summary>
    public long CVRID ;

    /// <summary>
    /// 卡券名称
    /// </summary>
    public String Name ;

    /// <summary>
    /// 卡券类型
    /// </summary>
    public Integer Type ;

    /// <summary>
    /// 核销方（1:不用核销 2：商场 3：商家）
    /// </summary>
    public Integer Verification ;

    /// <summary>
    /// 核销来源（1:猫管家 2：后台 3：口令核销 4 系统）
    /// </summary>
    public Integer VerificationSource ;

    /// <summary>
    /// 核销时间
    /// </summary>
    public String OperatorTime ;

    /// <summary>
    /// 核销商户名称
    /// </summary>
    public String OperatorShopName ;

    /// <summary>
    /// 核销商户ID
    /// </summary>
    public long OperatorShopID ;

    /// <summary>
    /// 投放ID
    /// </summary>
    public long PICMID ;
    /// <summary>
    /// 投放ID加密值（与开放平台一致）
    /// </summary>
    public String PICMIDEncrypt ;

    /// <summary>
    /// 核销商场ID
    /// </summary>
    public long OperatorMallID ;

    /// <summary>
    /// 核销商场名称
    /// </summary>
    public String OperatorMallName ;

    /// <summary>
    /// 核销人名称
    /// </summary>
    public String OperatorName ;

    /// <summary>
    /// 发券时间
    /// </summary>
    public String SendTime ;

    /// <summary>
    /// 商场ID
    /// </summary>
    public long MallID ;

    /// <summary>
    /// 用户ID
    /// </summary>
    public long UserID ;

    /// <summary>
    /// 券码 - 发券时仅第三方券会有值且与券包展示逻辑一致；核销、过期、作废时都有值。
    /// </summary>
    public String VCode ;

    /// <summary>
    /// 券投放渠道枚举
    /// </summary>
    public Integer ChannelEnumValue ;

    // region 渠道ID相关
    /// <summary>
    /// 第三方ID【一级渠道ID】
    /// </summary>
    public String ThirdPartyID ;

    /// <summary>
    /// 第三方ID子项ID(比如优惠的奖励计划ID)【二级渠道ID】
    /// </summary>
    public String ThirdPartyItemID ;

    /// <summary>
    /// 事务ID【三级渠道ID】
    /// </summary>
    public String BussinessID ;

    /// <summary>
    /// 追踪ID【四级渠道ID】
    /// </summary>
    public String TraceID ;
    public  String RuleNo;

    /// <summary>
    /// 是否第三方券码
    /// </summary>
    public Boolean IsThirdVCode ;

    @Override
    public String validate() {
        return null;
    }
    // endregion
}
