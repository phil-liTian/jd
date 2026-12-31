package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 投放
 */
@Data
public class PutInCoupon {

    /**
     * 投放ID
     */
    @JsonProperty("ID")
    @Schema(description = "投放ID")
    private Long id;

    /**
     * 卡券模板ID
     */
    @JsonProperty("CardVoucherRuleID")
    @Schema(description = "卡券模板ID")
    private Long cardVoucherRuleID;

    /**
     * 卡券类型
     * <p>枚举类型: CardVoucherType</p>
     */
    @JsonProperty("Type")
    @Schema(description = "卡券类型")
    private Integer type;

    /**
     * 商场ID
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    /**
     * 投放渠道ID 1：微信 2：活动 3：优惠 4：团购 5：抽奖 6：签到 7：猫管家发券 8：打印发券 9：后台发券
     */
    @JsonProperty("PutInChannelID")
    @Schema(description = "投放渠道ID 1：微信 2：活动 3：优惠 4：团购 5：抽奖 6：签到 7：猫管家发券 8：打印发券 9：后台发券")
    private Long putInChannelID;

    /**
     * 库存总数(大于等于0)
     */
    @JsonProperty("StoreCount")
    @Schema(description = "库存总数(大于等于0)")
    private Integer storeCount;

    /**
     * 每人最多领取数量（输入数字正整数）
     */
    @JsonProperty("EPMaxGet")
    @Schema(description = "每人最多领取数量（输入数字正整数）")
    private Integer epMaxGet;

    /**
     * 是否开启每人无限领取
     */
    @JsonProperty("IsEPMaxGetInfinite")
    @Schema(description = "是否开启每人无限领取")
    private Boolean isEPMaxGetInfinite;

    /**
     * 每日最多领取数量（输入数字正整数）
     */
    @JsonProperty("EDMaxGet")
    @Schema(description = "每日最多领取数量（输入数字正整数）")
    private Integer edMaxGet;

    /**
     * 是否开启每日无限领取
     */
    @JsonProperty("IsEDMaxGetInfinite")
    @Schema(description = "是否开启每日无限领取")
    private Boolean isEDMaxGetInfinite;

    /**
     * 每人每日最多领取数量（输入数字正整数）
     */
    @JsonProperty("EPEDMaxGet")
    @Schema(description = "每人每日最多领取数量（输入数字正整数）")
    private Integer epedMaxGet;

    /**
     * 是否开启每人每日无限领取（加"?"是为了兼容老的数据和操作）
     */
    @JsonProperty("IsEPEDMaxGetInfinite")
    @Schema(description = "是否开启每人每日无限领取（加'?'是为了兼容老的数据和操作）")
    private Boolean isEPEDMaxGetInfinite;

    /**
     * 第三方ID【各个子系统唯一ID】
     */
    @JsonProperty("ThirdPartyID")
    @Schema(description = "第三方ID【各个子系统唯一ID】")
    private Object thirdPartyID;

    /**
     * 第三方名称
     */
    @JsonProperty("ThirdPartyName")
    @Schema(description = "第三方名称")
    private String thirdPartyName;

    /**
     * 第三方ID子项ID(比如优惠的奖励计划ID)
     */
    @JsonProperty("ThirdPartyItemID")
    @Schema(description = "第三方ID子项ID(比如优惠的奖励计划ID)")
    private Object thirdPartyItemID;

    /**
     * 创建人ID
     */
    @JsonProperty("CreateID")
    @Schema(description = "创建人ID")
    private Long createID;

    /**
     * 创建人名称
     */
    @JsonProperty("CreateName")
    @Schema(description = "创建人名称")
    private String createName;

    /**
     * 创建时间
     */
    @JsonProperty("CreateTime")
    @Schema(description = "创建时间")
    private LocalDateTime createTime;

    /**
     * 最后修改人ID
     */
    @JsonProperty("UpdateID")
    @Schema(description = "最后修改人ID")
    private Long updateID;

    /**
     * 最后修改人名称
     */
    @JsonProperty("UpdateName")
    @Schema(description = "最后修改人名称")
    private String updateName;

    public PutInCoupon() {
        this.isEDMaxGetInfinite = false;
        this.isEPMaxGetInfinite = false;
    }
}
