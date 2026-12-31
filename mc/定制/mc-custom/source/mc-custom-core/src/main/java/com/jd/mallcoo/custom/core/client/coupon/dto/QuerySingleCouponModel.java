package com.jd.mallcoo.custom.core.client.coupon.dto;

public class QuerySingleCouponModel {
    //
    // 摘要:
    //     卡券ID
    public long CardVoucherInfoID;

    //
    // 摘要:
    //     卡券模板ID
    public long CardVoucherRuleID;

    //
    // 摘要:
    //     卡券模板名称
    public String CardVoucherRuleName;

    //
    // 摘要:
    //     副标题
    public String Subtitle;

    //
    // 摘要:
    //     卡券类型
    public int Type;

    //
    // 摘要:
    //     验证码
    public String VCode;

    //
    // 摘要:
    //     手机号码
    public String Mobile;

    //
    // 摘要:
    //     核销商户ID
    public long OperatorShopID;

    //
    // 摘要:
    //     核销商户名称
    public String OperatorShopName;

    //
    // 摘要:
    //     核销商场ID
    public long OperatorMallID;

    //
    // 摘要:
    //     核销商场名称
    public String OperatorMallName;

    //
    // 摘要:
    //     核销人ID【如果核销渠道为开放平台，则这里存储的将是开发者ID】
    public long OperatorID;

    //
    // 摘要:
    //     核销人名称【如果核销渠道为开放平台，则这里存储的将是开发者名称】
    public String OperatorName;

    //
    // 摘要:
    //     核销时间
    public String OperatorTime;

    //
    // 摘要:
    //     使用状态（单券状态）
    public int UseState;

    //
    // 摘要:
    //     用户ID
    public long UserID;

    //
    // 摘要:
    //     用户名
    public String UserName;

    //
    // 摘要:
    //     昵称
    public String NickName;

    //
    // 摘要:
    //     状态
    public int State;

    //
    // 摘要:
    //     简介
    public String Desc;

    //
    // 摘要:
    //     核销方（1:不用核销 2：商场 3：商家）
    public int Verification;

    //
    // 摘要:
    //     券有效期
    public String CouponDesc;

    //
    // 摘要:
    //     使用时段
    public String UsePartTime;

    //
    // 摘要:
    //     使用须知
    public String UseDesc;
}
