package com.jd.mallcoo.cardvoucher.contract.dto.history;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * 抽奖
 */
@Data
@Schema(description = "抽奖")
public class LotterModel {

    /**
     * 抽奖ID
     */
    @JsonProperty("ID")
    @Schema(description = "抽奖ID")
    private Long id;

    /**
     * 抽奖名称
     */
    @JsonProperty("Name")
    @Schema(description = "抽奖名称")
    private String name;

    /**
     * 抽奖名称
     */
    @JsonProperty("Type")
    @Schema(description = "抽奖名称")
    private Integer type;

    /**
     * 显示开始时间
     */
    @JsonProperty("ListDisplayTimeBegin")
    @Schema(description = "显示开始时间")
    private LocalDateTime listDisplayTimeBegin;

    /**
     * 显示结束时间
     */
    @JsonProperty("ListDisplayTimeEnd")
    @Schema(description = "显示结束时间")
    private LocalDateTime listDisplayTimeEnd;

    /**
     * 开始时间
     */
    @JsonProperty("DisplayTimeBegin")
    @Schema(description = "开始时间")
    private LocalDateTime displayTimeBegin;

    /**
     * 结束时间
     */
    @JsonProperty("DisplayTimeEnd")
    @Schema(description = "结束时间")
    private LocalDateTime displayTimeEnd;

}
