package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 把任务加入开始投放的队列接口的参数
 */
@Data
@Schema(description = "把任务加入开始投放的队列接口的参数")
public class JoinQueueParam {

    private static final long serialVersionUID = 1L;

    /**
     * 后台发券模板ID
     */
    @Schema(description = "后台发券模板ID")
    @JsonProperty("MPPICRID")
    private Long mppicrid;
}
