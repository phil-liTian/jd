package com.jd.mallcoo.custom.mpcore.client.coupon.dto;


import com.fasterxml.jackson.annotation.JsonFormat;

import java.time.LocalDateTime;
import java.util.List;

public class UseCouponOutModel {


    //
    // 摘要:
    //     券码
    public String VCode;
    //
    // 摘要:
    //     券规则ID
    public Long CVRID;
    //
    // 摘要:
    //     核销商户ID
    public Long UseShopID;
    //
    // 摘要:
    //     核销商户名称
    public String UseShopName;
    //
    // 摘要:
    //     核销人ID
    public Long OperatorID;
    //
    // 摘要:
    //     核销人名称
    public String OperatorName;
    //
    // 摘要:
    //     核销时间
    @JsonFormat(pattern = "yyyy/MM/dd HH:mm:ss",timezone = "GMT+8")
    public LocalDateTime OperatorTime;
    //
    // 摘要:
    //     POS机编号
    public String POSID;
    //
    // 摘要:
    //     流水号
    public String TradeSerialNo;
    //
    // 摘要:
    //     订单编号
    public String OrderNo;
    //
    // 摘要:
    //     第三方核销人
    public String ThirdOperator;
    //
    // 摘要:
    //     核销结果代码
    public Integer Code;
    //
    // 摘要:
    //     核销结果描述
    public String CodeMsg;
}
