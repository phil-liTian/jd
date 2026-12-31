package com.jd.mallcoo.mp.host.mp.contract.request.pqrcode;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * PQR场景编辑V2请求
 * 对应 C#: PQRSceneEditV2参数
 */
@Data
@Schema(description = "PQR场景编辑V2请求")
public class PQRSceneEditV2Request {

    @Schema(description = "商场ID")
    private Long mallID;

    @Schema(description = "业务类型标识")
    private Integer its;

    @Schema(description = "场景ID")
    private String sceneID;

    @Schema(description = "活动ID")
    private Long activityId;

    @Schema(description = "活动名称")
    private String activityName;

    @Schema(description = "活动开始时间")
    private LocalDateTime activityStartTime;

    @Schema(description = "活动结束时间")
    private LocalDateTime activityEndTime;

    @Schema(description = "活动类型")
    private Integer activityType;
}
