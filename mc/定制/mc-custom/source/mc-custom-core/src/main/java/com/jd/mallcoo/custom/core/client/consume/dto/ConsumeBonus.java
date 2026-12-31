package com.jd.mallcoo.custom.core.client.consume.dto;

import java.time.LocalDateTime;

public class ConsumeBonus {
    //
    // 摘要:
    //     商场ID
    public Long MallID ;

    //
    // 摘要:
    //     商户ID
    public Long ShopID ;

    //
    // 摘要:
    //     获得积分
    public Double Bonus ;

    //
    // 摘要:
    //     当前可用积分
    public Double CurBonus ;

    //
    // 摘要:
    //     历史总积分
    public Double TotalBonus ;

    //
    // 摘要:
    //     备注信息
    public String Remark ;

    //
    // 摘要:
    //     第三个CRM系统，是否拍照积分只使用审批功能
    public Boolean IsOnlyMark ;

    //
    // 摘要:
    //     记录创建时间
    public LocalDateTime CreateTime ;

    //
    // 摘要:
    //     是否第三个CRM系统
    public Boolean IsThirdCRM ;

    //
    // 摘要:
    //     交易ID
    public String TradeID ;
}
