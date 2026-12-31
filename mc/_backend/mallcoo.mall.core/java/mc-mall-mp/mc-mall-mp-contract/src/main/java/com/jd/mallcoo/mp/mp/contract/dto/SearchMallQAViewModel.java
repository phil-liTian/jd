package com.jd.mallcoo.mp.mp.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 搜索商场QA视图模型
 */
@Data
@Schema(description = "搜索商场QA视图模型")
public class SearchMallQAViewModel {

    @JsonProperty("MallID")
    @Schema(description = "商场ID")
    private Long mallID;

    @JsonProperty("ApplyTimeStart")
    @Schema(description = "申请时间开始")
    private String applyTimeStart;

    @JsonProperty("ApplyTimeEnd")
    @Schema(description = "申请时间结束")
    private String applyTimeEnd;

    @JsonProperty("UserKeyWord")
    @Schema(description = "用户关键词")
    private String userKeyWord;

    @JsonProperty("IsReply")
    @Schema(description = "是否已回复")
    private String isReply;

    @JsonProperty("Status")
    @Schema(description = "状态")
    private int status;
}
