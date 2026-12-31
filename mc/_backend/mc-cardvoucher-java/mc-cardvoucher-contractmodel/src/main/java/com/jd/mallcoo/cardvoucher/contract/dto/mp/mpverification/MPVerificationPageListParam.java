package com.jd.mallcoo.cardvoucher.contract.dto.mp.mpverification;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.databind.annotation.JsonDeserialize;
import com.jd.mallcoo.cardvoucher.common.deserializer.MultiFormatLocalDateTimeDeserializer;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.BasePageListParam;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import lombok.EqualsAndHashCode;

import java.time.LocalDateTime;

/**
 * 券核销列表分页查询实体
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Schema(description = "券核销列表分页查询实体")
public class MPVerificationPageListParam extends BasePageListParam {

    private static final long serialVersionUID = 1L;

    /**
     * 卡券名称
     */
    @JsonProperty("Name")
    @Schema(description = "卡券名称")
    private String name;

    /**
     * 卡券类型
     *
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private Integer type;

    /**
     * 商场券模板ID
     */
    @JsonProperty("CardVoucherRuleID")
    @Schema(description = "商场券模板ID")
    private Long cardVoucherRuleID;

    /**
     * 集团券模板ID
     */
    @JsonProperty("GroupRuleID")
    @Schema(description = "集团券模板ID")
    private Long groupRuleID;

    /**
     * 核销时间开始
     */
    @JsonProperty("OperatorTimeBegin")
    @Schema(description = "核销时间开始")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime operatorTimeBegin;

    /**
     * 核销时间结束
     */
    @JsonProperty("OperatorTimeEnd")
    @Schema(description = "核销时间结束")
    @JsonDeserialize(using = MultiFormatLocalDateTimeDeserializer.class)
    private LocalDateTime operatorTimeEnd;

    /**
     * 手机号码
     */
    @JsonProperty("Mobile")
    @Schema(description = "手机号码")
    private String mobile;

    /**
     * 昵称
     */
    @JsonProperty("NickName")
    @Schema(description = "昵称")
    private String nickName;

    /**
     * 券渠道（猫酷券、微信券、……）
     */
    @JsonProperty("PlatformType")
    @Schema(description = "券渠道（猫酷券、微信券、……）")
    private Integer platformType;

    /**
     * 操作对象【核销人】
     */
    @JsonProperty("OperatorName")
    @Schema(description = "操作对象【核销人】")
    private String operatorName;

    /**
     * 所属方类别（查询用）
     *
     * <p>枚举类型: BlevelType</p>
     */
    @JsonProperty("BlevelType")
    @Schema(description = "所属方类别（查询用）")
    private Integer blevelType;
}
