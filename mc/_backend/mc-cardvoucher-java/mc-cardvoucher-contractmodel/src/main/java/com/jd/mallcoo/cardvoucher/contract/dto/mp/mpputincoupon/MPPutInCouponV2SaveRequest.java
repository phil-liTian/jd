package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.ArrayList;
import java.util.List;

/**
 * 后台发券保存请求（V2）
 * <p>
 * id&lt;=0 新增；id&gt;0 更新（整表替换发放券信息与投放对象）。
 */
@Data
@Schema(description = "后台发券保存请求（V2）")
public class MPPutInCouponV2SaveRequest {

    @Schema(description = "任务ID，新增传0或不传")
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

    @Schema(description = "发放券列表")
    private List<MPPutInCouponV2CouponDTO> coupons = new ArrayList<>();

    @Schema(description = "投放对象列表")
    private List<MPPutInCouponV2RecipientDTO> recipients = new ArrayList<>();
}
