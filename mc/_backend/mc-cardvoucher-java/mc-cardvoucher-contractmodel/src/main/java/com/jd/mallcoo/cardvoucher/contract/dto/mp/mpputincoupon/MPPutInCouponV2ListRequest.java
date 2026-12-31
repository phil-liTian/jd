package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon;

import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import com.jd.mallcoo.cardvoucher.common.deserializer.MultiFormatLocalDateTimeDeserializer;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 后台发券任务分页查询请求（V2）
 */
@Data
@Schema(description = "后台发券任务分页查询请求（V2）")
public class MPPutInCouponV2ListRequest {

    @Schema(description = "数量")
    private Integer pageSize;

    @Schema(description = "页数")
    private Integer pageIndex;

    @Schema(description = "任务编号")
    private Long id;

    @Schema(description = "标题")
    private String title;

    @Schema(description = "备注")
    private String remark;

    @Schema(description = "投放状态（MPPutInState）")
    private Integer putInState;

    @Schema(description = "发券方类型")
    private Integer sendNodeType;

    @Schema(description = "发券方节点ID")
    private Long sendNodeId;

    @Schema(description = "投放时间-开始")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime putInTimeBegin;

    @Schema(description = "投放时间-结束")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime putInTimeEnd;
}
