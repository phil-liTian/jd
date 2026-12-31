package com.jd.mallcoo.custom.contract.request.xtd;

public class DeductStandardRightsRequest {

    //
    // 摘要:
    //     第三方会员ID
    public String RefID ;
    //
    // 摘要:
    //     优惠金额 核销必传
    public double Amount ;
    //
    // 摘要:
    //     优惠ID 核销必传
    public String RightID ;
    //
    // 摘要:
    //     订单记录字段
    public String OrderRecord ;
    //
    // 摘要:
    //     订单id
    public long OrderId ;
    //
    // 摘要:
    //     车场ID
    public long ParkID ;
    //
    // 摘要:
    //     会员等级ID
    public long CardTypeID ;
    //
    // 摘要:
    //     会员等级
    public String CardTitle ;
    //
    // 摘要:
    //     补差金额
    public int AllowanceAmount ;
    public String Mobile ;
    //
    // 摘要:
    //     会员卡号
    public String CardNo ;
    //
    // 摘要:
    //     猫酷会员ID
    public long UID ;
    //
    // 摘要:
    //     业务核销扩展字段
    public String ExtendFields ;
    //
    // 摘要:
    //     业务相关ID
    public String BusinessID ;
    //
    // 摘要:
    //     二级分类ID
    public String BusiID ;
    //
    // 摘要:
    //     商场ID
    public long MallID ;
    //
    // 摘要:
    //     优惠分钟 核销必传
    public int Minutes ;
}
