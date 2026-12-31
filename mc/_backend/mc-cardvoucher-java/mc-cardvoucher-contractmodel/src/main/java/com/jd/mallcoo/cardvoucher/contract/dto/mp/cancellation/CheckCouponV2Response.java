package com.jd.mallcoo.cardvoucher.contract.dto.mp.cancellation;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 撤销核销前校验出参（V2），对齐 UE「券撤销核销 → 搜索券码」展示
 */
@Data
@Schema(description = "撤销核销前校验出参（V2）")
public class CheckCouponV2Response {

    // ---- 券信息 ----
    @Schema(description = "券名称")
    @JsonProperty("Name")
    private String name;

    @Schema(description = "券码")
    @JsonProperty("VCode")
    private String vCode;

    @Schema(description = "UID")
    @JsonProperty("UserID")
    private Long userID;

    @Schema(description = "券明细ID")
    @JsonProperty("CviiD")
    private Long cviiD;

    @Schema(description = "核销方组织架构节点ID（撤销时回传）")
    @JsonProperty("NodeID")
    private Long nodeId;

    // ---- 核销信息 ----
    @Schema(description = "券核销方类型")
    @JsonProperty("UseNodeType")
    private Integer useNodeType;

    @Schema(description = "券核销方类型名称")
    @JsonProperty("UseNodeTypeName")
    private String useNodeTypeName;

    @Schema(description = "券核销主体")
    @JsonProperty("UseNodeName")
    private String useNodeName;

    @Schema(description = "核销业务名称")
    @JsonProperty("UseSourceName")
    private String useSourceName;

    @Schema(description = "核销时间（yyyy-MM-dd HH:mm:ss）")
    @JsonProperty("OperatorTimeDesc")
    private String operatorTimeDesc;

    // ---- 用户信息 ----
    @Schema(description = "用户昵称")
    @JsonProperty("NickName")
    private String nickName;

    @Schema(description = "用户手机号")
    @JsonProperty("Mobile")
    private String mobile;
}
