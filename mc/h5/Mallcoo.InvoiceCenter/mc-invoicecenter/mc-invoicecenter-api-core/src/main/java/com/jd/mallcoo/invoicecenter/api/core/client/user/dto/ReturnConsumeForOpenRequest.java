package com.jd.mallcoo.invoicecenter.api.core.client.user.dto;

import java.time.LocalDateTime;

public class ReturnConsumeForOpenRequest extends RequestModelConsume {
    //
    // 摘要:
    //     用户ID
    public Long UID ;

    //
    // 摘要:
    //     退货金额
    public Double ReturnAmount ;

    //
    // 摘要:
    //     消费积分记录关联ID
    public Long ConsumeBonusHistoryID ;

    //
    // 摘要:
    //     积分差价
    public Double BonusAmountDifference ;

    //
    // 摘要:
    //     是否已经补差价
    public Boolean IsAmountDifference ;

    //
    // 摘要:
    //     当前处理的退单ID
    public Long CurrentReturnID ;

    //
    // 摘要:
    //     修改人ID
    public Long UpdatorID ;

    //
    // 摘要:
    //     修改人
    public String Updator ;

    //
    // 摘要:
    //     外部退货单号
    public String ReturnSerialNo ;

    //
    // 摘要:
    //     渠道
    public Integer Channel ;

    //
    // 摘要:
    //     第三方ID
    public String ThirdPartyID ;

    //
    // 摘要:
    //     第三方名称
    public String ThirdPartyName ;

    //
    // 摘要:
    //     退货时间
    public LocalDateTime ReturnDateTime ;

    //
    // 摘要:
    //     2021-4-14 是否只检查(预计算)
    public Boolean IsOnlyCheck ;
}
