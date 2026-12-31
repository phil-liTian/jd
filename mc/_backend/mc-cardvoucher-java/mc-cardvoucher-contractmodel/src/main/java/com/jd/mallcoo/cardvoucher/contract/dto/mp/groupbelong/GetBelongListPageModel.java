package com.jd.mallcoo.cardvoucher.contract.dto.mp.groupbelong;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.cardvoucher.contract.entity.JoinMall;
import com.jd.mallcoo.cardvoucher.contract.entity.JoinShop;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalTime;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.List;

/**
 * 集团券模板分配管理列表分页 回参DTO
 */
@Data
public class GetBelongListPageModel {

    /**
     * 卡券模板ID
     */
    @JsonProperty("ID")
    @Schema(description = "卡券模板ID")
    private Long id;

    /**
     * 卡券模板编号
     */
    @JsonProperty("RuleNo")
    @Schema(description = "卡券模板编号")
    private String ruleNo;

    /**
     * 券名称(标题)
     */
    @JsonProperty("Name")
    @Schema(description = "券名称(标题)")
    private String name;

    /**
     * 有效期描述
     */
    @JsonProperty("UseSpanDsc")
    @Schema(description = "有效期描述")
    private String useSpanDsc;

    /**
     * 有效期是否为空[true:没有有效期;false:有有效期]
     * @deprecated 使用IndateType代替（老数据：IndateType.Empty）
     */
    @Deprecated
    @JsonProperty("IsEmptyValidityDate")
    @Schema(description = "有效期是否为空[true:没有有效期;false:有有效期]")
    private Boolean isEmptyValidityDate;

    /**
     * 是否固定日期
     * @deprecated 使用IndateType代替（老数据：true为IndateType.Fixed，false为IndateType.RelativeDays）
     */
    @Deprecated
    @JsonProperty("IsFixedDate")
    @Schema(description = "是否固定日期")
    private Boolean isFixedDate;

    /**
     * 有效期类别
     * <p>枚举类型: IndateType</p>
     */
    @JsonProperty("IndateType")
    @Schema(description = "有效期类别")
    private Integer indateType;

    /**
     * 固定日期[开始]
     */
    @JsonProperty("FixedDateBegin")
    @Schema(description = "固定日期[开始]")
    private LocalDateTime fixedDateBegin;

    /**
     * 固定日期[结束]
     */
    @JsonProperty("FixedDateEnd")
    @Schema(description = "固定日期[结束]")
    private LocalDateTime fixedDateEnd;

    /**
     * 延后生效天数
     */
    @JsonProperty("DelayEffectiveDays")
    @Schema(description = "延后生效天数")
    private Integer delayEffectiveDays;

    /**
     * 延后生效天数的时分秒
     */
    @JsonProperty("DelayEffectiveTime")
    @Schema(description = "延后生效天数的时分秒")
    private LocalTime delayEffectiveTime;

    /**
     * 有效天数
     */
    @JsonProperty("EffectiveDays")
    @Schema(description = "有效天数")
    private Integer effectiveDays;

    /**
     * 有效天数的时分秒
     */
    @JsonProperty("EffectiveTime")
    @Schema(description = "有效天数的时分秒")
    private LocalTime effectiveTime;

    /**
     * 相对有效期周期类别
     * <p>枚举类型: DateCycleType</p>
     */
    @JsonProperty("DateCycleType")
    @Schema(description = "相对有效期周期类别")
    private Integer dateCycleType;

    /**
     * 库存总数(大于等于0)
     */
    @JsonProperty("StoreCount")
    @Schema(description = "库存总数(大于等于0)")
    private Integer storeCount;

    /**
     * 剩余库存
     */
    @JsonProperty("StoreOverCount")
    @Schema(description = "剩余库存")
    private Integer storeOverCount;

    /**
     * 库存总数(大于等于0)
     */
    @JsonProperty("GroupStoreCount")
    @Schema(description = "库存总数(大于等于0)")
    private Integer groupStoreCount;

    /**
     * 剩余库存
     */
    @JsonProperty("GroupStoreOverCount")
    @Schema(description = "剩余库存")
    private Integer groupStoreOverCount;

    /**
     * 参与商场集合（核销商场）
     */
    @JsonProperty("JoinMallList")
    @Schema(description = "参与商场集合（核销商场）")
    private List<JoinMall> joinMallList;

    /**
     * 参与商家集合（核销商户）
     */
    @JsonProperty("JoinShopList")
    @Schema(description = "参与商家集合（核销商户）")
    private List<JoinShop> joinShopList;

    /**
     * 商场ID【商场券或集团分配至商场券有值】
     */
    @JsonProperty("MallID")
    @Schema(description = "商场ID【商场券或集团分配至商场券有值】")
    private Long mallID;

    /**
     * 商场名【商场券或集团分配至商场券有值】
     */
    @JsonProperty("MallName")
    @Schema(description = "商场名【商场券或集团分配至商场券有值】")
    private String mallName;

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

    /**
     * 最后修改时间
     */
    @JsonProperty("UpdateTime")
    @Schema(description = "最后修改时间")
    private LocalDateTime updateTime;

    /**
     * 集团ID【集团券有值】
     */
    @JsonProperty("GroupID")
    @Schema(description = "集团ID【集团券有值】")
    private Long groupID;

    /**
     * 集团券模板ID【仅集团券模板分配到商场去的此列有值】
     */
    @JsonProperty("GroupRuleID")
    @Schema(description = "集团券模板ID【仅集团券模板分配到商场去的此列有值】")
    private Long groupRuleID;

    /**
     * 集团券模板编号【仅集团券模板分配到商场去的此列有值】
     */
    @JsonProperty("GroupRuleNo")
    @Schema(description = "集团券模板编号【仅集团券模板分配到商场去的此列有值】")
    private String groupRuleNo;
}
