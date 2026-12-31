package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.ArrayList;
import java.util.List;

/**
 * 后台发券详情响应（V2）
 */
@Data
@Schema(description = "后台发券详情响应（V2）")
public class MPPutInCouponV2DetailResponse {

    @Schema(description = "任务ID")
    private Long id;

    @Schema(description = "标题")
    private String title;

    @Schema(description = "备注")
    private String remark;

    @Schema(description = "发券方类型")
    private Integer sendNodeType;

    @Schema(description = "发券方节点ID")
    private Long sendNodeId;

    @Schema(description = "发券方名称")
    private String sendNodeName;

    @Schema(description = "投放状态")
    private Integer putInState;

    @Schema(description = "是否允许修改")
    private Boolean isUpdate;

    @Schema(description = "发放券列表")
    private List<MPPutInCouponV2DetailCouponDTO> coupons = new ArrayList<>();

    @Schema(description = "投放对象列表")
    private List<MPPutInCouponV2RecipientDTO> recipients = new ArrayList<>();
}
