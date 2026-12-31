package com.jd.paas.custom.service.core.client.vip.dto;

public class GetInfoByUIDModel {

    //
// 摘要:
//     用户手机号
    public String Mobile;

    //
    // 摘要:
    //     身份证号
    public String IDNumber;

    //
    // 摘要:
    //     真实姓名（与“身份证号”对应）
    public String RealName;

    //
    // 摘要:
    //     生效时间，也是最近一次购买，激活，变更卡级的时间
    public String EnableTime;

    //
    // 摘要:
    //     到期时间
    public String ExpireTime;

    //
// 摘要:
//     首次购买时间
    public String FirstBuyTime;

    //
    // 摘要:
    //     付费会员状态
    //
    //     从未 | 1
    //     生效中 | 2
    //     已过期 | 3
    //     已冻结 | 4
    public Integer MemberPlusStatus;

    //
    // 摘要:
    //     当前（或过期前）卡级id
    public long CardLevelID;

    //
    // 摘要:
    //     当前（或过期前）卡级名称
    public String CardLevelName;

    //
    // 摘要:
    //     当前生效中周期的开始时间
    public String CurrentPeriodEnableTime;

    //
// 摘要:
//     当前生效中周期的结束时间
    public String CurrentPeriodExpireTime;
}
