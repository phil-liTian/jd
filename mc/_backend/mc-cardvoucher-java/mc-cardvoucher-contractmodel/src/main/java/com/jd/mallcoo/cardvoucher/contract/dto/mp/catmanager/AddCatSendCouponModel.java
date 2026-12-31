package com.jd.mallcoo.cardvoucher.contract.dto.mp.catmanager;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;
import java.util.List;

/**
 * 猫管家2.0发券新增实体
 */
@Data
@Schema(description = "猫管家2.0发券新增实体")
public class AddCatSendCouponModel {

    /**
     * 主键ID
     */
    @JsonProperty("ID")
    @Schema(description = "主键ID")
    private Long id;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 卡券模板ID
     */
    @JsonProperty("CardVoucherRuleID")
    @Schema(description = "卡券模板ID")
    private Long cardVoucherRuleID;

    /**
     * 卡券模板编号
     */
    @JsonProperty("CardVoucherRuleNO")
    @Schema(description = "卡券模板编号")
    private String cardVoucherRuleNO;

    /**
     * 卡券模板名称
     */
    @JsonProperty("CardVoucherRuleName")
    @Schema(description = "卡券模板名称")
    private String cardVoucherRuleName;

    /**
     * 卡券类型
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private Integer type;

    /**
     * 发券方（1:不用核销 2：商场 3：商家）
     * <p>枚举类型: VerificationType</p>
     */
    @JsonProperty("Verification")
    @Schema(description = "发券方（1:不用核销 2：商场 3：商家）")
    private Integer verification;

    /**
     * 发放商场用户集合
     */
    @JsonProperty("JoinMallUserIDList")
    @Schema(description = "发放商场用户集合")
    private List<Long> joinMallUserIDList;

    /**
     * 属性类型（选择商家时显示  默认代发）
     * <p>枚举类型: AttributeType</p>
     */
    @JsonProperty("AttributeType")
    @Schema(description = "属性类型（选择商家时显示  默认代发）")
    private Integer attributeType;

    /**
     * 参与商家
     */
    @JsonProperty("JoinShop")
    @Schema(description = "参与商家")
    private Long joinShop;

    /**
     * 投放ID
     */
    @JsonProperty("PICMID")
    @Schema(description = "投放ID")
    private Long picmid;

    /**
     * 最后修改时间
     */
    @JsonProperty("LastUpdateTime")
    @Schema(description = "最后修改时间")
    private LocalDateTime lastUpdateTime;

    /**
     * 操作人ID
     */
    @JsonProperty("OperatorID")
    @Schema(description = "操作人ID")
    private Long operatorID;

    /**
     * 操作人Name
     */
    @JsonProperty("OperatorName")
    @Schema(description = "操作人Name")
    private String operatorName;

    /**
     * 每人最多领取数量（输入数字正整数）
     */
    @JsonProperty("EPMaxGet")
    @Schema(description = "每人最多领取数量（输入数字正整数）")
    private Integer epMaxGet;

    /**
     * 投放库存
     */
    @JsonProperty("StoreCount")
    @Schema(description = "投放库存")
    private Integer storeCount;

}
