package com.jd.mallcoo.mp.host.mp.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 抽奖信息模型
 */
@Data
@Schema(description = "抽奖信息模型")
public class LotteryInfoModel {

    /**
     * 编号
     */
    @JsonProperty("ID")
    @Schema(description = "编号")
    private Long id;

    /**
     * 名称
     */
    @JsonProperty("Name")
    @Schema(description = "名称")
    private String name;

    /**
     * 抽奖类型
     */
    @JsonProperty("Type")
    @Schema(description = "抽奖类型")
    private String type;

    /**
     * 抽奖开始时间
     */
    @JsonProperty("StartTime")
    @Schema(description = "抽奖开始时间")
    private LocalDateTime startTime;

    /**
     * 抽奖结束时间
     */
    @JsonProperty("EndTime")
    @Schema(description = "抽奖结束时间")
    private LocalDateTime endTime;

    /**
     * 状态 1|启用 0|禁用 -1|删除
     *
     * <p>枚举类型: Status</p>
     * <p>枚举值: 1-启用, 0-禁用, -1-删除</p>
     */
    @JsonProperty("Status")
    @Schema(description = "状态")
    private Integer status;
}
