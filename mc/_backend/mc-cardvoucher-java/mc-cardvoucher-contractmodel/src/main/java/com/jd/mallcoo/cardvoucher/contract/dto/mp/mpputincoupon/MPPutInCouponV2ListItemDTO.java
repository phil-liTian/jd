package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 后台发券任务列表项（V2）
 */
@Data
@Schema(description = "后台发券任务列表项（V2）")
public class MPPutInCouponV2ListItemDTO {

    @Schema(description = "任务编号")
    private long id;

    @Schema(description = "标题")
    private String title;

    @Schema(description = "发券方")
    private String sendNodeName;

    @Schema(description = "发券方类型")
    private int sendNodeType;

    @Schema(description = "投放状态")
    private int putInState;

    @Schema(description = "投放对象数（对应 PutInObject）")
    private long targetCount;

    @Schema(description = "发券券数（券模板种数）")
    private int couponCount;

    @Schema(description = "投放时间")
    private LocalDateTime putInTime;

    @Schema(description = "发券成功量")
    private int successCount;

    @Schema(description = "发券失败量")
    private int failCount;

    @Schema(description = "备注")
    private String remark;

    @Schema(description = "最后修改时间")
    private LocalDateTime updateTime;

    @Schema(description = "最后修改人")
    private String updateName;
}
