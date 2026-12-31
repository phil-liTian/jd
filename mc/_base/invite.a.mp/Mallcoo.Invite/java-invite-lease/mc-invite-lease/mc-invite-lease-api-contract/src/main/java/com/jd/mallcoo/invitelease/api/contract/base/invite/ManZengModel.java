package com.jd.mallcoo.invitelease.api.contract.base.invite;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.util.List;

/**
 * 满赠
 */
@Data
@Schema(description = "满赠")
public class ManZengModel {
    /**
     * 奖励数量
     */
    @JsonProperty("Count")
    @Schema(description = "奖励数量")
    private Integer count;

    /**
     * 启用时间
     */
    @JsonProperty("txtEnableTime")
    @Schema(description = "启用时间")
    private String txtEnableTime;

    /**
     * 显示时间
     */
    @JsonProperty("txtShowTime")
    @Schema(description = "显示时间")
    private String txtShowTime;

    /**
     * 满赠活动id
     */
    @JsonProperty("IBRID")
    @Schema(description = "满赠活动id")
    private Integer iBRID;

    /**
     * 满赠活动名称
     */
    @JsonProperty("IBRName")
    @Schema(description = "满赠活动名称")
    private String iBRName;

    /**
     * 是否支持额外参与机会
     */
    @JsonProperty("IsExtraChance")
    @Schema(description = "是否支持额外参与机会")
    private String isExtraChance;

    /**
     * 计算规则描述
     */
    @JsonProperty("CalcuRuleDesc")
    @Schema(description = "计算规则描述")
    private String calcuRuleDesc;

    /**
     * 计算方式描述
     */
    @JsonProperty("CalcuWayDesc")
    @Schema(description = "计算方式描述")
    private String calcuWayDesc;

    /**
     * 启用时间【开始】
     */
    @JsonProperty("EnableBeginTime")
    @Schema(description = "启用时间【开始】")
    private String enableBeginTime;

    /**
     * 启用时间【结束】
     */
    @JsonProperty("EnableEndTime")
    @Schema(description = "启用时间【结束】")
    private String enableEndTime;

    /**
     * 展示时间【开始】
     */
    @JsonProperty("ShowBeginTime")
    @Schema(description = "展示时间【开始】")
    private String showBeginTime;

    /**
     * 展示时间【结束】
     */
    @JsonProperty("ShowEndTime")
    @Schema(description = "展示时间【结束】")
    private String showEndTime;

    /**
     * 状态
     */
    @JsonProperty("State")
    @Schema(description = "状态")
    private Integer state;

    /**
     * 对应子规则集合
     */
    @JsonProperty("GetRuleAdvancedList")
    @Schema(description = "对应子规则集合")
    private List<GetRuleAdvancedListItem> getRuleAdvancedList;
}