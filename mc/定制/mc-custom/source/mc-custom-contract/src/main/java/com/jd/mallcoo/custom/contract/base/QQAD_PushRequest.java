package com.jd.mallcoo.custom.contract.base;

public class QQAD_PushRequest implements ICustomValidate {
    /// <summary>
    /// 商场ID
    /// </summary>
    public long MallID ;

    /// <summary>
    /// 订单编号
    /// </summary>
    public String OrderNo ;

    /// <summary>
    /// 订单金额
    /// </summary>
    public Double OrderAmount ;

    /// <summary>
    /// 腾讯广告 标识(卓悦定制)
    /// </summary>
    public String GdtVid ;
    /// <summary>
    /// 微信openid
    /// </summary>
    public String OpenID;

    /// <summary>
    /// 微信小程序Appid
    /// </summary>
    public String AppID;

    @Override
    public String validate() {
        return null;
    }
}
