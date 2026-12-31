package com.jd.mallcoo.custom.core.client.user.dto;

public class ReturnConsumeRequest {

    public long MallID;

    //
    // 摘要:
    //     用户ID
    public long UID;

    //
    // 摘要:
    //     退货金额
    public double ReturnAmount;

    //
    // 摘要:
    //     交易ID
    public String TradeID;

    //
    // 摘要:
    //     消费积分记录关联ID
    public long ConsumeBonusHistoryID;

    //
    // 摘要:
    //     积分差价
    public double BonusAmountDifference;

    //
    // 摘要:
    //     是否已经补差价
    public boolean IsAmountDifference;

    //
    // 摘要:
    //     当前处理的退单ID
    public long CurrentReturnID;

    //
    // 摘要:
    //     修改人ID
    public long UpdatorID;

    //
    // 摘要:
    //     修改人
    public String Updator;

    //
    // 摘要:
    //     外部退货单号
    public String ReturnSerialNo;

    //
    // 摘要:
    //     渠道
    public Integer Channel;

    //
    // 摘要:
    //     第三方ID
    public String ThirdPartyID;

    //
    // 摘要:
    //     第三方名称
    public String ThirdPartyName;

    //
    // 摘要:
    //     2021-4-14 是否只检查(预计算)
    public boolean IsOnlyCheck;

    //
    // 摘要:
    //     备注
    public String Remarks;
    
}
