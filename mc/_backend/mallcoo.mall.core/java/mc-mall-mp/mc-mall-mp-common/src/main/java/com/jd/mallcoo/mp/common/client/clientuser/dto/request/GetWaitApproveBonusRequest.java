package com.jd.mallcoo.mp.common.client.clientuser.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取待审核摄影奖励请求
 * 对应 C#: GetWaitApprovePTBonusRequest
 */
@Data
@Accessors(chain = true)
public class GetWaitApproveBonusRequest {
    
    /** 商场ID */
    private Long mallID;
    
    /** 页码 */
    private Integer pageIndex;
    
    /** 每页大小 */
    private Integer pageSize;
}
