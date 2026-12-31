package com.jd.paas.custom.service.core.client.user.dto;

import java.time.LocalDateTime;

public class SerialNumberWeak {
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
    //     消费金额【必填】
    public Double Amount ;

    //
    // 摘要:
    //     交易时间【必填】
    public LocalDateTime TradeTime ;

    //
    // 摘要:
    //     设备ID【选填】
    public String DeviceID ;

    //
    // 摘要:
    //     交易流水号
    public String TradeSerialNo ;

    //
    // 摘要:
    //     交易单号
    public String TradeNo ;
}
