package com.jd.mallcoo.invitelease.service.core.client.user.dto;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2023-03-30
 */
public class ConsumeBonusModel {
    //
    // 摘要:
    //     总条数
    public long Count ;

    //
    // 摘要:
    //     分页标识ID
    public long PagingID ;

    //
    // 摘要:
    //     消费积分集合
    public List<ConsumeBonusDetail> ConsBonusDetailList ;
}
