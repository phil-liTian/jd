package com.jd.mallcoo.invoicecenter.api.core.client.user.dto;

public class SerialNumberStrong {
    //
    // 摘要:
    //     项目ID【必填】
    public Long MallID ;

    //
    // 摘要:
    //     商户ID【选填】
    public Long ShopID ;

    //
    // 摘要:
    //     第三方商户编号【选填】
    public String ShopCode ;

    //
    // 摘要:
    //     交易单号【必填】
    public String TradeNo ;
}
