package com.jd.mallcoo.tuan.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 团购详情页请求
 */
@Data
public class TuanDetailRequest {

    /**
     * 商场编号
     */
    @Schema(description = "商场编号")
    @JsonProperty("MallId")
    private long mallId;

    /**
     * 团购编号
     */
    @Schema(description = "团购编号")
    @JsonProperty("TuanId")
    private long tuanId;

    /**
     * 用户编号
     */
    @Schema(description = "用户编号")
    @JsonProperty("UserId")
    private Long userId;

    /**
     * 拼团Id
     */
    @Schema(description = "拼团Id")
    @JsonProperty("GroupId")
    private long groupId;

    /**
     * 是否拼单
     */
    @Schema(description = "是否拼单")
    @JsonProperty("IsGroupOrder")
    private boolean isGroupOrder;

    /**
     * 数据来源
     */
    @Schema(description = "数据来源")
    @JsonProperty("DataSource")
    private Integer dataSource;
}
