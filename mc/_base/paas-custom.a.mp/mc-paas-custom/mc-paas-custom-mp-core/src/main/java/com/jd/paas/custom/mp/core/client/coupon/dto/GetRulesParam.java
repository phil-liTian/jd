package com.jd.paas.custom.mp.core.client.coupon.dto;

import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/6/9 17:21
 * @Desc TODO
 */
@Data
public class GetRulesParam {
    private long MallID;

    private  String Name;
    private  String PlatformRuleNo;
    private int pageIndex;
    private int pageSize;
    private  String Type;
    private int Verification;
}
