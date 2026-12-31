package com.jd.mallcoo.invitelease.service.core.client.coupon.dto;

import java.util.List;

public class CancelByVCodesParam {
    //
    // 摘要:
    //     商场ID【必填】
    public long MallID;

    //
    // 摘要:
    //     选填（填则查询此用户下的，不填则不分用户）
    public long UID;

    //
    // 摘要:
    //     券码集合【必填】
    public List<String> VCodes;

    //
    // 摘要:
    //     变更渠道【必填】
    public int ChangeChannel;

    //
    // 摘要:
    //     变更人ID【必填】
    public long ChangePeopleID;

    //
    // 摘要:
    //     变更人【必填】
    public String ChangePeople;

    //
    // 摘要:
    //     变更平台【必填】
    public int ChangePlatform;
}
