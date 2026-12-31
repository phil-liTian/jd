package com.jd.mallcoo.custom.contract.request.bandao;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import io.swagger.annotations.ApiModelProperty;

/**
 * 获取拍照申请记录详情请求参数
 *
 * @author system
 * @date 2025-12-18
 */
public class GetPosTicketBonusDetailsRequest extends BaseMallIDRequest {
    
    /**
     * 消费ID
     */
    @ApiModelProperty(value = "消费ID", name = "consumeId")
    private Long consumeId;

    public Long getConsumeId() {
        return consumeId;
    }

    public void setConsumeId(Long consumeId) {
        this.consumeId = consumeId;
    }
}