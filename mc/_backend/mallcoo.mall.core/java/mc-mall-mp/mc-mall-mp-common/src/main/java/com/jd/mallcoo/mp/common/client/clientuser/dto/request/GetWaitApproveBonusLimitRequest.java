package com.jd.mallcoo.mp.common.client.clientuser.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取待审核奖励限额请求
 * 对应 C#: GetWaitApproveBonusLimitRequest
 */
@Data
@Accessors(chain = true)
public class GetWaitApproveBonusLimitRequest {
    
    /** 商场ID */
    private Long mallID;
}
